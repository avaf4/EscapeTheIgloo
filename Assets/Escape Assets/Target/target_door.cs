using UnityEngine;

public class target_door : MonoBehaviour
{
    Animator animator;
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
        if (other.CompareTag("Player") && Player.keyTouched)
        {
            animator.Play("Open");
        }
    }
    private void OnTriggerExit(Collider other)
    { 
        if (other.CompareTag("Player") && Player.keyTouched)
        {
            animator.Play("Close");
        }
    }
}
