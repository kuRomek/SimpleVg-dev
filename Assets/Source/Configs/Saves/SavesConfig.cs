using kuRomek.SimpleVg;
using UnityEngine;

[CreateAssetMenu(fileName = "Saves", menuName = "Configs/Saves")]
public class SavesConfig : ScriptableObject
{
    [SerializeField] private SaveConflictResolution _saveConflictResolution;

    public GameStatePack DefaultState { get; private set; }

    public SaveSettingsData GetSaveSettings()
    {
        var conflictResolver = GetCustomConflictResolver();

        if (_saveConflictResolution == SaveConflictResolution.Custom && conflictResolver == null)
        {
            Debug.LogWarning("Custom conflict resolution was chosen but no custom conflict resolver was implemented. " +
                "Switching conflict resolution choice to \"LatestWin\"");

            _saveConflictResolution = SaveConflictResolution.LatestWins;
        }

        return new()
        {
            CloudSaveProvider = GetCloudSaveProvider(),
            ConflictResolution = _saveConflictResolution,
            ConflictResolver = GetCustomConflictResolver(),
        };
    }

    public GameStatePack GetBlankState(string slotId) => new()
    {
        AudioSettings = new()
        {
            MasterVolume = 0.5f,
            MusicVolume = 0.5f,
            SoundsVolume = 0.5f,
        },

        Enemies = new(),
    };

    private ICloudSaveProvider GetCloudSaveProvider() => null;

    private ISaveConflictResolver GetCustomConflictResolver() => null;
}
