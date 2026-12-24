using UnityEngine;

public class BgMusicManager : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] SelectedSongDataSO _selectedSongData;

    [Header("References")]
    [SerializeField] AudioSource _audioSource;
    [SerializeField] Spawner _spawner;

    [Header("Settings")]
    [SerializeField] float _delay = 0.3f;

    void Start()
    {
        // if (!_selectedSongData.Mute)
        // {
            PlayMusic();
        // }

        _spawner.StartSpawner();
    }

    void PlayMusic()
    {
        float bpm = _selectedSongData.Song.BPM;
        float bps = bpm / 60;
        float interval = 1 / bps;
        float multiplier = (int)_selectedSongData.Song.BeatType;
        if (multiplier == 0)
            multiplier = 0.5f;

        float finalInterval = interval * multiplier;

        _spawner.CubeInterval = finalInterval;
        _spawner.ComboInterval = finalInterval * 5;

        _audioSource.clip = _selectedSongData.Song.MusicClip;
        Invoke(nameof(StartMusic), _delay);
    }

    void StartMusic()
    {
        _audioSource.Play();
    }
}