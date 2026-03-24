using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class PlayerMove : MonoBehaviour
{

    public float speed = 0;
    public Rigidbody rb;
    public float maxSpeed = 30;
    public float timeRich = 2;
    public float timer = 0;
    private float clicTiming;
    public float ValueToAddOnSpeed = 1;
    public float Rang1 = 1;
    public float Rang2 = 2;
    // current vitesse ui
    public Text Speed_Text;
    // clic signe ui
    public GameObject clic;
    public Wheel_Sound wheel_Sound;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(run());
        string Speed = speed.ToString();
        Speed_Text.text = $"Speed : {Speed} / {maxSpeed}";
        // audio 
        
    
       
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
       
       
        if (timer >= clicTiming && speed ==  maxSpeed)
        {
            clic.SetActive(true);
        }else
        {
            clic.SetActive(false);
        }

        // print speed value in UI 

        string Speed = speed.ToString();
        Speed_Text.text = $"Speed : {Speed} / {maxSpeed}";


        // count frome "timer" to "timeRich"
       

        if( timer <= timeRich)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            timer = 0;
        }

        // resset if speed == maxeSpeed 

        if ( speed >  maxSpeed ) 
        {
            speed = 0;
        }

        // MOVE PLAYER FUNC

        if (Input.GetKeyDown(KeyCode.Space) && timer >= clicTiming && speed == maxSpeed)
        {
            wheel_Sound.PlayWheelSound();
            move_NotAdd();

        } else if (Input.GetKeyDown(KeyCode.Space))
        {
            wheel_Sound.PlayWheelSound();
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

   // play Wheel sound

 
    

}   
