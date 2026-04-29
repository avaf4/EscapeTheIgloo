using UnityEngine;

public class cube : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hello, World!");
        // test FindObjectsOfType<>()
        Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
        
        Debug.Log($"There are {lights.Length} lights in the scene.");
        foreach (Light light in lights)
        {
            Debug.Log($"Light name: {light.name}.");
        }

        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Sphere");
        Debug.Log($"There are {gameObjects.Length} game objects with the tag 'Sphere' in the scene.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
