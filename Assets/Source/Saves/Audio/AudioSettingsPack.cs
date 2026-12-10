using System;
using MemoryPack;

[MemoryPackable, Serializable]
public partial struct AudioSettingsPack
{
    public AudioSettingsPack(float masterVolume, float musicVolume, float soundsVolume)
    {
        MasterVolume = masterVolume;
        MusicVolume = musicVolume;
        SoundsVolume = soundsVolume;
    }

    public float MasterVolume;
    public float MusicVolume;
    public float SoundsVolume;
}
