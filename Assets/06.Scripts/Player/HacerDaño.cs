using UnityEngine;

public class HacerDaño : MonoBehaviour
{
    [SerializeField] private float daño = 25f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Dañar(collision);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Dañar(collision.collider);
    }

    private void Dañar(Collider2D otro)
    {
        if (!otro.CompareTag("Player"))
        {
            return;

        }

        CombateJugadotr jugador = otro.GetComponentInParent<CombateJugadotr>();
        if (jugador != null)
        {
            jugador.TomarDaño(daño);
        }

    }
}

