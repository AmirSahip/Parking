using UnityEngine;
using UnityEngine.UI;
public class Map1 : MonoBehaviour
{

    public Text CountCoin;
    
    public void BuyMap(int price)
    {
        if (PlayerPrefs.GetInt("CarCoins") >= price)
        {
            PlayerPrefs.SetInt("CarCoins", PlayerPrefs.GetInt("CarCoins") - price);
            PlayerPrefs.SetString("CurrMap", "NewMapa");
            CountCoin.text = PlayerPrefs.GetInt("CarCoins").ToString();
        }
    }
    
}
