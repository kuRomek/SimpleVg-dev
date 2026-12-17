using System.Collections.Generic;
using UnityEngine;

namespace kuRomek.SimpleVg
{
    [CreateAssetMenu(fileName = "Audio", menuName = "Configs/Audio")]
    public class AudioConfig : ScriptableObject
    {
        [SerializeField] private List<AudioTrackData> _audioTracks;

        public IReadOnlyList<AudioTrackData> AudioTracksData => _audioTracks;

        public AudioTrackData GetAudioTrackData(AudioTrack audioTrack)
        {
            return _audioTracks.Find(data => data.Track == audioTrack);
        }
    }
}
