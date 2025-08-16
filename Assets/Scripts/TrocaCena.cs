using UnityEngine;

public class TrocaCena : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Principal");
        if (gameObjects.Length > 1)
        {
            foreach (GameObject gobj in gameObjects)
            {
                if (gobj.GetInstanceID() != gameObject.GetInstanceID())
                {
                    gobj.transform.GetChild(0).transform.position = transform.GetChild(0).transform.position;
                }
            }
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
