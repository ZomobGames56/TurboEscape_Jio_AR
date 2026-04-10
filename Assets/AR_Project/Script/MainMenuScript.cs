using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class MainMenuScript : MonoBehaviour
{
    private string gameStarted = "MainMenuPref";
    private float maxHealth = 250, maxFuel = 150, maxSpeed = 100, maxHandling = 50;
    private static string carString = "CarString" , coinString = "CoinString";
    private int carInt = 0 , coin = 0;
    private int price = 0;
    [SerializeField] private GameObject vehicleHandler;
    [SerializeField] private TextMeshProUGUI coinText , priceText;
    [SerializeField] private Button selectButton , buyButton;
    public GameObject exitPanel;
    [SerializeField] private List<GameObject> carPrefab = new List<GameObject>();
    [SerializeField] private List<DetailScript> details = new List<DetailScript>();
    [SerializeField] private GameObject infiniteCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        infiniteCanvas.SetActive(false);
        Application.targetFrameRate = 144;
        foreach(GameObject car in carPrefab)
        {
            car.GetComponent<CarScript>().SetInteraction(false);
        }
    }
    void Start()
    {
        if(PlayerPrefs.HasKey(carString))
        {
            carInt = PlayerPrefs.GetInt(carString);
        }
        else
        {
            PlayerPrefs.SetInt(carString, 0);
        }
        if (PlayerPrefs.HasKey(coinString))
        {
            coin = PlayerPrefs.GetInt(coinString);
        }
        else
        {
            PlayerPrefs.SetInt(coinString, 0);
        }
        UpdatePrice();
        SetCar(carInt);
    }
    public void Update()
    {
        if(Input.GetKeyUp(KeyCode.Escape))
        {
            ExitButton();
        }
    }
    public void NextCar()
    {
        vehicleHandler.SetActive(false);
        vehicleHandler.SetActive(true);
        if (carInt < carPrefab.Count-1)
        {
            carInt++;
        }
        else
        {
            carInt = 0;
        }
        SetCar(carInt);
        if(PlayerPrefs.GetInt(carString) == carInt)
        {
            selectButton.interactable = false;
        }
        else
        {
            selectButton.interactable = true;
        }
    }
    public void PreviousCar()
    {
        vehicleHandler.SetActive(false);
        vehicleHandler.SetActive(true);
        if(carInt > 0)
        {
            carInt--;
        }
        else
        {
            carInt = carPrefab.Count - 1;
        }
        SetCar(carInt);
        if (PlayerPrefs.GetInt(carString) == carInt)
        {
            selectButton.interactable = false;
        }
        else
        {
            selectButton.interactable = true;
        }
    }
    public void StartLevel()
    {
        if (!PlayerPrefs.HasKey(gameStarted))
        {
            SceneManager.LoadScene(1);
            PlayerPrefs.SetInt(gameStarted, 1);
        }
        else
            SceneManager.LoadScene(1);
            //infiniteCanvas.SetActive(true);
    }
    public void SelectCar()
    {
        PlayerPrefs.SetInt(carString, carInt);
        selectButton.interactable = false;
    }
    private void SetCar(int carValue)
    {
        foreach(GameObject car in carPrefab)
        {
            car.SetActive(false);
        }
        carPrefab[carValue].SetActive(true);
        SetDetails(carPrefab[carValue].GetComponent<CarScript>().GetCarSO());
    }
    private void SetDetails(CarObject car_SO)
    {
        if(car_SO.isAvailable)
        {
            selectButton.gameObject.SetActive(true);
            buyButton.gameObject.SetActive(false);
        }
        else
        {
            priceText.text = car_SO.Price.ToString();
            buyButton.gameObject.SetActive(true);
            selectButton.gameObject.SetActive(false);
            if (carPrefab[carInt].GetComponent<CarScript>().GetCarSO().Price < coin)
            {
                buyButton.interactable = true;
            }
            else
            {
                buyButton.interactable = false;
            }
        }
        details[0].SetDetails("Health", car_SO.Health.ToString(), car_SO.Health / maxHealth);
        details[1].SetDetails("Fuel", car_SO.FuelCapacity.ToString(), car_SO.FuelCapacity / maxFuel);
        details[2].SetDetails("Speed", car_SO.Speed.ToString(), car_SO.Speed / maxSpeed);
        details[3].SetDetails("Handling", car_SO.Handling.ToString(), car_SO.Handling / maxHandling);
    }
    public void BuyCar()
    {
        if(carPrefab[carInt].GetComponent<CarScript>().GetCarSO().Price < coin)
        {
            coin -= carPrefab[carInt].GetComponent<CarScript>().GetCarSO().Price;
            carPrefab[carInt].GetComponent<CarScript>().GetCarSO().isAvailable = true;
            UpdatePrice();
            SetCar(carInt);
        }
    }
    private void UpdatePrice()
    {
        coinText.text = coin.ToString();
        PlayerPrefs.SetInt(coinString, coin);
    }
    public void ExitButton()
    {
        exitPanel.SetActive(true);
    }
    public void noButtonPressed()
    {
        exitPanel.SetActive(false);
    }
    public void GameExit()
    {
        Application.Quit();
        Debug.Log("Application exitted");
    }
}
