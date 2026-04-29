using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject ammo;
    private AudioSource audio;
    private float fireRate = 0.5f; // Time between shots
    private float nextFireTime = 0f;
    
    void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Check for mouse click
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }
    
    private void Shoot()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        Instantiate(ammo, player.transform.position, player.transform.rotation);
        audio.Play();
    }
}
