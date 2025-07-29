using UnityEngine;
using UnityEngine.UI;
using System;

public class SelectLevel : MonoBehaviour
{
    public Text CountMoves;

    [Serializable]
    public struct Levels
    {
        public GameObject level;
        public int moves;
    }
    
    public Levels[] levels;
    
    
    void Start()
    {
        
        if(!PlayerPrefs.HasKey("CurrentLevel")) PlayerPrefs.SetInt("CurrentLevel", 1);
        
        if(PlayerPrefs.GetInt("CurrentLevel") >=  levels.Length) PlayerPrefs.SetInt("CurrentLevel", levels.Length);
        
        Levels now =  levels[PlayerPrefs.GetInt("CurrentLevel") - 1];
        
        now.level.SetActive(true);
        CountMoves.text = now.moves.ToString();
        
    }
}
