using UnityEngine;
using UnityEngine.UI;

public class Coin : MonoBehaviour
{
    void Start()
    {
        GetComponent<Text>().text = PlayerPrefs.GetInt("CarCoins").ToString();
    }
}
