using Unity.VisualScripting;
using UnityEngine;

public class SolScript : MonoBehaviour
{
    
    [SerializeField] private Collider2D col;

    private LogicScript logic;

    public enum TipoSol { Cielo, Girasol }
    public TipoSol tipoSol = TipoSol.Cielo;

    private float velocidad = 1.5f;
    private float limiteInferior = -3.41f;

    private float dañoSol = 10;

    private ZombieController zombie;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        
    }

    void Update()
    {
        if (tipoSol == TipoSol.Cielo && transform.position.y >= limiteInferior)
        {
            transform.position += Vector3.down * velocidad * Time.deltaTime;
        }
        else if (tipoSol == TipoSol.Girasol)
        {
            transform.position += Vector3.right * velocidad * Time.deltaTime;
        }

        if (transform.position.x > 13)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.layer == 3)
        {
            zombie = GameObject.FindGameObjectWithTag("Zombie").GetComponent<ZombieController>();
            zombie.zombieDamage(dañoSol);
            Destroy(gameObject);
        }
    }
    void OnMouseDown()
    {
        logic.agrgarSoles(25);
        Destroy(gameObject);
    }

    
}
