using UnityEngine;

public class LogicScript : MonoBehaviour
{
    private int solesAcumulados = 25;


    public void colocarCarta(int costoSoles)
    {
        solesAcumulados -= costoSoles;
    }
    public void agrgarSoles(int cantidadSoles)
    {
        solesAcumulados += cantidadSoles;
    }

    public int getSoles()
    {
        return solesAcumulados;
    }
}
