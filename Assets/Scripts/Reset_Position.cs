using UnityEngine;

public class Reset_Position : MonoBehaviour
{
        
    public Vector3 initial_position;
    public Quaternion initial_rotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initial_position = transform.position;
        initial_rotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ResetPosition()
    {
        transform.position = initial_position;
        transform.rotation = initial_rotation;
    }
}
