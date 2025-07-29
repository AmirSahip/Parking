using UnityEngine;
using UnityEngine.SceneManagement;

public class Start : MonoBehaviour
{

    public static bool isGameStarted = false;
    public GameObject Logo, PlayImage, CountMoves, LoseMenu, WinMenu, Shop;

    private bool IsLose = false, IsWin = false;
    
    public void GameOn()
    {
        if (!IsLose && !IsWin)
        {
            isGameStarted = true;
            Logo.SetActive(false);
            PlayImage.SetActive(false);
            CountMoves.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void GameOff()
    {
        IsLose = true;
        isGameStarted  = false;
        Logo.SetActive(false);
        PlayImage.SetActive(true);
        CountMoves.SetActive(false);
        LoseMenu.SetActive(true);
    }

    public void GameWin()
    {
        IsWin = true;
        Logo.SetActive(false);
        PlayImage.SetActive(true);
        WinMenu.SetActive(true);
        Shop.SetActive(true);
        CountMoves.SetActive(false);
        PlayerPrefs.SetInt("CurrentLevel", PlayerPrefs.GetInt("CurrentLevel") + 1);
    }
    
}
