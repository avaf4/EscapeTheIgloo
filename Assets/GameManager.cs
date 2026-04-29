using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static int Lives = 3;
    public int currentLives;
    public TMP_Text TxtLives;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Invoke("loadScreen", 0.005f);

        currentLives = Lives;
        TxtLives.text = "Lives Left: " + Lives;


    }
    private void loadScreen()
    {
        if (Player.targetCaptured == true)
        {
            SceneManager.LoadScene("Win");
        }
        else if (Lives == 0)
        {
            SceneManager.LoadScene("Lose");
        }
    }
}
