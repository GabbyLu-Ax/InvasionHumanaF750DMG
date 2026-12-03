using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    
    public Animator animator;
    public GameObject proyectilPrefab;     // Prefab con ProyectilRayo y HacerDaño
    public Transform puntoDisparo;         // Hijo vacío en la boca o mano del boss
   

 
    public float rango = 5f;               // Distancia a cada lado del punto inicial
    public float velocidadBase = 2f;
    public float aumentoPorSalto = 1.5f;   // Cuánto se acelera con cada salto en la cabeza
    public bool spriteMiraDerecha = true;  // Desmárcalo si tu sprite original mira a la izquierda

    public int saltosParaMorir = 3;
    public float fuerzaRebote = 12f;

    
    public float danoContacto = 25f;
    public float tiempoEntreDanos = 1f;

 
    public float pausaDisparo = 4f;
    public float cargaDisparo = 0.7f;      // Aviso antes de disparar
    public float recuperacion = 0.5f;      // Pausa después de disparar

    private Transform jugador;
    private float xInicial;
    private int direccion = 1;
    private int saltos;
    private bool disparando;
    private bool muerto;
    private float proximoDano;

    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        xInicial = transform.position.x;

        StartCoroutine(CicloDisparo());
    }

    void Update()
    {
        if (disparando || muerto) return;

        float velocidad = velocidadBase + saltos * aumentoPorSalto;
        transform.Translate(Vector2.right * direccion * velocidad * Time.deltaTime, Space.World);

        float x = transform.position.x - xInicial;
        if (x >= rango) direccion = -1;
        else if (x <= -rango) direccion = 1;

        Voltear();
    }

    void Voltear()
    {
        Vector3 escala = transform.localScale;
        float signo = spriteMiraDerecha ? direccion : -direccion;
        escala.x = signo * Mathf.Abs(escala.x);
        transform.localScale = escala;
    }

    IEnumerator CicloDisparo()
    {
        while (!muerto)
        {
            yield return new WaitForSeconds(pausaDisparo);
            if (muerto) yield break;

            // Se detiene y mira al jugador
            disparando = true;
            direccion = jugador.position.x > transform.position.x ? 1 : -1;
            Voltear();

            animator.SetTrigger("Laser");
            yield return new WaitForSeconds(cargaDisparo);

            if (muerto) yield break;
            Disparar();

            yield return new WaitForSeconds(recuperacion);
            disparando = false;
        }
    }

    void Disparar()
    {
        Vector2 dir = (jugador.position - puntoDisparo.position).normalized;
        GameObject bala = Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
        bala.GetComponent<ProyectilRayo>().Configurar(dir);
    }

    // Jugador cayendo sobre la cabeza
    void OnCollisionEnter2D(Collision2D c)
    {
        if (muerto || !c.collider.CompareTag("Player")) return;

        if (c.GetContact(0).normal.y < -0.5f)
        {
            if (c.rigidbody != null) c.rigidbody.linearVelocity = Vector2.up * fuerzaRebote;

            saltos++;

            if (saltos >= saltosParaMorir) StartCoroutine(Morir());
            else animator.SetTrigger("Golpe");
        }
    }

    // Daño por contacto lateral, con pausa entre golpes
    void OnCollisionStay2D(Collision2D c)
    {
        if (muerto || Time.time < proximoDano || !c.collider.CompareTag("Player")) return;
        if (c.GetContact(0).normal.y < -0.5f) return;   // Si está encima, no hay daño

        CombateJugadotr vida = c.collider.GetComponentInParent<CombateJugadotr>();
        if (vida != null)
        {
            vida.TomarDaño(danoContacto);
            proximoDano = Time.time + tiempoEntreDanos;
        }
    }

    IEnumerator Morir()
    {
        muerto = true;
        GetComponent<Collider2D>().enabled = false;
        animator.SetTrigger("Muerte");

        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}