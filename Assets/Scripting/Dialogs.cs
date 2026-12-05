using UnityEngine;
using TMPro;
using System.Collections;

public class Dialogs : MonoBehaviour
{
    [Header("References")]
    public TMP_Text dialogueText;
    public TMP_Text spacePrompt;
    public GameObject dialoguePanel;

    public Color playerColor = Color.yellow;
    public Color otherColor = Color.white;

    public float startDelay = 5f;
    public float typingSpeed = 0.025f;

    private bool dialogueActive = false;
    private bool spacePressed = false;
    private bool isTyping = false;

    public Player player;
    public Bus bus;

    private Coroutine typingCoroutine;

    void Start()
    {
        HideDialogue();
        StartCoroutine(OpeningDialogue());
    }

    void Update()
    {
        if (!dialogueActive || isTyping)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            spacePressed = true;
        }
    }

    IEnumerator OpeningDialogue()
    {
        yield return new WaitForSeconds(startDelay);

        yield return ShowDialogue(
            "Pallavi",
            "Finally, after a long time, I got some days off from the office.",
            true
        );

        yield return ShowDialogue(
            "Pallavi",
            "I can't wait to see my mom, dad and everyone in my hometown.",
            true
        );

        yield return ShowDialogue(
            "Pallavi",
            "It's getting kinda cold out here.\n\nI wonder why the bus didn't arrive till now.",
            true
        );

        HideDialogue();

        player.canMove = true;
        bus.SpawnBus();
    }

    IEnumerator ShowDialogue(string speaker, string message, bool isPlayer)
    {
        dialogueActive = true;
        spacePressed = false;

        dialoguePanel.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        spacePrompt.gameObject.SetActive(true);

        dialogueText.text = isPlayer
            ? message
            : speaker + " : " + message;

        dialogueText.color = isPlayer ? playerColor : otherColor;
        dialogueText.maxVisibleCharacters = 0;

        isTyping = true;
        typingCoroutine = StartCoroutine(TypeText());

        yield return new WaitUntil(() => spacePressed);

        dialogueActive = false;
    }

    IEnumerator TypeText()
    {
        for (int i = 0; i < dialogueText.text.Length; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void HideDialogue()
    {
        dialogueActive = false;
        isTyping = false;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        dialoguePanel.SetActive(false);
        dialogueText.gameObject.SetActive(false);
        spacePrompt.gameObject.SetActive(false);
    }

    public void PlayEventDialogue(string speaker, string message, bool isPlayer)
    {
        StopAllCoroutines();
        HideDialogue();
        StartCoroutine(ShowDialogue(speaker, message, isPlayer));
    }
}






