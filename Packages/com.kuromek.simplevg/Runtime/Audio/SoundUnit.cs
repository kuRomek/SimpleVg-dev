using System;
using UnityEngine;

namespace kuRomek.SimpleVg
{
    [Serializable]
    public struct SoundUnit
    {
        public AudioClip SoundClip;
        public Vector2 PitchRange;
        [Range(0f, 1f)] public float Volume;
    }
}
