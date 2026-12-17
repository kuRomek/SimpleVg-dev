using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace kuRomek.SimpleVg
{
    public class AudioPlayer : Installer
    {
        private const string AudioMixerPath = "AudioMixer";
        private const string AudioConfigPath = "Audio";

        [SerializeField] private AudioSourcePool _audioSourcePoolPrefab;
        [SerializeField] private SingleAudioSource _singleAudioSourcePrefab;

        private static AudioPlayer _instance;

        private AudioMixer _audioMixer;
        private Dictionary<AudioTrack, IAudioSourceUnit> _audioSources = new();

        protected override void Install()
        {
            if (_instance != null)
            {
                Debug.LogError($"Multiple instances of {nameof(AudioPlayer)} detected. Leaving the last instantiated one.");
                Destroy(_instance.gameObject);
            }

            _instance = this;

            _instance.gameObject.name = nameof(AudioPlayer);

            var config = Resources.Load<AudioConfig>(AudioConfigPath);
            _audioMixer = Resources.Load<AudioMixer>(AudioMixerPath);

            if (config == null || _audioMixer == null)
            {
                throw new System.NullReferenceException($"{nameof(AudioConfig)} or {nameof(AudioMixer)} could not be" +
                    "found in Resources. Possibly haven't imported Context.unitypackage");
            }

            foreach (var data in config.AudioTracksData)
            {
                AudioMixerGroup[] groups = _audioMixer.FindMatchingGroups(data.Track.ToString());

                if (groups.Length == 1)
                {
                    IAudioSourceUnit audioSourceUnit;

                    if (data.SingleSource)
                    {
                        var source = Instantiate(_singleAudioSourcePrefab, transform);
                        source.gameObject.name = data.Track.ToString() + "Source";
                        audioSourceUnit = source;
                    }
                    else
                    {
                        var source = Instantiate(_audioSourcePoolPrefab, transform);
                        source.gameObject.name = data.Track.ToString() + "Source";
                        audioSourceUnit = source;
                    }

                    audioSourceUnit.Initialize(groups[0]);
                    _audioSources[data.Track] = audioSourceUnit;
                }
                else
                {
                    throw new System.FormatException("Config file doesn't match audio mixer groups. Each track name " +
                        "have to be exactly the same as audio mixer group name, and one name cannot be substring of " +
                        "other.");
                }
            }
        }

        public static float GetVolume(AudioTrack audioTrack)
        {
            return _instance.GetVolumeInternal(audioTrack);
        }

        public static void SetVolume(AudioTrack audioTrack, float linearVolume)
        {
            _instance.SetVolumeInternal(audioTrack, Mathf.Clamp01(linearVolume));
        }

        public static void PlaySoundEffect(AudioTrack track, SoundUnit soundEffect, Vector3? position = null)
        {
            _instance.PlaySoundEffectInternal(track, soundEffect, position).Forget();
        }

        public static void PlayMusic(AudioTrack track, MusicUnit musicUnit)
        {
            _instance.PlayMusicInternal(track, musicUnit);
        }

        private float GetVolumeInternal(AudioTrack audioTrack)
        {
            if (_audioMixer.GetFloat(audioTrack.ToString(), out float value))
                return value;
            else
                throw new System.Exception("The exposed volume parameter's name have to match exactly audio mixer " +
                    "group name.");
        }

        private void SetVolumeInternal(AudioTrack audioTrack, float volume)
        {
            if (_audioMixer.SetFloat(audioTrack.ToString(), volume == 0f ? -80f : Mathf.Log10(volume) * 20f) == false)
                throw new System.Exception("The exposed volume parameter's name have to match exactly audio mixer " +
                    "group name.");
        }

        private async UniTaskVoid PlaySoundEffectInternal(AudioTrack track, SoundUnit soundEffect, Vector3? position = null)
        {
            AudioSource audioSource = _audioSources[track].Get();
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

            if (_audioSources[track] is AudioSourcePool pool && audioSource != null)
                pool.Release(audioSource);
        }

        private void PlayMusicInternal(AudioTrack track, MusicUnit musicUnit)
        {
            AudioSource audioSource = _audioSources[track].Get();

            audioSource.Stop();
            audioSource.clip = musicUnit.Clip;
            audioSource.Play();
        }
    }
}
