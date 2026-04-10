using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
public class GameManager : MonoBehaviour
{
    private string highScoreString = "HighScore";
    private GameObject player;
    private bool gameRunning;
    private float _highScore;
    private int coin , highScore;
    private int carInt;
    public AIManager aiManager;
    private Vector3 offset = new Vector3(0, 30, -45);
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private CarFadeRayCast raycastScript;
    [SerializeField] private TextMeshProUGUI scoreText, highScoreText , overScoreText, timer;
    [SerializeField] private GameObject inGameUI, gameOverUI , gamePauseUI;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private Slider fuelSlider, healthSlider;
    [SerializeField] private GameObject Camera;
    [SerializeField] private List<GameObject> cars = new List<GameObject>();
    private void Start()
    {
        Time.timeScale = 1;
        if (PlayerPrefs.HasKey("CoinString"))
        {
            coin = PlayerPrefs.GetInt("CoinString");
        }
        carInt = PlayerPrefs.GetInt("CarString");
        player = Instantiate(cars[carInt]);
        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;
        player.GetComponent<CarScript>().SetInteraction(true);
        player.GetComponent<CarScript>().SetGameManager(this);
        player.GetComponent<CarScript>().enabled = false;
        Camera.transform.SetParent(player.transform);
        Camera.transform.localPosition = offset;
        Camera.transform.LookAt(player.transform);
        aiManager.GetTarget(player);
        UpdateUI();
        SetUI(inGameUI);
        gameRunning = false;
        aiManager.enabled = false;
        scoreText.gameObject.SetActive(false);
        raycastScript.SetObject(player);
        StartCoroutine(DelayFunction(3f, StartGame , timer));
    }
    private void StartGame()
    {
        player.GetComponent<CarScript>().enabled = true;
        scoreText.gameObject.SetActive(true);
        gameRunning = true;
        aiManager.enabled = true;
    }
    private void Update()
    {
        if (gameRunning)
        {
            _highScore += Time.deltaTime;
            highScore = (int)_highScore;
            scoreText.text = highScore.ToString();
        }

    }
    public void GamePause()
    {
        SetUI(gamePauseUI);
        Time.timeScale = 0;
    }
    public void GameExit()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
    public void Resume()
    {
        Time.timeScale = 1;
        SetUI(inGameUI);
    }
    public void GameRestart()
    {
        SceneManager.LoadScene(1);
    }
    public void CoinPicked(int amount)
    {
        coin += amount;
        UpdateUI();
        PlayerPrefs.SetInt("CoinString", coin);
    }
    public void SetSliders(float fuelValue , float healthValue)
    {
        fuelSlider.value = fuelValue;
        healthSlider.value = healthValue;
    }
    private void UpdateUI()
    {
        coinText.text = coin.ToString();
    }
    public void GameOver()
    {
        aiManager.enabled = false;
        gameRunning = false;
        int p_highScore = 0;
        if (PlayerPrefs.HasKey(highScoreString))
        {
            p_highScore = PlayerPrefs.GetInt(highScoreString);
        }
        if(p_highScore < highScore)
        {
            PlayerPrefs.SetInt(highScoreString, highScore);
            highScoreText.text = "New Highscore - " + highScore;
            overScoreText.text = "Score - " + highScore.ToString();
        }
        else
        {
            highScoreText.text = "Highscore - " + p_highScore;
            overScoreText.text = "Score - "+ highScore.ToString();
        }

        SetUI(gameOverUI);
    }
    private void SetUI(GameObject go)
    {
        inGameUI.SetActive(false);
        gameOverUI.SetActive(false);
        gamePauseUI.SetActive(false);
        go.SetActive(true);
    }
    IEnumerator DelayFunction(float delay, System.Action functionToCall , TextMeshProUGUI timerText = null)
    {
        if(timerText != null)
        {
            while(delay > 0)
            {
                timerText.gameObject.SetActive(true);
                timerText.text = delay.ToString();
                delay--;
                yield return new WaitForSeconds(1);
                timerText.gameObject.SetActive(false);
            }
        }
        else
        {
            yield return new WaitForSeconds(delay);
        }
        functionToCall();
    }
}
