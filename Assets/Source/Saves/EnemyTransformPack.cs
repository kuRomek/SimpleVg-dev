using MemoryPack;
using UnityEngine;

[MemoryPackable]
public partial struct EnemyTransformPack
{
    public Vector3 Position;
    public Quaternion Rotation;
}