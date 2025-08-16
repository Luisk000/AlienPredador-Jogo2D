using UnityEngine;
using UnityEngine.SceneManagement;

public class ControleCutscene : MonoBehaviour
{
    public Animator animator;
    AudioSource audioSource;

    [SerializeField]
    AudioClip audioPassos;
    
    public string animationName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /* AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime > 1.0f)
        {
            SceneManager.LoadScene("Fase 1");
        } */

/*         animator.SetBool("ANDANDO", true);
        if (animator.GetBool("NOCHAO") == true)
        {
            audioSource.PlayOneShot(audioPassos);
        } */

    }
}
