# SimpleVg

A lightweight, simple to use Unity plugin with the basic building blocks for a game project that includes:

- **DI** — dependency injection container and installers
- **Reactive values** — observable properties
- **Services** — configs, input, audio, saves
- **MVP** — base classes for the Model-View-Presenter pattern

**Requires:** Unity 6000.3+

## Installation

1. Install the dependencies (see below).
2. Add the package via Package Manager (*Add package from git URL*):

   ```
   https://github.com/kuRomek/SimpleVg.git?path=Packages/com.kuromek.simplevg
   ```

3. Import `Context.unitypackage` from the package folder.

## Dependencies

| Package | Source |
|---|---|
| [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) | upm: `https://github.com/GlitchEnzo/NuGetForUnity.git?path=/src/NuGetForUnity` |
| [MemoryPack](https://github.com/Cysharp/MemoryPack) | NuGet: `MemoryPack`, plus upm: `https://github.com/Cysharp/MemoryPack.git?path=src/MemoryPack.Unity/Assets/MemoryPack.Unity` |
| [UniTask](https://github.com/Cysharp/UniTask) | upm: `https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask` |
| [Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.18/manual/index.html) | Unity Package Manager |
| [Universal Render Pipeline](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-introduction) | Unity Package Manager |

> After installing NuGetForUnity, set **Project Settings → NuGet For Unity → Placement** to **In Packages Folder**.
> MemoryPack needs both parts installed: the NuGet package and the upm package.

## Credits

Sound effects generated with https://sfxr.me/.
