using kuRomek.SimpleVG;
using UnityEngine;

public class CloudSaveInstaller : Installer
{
    private static CloudSaveInstaller _instance;

    protected override void Install()
    {
        if (_instance != null)
        {
            Debug.LogError($"Multiple instances of {nameof(CloudSaveInstaller)} detected. Leaving the last instantiated one.");
            Destroy(_instance.gameObject);
        }

        _instance = this;

        _instance.gameObject.name = nameof(CloudSaveInstaller);

        GameState.SetSettings(Configs.Saves.GetSaveSettings());
    }
}
