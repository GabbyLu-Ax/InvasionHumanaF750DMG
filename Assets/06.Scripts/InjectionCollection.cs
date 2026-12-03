using System;
using UnityEngine;

public class InjectionCollection : MonoBehaviour
{
    [SerializeField] private AudioClip sonidoExplo;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GetComponent<Collider2D>().enabled = false;
            AudioSource.PlayClipAtPoint(sonidoExplo, Camera.main.transform.position);

            CompleteInjections.Instance.CollectInjections();
            GetComponent<SpriteRenderer>().enabled = false;
            gameObject.transform.GetChild(0).gameObject.SetActive(true);
            Destroy(gameObject, 0.5f);
        }
    }
}
