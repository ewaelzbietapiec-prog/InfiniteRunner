using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Text scoreText;
    private float score;

    public bool inGame;
    public GameObject resetButton;
    // Start is called before the first frame update
    public float worldScrollingSpeed = 0.2f;
    void Start()
    {
        if (instance == null)
        {
            instance = this;
            InitializeGame();
        }


    }
    void InitializeGame()
    {
        inGame = true;
    }
    public void GameOver()
    {
        inGame = false;
        resetButton.SetActive(true);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
    void FixedUpdate()
    {
        if (!GameManager.instance.inGame) return;
        score += worldScrollingSpeed;
        scoreText.text = score.ToString("0");
    }


}
