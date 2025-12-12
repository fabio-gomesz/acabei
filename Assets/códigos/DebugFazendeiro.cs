using UnityEngine;

public class DebugFazendeiro : MonoBehaviour
{
    private NPC_Talk npcTalk;
    private CircleCollider2D collider2D;
    
    void Start()
    {
        Debug.Log("=== DEBUG FAZENDEIRO START ===");
        Debug.Log($"GameObject: {gameObject.name}");
        Debug.Log($"Ativo na hierarquia: {gameObject.activeInHierarchy}");
        Debug.Log($"Ativo self: {gameObject.activeSelf}");
        Debug.Log($"Layer: {gameObject.layer}");
        
        npcTalk = GetComponent<NPC_Talk>();
        collider2D = GetComponent<CircleCollider2D>();
        
        if (npcTalk != null)
        {
            Debug.Log($"NPC_Talk encontrado: SIM");
            Debug.Log($"isQuestGiver: {npcTalk.isQuestGiver}");
            Debug.Log($"questType: {npcTalk.questType}");
            Debug.Log($"dialogueSo atribuído: {npcTalk.dialogueSo != null}");
            if (npcTalk.dialogueSo == null)
                Debug.LogError("DIALOGUE SO É NULL!");
        }
        else
        {
            Debug.LogError("NPC_Talk NÃO encontrado no GameObject!");
        }
        
        if (collider2D != null)
        {
            Debug.Log($"CircleCollider2D encontrado: SIM");
            Debug.Log($"Is Trigger: {collider2D.isTrigger}");
            Debug.Log($"Raio: {collider2D.radius}");
            Debug.Log($"Enabled: {collider2D.enabled}");
        }
        else
        {
            Debug.LogError("CircleCollider2D NÃO encontrado!");
        }
        
        if (QuestManager.Instance != null)
        {
            Debug.Log($"QuestManager encontrado: SIM");
            Debug.Log($"Missão Fazendeiro completada: {QuestManager.Instance.HasCompletedFarmerQuest()}");
            Debug.Log($"Missão Padeiro completada: {QuestManager.Instance.HasCompletedBakerQuest()}");
            Debug.Log($"Missão ativa: {QuestManager.Instance.QuestActive}");
        }
        else
        {
            Debug.LogError("QuestManager.Instance é NULL!");
        }
        
        if (DialogueManager.Instance != null)
        {
            Debug.Log($"DialogueManager encontrado: SIM");
        }
        else
        {
            Debug.LogError("DialogueManager.Instance é NULL!");
        }
    }
    
    void Update()
    {
        // Verificar interação em tempo real
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log($"Mouse click em: {Time.time}");
            Debug.Log($"Player in range (se tiver): {(npcTalk != null ? "NPC_Talk existe" : "NPC_Talk null")}");
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"OnTriggerEnter2D chamado com: {other.name}");
        Debug.Log($"Tag do objeto: {other.tag}");
        Debug.Log($"É player? {other.CompareTag("Player")}");
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"OnTriggerExit2D chamado com: {other.name}");
    }
}