using UnityEngine;

public class Card : MonoBehaviour
{
    private Collider2D col;

    [SerializeField] private GameObject casillas;
    private Vector3 startDragPosition;

    [SerializeField] private LogicScript logic;

    [SerializeField] private int costoSoles = 100;

    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private bool esPala = false; 

    private bool canDrag = false;

    void Start()
    {
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (esPala || costoSoles <= logic.getSoles()) 
        {
            ChangeOpacity(1.0f);
            canDrag = true;
        }
        else
        {
            ChangeOpacity(0.3f);
            canDrag = false;
        }
    }

    private void OnMouseDown()
    {
        startDragPosition = transform.position;
        if (canDrag)
        {
            transform.position = GetMousePositionInWorldSpace();
            casillas.SetActive(true);
        }
    }

    void OnMouseDrag()
    {
        transform.position = GetMousePositionInWorldSpace();
    }

    void OnMouseUp()
    {
        col.enabled = false;
        Collider2D hitCollider = Physics2D.OverlapPoint(transform.position);
        col.enabled = true;

        if (hitCollider != null && hitCollider.TryGetComponent(out ICardDropArea cardDropArea))
        {
            if (esPala)
            {
                GameObject planta = cardDropArea.GetPlanta();
                if (planta != null)
                {
                    Destroy(planta);
                    Destroy(planta.gameObject);
                    planta.SetActive(false);
                    logic.agrgarSoles(25);
                    Debug.Log("Planta eliminada");


                }
            }
            else
            {
                cardDropArea.OnCardDrop(this);
                logic.colocarCarta(costoSoles);
                Debug.Log("Planta Colocada");

            }

            transform.position = startDragPosition;
        }
        else
        {
            transform.position = startDragPosition;
        }

        casillas.SetActive(false);
    }

    public Vector3 GetMousePositionInWorldSpace()
    {
        Vector3 p = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        p.z = 0f;
        return p;
    }

    public void ChangeOpacity(float opacity)
    {
        Color currentColor = spriteRenderer.color;
        currentColor.a = Mathf.Clamp(opacity, 0f, 1f);
        spriteRenderer.color = currentColor;
    }
}
