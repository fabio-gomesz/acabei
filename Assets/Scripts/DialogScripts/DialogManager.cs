using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")] 
    public Image portrait;
    public CanvasGroup canvasGroup;
    public TMP_Text actorName;
    public TMP_Text dialogueText;

    public DialogueSO currentDialogue;
    private int dialogueIndex;
    public bool isDialogueActive;
    
    public event Action OnDialogueEnded;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        // Garantir que o CanvasGroup comece escondido e NÃO bloqueie raycasts
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false; // IMPORTANTE: false!
        }
    }

    public void StartDialogue(DialogueSO dialogueSO)
    {
        if (dialogueSO == null || dialogueSO.lines == null || dialogueSO.lines.Length == 0)
        {
            Debug.LogWarning("Tentativa de iniciar diálogo vazio ou nulo.");
            return;
        }

        currentDialogue = dialogueSO;
        dialogueIndex = 0;
        isDialogueActive = true;
        
        Debug.Log($"StartDialogue: {dialogueSO.name} com {dialogueSO.lines.Length} linhas");
        ShowDialogue();
    }

    public void AdvanceDialogue()
    {
        Debug.Log($"AdvanceDialogue chamado. Índice atual: {dialogueIndex}");
        
        if (currentDialogue == null)
        {
            Debug.LogWarning("Tentativa de avançar diálogo nulo.");
            EndDialogue();
            return;
        }

        if (dialogueIndex < currentDialogue.lines.Length)
        {
            Debug.Log($"Avançando para linha {dialogueIndex + 1}/{currentDialogue.lines.Length}");
            ShowDialogue();
        }
        else
        {
            Debug.Log("Fim do diálogo alcançado. Chamando EndDialogue...");
            EndDialogue();
        }
    }

    private void ShowDialogue()
    {
        if (currentDialogue == null || currentDialogue.lines == null)
        {
            Debug.LogWarning("Tentativa de exibir diálogo nulo.");
            EndDialogue();
            return;
        }

        if (dialogueIndex >= currentDialogue.lines.Length)
        {
            Debug.Log("Índice maior que número de linhas. Chamando EndDialogue...");
            EndDialogue();
            return;
        }

        DialogueLine line = currentDialogue.lines[dialogueIndex];
        
        if (line == null || line.speaker == null)
        {
            Debug.LogWarning("Linha de diálogo ou speaker nulo.");
            dialogueIndex++;
            AdvanceDialogue();
            return;
        }

        // Atualizar UI
        if (portrait != null && line.speaker.portrait != null)
            portrait.sprite = line.speaker.portrait;
            
        if (actorName != null)
            actorName.text = line.speaker.actorName;
            
        if (dialogueText != null)
            dialogueText.text = line.text;

        // Mostrar UI - MAS NÃO BLOQUEAR RAYCASTS!
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1;
            canvasGroup.interactable = false; // Mantém como false
            canvasGroup.blocksRaycasts = false; // IMPORTANTE: Mantém como false para não bloquear cliques!
        }

        Debug.Log($"Mostrando linha {dialogueIndex + 1}/{currentDialogue.lines.Length}: '{line.text}'");
        Debug.Log($"CanvasGroup.blocksRaycasts = {canvasGroup?.blocksRaycasts}");
        
        dialogueIndex++;
    }

    public void EndDialogue()
    {
        Debug.Log("EndDialogue chamado!");
        
        isDialogueActive = false;
        dialogueIndex = 0;
        currentDialogue = null;

        // Esconder UI
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        // Disparar evento
        Debug.Log("Disparando evento OnDialogueEnded...");
        OnDialogueEnded?.Invoke();
    }

    public void ForceCloseDialogue()
    {
        Debug.Log("ForceCloseDialogue chamado");
        isDialogueActive = false;
        
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
}