using UnityEngine;

public class LookRotationScript : MonoBehaviour
{
    private int distance = 5;
    public Transform TargetToLookAt;
    public Transform upTarget;
    private float timeCount;
    public int speed;
    void Start()
    {
        timeCount = Time.deltaTime * speed;
        transform.position = new Vector3(0, 0, 0);
    }

    
    void Update()
    {
        Vector3 relativePos = TargetToLookAt.position - transform.position;
        Vector3 relativeUpPos = upTarget.position - transform.position;

        transform.position = new Vector3(Mathf.Sin(Time.time) * distance, 0, 0);
        Quaternion targetRotation = Quaternion.LookRotation(relativePos, relativeUpPos);
        Quaternion rotation = Quaternion.Slerp(transform.rotation, targetRotation, timeCount);
        transform.rotation = rotation;
        
    }
}
