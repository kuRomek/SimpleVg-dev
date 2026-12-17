using UnityEngine;
using UnityEngine.Audio;

namespace kuRomek.SimpleVg
{
    public interface IAudioSourceUnit
    {
        void Initialize(AudioMixerGroup audioMixerGroup);
        AudioSource Get();
    }
}
