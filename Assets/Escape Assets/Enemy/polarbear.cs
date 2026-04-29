using UnityEngine;
using UnityEngine.Playables;

public class polarbear : MonoBehaviour
{
    private Transform player;
    Animator animator;
    public float detectionRange = 5f;
    public float cooldown = 3f;
    public float speed = 5f;
    private float lastAttackTime = 0f;
    private bool isStunned = false;
    private AudioSource audio;
    public AudioSource hurtSound;
    private PlayableDirector stunTimeline;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        stunTimeline = GetComponent<PlayableDirector>();
        audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isStunned==true) 
            return; // Don't move or attack while stunned
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= detectionRange)
        {
            transform.LookAt(player);
            animator.SetBool("Running", true);
            
            // Calculate direction to player while keeping Y position constant
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            directionToPlayer.y = 0; // Keep Y position unchanged
            directionToPlayer = directionToPlayer.normalized;
            
            // Move the bear towards the player on horizontal plane only
            transform.position += directionToPlayer * speed * Time.deltaTime;
        }
        else
        {
            animator.SetBool("Running", false);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!isStunned && Time.time >= lastAttackTime + cooldown)
            {
                audio.Play();
                hurtSound.Play();
                animator.SetTrigger("Attack");
                GameManager.Lives -= 1;
                lastAttackTime = Time.time;
            }
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        // Check if hit by snowball
        if (collision.gameObject.name.Contains("ammo") || collision.CompareTag("SnowBall"))
        {
            StunBear();
        }
    }

    void StunBear()
    {
        isStunned = true;
        animator.SetBool("Running", false);
        
        // Play stun timeline
        if (stunTimeline != null)
        {
            stunTimeline.Play();
        }
        
        // Duration depends on timeline, default to 4 seconds
        Invoke("ResumeMovement", 4f);
    }

    void ResumeMovement()
    {
        isStunned = false;
    }
}
