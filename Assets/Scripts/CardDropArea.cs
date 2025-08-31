using Unity.VisualScripting;
using UnityEngine;

public class RightCardDropArea : MonoBehaviour, ICardDropArea

{
    private GameObject plantaActual;
    [SerializeField] private GameObject prefLanzaGuisante;
    [SerializeField] private GameObject prefGirasol;

    [SerializeField] private GameObject prefChessaNuez;

    public void OnCardDrop(Card card)
    {
        GameObject objectToSpawn = getPrefabByTag(card.tag);

        if (objectToSpawn != null)
        {
            plantaActual = Instantiate(objectToSpawn, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogWarning($"No hay prefab asignado para la etiqueta: {card.tag}");
        }

    }

    public GameObject GetPlanta()
    {
        return plantaActual;
    }

    private GameObject getPrefabByTag(string tag)
    {
        
        switch (tag)
        {
            case "Guisante": return prefLanzaGuisante;
            case "Girasol": return prefGirasol;
            case "Nuez": return prefChessaNuez;
            default: return null;
        }
    }
}
