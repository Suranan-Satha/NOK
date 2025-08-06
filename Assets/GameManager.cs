using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text scoreTextUi;
    public Text gameOverTextUi;
    public Button playButton;
    public PipCreatorscript pipCreator;

    private static bool isRestarting = false;

    public float pipeSpeed = 5f;
    private float initialPipeSpeed = 5f;
    public float speedIncreaseAmount = 0.2f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        
        gameOverTextUi.gameObject.SetActive(false);
        playButton.gameObject.SetActive(false);

        
        if (isRestarting)
        {
            
            Time.timeScale = 1f;
            isRestarting = false;
        }
        else
        {
            
            Debug.Log("Game Started");
            Pause();
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        playButton.gameObject.SetActive(true);
    }

    public void Play()
    {
        
        isRestarting = true;

        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IncreaseScore()
    {
        int currentScore = int.Parse(scoreTextUi.text);
        currentScore++;
        scoreTextUi.text = currentScore.ToString();

        pipeSpeed += speedIncreaseAmount;
        Debug.Log("Score: " + currentScore + ", New Pipe Speed: " + pipeSpeed);
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        
        gameOverTextUi.gameObject.SetActive(true);
        playButton.gameObject.SetActive(true);
        Pause();
    }
}