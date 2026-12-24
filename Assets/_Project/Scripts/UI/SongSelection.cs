using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SongSelection : MonoBehaviour
{
    [SerializeField] SelectedSongDataSO _selectedSongData;
    [SerializeField] MusicDataSO[] _musicData;
    [SerializeField] Toggle _muteToggle;

    void Awake()
    {
        SelectSong(0);

        TMP_Dropdown dropdown = GetComponent<TMP_Dropdown>();
        dropdown.onValueChanged.AddListener(SelectSong);

        _muteToggle.onValueChanged.AddListener(OnMuteToggleChanged);
    }

    void SelectSong(int value)
    {
        _selectedSongData.Song = _musicData[value];
        _selectedSongData.Mute = false;
    }

    void OnMuteToggleChanged(bool isMuted)
    {
        _selectedSongData.Mute = isMuted;
    }
}