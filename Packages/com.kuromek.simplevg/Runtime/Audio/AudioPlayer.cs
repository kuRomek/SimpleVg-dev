using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace kuRomek.SimpleVG
{
    public class AudioPlayer : Installer
    {
        private const string AudioResourcesPath = "Audio";

        [SerializeField] private AudioSourcePool _soundAudioSourcePool;
        [SerializeField] private AudioSource _musicAudioSource;

        private static AudioPlayer _instance;
        private AudioMixer _audioMixer;
        private Dictionary<AudioTrack, AudioMixerGroup> _audioMixerGroups = new();

        protected override void Install()
        {
            if (_instance != null)
            {
                Debug.LogError($"Multiple instances of {nameof(AudioPlayer)} detected. Leaving the last instantiated one.");
                Destroy(_instance.gameObject);
            }

            _instance = this;

            _instance.gameObject.name = nameof(AudioPlayer);

            _audioMixer = Resources.Load<AudioMixer>(AudioResourcesPath + "/AudioMixer");

            foreach (var group in _audioMixer.FindMatchingGroups(""))
                if (System.Enum.TryParse(group.name, out AudioTrack audioTrack))
                    _audioMixerGroups[audioTrack] = group;

            _soundAudioSourcePool.Initialize(_audioMixerGroups[AudioTrack.Sounds]);
            _musicAudioSource.outputAudioMixerGroup = _audioMixerGroups[AudioTrack.Music];
        }

        public static float GetVolume(AudioTrack audioTrack)
        {
            return _instance.GetVolumeInternal(audioTrack);
        }

        public static void SetVolume(AudioTrack audioTrack, float linearVolume)
        {
            _instance.SetVolumeInternal(audioTrack, Mathf.Clamp01(linearVolume));
        }

        public static void PlaySoundEffect(SoundUnit soundEffect, Vector3? position = null)
        {
            _instance.PlaySoundEffectInternal(soundEffect, position).Forget();
        }

        public static void PlayMusic(MusicUnit musicUnit)
        {
            _instance.PlayMusicInternal(musicUnit);
        }

        private float GetVolumeInternal(AudioTrack audioTrack)
        {
            return _audioMixer.GetFloat(audioTrack.ToString(), out float value) ? value : -1f;
        }

        private void SetVolumeInternal(AudioTrack audioTrack, float volume)
        {
            _audioMixer.SetFloat(audioTrack.ToString(), volume == 0f ? -80f : Mathf.Log10(volume) * 20f);
        }

        private async UniTaskVoid PlaySoundEffectInternal(SoundUnit soundEffect, Vector3? position = null)
        {
            AudioSource audioSource = _soundAudioSourcePool.Get();
            audioSource.volume = soundEffect.Volume;
            audioSource.pitch = Random.Range(soundEffect.PitchRange.x, soundEffect.PitchRange.y);

            if (position is Vector3 value)
            {
                audioSource.transform.position = value;
                audioSource.spatialBlend = 1f;
                audioSource.minDistance = 4f;
            }
            else
            {
                audioSource.spatialBlend = 0f;
            }

            audioSource.PlayOneShot(soundEffect.SoundClip);

            await UniTask.WaitWhile(() => audioSource != null && audioSource.isPlaying);

            if (audioSource != null)
                _soundAudioSourcePool.Release(audioSource);
        }

        private void PlayMusicInternal(MusicUnit musicUnit)
        {
            _musicAudioSource.Stop();
            _musicAudioSource.clip = musicUnit.Clip;
            _musicAudioSource.Play();
        }

    }
}
