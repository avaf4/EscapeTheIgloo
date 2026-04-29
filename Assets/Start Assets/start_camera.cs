using UnityEngine;

public class start_camera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Invoke("MovetoPosition", 4*Time.deltaTime);
    }

    private void MovetoPosition()
    {
        // Implementation for moving to a specific position
        transform.position = Vector3.Lerp(transform.position, new Vector3(116f, 34f, 351f), Time.deltaTime * 2f);
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(-2.106f, 70.7f, 1.4f), Time.deltaTime * 2f);

    }
}