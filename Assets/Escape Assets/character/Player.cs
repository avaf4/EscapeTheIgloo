using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 15f;
    public GameObject Key;
    public static bool keyTouched = false;
    private Rigidbody rb;
    private Transform cameraTransform;
    private AudioSource audio;

    public static bool targetCaptured = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody>();
        audio = GetComponent<AudioSource>();

        // Get the camera transform (should be child of player)
        cameraTransform = GetComponentInChildren<Camera>().transform;
    }

    void FixedUpdate()
    {
        Vector3 moveDirection = Vector3.zero;
        
        // Get camera-relative directions
        Vector3 cameraForward = new Vector3(cameraTransform.forward.x, 0, cameraTransform.forward.z).normalized;
        Vector3 cameraRight = new Vector3(cameraTransform.right.x, 0, cameraTransform.right.z).normalized;

        if (Input.GetAxis("Horizontal") > 0.1f)
        {
            moveDirection += cameraRight;
            audio.Play();
        }
        else if (Input.GetAxis("Horizontal") < -0.1f)
        {
            moveDirection += -cameraRight;
            audio.Play();
        }

        if (Input.GetAxis("Vertical") > 0.1f)
        {
            moveDirection += cameraForward;
            audio.Play();
        }
        else if (Input.GetAxis("Vertical") < -0.1f)
        {
            moveDirection += -cameraForward;
            audio.Play();
        }

        // Keep Y velocity unchanged for gravity
        Vector3 velocity = moveDirection.normalized * speed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Key)
        {
            keyTouched = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Next")
        {
            SceneManager.LoadScene("MainGame");
        }
        if (collision.gameObject.tag == "Finish")
        {
            Debug.Log("Target captured!");
            targetCaptured = true;
        }
    }

}
