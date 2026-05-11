using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

//Global manager for score and UI
//Create an empty GameOject "GameManager" and attach this script
//Assign ScoreText and MesageText in the Inspector
public class GameManagerSimple : MonoBehaviour
{

    //Create a Singleton Loop: Create an Instance of this object and point it at itself
    public static GameManagerSimple Instance;

    //Define UI Elements
    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI messageText;

    //Define Global variables
    private int score = 0;
    private bool gameOver = false;

    //Simple singleton loop using void Awake()
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreUI();
        ShowMessage(""); //Empty at the start

    }

    // Update is called once per frame
    void Update()
    {
        //Handle win/lose and Restart
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    //Void to add score
    public void AddScore(int amount)
    {
        if (gameOver) return;
        score += amount;
        //Call method to update the UI
        UpdateScoreUI();
    }

    //Void to Show Message
    public void ShowMessage(string msg)
    {
        if (messageText.text !=null) messageText.text = msg;
    }
    //Void to Win
    public void Win()
    {
        gameOver = true;
        ShowMessage("YOU WIN! Press R to Restart");
        //Set timescale to 0 to pause until restart
        Time.timeScale = 0f;
    }
    //Void to Lose
    public void Lose()
    {
        gameOver = true;
        ShowMessage("GAME OVER! Press R to Restart");
        //Set timescale to 0 to pause until restart
        Time.timeScale = 0f;
    }

    //Void to Update the UI
    private void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }
}
