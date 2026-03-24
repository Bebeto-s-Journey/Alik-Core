using System.Collections;

using UnityEngine;

public class AddSpeed : MonoBehaviour
{
    private PlayerMove Player;
    public float speedBonus = 20;
    public AudioSource audioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player1").GetComponent<PlayerMove>();
        
    }

    



    private  void OnTriggerEnter(Collider other)
    {
        audioSource.Play();
        StartCoroutine(Remove());
      
        
    }
    IEnumerator Remove()
    {
        Player.maxSpeed = Player.maxSpeed + speedBonus;
        yield return new WaitForSeconds(10);
        Player.maxSpeed = Player.maxSpeed - speedBonus;
    }

}
