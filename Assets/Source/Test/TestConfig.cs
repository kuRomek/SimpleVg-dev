using System;
using UnityEngine;

namespace kuRomek.SimpleVg
{
    [CreateAssetMenu(fileName = "Test", menuName = "Configs/Test")]
    public class TestConfig : ScriptableObject
    {
        [field: SerializeField] public EnemyView EnemyPrefab { get; private set; }
        [field: SerializeField, Range(1, 100)] public int EnemyCountMax { get; private set; } = 30;
        [field: SerializeField] public SoundUnit SpawnSound { get; private set; }
        [field: SerializeField] public TestData Data { get; private set; }
    }

    [Serializable]
    public struct TestData
    {
        [Range(0.1f, 10f)] public float Speed;
        [Range(0.1f, 80f)] public float Acceleration;
        [Range(0.1f, 10f)] public float MouseSensitivity;
        [Range(0.1f, 30f)] public float JumpForce;
        [Range(0.1f, 1000f)] public float Damage;
        [Range(0.1f, 30f)] public float DamageForce;
        [Range(0.1f, 100f)] public float GunRate;
        [Range(0.1f, 5f)] public float SprintingSpeedMultiplier;
    }
}
