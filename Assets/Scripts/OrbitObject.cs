using System.Threading;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class OrbitObject : MonoBehaviour
{
    public Transform Target;
    public float speed = 1.0f;
    private float step;
    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
    }

   
    void Update()
    {
        step = speed * Time.deltaTime;

        Vector3 relativePos = Target.position - transform.position;
        

     
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(relativePos), step);


        transform.Translate(Vector3.right * speed * Time.deltaTime);

    }
}
