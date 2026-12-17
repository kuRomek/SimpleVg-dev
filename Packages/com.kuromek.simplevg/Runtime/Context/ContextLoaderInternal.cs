using UnityEngine;

namespace kuRomek.SimpleVg
{
    public static class ContextLoaderInternal
    {
        public static void Load()
        {
            Utils.InstallerLoader.Load<AudioPlayer>(nameof(AudioPlayer));
            Utils.InstallerLoader.Load<GlobalVolumeInstaller>(nameof(GlobalVolumeInstaller));
            Utils.InstallerLoader.Load<EventSystemInstaller>(nameof(EventSystemInstaller));
            Utils.InstallerLoader.Load<InputController>(nameof(InputController));
            Utils.InstallerLoader.Load<GameState>(nameof(GameState));
        }
    }
}
