using UnityEngine;

[CreateAssetMenu(fileName = "SelectedSong", menuName = "ScriptableObjects/SelectedSong")]
public class SelectedSongDataSO : ScriptableObject
{
    public MusicDataSO Song;
    public bool Mute;
}