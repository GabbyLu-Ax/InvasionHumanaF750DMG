using UnityEngine;

public class CheckGround : MonoBehaviour
{
    public static bool isGround;
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Suelo"))
        {

            isGround = true;
            Debug.Log("Estamos en contacto con el suelo");
        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.CompareTag("Suelo"))
        {

            isGround = true;
            Debug.Log("Estamos en contacto con el suelo");
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Suelo"))
        {
            isGround = false;

        }
    }
}
