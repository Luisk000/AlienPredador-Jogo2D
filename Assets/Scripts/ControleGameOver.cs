using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class COntroleGameOver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaitSeconds(5f));
    }

    // Update is called once per frame

    IEnumerator WaitSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        SceneManager.LoadScene("Inicio");
    }

    void Update()
    {
        
    }
}
