using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombateJugadotr : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float vida;

    [SerializeField] private float maxVida;
    [SerializeField] private BarraDeVida barraDeVida;
    private bool muerto;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void start()
    {
        vida = maxVida;
        barraDeVida.InizializarBarraDeVida(maxVida);
    }

    public void TomarDaño(float daño)
    {
        if (muerto)
        {
            return;
        }


        vida -= daño;
        barraDeVida.CambiarVidaActual(vida);
        if (vida <= 0)
        {
            muerto = true;
            animator.SetTrigger("isHit");
            StartCoroutine(Morir());
        }
    }

    private IEnumerator Morir()
    {

        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
