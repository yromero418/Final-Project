using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Text speakerName;
    [SerializeField] private Text dialogueText;

    private bool isDialogueActive = false;

    private void Start()
    {
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(KeyCode.E))
        {
            HideDialogue();
        }
    }

    public void ShowDialogue(string speaker, string message)
    {
        speakerName.text = speaker;
        dialogueText.text = message;

        dialoguePanel.SetActive(true);
        isDialogueActive = true;

        Time.timeScale = 0f;
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
        isDialogueActive = false;

        Time.timeScale = 1f;
    }

    private void OnDisable()
    {
        if (isDialogueActive)
        {
            Time.timeScale = 1f;
            isDialogueActive = false;
        }
    }
}
