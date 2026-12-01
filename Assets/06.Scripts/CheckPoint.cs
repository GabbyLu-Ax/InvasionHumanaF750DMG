using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private string siguienteNivel;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            if (CompleteInjections.Instance._completeInjections)
            {

                SceneManager.LoadScene(siguienteNivel);
            }
            else
            {
                Debug.Log("Faltan frutas");
            }
        }
    }
}