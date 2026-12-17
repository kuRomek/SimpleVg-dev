using kuRomek.SimpleVg;
using UnityEngine;

public static class ContextLoader
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        ContextLoaderInternal.Load();

        Utils.InstallerLoader.Load<ConfigsInstaller>(nameof(ConfigsInstaller));
        Utils.InstallerLoader.Load<CloudSaveInstaller>(nameof(CloudSaveInstaller));
    }
}
