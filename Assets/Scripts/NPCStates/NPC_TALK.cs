using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class NPC_Talk : MonoBehaviour
{
    [Header("Dialogue")]
    public DialogueSO dialogueSo;
    public DialogueSO questCompleteDialogue;
    public DialogueSO queenFinalDialogue;
    
    [Header("Prompt Settings")]
    public string message = "Clique para interagir";
    public float promptHeight = -0.5f; 
    public float interactionRange = 2f;
    
    [Header("Quest Settings")]
    public bool isQuestGiver = false;
    public QuestType questType = QuestType.None;
    public bool disableAfterQuestGiven = false;
    public bool canTalkAgainAfterQuest = true;
    
    [Header("Queen Settings")]
    public bool isQueen = false;
    public DialogueSO queenAfterBakerDialogue;
    public DialogueSO queenAfterFarmerDialogue;
    public bool updateQueenDialogueOnStart = true;
    
    [Header("Final Dialogue Settings")]
    public float returnToMenuDelay = 2f;
    
    // Componentes
    private GameObject _promptObject;
    private TextMeshPro _textMesh;
    private bool _playerInRange;
    private CircleCollider2D _interactionCollider;
    private bool _hasTalked = false;
    private bool _isQuestCompleted = false;
    private bool _hasGivenQuest = false;
    private bool _isPlayerInDialogue = false;
    private bool _hasGivenFinalDialogue = false;

    // Variável para guardar o diálogo original da Rainha
    private DialogueSO _originalQueenDialogue;

    // Coroutine ativa
    private Coroutine _fadeCoroutine;

    // Enum para tipos de missão
    public enum QuestType { None, BakerQuest, FarmerQuest }

    private void Start()
    {
        Debug.Log($"NPC_Talk Start: {gameObject.name} (isQueen={isQueen})");
        
        // Guardar o diálogo original se for Rainha
        if (isQueen)
        {
            _originalQueenDialogue = dialogueSo;
            Debug.Log($"Rainha: Diálogo original guardado: {_originalQueenDialogue?.name}");
        }
        
        SetupInteractionCollider();
        CreateGroundPrompt();
        
        if (isQueen && updateQueenDialogueOnStart)
        {
            Invoke(nameof(UpdateQueenDialogueBasedOnQuests), 0.5f);
        }
        
        UpdatePromptText();
    }

    private void SetupInteractionCollider()
    {
        _interactionCollider = GetComponent<CircleCollider2D>();
        if (_interactionCollider == null)
            _interactionCollider = gameObject.AddComponent<CircleCollider2D>();
        
        _interactionCollider.isTrigger = true;
        _interactionCollider.radius = interactionRange;
    }

    private void CreateGroundPrompt()
    {
        if (_promptObject != null)
            Destroy(_promptObject);
        
        _promptObject = new GameObject("GroundPrompt");
        _promptObject.transform.SetParent(transform);
        _promptObject.transform.localPosition = new Vector3(0, promptHeight, 0);
        
        _textMesh = _promptObject.AddComponent<TextMeshPro>();
        _textMesh.fontSize = 2;
        _textMesh.alignment = TextAlignmentOptions.Center;
        _textMesh.color = new Color(1,1,1,0);
        _textMesh.fontStyle = FontStyles.Bold;
        _textMesh.outlineWidth = 0.15f;
        _textMesh.outlineColor = Color.black;
        _textMesh.sortingOrder = 999;

        _promptObject.SetActive(false);
    }

    private void Update()
    {
        // DEBUG: Tecla A para avançar diálogo manualmente
        if (Input.GetKeyDown(KeyCode.A) && DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
        {
            Debug.Log("🔄 DEBUG: Tecla A - Avançando diálogo manualmente");
            DialogueManager.Instance.AdvanceDialogue();
        }
        
        // DEBUG: Tecla S para ver estado
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("🔍 DEBUG: Estado do diálogo");
            Debug.Log($"isDialogueActive: {DialogueManager.Instance?.isDialogueActive}");
            Debug.Log($"currentDialogue: {DialogueManager.Instance?.currentDialogue?.name}");
        }
        
        if (_playerInRange && Input.GetMouseButtonDown(0) && CanTalk())
        {
            Debug.Log($"=== CLIQUE NO NPC ===");
            HandleInteraction();
        }
        
        // Fechar diálogo se jogador saiu do alcance
        if (_isPlayerInDialogue && !_playerInRange && DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
        {
            Debug.Log($"Jogador saiu do alcance durante diálogo. Fechando diálogo de {gameObject.name}");
            ForceCloseDialogue();
        }
    }

    private bool CanTalk()
    {
        if (!gameObject.activeInHierarchy) return false;
        
        // Rainha já deu diálogo final? Não pode mais falar
        if (isQueen && _hasGivenFinalDialogue)
            return false;
        
        if (_isQuestCompleted && canTalkAgainAfterQuest)
            return true;
            
        if (!_hasTalked)
            return true;
            
        if (_hasGivenQuest && canTalkAgainAfterQuest)
            return true;
            
        return false;
    }

    private void HandleInteraction()
    {
        Debug.Log($"=== HANDLE INTERACTION ===");
        Debug.Log($"NPC: {gameObject.name}");
        Debug.Log($"isDialogueActive: {DialogueManager.Instance?.isDialogueActive}");
        
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager é null!");
            return;
        }
        
        // PRIMEIRO: Se já está em diálogo, SEMPRE avança
        if (DialogueManager.Instance.isDialogueActive)
        {
            Debug.Log("🚀 Diálogo já ativo, chamando AdvanceDialogue()");
            DialogueManager.Instance.AdvanceDialogue();
            return;
        }
        
        // SEGUNDO: Se é Rainha e todas as missões estão completadas
        if (isQueen && QuestManager.Instance != null && QuestManager.Instance.AllQuestsCompleted)
        {
            Debug.Log("👑 CONDICÃO 1: Rainha + Todas missões completadas");
            
            if (!_hasGivenFinalDialogue)
            {
                PlayFinalQueenDialogue();
            }
            else
            {
                Debug.Log("Rainha já deu diálogo final");
            }
            return;
        }
        
        // TERCEIRO: Se é NPC que dá missão e missão está pronta para conclusão
        if (isQuestGiver && QuestManager.Instance != null && QuestManager.Instance.IsReadyForFinalTalk())
        {
            Debug.Log($"✅ CONDICÃO 2: NPC de missão pronto para conclusão: {gameObject.name}");
            PlayQuestCompleteDialogue();
            return;
        }
        
        // QUARTO: Diálogo normal da Rainha (após completar uma missão)
        if (isQueen && QuestManager.Instance != null)
        {
            Debug.Log($"✅ CONDICÃO 3: Rainha com diálogo especial");
            PlayQueenSpecialDialogue();
            return;
        }
        
        // QUINTO: Diálogo normal para outros NPCs
        if (dialogueSo == null)
        {
            Debug.LogError($"NPC {gameObject.name} não tem diálogo normal!");
            return;
        }
        
        Debug.Log($"✅ CONDICÃO 4: Diálogo normal com {gameObject.name}");
        StartNormalDialogue();
    }

    // ===== DIALOGO FINAL DA RAINHA (após TODAS missões) =====
    private void PlayFinalQueenDialogue()
    {
        Debug.Log("🎬 Iniciando PlayFinalQueenDialogue (FINAL)");
        
        if (queenFinalDialogue == null)
        {
            Debug.LogError("❌ queenFinalDialogue é null!");
            return;
        }
        
        if (queenFinalDialogue.lines == null || queenFinalDialogue.lines.Length == 0)
        {
            Debug.LogError("❌ queenFinalDialogue não tem linhas!");
            return;
        }
        
        Debug.Log($"QueenFinalDialogue tem {queenFinalDialogue.lines.Length} linhas");
        
        // Remover qualquer callback anterior primeiro (evitar duplicação)
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnFinalQueenDialogueEnded;
        }
        
        // Iniciar diálogo FINAL
        DialogueManager.Instance.StartDialogue(queenFinalDialogue);
        _isPlayerInDialogue = true;
        
        // Configurar callback para quando o diálogo terminar
        DialogueManager.Instance.OnDialogueEnded += OnFinalQueenDialogueEnded;
        
        Debug.Log("✅ Diálogo FINAL da Rainha iniciado!");
    }

    private void OnFinalQueenDialogueEnded()
    {
        Debug.Log("🏁 OnFinalQueenDialogueEnded chamado! (FINAL)");
        
        // Remover callback
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnFinalQueenDialogueEnded;
        }
        
        _hasGivenFinalDialogue = true;
        _isPlayerInDialogue = false;
        
        // Atualizar prompt
        UpdatePromptText();
        
        // Voltar ao menu após delay
        Invoke(nameof(ReturnToMenu), returnToMenuDelay);
        
        Debug.Log($"⏱️ Voltando ao menu em {returnToMenuDelay} segundos...");
    }

    // ===== DIALOGO ESPECIAL DA RAINHA (após UMA missão) =====
    private void PlayQueenSpecialDialogue()
    {
        Debug.Log("🎬 Iniciando PlayQueenSpecialDialogue (ESPECIAL)");
        
        // Primeiro, atualizar o diálogo baseado no estado das missões
        UpdateQueenDialogueBasedOnQuests();
        
        if (dialogueSo == null)
        {
            Debug.LogError("❌ Rainha não tem diálogo atribuído!");
            return;
        }
        
        if (dialogueSo.lines == null || dialogueSo.lines.Length == 0)
        {
            Debug.LogError("❌ Diálogo da Rainha não tem linhas!");
            return;
        }
        
        Debug.Log($"Rainha: diálogo especial tem {dialogueSo.lines.Length} linhas");
        
        // Iniciar diálogo ESPECIAL
        DialogueManager.Instance.StartDialogue(dialogueSo);
        _isPlayerInDialogue = true;
        
        // Configurar callback
        DialogueManager.Instance.OnDialogueEnded += OnQueenSpecialDialogueEnded;
        
        Debug.Log("✅ Diálogo ESPECIAL da Rainha iniciado!");
    }

    private void OnQueenSpecialDialogueEnded()
    {
        Debug.Log("🏁 OnQueenSpecialDialogueEnded chamado! (ESPECIAL)");
        
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnQueenSpecialDialogueEnded;
        }
        
        _hasTalked = true;
        _isPlayerInDialogue = false;
        
        Debug.Log("Rainha: diálogo especial terminado");
    }

    // ===== DIALOGO DE CONCLUSÃO DE MISSÃO (Padeiro/Fazendeiro) =====
    private void PlayQuestCompleteDialogue()
    {
        Debug.Log($"🎬 PlayQuestCompleteDialogue para {gameObject.name}");
        
        DialogueSO dialogueToUse = questCompleteDialogue != null ? questCompleteDialogue : dialogueSo;
        
        if (dialogueToUse == null)
        {
            Debug.LogError($"❌ Nenhum diálogo para conclusão de missão!");
            return;
        }
        
        DialogueManager.Instance.StartDialogue(dialogueToUse);
        _isPlayerInDialogue = true;
        
        DialogueManager.Instance.OnDialogueEnded += OnQuestCompleteDialogueEnded;
    }

    private void OnQuestCompleteDialogueEnded()
    {
        Debug.Log($"OnQuestCompleteDialogueEnded para {gameObject.name}");
        
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnQuestCompleteDialogueEnded;
        }
        
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.NPCInteracted(gameObject.name);
        }
        
        _isPlayerInDialogue = false;
        _isQuestCompleted = true;
        
        UpdatePromptText();
    }

    // ===== DIALOGO NORMAL =====
    private void StartNormalDialogue()
    {
        Debug.Log($"StartNormalDialogue para {gameObject.name}");
        
        DialogueManager.Instance.StartDialogue(dialogueSo);
        _isPlayerInDialogue = true;
        
        // Se for NPC que dá missão inicial
        if (isQuestGiver && !_hasGivenQuest && questType != QuestType.None)
        {
            Debug.Log($"Configurando para dar missão: {questType}");
            DialogueManager.Instance.OnDialogueEnded += OnDialogueEndGiveQuest;
        }
        
        DialogueManager.Instance.OnDialogueEnded += OnDialogueEnded;
    }

    private void OnDialogueEndGiveQuest()
    {
        Debug.Log($"OnDialogueEndGiveQuest: {questType}");
        
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEndGiveQuest;
        }
        
        if (QuestManager.Instance != null)
        {
            if (questType == QuestType.BakerQuest)
            {
                QuestManager.Instance.StartBakerQuest();
                Debug.Log("✅ Missão do Padeiro iniciada!");
            }
            else if (questType == QuestType.FarmerQuest)
            {
                QuestManager.Instance.StartFarmerQuest();
                Debug.Log("✅ Missão do Fazendeiro iniciada!");
            }
            
            _hasGivenQuest = true;
            UpdatePromptText();
        }
    }

    private void OnDialogueEnded()
    {
        Debug.Log($"OnDialogueEnded para {gameObject.name}");
        
        _hasTalked = true;
        _isPlayerInDialogue = false;
        
        // Remover callbacks
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnded;
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEndGiveQuest;
        }
        
        UpdatePromptText();
    }

    // ===== FECHAR DIÁLOGO QUANDO SAIR DO ALCANCE =====
    private void ForceCloseDialogue()
    {
        Debug.Log($"ForceCloseDialogue chamado para {gameObject.name}");
        
        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
        {
            Debug.Log($"Fechando diálogo de {gameObject.name} porque jogador saiu do alcance");
            DialogueManager.Instance.ForceCloseDialogue();
            
            // Remover todos os callbacks
            UnsubscribeDialogueEnd();
            
            // Resetar estados
            _isPlayerInDialogue = false;
        }
    }

    // ===== VOLTAR AO MENU =====
    private void ReturnToMenu()
    {
        Debug.Log("🏠 ReturnToMenu chamado!");
        
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.ReturnToMenu();
        }
        else
        {
            Debug.LogError("QuestManager não encontrado! Carregando cena 3 diretamente...");
            SceneManager.LoadScene(3);
        }
    }

    // ===== TRIGGERS E PROMPT =====
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeInHierarchy) return;
        
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Player entrou no alcance de {gameObject.name}");
            _playerInRange = true;
            
            if (CanTalk())
            {
                ShowPrompt();
            }
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!gameObject.activeInHierarchy) return;
        
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Player saiu do alcance de {gameObject.name}");
            _playerInRange = false;
            HidePrompt();
            
            // FECHAR DIÁLOGO SE JOGADOR SAIR DO ALCANCE
            if (_isPlayerInDialogue)
            {
                ForceCloseDialogue();
            }
        }
    }

    private void ShowPrompt()
    {
        if (_promptObject == null || !gameObject.activeInHierarchy) return;
        
        UpdatePromptText();
        
        _promptObject.SetActive(true);
        
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }
        
        _fadeCoroutine = StartCoroutine(FadePrompt(0, 1, 0.2f));
    }

    private void HidePrompt()
    {
        if (_promptObject == null || !gameObject.activeInHierarchy) return;
        
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }
        
        _fadeCoroutine = StartCoroutine(FadePrompt(1, 0, 0.2f));
    }

    private IEnumerator FadePrompt(float fromAlpha, float toAlpha, float duration)
    {
        if (!gameObject.activeInHierarchy) yield break;
        
        float elapsed = 0;
        
        while (elapsed < duration && gameObject.activeInHierarchy)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, elapsed / duration);
            
            if (_textMesh != null)
            {
                Color color = _textMesh.color;
                _textMesh.color = new Color(color.r, color.g, color.b, alpha);
            }
            
            yield return null;
        }
        
        if (toAlpha == 0 && _promptObject != null && gameObject.activeInHierarchy)
        {
            _promptObject.SetActive(false);
        }
        
        _fadeCoroutine = null;
    }

    private void UpdatePromptText()
    {
        if (_textMesh == null) return;
        
        if (isQueen && QuestManager.Instance != null && QuestManager.Instance.AllQuestsCompleted)
        {
            if (_hasGivenFinalDialogue)
            {
                _textMesh.text = "Missão Cumprida!";
                _textMesh.color = Color.green;
            }
            else
            {
                _textMesh.text = "Falar com a Rainha";
                _textMesh.color = Color.yellow;
            }
        }
        else if (_isQuestCompleted)
        {
            _textMesh.text = "Missão Concluída";
            _textMesh.color = Color.green;
        }
        else if (_hasGivenQuest)
        {
            _textMesh.text = "Missão em Andamento";
            _textMesh.color = Color.yellow;
        }
        else
        {
            _textMesh.text = message;
            _textMesh.color = Color.white;
        }
    }

    // ===== SISTEMA DE DIÁLOGO CONDICIONAL PARA RAINHA =====
    private void UpdateQueenDialogueBasedOnQuests()
    {
        if (!isQueen || QuestManager.Instance == null) return;

        bool bakerCompleted = QuestManager.Instance.HasCompletedBakerQuest();
        bool farmerCompleted = QuestManager.Instance.HasCompletedFarmerQuest();
        bool allCompleted = bakerCompleted && farmerCompleted;

        Debug.Log($"UpdateQueenDialogueBasedOnQuests: Baker={bakerCompleted}, Farmer={farmerCompleted}, All={allCompleted}");

        // Se todas as missões estão completadas, usar o diálogo final
        if (allCompleted)
        {
            Debug.Log("Rainha: Todas missões completadas, usando diálogo FINAL");
            // Não modificar dialogueSo aqui - o PlayFinalQueenDialogue usará queenFinalDialogue diretamente
            return;
        }

        // Se apenas uma missão está completa, usar diálogo especial
        DialogueSO newDialogue = _originalQueenDialogue ?? dialogueSo;

        if (bakerCompleted && queenAfterBakerDialogue != null)
        {
            newDialogue = queenAfterBakerDialogue;
            Debug.Log($"Rainha: usando diálogo especial após Padeiro");
        }
        else if (farmerCompleted && queenAfterFarmerDialogue != null)
        {
            newDialogue = queenAfterFarmerDialogue;
            Debug.Log($"Rainha: usando diálogo especial após Fazendeiro");
        }

        if (newDialogue != null && newDialogue != dialogueSo)
        {
            dialogueSo = newDialogue;
            Debug.Log($"Rainha: diálogo atualizado para {newDialogue.name}");
        }
    }

    private void UnsubscribeDialogueEnd()
    {
        if (DialogueManager.Instance == null) return;
        
        DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnded;
        DialogueManager.Instance.OnDialogueEnded -= OnDialogueEndGiveQuest;
        DialogueManager.Instance.OnDialogueEnded -= OnQuestCompleteDialogueEnded;
        DialogueManager.Instance.OnDialogueEnded -= OnFinalQueenDialogueEnded;
        DialogueManager.Instance.OnDialogueEnded -= OnQueenSpecialDialogueEnded;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        Gizmos.color = Color.red;
        Vector3 promptPos = transform.position + new Vector3(0, promptHeight, 0);
        Gizmos.DrawWireSphere(promptPos, 0.1f);
        Gizmos.DrawLine(transform.position, promptPos);
    }
}