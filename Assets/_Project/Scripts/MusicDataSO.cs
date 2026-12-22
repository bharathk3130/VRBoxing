using UnityEngine;

public enum BeatType
{
    Quaver,
    Quarter,
    Half,
    ThreeQuarters,
    Whole
}

[CreateAssetMenu(fileName = "MusicData", menuName = "ScriptableObjects/MusicData")]
public class MusicDataSO : ScriptableObject
{
    public AudioClip MusicClip;
    public int BPM;
    public BeatType BeatType;
}