using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAssets;
    private InputAction interact;
    private InputAction activeDialogue;

    [SerializeField] private GameObject gameObject;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    private bool isPlayerInRange;
    private float typingTime = 0.05f;

    private bool didDialogueStart;
    private int lineText;
    [SerializeField, TextArea(4, 6)] private string[] dialogueLines;


    private void Awake()
    {
        interact = inputActionAssets.FindAction("Interact");
        activeDialogue = inputActionAssets.FindAction("ActiveDialogue");


    }
    private void Update()
    {
        if (!didDialogueStart && activeDialogue.WasPressedThisFrame())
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


    private void NextDialogueLine()
    {
        lineText++;
        if (lineText < dialogueLines.Length)
        {
            StartCoroutine(ShowLine());
        }
        else
        {
            didDialogueStart = false;
            dialoguePanel.SetActive(false);
            gameObject.SetActive(true);
        }
    }

    IEnumerator ShowLine()// Corutina
    {
        dialogueText.text = string.Empty;

        foreach (char ch in dialogueLines[lineText])
        {
            dialogueText.text += ch;
            yield return new WaitForSecondsRealtime(typingTime);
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
