using System;
using System.Collections.Generic;
using MemoryPack;

[MemoryPackable, Serializable]
public partial struct GameStatePack
{
    public AudioSettingsPack AudioSettings;
    public Dictionary<int, EnemyTransformPack> Enemies;
}
