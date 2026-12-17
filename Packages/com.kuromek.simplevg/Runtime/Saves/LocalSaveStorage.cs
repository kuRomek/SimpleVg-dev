using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace kuRomek.SimpleVg
{
    public class LocalSaveStorage
    {
        private readonly string _directory;

        public LocalSaveStorage()
        {
            _directory = Path.Combine(
                Application.persistentDataPath,
                "Saves"
            );
        }

        public async UniTask<byte[]> LoadAsync(string slotId)
        {
            string path = GetPath(slotId);

            if (!File.Exists(path))
                return null;

            return await File.ReadAllBytesAsync(path);
        }

        public async UniTask SaveAsync(string slotId, byte[] data)
        {
            Directory.CreateDirectory(_directory);

            string path = GetPath(slotId);

            await File.WriteAllBytesAsync(path, data);
        }

        public void Delete(string slotId)
        {
            string path = GetPath(slotId);

            if (File.Exists(path))
                File.Delete(path);
        }

        private string GetPath(string slotId)
        {
            return Path.Combine(_directory, $"{slotId}.save");
        }
    }
}
