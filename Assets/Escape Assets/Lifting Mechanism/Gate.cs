using UnityEngine;

public class Gate : MonoBehaviour
{
    Animator animator;
    GameObject coin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("SnowBall"))
            animator.Play("Open");
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("SnowBall"))
            animator.Play("Close");
    
    }
}
