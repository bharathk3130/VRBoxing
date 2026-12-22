using UnityEngine;

public class BgMusicManager : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] MusicDataSO _musicDataSO;

    [Header("References")]
    [SerializeField] AudioSource _audioSource;
    [SerializeField] Spawner _spawner;

    [Header("Settings")]
    [SerializeField] float _delay = 0.3f;
    [SerializeField] bool _playMusic = true;

    void Start()
    {
        if (_playMusic)
        {
            PlayMusic();
        }

        _spawner.StartSpawner();
    }

    void PlayMusic()
    {
        float bpm = _musicDataSO.BPM;
        float bps = bpm / 60;
        float interval = 1 / bps;
        float multiplier = (int)_musicDataSO.BeatType;
        if (multiplier == 0)
            multiplier = 0.5f;

        float finalInterval = interval * multiplier;

        _spawner.CubeInterval = finalInterval;
        _spawner.ComboInterval = finalInterval * 6;

        _audioSource.clip = _musicDataSO.MusicClip;
        Invoke(nameof(StartMusic), _delay);
    }

    void StartMusic()
    {
        _audioSource.Play();
    }
}