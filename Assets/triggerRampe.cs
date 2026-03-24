
using UnityEngine;

public class triggerRampe : MonoBehaviour
{
    public GameObject rampe;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        rampe.transform.position = rampe.transform.position + new Vector3(0,5,0);
    }
}
