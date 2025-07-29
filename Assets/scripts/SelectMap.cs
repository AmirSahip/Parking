using UnityEngine;

public class SelectMap : MonoBehaviour
{
    public GameObject map1, map2;

    void Start()
    {
        if (PlayerPrefs.GetString("CurrMap") == "NewMapa")
        {
            map2.SetActive(true);
        }
        else if (PlayerPrefs.GetString("CurrMap") == "OldMapa")
        {
            map1.SetActive(true);
        }
    }
    
}
