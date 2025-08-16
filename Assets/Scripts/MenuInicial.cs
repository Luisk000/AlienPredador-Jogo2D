using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    void Start()
    {
        
    }
    public void botIniciar()
    {
        SceneManager.LoadScene("Cutscene Scene");
    }
}
