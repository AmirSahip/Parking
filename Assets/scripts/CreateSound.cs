using UnityEngine;

public class CreateSound : MonoBehaviour
{
    public GameObject Sound;
    private static bool isCreated = false;
    void Start()
    {
        if (isCreated)
        {
            return;
        }
        isCreated = true;
        DontDestroyOnLoad(Instantiate(Sound));
    }
}
