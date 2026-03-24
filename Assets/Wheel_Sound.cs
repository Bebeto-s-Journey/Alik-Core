
using UnityEngine;

public class Wheel_Sound : MonoBehaviour
{
    
    private AudioSource audioSource;
    public AudioClip AudioClip;
    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = AudioClip;
    }

    
    public void PlayWheelSound()
    {

        audioSource.Play();
    }
    
}
