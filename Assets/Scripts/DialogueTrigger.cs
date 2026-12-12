using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [SerializeField] private DialogueManager dialogueManager;

    [SerializeField] private string speaker = "HERO";

    [TextArea]
    [SerializeField] private string message;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            if (dialogueManager == null)
            {
                Debug.LogWarning("DialogueManager is not assigned.", this);
                return;
            }

            triggered = true;
            dialogueManager.ShowDialogue(speaker, message);
        }
    }
}
