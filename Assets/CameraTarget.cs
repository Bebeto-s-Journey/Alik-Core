
using UnityEngine;

public class CameraTarget : MonoBehaviour
{
    public GameObject target;
    public Vector3 OffSet;
    public float t = 0.5f;
    public Transform Transform;
    public GameObject storeCamerEndPosition;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
     void Update()
    {
        
       
        Vector3 targetPosition = target.transform.position + OffSet;
        Vector3 followerPos = transform.position;
        transform.position = Vector3.Lerp(followerPos, targetPosition, t  );
         transform.LookAt(Transform);
    }
}
