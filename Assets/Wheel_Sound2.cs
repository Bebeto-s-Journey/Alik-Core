
using UnityEngine;

public class Wheel_Sound2 : MonoBehaviour
{

    private AudioSource audioSource;
    public AudioClip AudioClip;
    private void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
        audioSource.clip = AudioClip;
    }


    public void PlayWheelSound()
    {

        audioSource.Play();
    }

}
