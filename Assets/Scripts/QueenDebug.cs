using UnityEngine;

public class QueenDebug : MonoBehaviour
{
    private NPC_Talk npcTalk;
    
    void Start()
    {
        npcTalk = GetComponent<NPC_Talk>();
        
        if (npcTalk != null)
        {
            Debug.Log("=== QUEEN DEBUG START ===");
            Debug.Log($"Rainha: isQueen={npcTalk.isQueen}");
            Debug.Log($"QueenFinalDialogue atribuído: {npcTalk.queenFinalDialogue != null}");
            
            if (QuestManager.Instance != null)
            {
                Debug.Log($"QuestManager: AllQuestsCompleted={QuestManager.Instance.AllQuestsCompleted}");
                Debug.Log($"Baker completada: {QuestManager.Instance.HasCompletedBakerQuest()}");
                Debug.Log($"Farmer completada: {QuestManager.Instance.HasCompletedFarmerQuest()}");
            }
            else
            {
                Debug.LogError("QuestManager não encontrado!");
            }
            
            if (DialogueManager.Instance != null)
            {
                Debug.Log($"DialogueManager encontrado");
            }
            else
            {
                Debug.LogError("DialogueManager não encontrado!");
            }
        }
        else
        {
            Debug.LogError("NPC_Talk não encontrado na Rainha!");
        }
    }
    
    void Update()
    {
        // Teste manual: pressione T para testar diálogo
        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("=== TESTE MANUAL COM T ===");
            
            if (DialogueManager.Instance != null)
            {
                if (npcTalk.queenFinalDialogue != null)
                {
                    Debug.Log("Iniciando diálogo final manualmente...");
                    DialogueManager.Instance.StartDialogue(npcTalk.queenFinalDialogue);
                }
                else
                {
                    Debug.LogError("QueenFinalDialogue é null!");
                }
            }
        }
        
        // Teste: pressione Y para ver estado atual
        if (Input.GetKeyDown(KeyCode.Y))
        {
            Debug.Log("=== ESTADO ATUAL ===");
            Debug.Log($"DialogueManager.isDialogueActive: {DialogueManager.Instance?.isDialogueActive}");
            Debug.Log($"CurrentDialogue: {DialogueManager.Instance?.currentDialogue?.name}");
        }
    }
}