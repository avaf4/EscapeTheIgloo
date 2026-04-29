using UnityEngine;
using UnityEngine.Events;

public class Key : MonoBehaviour
{
    // public UnityEvent<string> PowerUp = new UnityEvent<string>();
        public UnityEvent keyObtained = new UnityEvent();
        private AudioSource audio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyObtained.AddListener(OnKeyObtained);
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnKeyObtained()
    {
        // Do something when the key is obtained
        Debug.Log("Key obtained!");
        keyObtained.RemoveListener(OnKeyObtained);
        Destroy(gameObject); // Remove the key from the scene
    }

    private void OnTriggerEnter(Collider collision)
    {
        // Check if the object that touched the key is the player
        if (collision.CompareTag("Player"))
        {
            audio.Play();
            keyObtained.Invoke();
        }
    }


}
