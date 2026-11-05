using UnityEngine;
using UnityEngine.SceneManagement;

public class CarCustomization : MonoBehaviour
{
    [SerializeField] private GameObject[] player1Cars;
    [SerializeField] private GameObject[] player2Cars;
    [SerializeField] private string homeSceneName = "Home Scene";

    private int player1Index;
    private int player2Index;

    private void Start()
    {
        AudioListener.pause = false;
        player1Index = LoadSelection("Player1Car", player1Cars);
        player2Index = LoadSelection("Player2Car", player2Cars);

        ShowCar(player1Cars, player1Index);
        ShowCar(player2Cars, player2Index);
    }

    private int LoadSelection(string key, GameObject[] cars)
    {
        if (cars.Length == 0)
            return 0;

        return Mathf.Clamp(
            PlayerPrefs.GetInt(key, 0),
            0,
            cars.Length - 1
        );
    }

    private void ShowCar(GameObject[] cars, int selectedIndex)
    {
        for (int i = 0; i < cars.Length; i++)
        {
            if (cars[i] != null)
                cars[i].SetActive(i == selectedIndex);
        }
    }

    public void Player1Previous()
    {
        ChangeCar(player1Cars, ref player1Index, -1);
    }

    public void Player1Next()
    {
        ChangeCar(player1Cars, ref player1Index, 1);
    }

    public void Player2Previous()
    {
        ChangeCar(player2Cars, ref player2Index, -1);
    }

    public void Player2Next()
    {
        ChangeCar(player2Cars, ref player2Index, 1);
    }

    private void ChangeCar(GameObject[] cars, ref int index, int direction)
    {
        if (cars.Length == 0)
            return;

        index = (index + direction + cars.Length) % cars.Length;
        ShowCar(cars, index);
    }

    public void SaveAndBack()
    {
        if (player1Cars.Length == 0 || player2Cars.Length == 0)
        {
            Debug.LogError("Assign car options for both players first.");
            return;
        }

        PlayerPrefs.SetInt("Player1Car", player1Index);
        PlayerPrefs.SetInt("Player2Car", player2Index);
        PlayerPrefs.Save();

        SceneManager.LoadSceneAsync(homeSceneName);
    }
}