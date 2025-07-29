using UnityEngine;
using UnityEngine.UI;

public class LevelNum : MonoBehaviour
{
    void Start()
    {
        GetComponent<Text>().text = "Level " + PlayerPrefs.GetInt("CurrentLevel");
    }

}
