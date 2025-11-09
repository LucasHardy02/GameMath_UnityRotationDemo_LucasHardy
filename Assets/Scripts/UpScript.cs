using UnityEngine;

public class UpScript : MonoBehaviour
{
    private int distance = 10;
    void Start()
    {
        transform.position = new Vector3(0, 5, 0);
    }


    void Update()
    {
        transform.position = new Vector3(Mathf.Sin(Time.time) * distance, 5, 0);
    }
}
