using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class Player2Move : MonoBehaviour
{
    float horizontal;
    float vertical;
    public float speed = 0;
    public Rigidbody rb;
    public float maxSpeed = 30;
    public float timeRich = 2;
    public float timer = 0;
    private float clicTiming;
    public float ValueToAddOnSpeed = 1;
    public float Rang1 = 1;
    public float Rang2 = 2;
    // sound call
    public Wheel_Sound2 wheelSound;
    // current vitesse ui
    public Text Speed_Text;
    // clic signe ui
    public GameObject clic;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(run());
        string Speed = speed.ToString();
        Speed_Text.text = $"Speed : {Speed} / {maxSpeed}";
    }

    // corourtine to change clicetiming 
    IEnumerator run()
    {
        while (true)
        {

            yield return new WaitForSeconds(1.2f);
            clicTiming = Random.Range(Rang1, Rang2);

        }
    }
    // Update is called once per frame
    void Update()
    {


        // clic timing 


        if (timer >= clicTiming && speed == maxSpeed)
        {
            
            clic.SetActive(true);
        }
        else
        {
            
            clic.SetActive(false);
        }

        // print speed value in UI 

        string Speed = speed.ToString();
        Speed_Text.text = $"Speed : {Speed} / {maxSpeed}";


        // coute frome "timer" to "timeRich"


        if (timer <= timeRich)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            timer = 0;
        }

        // resset if speed == maxeSpeed 

        if (speed > maxSpeed)
        {
            speed = 0;
        }

        if (Input.GetKeyDown(KeyCode.S) && timer >= clicTiming && speed == maxSpeed)
        {
            wheelSound.PlayWheelSound();
            Debug.Log("done");
            move_NotAdd();

        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            wheelSound.PlayWheelSound();
            move_AddSpeed();
        }


    }
    // move and add speed

    public void move_AddSpeed()
    {
        rb.linearVelocity = Vector3.forward * speed;
        speed += ValueToAddOnSpeed;
    }


    //move and not add speed 
    public void move_NotAdd()
    {
        rb.linearVelocity = Vector3.forward * speed;

    }
    // my coroutine 

    // func that lower the player speed whil not moving in after 5 seconds
    public void LowerSpeed()
    {


    }

}
