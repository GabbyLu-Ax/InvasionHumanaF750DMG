using UnityEngine;
using System.Collections;
using TMPro;

public class Dialogue : MonoBehaviour
{

    [SerializeField] private GameObject gameObject;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    private bool isPlayerInRange;
    private float typingTime = 0.05f;

    private bool didDialogueStart;
    private int lineText;
    [SerializeField, TextArea(4, 6)] private string[] dialogueLines;

    private void Update()
    {
        if (!didDialogueStart && Input.GetButtonDown("Fire1"))
        {
            StartDialogue();

        }

    }
    private void StartDialogue()
    {

        didDialogueStart = true;
        dialoguePanel.SetActive(true);
        gameObject.SetActive(false);
        lineText = 0;
        StartCoroutine(ShowLine());


    }

    IEnumerator ShowLine()// Corutina
    {
        dialogueText.text = string.Empty;

        foreach (char ch in dialogueLines[lineText])
        {
            dialogueText.text += ch;
            yield return new WaitForSeconds(typingTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = true;
            gameObject.SetActive(true);

        }

    }



    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInRange = false;
            gameObject.SetActive(false);


        }
    }
}
