using UnityEngine;
using UnityEngine.SceneManagement;

public class ControleLoadCena : MonoBehaviour
{
    [SerializeField]
    string cena;
    void Start()
    {

    }
    public void botIniciar()
    {
        SceneManager.LoadScene(cena);
    }
}
