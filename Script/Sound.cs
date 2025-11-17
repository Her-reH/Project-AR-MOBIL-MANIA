using UnityEngine;

public class SoundToggle : MonoBehaviour
{
    public AudioSource bgmSource;
    private bool isMuted = false;

    public void ToggleSound()
    {
        isMuted = !isMuted;
        bgmSource.mute = isMuted;

        Debug.Log("Sound: " + (isMuted ? "Mute" : "On"));
    }
}
