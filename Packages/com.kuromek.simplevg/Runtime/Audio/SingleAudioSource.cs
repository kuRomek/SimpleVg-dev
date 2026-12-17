using UnityEngine;
using UnityEngine.Audio;

namespace kuRomek.SimpleVg
{
    public class SingleAudioSource : MonoBehaviour, IAudioSourceUnit
    {
        [SerializeField] private AudioSource _audioSource;

        void IAudioSourceUnit.Initialize(AudioMixerGroup audioMixerGroup)
        {
            _audioSource.outputAudioMixerGroup = audioMixerGroup;
        }

        AudioSource IAudioSourceUnit.Get()
        {
            return _audioSource;
        }
    }
}
