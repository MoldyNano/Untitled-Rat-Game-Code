using UnityEngine;

public class MusicSwitcher : MonoBehaviour
{
    [SerializeField] private AudioClip trackToSwitchTo;
    [SerializeField] private bool switchOnStart;

    private void Start()
    {
        if (switchOnStart)
            SwitchTrack();
    }
    
    public void SwitchTrack()
    {
        GameAudioManager.Instance.PlayMusic(trackToSwitchTo);
    }
}
