using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using kuRomek.SimpleVG;
using UnityEngine;

public class SaveSystem
{
    private const string SlotToCurrentId = "current";

    public event Action BeforeSave;
    public event Action Saved;
    public event Action Loaded;

    public GameStatePack CurrentState { get; private set; }
    public string CurrentSlotId { get; private set; }

    public async UniTask LoadCurrentSlotIdAsync(string defaultSlotId)
    {
        var saveData = await GameState.LoadAsync<string>(SlotToCurrentId);

        if (saveData != null)
        {
            CurrentSlotId = saveData.Data;
        }
        else
        {
            CurrentSlotId = defaultSlotId;
            await SaveCurrentSlotAsync();
        }
    }

    public async UniTask LoadAsync(string slotId)
    {
        var saveData = await GameState.LoadAsync<GameStatePack>(slotId);

        if (saveData != null)
        {
            CurrentState = saveData.Data;
        }
        else
        {
            CurrentState = Configs.Saves.GetBlankState(slotId);
            await SaveAsync(slotId);
        }

        Loaded?.Invoke();
    }

    public async UniTask SaveAsync(string slotId)
    {
        BeforeSave?.Invoke();
        await GameState.SaveAsync(slotId, CurrentState);
        Saved?.Invoke();
    }

    public async UniTask SetCurrentSlotId(string id)
    {
        CurrentSlotId = id;

        await SaveCurrentSlotAsync();
    }

    public void UpdateAudioSettingsVolume(float master, float music, float sounds)
    {
        var state = CurrentState;
        var audioSettings = state.AudioSettings;

        audioSettings.MasterVolume = master;
        audioSettings.MusicVolume = music;
        audioSettings.SoundsVolume = sounds;

        state.AudioSettings = audioSettings;
        CurrentState = state;
    }

    public void UpdateMasterVolume(float value)
    {
        var state = CurrentState;
        var audioSettings = state.AudioSettings;

        audioSettings.MasterVolume = value;

        state.AudioSettings = audioSettings;
        CurrentState = state;
    }

    public void UpdateMusicVolume(float value)
    {
        var state = CurrentState;
        var audioSettings = state.AudioSettings;

        audioSettings.MusicVolume = value;
        state.AudioSettings = audioSettings;

        CurrentState = state;
    }

    public void UpdateSoundsVolume(float value)
    {
        var state = CurrentState;
        var audioSettings = state.AudioSettings;

        audioSettings.SoundsVolume = value;

        state.AudioSettings = audioSettings;
        CurrentState = state;
    }

    public void SetEnemy(int id, Vector3 position, Quaternion rotation)
    {
        var state = CurrentState;
        Dictionary<int, EnemyTransformPack> enemies = state.Enemies;

        enemies ??= new();

        enemies[id] = new() { Position = position, Rotation = rotation };

        state.Enemies = enemies;
        CurrentState = state;
    }

    public void DeleteEnemy(int id)
    {
        Dictionary<int, EnemyTransformPack> enemies = CurrentState.Enemies;

        if (enemies == null)
            return;

        enemies.Remove(id);
    }

    public void ClearEnemies()
    {
        Dictionary<int, EnemyTransformPack> enemies = CurrentState.Enemies;

        if (enemies == null)
            return;

        enemies.Clear();
    }

    private async UniTask SaveCurrentSlotAsync()
    {
        await GameState.SaveAsync(SlotToCurrentId, CurrentSlotId);
    }
}
