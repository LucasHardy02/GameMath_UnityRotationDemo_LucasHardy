using UnityEngine;

public class EulerAngles : MonoBehaviour
{
    public int distance;
    private Vector3 currentEulerAngles;
    private float x;
    private float y;
    private float z;
    public int rotationSpeed;
    void Update()
    {
        currentEulerAngles += new Vector3(x, Mathf.Sin(Time.time) * distance, z) * Time.deltaTime * rotationSpeed;
        transform.eulerAngles = currentEulerAngles;
    }
}
