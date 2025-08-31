using UnityEngine;

public class ChessaNuezScript : PlantsScript
{

    [SerializeField] Sprite sprite1;
    [SerializeField] Sprite sprite2;
    [SerializeField] Sprite sprite3;

    void Start()
    {
        plantaVida = 3600;
    
    }


    void Update()
    {
        if (plantaVida <= 0)
        {
            Destroy(gameObject);
        }
        else if (plantaVida <= 500)
        {
            GetComponent<SpriteRenderer>().sprite = sprite3;
        }
        else if (plantaVida <= 1500)
        {
            GetComponent<SpriteRenderer>().sprite = sprite2;
        }
        else if (plantaVida <= 2500)
        {
            GetComponent<SpriteRenderer>().sprite = sprite1;
        }
        
        
    }
}
