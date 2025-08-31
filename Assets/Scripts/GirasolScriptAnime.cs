using UnityEngine;

public class GirasolScriptAnime : MonoBehaviour
{

    public AudioSource audioSource;

    public Animator animator;

    public void TocarSonido()
    {
        audioSource.Play();
        animator.SetTrigger("click");
    }
    

}
