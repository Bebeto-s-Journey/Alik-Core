
using UnityEngine;

public class SendBack : MonoBehaviour
{
    public AudioSource audioSourc;
    public GameObject Player;
    public Vector3 sendBack = new Vector3 (0, 0, -100);
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player1");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        audioSourc.Play();
        Player.transform.position = Player.transform.position + sendBack;
    }
}
