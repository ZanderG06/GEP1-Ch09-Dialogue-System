using System.Collections.Generic;
using UnityEngine;

public class InteractableDialogue : MonoBehaviour, IInteractable
{
    private DialogueManager dialogueManager;

    [Header("Dialogue Text")]
    [TextArea] public string[] sentences;
    
    private void Awake()
    {
        dialogueManager = ServiceHub.Instance.DialogueManager;
    }

    public void Interact()
    {
        if (dialogueManager.inDialogue) dialogueManager.DisplayNextString();
        else dialogueManager.StartDialogue(sentences);
    }
}
