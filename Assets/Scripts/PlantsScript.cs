using UnityEngine;

public class PlantsScript : MonoBehaviour
{

    public float plantaVida;


    public virtual void plantDamage(float zombieDamage)
    {
        plantaVida -= zombieDamage;
    }

}
