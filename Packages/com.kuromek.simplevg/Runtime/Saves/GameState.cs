using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MemoryPack;
using UnityEngine;

namespace kuRomek.SimpleVg
{
    public class GameState : Installer
    {
        private static GameState _instance;

        private readonly Dictionary<string, long> _revisions = new();

        private LocalSaveStorage _localSaveStorage;
        private ICloudSaveProvider _cloudSaveProvider;
        private SaveConflictResolution _conflictResolution;
        private ISaveConflictResolver _conflictResolver;

        protected override void Install()
        {
            if (_instance != null)
            {
                Debug.LogError($"Multiple instances of {nameof(GameState)} detected. Leaving the last instantiated one.");
                Destroy(_instance.gameObject);
            }

            _instance = this;

            _instance.gameObject.name = nameof(GameState);

            _localSaveStorage = new();
        }

        public static void SetSettings(SaveSettingsData settings)
        {
            _instance._cloudSaveProvider = settings.CloudSaveProvider;
            _instance._conflictResolution = settings.ConflictResolution;
            _instance._conflictResolver = settings.ConflictResolver;

            if (settings.ConflictResolution == SaveConflictResolution.Custom && settings.ConflictResolver == null)
                throw new ArgumentNullException("Custom conflict resolution was chosen but no resolver was provided");
        }

        public static async UniTask<SaveData<T>> LoadAsync<T>(string slotId)
        {
            return await _instance.LoadAsyncInternal<T>(slotId);
        }

        public static async UniTask SaveAsync<T>(string slotId, T data)
        {
            await _instance.SaveAsyncInternal(slotId, data);
        }

        private async UniTask<SaveData<T>> LoadAsyncInternal<T>(string slotId)
        {
            byte[] localData = null;
            byte[] cloudData = null;

            localData = await _localSaveStorage.LoadAsync(slotId);

            if (_cloudSaveProvider != null && _cloudSaveProvider.Available)
                cloudData = await _cloudSaveProvider.DownloadAsync(slotId);

            if (localData == null && cloudData == null)
                return null;

            SaveData<T> deserializedData;

            if (cloudData == null)
            {
                deserializedData = MemoryPackSerializer.Deserialize<SaveData<T>>(localData);
            }
            else if (localData == null)
            {
                deserializedData = MemoryPackSerializer.Deserialize<SaveData<T>>(cloudData);
            }
            else
            {
                deserializedData = ResolveConflicts(
                    MemoryPackSerializer.Deserialize<SaveData<T>>(localData),
                    MemoryPackSerializer.Deserialize<SaveData<T>>(cloudData));
            }


            _revisions[slotId] = deserializedData.Revision;

            return deserializedData;
        }

        private async UniTask SaveAsyncInternal<T>(string slotId, T data)
        {
            long revision = _revisions.GetValueOrDefault(slotId) + 1;

            SaveData<T> saveData = new(data, DateTime.UtcNow.Ticks, revision);

            byte[] serializedData = MemoryPackSerializer.Serialize(saveData);

            await _localSaveStorage.SaveAsync(slotId, serializedData);

            if (_cloudSaveProvider != null && _cloudSaveProvider.Available)
                await _cloudSaveProvider.UploadAsync(slotId, serializedData);
        }

        private SaveData<T> ResolveConflicts<T>(SaveData<T> local, SaveData<T> cloud) => _conflictResolution switch
        {
            SaveConflictResolution.LocalWins => local,
            SaveConflictResolution.CloudWins => cloud,
            SaveConflictResolution.LatestWins => local.Revision > cloud.Revision ? local : cloud,
            SaveConflictResolution.Custom => _conflictResolver.ResolveConflicts(local, cloud),
            _ => throw new ArgumentOutOfRangeException(nameof(_conflictResolution)),
        };
    }
}
