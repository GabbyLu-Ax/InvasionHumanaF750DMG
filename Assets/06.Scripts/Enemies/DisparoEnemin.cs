using UnityEngine;
using UnityEngine.Rendering;

public class DisparoEnemin : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteHuman;
    public Transform controladorDiapro;
    public float distanciaLinea;
    public LayerMask CapaJugador;
    public bool jugadorEnRango;
    private Vector2 direccion;


    private void Update()
    {

        if (spriteHuman.flipX == true)
        {
            direccion = Vector2.left;
        }
        else
        {
            direccion = Vector2.right;
        }

        jugadorEnRango = Physics2D.Raycast(controladorDiapro.position, direccion, distanciaLinea, CapaJugador);

        if (jugadorEnRango)
        {

        }
    }

    private void OnDrawGizmos()
    {
        if (controladorDiapro == null || spriteHuman == null)
        {
            return;
        }


        if (spriteHuman.flipX == true)
        {
            direccion = Vector2.left;
        }
        else
        {
            direccion = Vector2.right;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawLine(controladorDiapro.position, direccion * distanciaLinea);
    }
}
