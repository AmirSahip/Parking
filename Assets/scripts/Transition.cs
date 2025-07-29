using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition : MonoBehaviour
{
    public void OpenShop(string name)
    {
        SceneManager.LoadScene(name);
    }
}
