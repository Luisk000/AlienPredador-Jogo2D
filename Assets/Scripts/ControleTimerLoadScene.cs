using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControleTimerLoadScene : MonoBehaviour
{
    [SerializeField]
    string cena;
    [SerializeField]
    float seconds;

    void Start()
    {
        StartCoroutine(WaitSeconds(seconds));
    }

    // Update is called once per frame

    IEnumerator WaitSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene(cena);
    }

}
