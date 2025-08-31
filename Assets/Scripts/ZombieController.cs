using UnityEngine;
using UnityEngine.UI;


public class ZombieController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidZombie;
    [SerializeField] private float speed = 0.2f;

    [SerializeField] private float dañoZombie = 100;

    [SerializeField] private float vidaZombie = 200;

    [SerializeField] private float biteRate = 1.5f;
    [SerializeField] private float timer = 0;

    [SerializeField] private bool isBiting = false;

    [SerializeField] private PodadoraController podadora;  // Asignar en Inspector la podadora de la fila

    [SerializeField] Animator zombieAnimator;

    [SerializeField] GameObject currentPlant = null;

    private CanvaScript canva;
    private GameObject menuGameOverPanel;

    void Start()
    {
        canva = GameObject.FindGameObjectWithTag("Canva").GetComponent<CanvaScript>();
    }


    void Update()
    {

        zombieAnimator.SetBool("biting", isBiting);

        if (!isBiting)
        {
            rigidZombie.transform.position += (Vector3.left * speed) * Time.deltaTime;
        }
        else
        {
            timer += Time.deltaTime;
            if (timer >= biteRate)
            {
                TryBite();
                timer = 0;
            }
        }

        if (vidaZombie <= 0)
        {
            Destroy(gameObject);
        }

        if (transform.position.x < -8.27)
        {
            canva.panel.SetActive(true);
            Destroy(gameObject);
        }

        if (transform.position.x < -8.27f)
        {
            if (podadora != null)
            {
                podadora.ActivatePodadora();
            }
            Destroy(gameObject);
        }


    }




    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            isBiting = true;
            currentPlant = collision.gameObject;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            isBiting = false;
            timer = 0;
            currentPlant = null;
        }
    }



    public void zombieDamage(float dañoPlanta)
    {
        vidaZombie -= dañoPlanta;
    }


    void TryBite()
    {
        if (currentPlant != null)
        {
            PlantsScript planta = currentPlant.GetComponent<PlantsScript>();
            if (planta != null)
            {
                planta.plantDamage(dañoZombie);
            }
        }
    }
}
