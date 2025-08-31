using UnityEngine;
using UnityEngine.Audio;
public class MenuOpciones : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    public void PantallaCpmpleta(bool pantallaCompleta)
    {
        Screen.fullScreen = pantallaCompleta;
    }

    public void CambiarVolumen(float volumen) { 

        audioMixer.SetFloat("Volumen", volumen);
    }
}
