using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SnowBall : MonoBehaviour
{
    public float speed = 4.0f; 
    void Start()
    {
        Destroy(gameObject, 5.0f);
    }

    void Update()
    {
        // Move snowball forward relative to main camera direction
        transform.position += Camera.main.transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            // Get the PlayableDirector component from the polar bear
            PlayableDirector director = other.GetComponent<PlayableDirector>();
            
            if (director != null)
            {
                director.Play();
            }
            
            Destroy(gameObject);
        }
    }
}
