using kuRomek.SimpleVG;
using UnityEngine;
using UnityEngine.UI;

public class DebugUtils : MonoBehaviour
{
    [SerializeField] private Slider _masterVolume;
    [SerializeField] private Slider _musicVolume;
    [SerializeField] private Slider _soundsVolume;
    [SerializeField] private MusicUnit _musicUnit;
    [SerializeField] private SoundUnit[] _soundUnits;
    [SerializeField] private string _audioSettingsSaveId;

    private float _soundCooldown = 0.5f;
    private float _timeLeft = 0f;
    private SaveSystem _saveSystem;

    private void Construct(SaveSystem saveSystem)
    {
        _saveSystem = saveSystem;
        Initialize();
    }

    private void Update()
    {
        if (_timeLeft > 0f)
            _timeLeft -= Time.deltaTime;
    }

    private void Initialize()
    {
        AudioSettingsPack audioSettings = _saveSystem.CurrentState.AudioSettings;

        AudioPlayer.SetVolume(AudioTrack.Master, audioSettings.MasterVolume);
        AudioPlayer.SetVolume(AudioTrack.Music, audioSettings.MusicVolume);
        AudioPlayer.SetVolume(AudioTrack.Sounds, audioSettings.SoundsVolume);

        _masterVolume.value = audioSettings.MasterVolume;
        _musicVolume.value = audioSettings.MusicVolume;
        _soundsVolume.value = audioSettings.SoundsVolume;

        _masterVolume.onValueChanged.AddListener(OnMasterVolumeChanged);
        _musicVolume.onValueChanged.AddListener(OnMusicVolumeChanged);
        _soundsVolume.onValueChanged.AddListener(OnSoundVolumeChanged);

        AudioPlayer.PlayMusic(_musicUnit);
    }

    private void OnMasterVolumeChanged(float value)
    {
        SetMasterVolume(value, true);
    }

    private void OnMusicVolumeChanged(float value)
    {
        SetMusicVolume(value);
    }

    private void OnSoundVolumeChanged(float value)
    {
        SetSoundVolume(value, true);
    }

    private void SetMasterVolume(float value, bool playSoundEffect = false)
    {
        AudioPlayer.SetVolume(AudioTrack.Master, value);

        if (playSoundEffect)
            PlaySoundEffect();

        _saveSystem.UpdateMasterVolume(value);
    }

    private void SetMusicVolume(float value)
    {
        AudioPlayer.SetVolume(AudioTrack.Music, value);
        _saveSystem.UpdateMusicVolume(value);
    }

    private void SetSoundVolume(float value, bool playSoundEffect = false)
    {
        AudioPlayer.SetVolume(AudioTrack.Sounds, value);

        if (playSoundEffect)
            PlaySoundEffect();

        _saveSystem.UpdateSoundsVolume(value);
    }

    private void PlaySoundEffect()
    {
        if (_timeLeft <= 0f)
        {
            AudioPlayer.PlaySoundEffect(_soundUnits[Random.Range(0, _soundUnits.Length)], Vector3.zero);
            _timeLeft = _soundCooldown;
        }
    }
}
