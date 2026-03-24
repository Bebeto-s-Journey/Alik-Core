using System.Collections;
using UnityEngine;

public class Lower2sCRIPT : MonoBehaviour
{
    public Player2Move PlayerMove;
    private Rigidbody rb;
    private bool isDecreasingSpeed = false;
    public float Wait_Before_Decrease = 2f;
    public float Time_Between_speedDecrease = 1f;


    void Start()
    {
        rb = PlayerMove.gameObject.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (rb.linearVelocity.magnitude == 0 && !isDecreasingSpeed)
        {
            isDecreasingSpeed = true;
            StartCoroutine(DecreaseSpeedOverTime());
        }
        else if (rb.linearVelocity.magnitude > 0 && isDecreasingSpeed)
        {
            isDecreasingSpeed = false;
            StopCoroutine(DecreaseSpeedOverTime());
        }
    }

    IEnumerator DecreaseSpeedOverTime()
    {
        yield return new WaitForSeconds(Wait_Before_Decrease); // Attendre 4 secondes avant de commencer � diminuer la vitesse
        while (isDecreasingSpeed)
        {
            if (PlayerMove.speed > 0)
            {
                PlayerMove.speed -= 5;
            }
            yield return new WaitForSeconds(Time_Between_speedDecrease); // Diminuer la vitesse toutes les secondes
        }
    }
}
