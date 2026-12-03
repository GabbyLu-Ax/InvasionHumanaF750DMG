using UnityEngine;

public class ProyectilRayo : MonoBehaviour
{
    public float velocidad = 10f;
    public float tiempoDeVida = 4f;

    private Vector2 direccion;

    public void Configurar(Vector2 nuevaDireccion)
    {
        direccion = nuevaDireccion.normalized;

        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) Destroy(gameObject);
    }
}