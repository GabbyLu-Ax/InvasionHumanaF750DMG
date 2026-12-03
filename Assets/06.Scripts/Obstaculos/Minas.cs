using System;
using System.Collections;
using UnityEngine;

public class Minas : MonoBehaviour
{

    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private float tiempo;
    [SerializeField] private float fuegoDuration;

    private bool activoFuego = false;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!activoFuego && collision.CompareTag("Player"))
        {
            StartCoroutine(Prender());

        }

    }

    public IEnumerator Prender() //Corrutina
    {
        activoFuego = true;
        sprite = GetComponent<SpriteRenderer>();
        GameObject fuego = transform.GetChild(0).gameObject;

        yield return new WaitForSeconds(tiempo);

        sprite.enabled = false;
        fuego.SetActive(true);

        yield return new WaitForSeconds(fuegoDuration);

        sprite.enabled = true;
        fuego.SetActive(false);
        activoFuego = false;

    }


}
