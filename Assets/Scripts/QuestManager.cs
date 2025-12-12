using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public bool QuestActive { get; private set; }
    public int TargetAssets { get; private set; }
    public int FoundAssets { get; private set; }
    
    [Header("Quest Settings")]
    public string currentQuestName = "";
    public string questDescription = "";
    public string npcToTalkTo = "Padeiro";
    public float teleportDelay = 2f;

    [Header("Scene Settings")]
    public int questCompleteSceneIndex = 2; // Cena do Wordle
    public int menuSceneIndex = 3; // NOVO: Cena do Menu principal
    
    [Header("UI Settings")]
    public bool showUI = true;
    public Vector2 uiPosition = new Vector2(20, -20);
    public Vector2 uiSize = new Vector2(300, 120);
    public Color panelColor = new Color(0.1f, 0.1f, 0.1f, 0.8f);
    public Color textColor = Color.white;
    public int fontSize = 14;
    
    public event Action OnQuestStarted;
    public event Action OnQuestUpdated;
    public event Action OnQuestCompleted;
    public event Action<string> OnQuestReadyForFinalTalk;
    public event Action OnAllQuestsCompleted; // NOVO: Evento quando todas as missões forem completadas

    private GameObject _questCanvas;
    private GameObject _questPanel;
    private TMP_Text _questTitleText;
    private TMP_Text _questDescriptionText;
    private TMP_Text _questProgressText;

    private bool _readyForFinalTalk = false;
    private bool _finalTalkCompleted = false;
    private string _currentNPC = "";

    private bool _bakerQuestCompleted = false;
    private bool _farmerQuestCompleted = false;

    // NOVO: Propriedade pública para verificar se ambas as missões foram completadas
    public bool AllQuestsCompleted
    {
        get { return _bakerQuestCompleted && _farmerQuestCompleted; }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateQuestUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HideQuestUI();
    }

    private void CreateQuestUI()
    {
        if (!showUI) return;

        _questCanvas = new GameObject("QuestCanvas");
        _questCanvas.transform.SetParent(transform);
        
        Canvas canvas = _questCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        
        CanvasScaler scaler = _questCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        
        _questCanvas.AddComponent<GraphicRaycaster>();

        _questPanel = new GameObject("QuestPanel");
        _questPanel.transform.SetParent(_questCanvas.transform);
        
        Image panelImage = _questPanel.AddComponent<Image>();
        panelImage.color = panelColor;
        
        RectTransform panelRect = _questPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 1);
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = uiPosition;
        panelRect.sizeDelta = uiSize;

        GameObject titleObj = CreateTextObject("QuestTitle", _questPanel.transform, 
            new Vector2(10, -10), new Vector2(uiSize.x - 20, 30));
        _questTitleText = titleObj.GetComponent<TMP_Text>();
        _questTitleText.text = "Sem Missão Ativa";
        _questTitleText.fontSize = fontSize + 2;
        _questTitleText.fontStyle = FontStyles.Bold;
        _questTitleText.color = textColor;
        _questTitleText.alignment = TextAlignmentOptions.TopLeft;

        GameObject descObj = CreateTextObject("QuestDescription", _questPanel.transform,
            new Vector2(10, -45), new Vector2(uiSize.x - 20, 40));
        _questDescriptionText = descObj.GetComponent<TMP_Text>();
        _questDescriptionText.text = "Nenhuma missão ativa no momento.";
        _questDescriptionText.fontSize = fontSize;
        _questDescriptionText.color = textColor;
        _questDescriptionText.alignment = TextAlignmentOptions.TopLeft;

        GameObject progressObj = CreateTextObject("QuestProgress", _questPanel.transform,
            new Vector2(10, -90), new Vector2(uiSize.x - 20, 25));
        _questProgressText = progressObj.GetComponent<TMP_Text>();
        _questProgressText.text = "";
        _questProgressText.fontSize = fontSize;
        _questProgressText.color = Color.yellow;
        _questProgressText.fontStyle = FontStyles.Bold;
        _questProgressText.alignment = TextAlignmentOptions.TopLeft;

        DontDestroyOnLoad(_questCanvas);
    }

    private GameObject CreateTextObject(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent);
        
        TMP_Text text = textObj.AddComponent<TextMeshProUGUI>();
        
        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        
        return textObj;
    }

    private void UpdateQuestUI()
    {
        if (!showUI || _questTitleText == null) return;

        if (QuestActive)
        {
            _questTitleText.text = currentQuestName;
            _questDescriptionText.text = questDescription;
            _questProgressText.text = $"Progresso: {FoundAssets}/{TargetAssets}";
            
            float progress = (float)FoundAssets / TargetAssets;
            _questProgressText.color = Color.Lerp(Color.red, Color.green, progress);
        }
        else
        {
            _questTitleText.text = "Sem Missão Ativa";
            _questDescriptionText.text = "Nenhuma missão ativa no momento.";
            _questProgressText.text = "";
        }
    }

    private void ShowQuestUI(bool show)
    {
        if (_questPanel != null)
            _questPanel.SetActive(show);
    }

    private void HideQuestUI()
    {
        if (_questPanel != null)
            _questPanel.SetActive(false);
    }

    public void StartBakerQuest()
    {
        _bakerQuestCompleted = false;
        StartQuest(
            questName: "Missão do Padeiro",
            description: "Encontre 5 ossos para o padeiro.",
            targetCount: 5,
            npcName: "Padeiro"
        );
    }

    public void StartFarmerQuest()
    {
        _farmerQuestCompleted = false;
        StartQuest(
            questName: "Missão do Fazendeiro", 
            description: "Encontre 5 galinhas perdidas do fazendeiro.",
            targetCount: 5,
            npcName: "Fazendeiro"
        );
    }

    public void StartQuest(string questName, string description, int targetCount, string npcName)
    {
        if (targetCount <= 0)
        {
            Debug.LogError("Contagem de itens inválida!");
            return;
        }

        currentQuestName = questName;
        questDescription = description;
        TargetAssets = targetCount;
        FoundAssets = 0;
        QuestActive = true;
        _readyForFinalTalk = false;
        _finalTalkCompleted = false;
        _currentNPC = npcName;

        Debug.Log($"Missão iniciada: {questName}");
        
        UpdateQuestUI();
        ShowQuestUI(true);
        
        OnQuestStarted?.Invoke();
        OnQuestUpdated?.Invoke();
    }

    public void AssetFound()
    {
        if (!QuestActive)
            return;

        FoundAssets++;
        
        Debug.Log($"Item encontrado: {FoundAssets}/{TargetAssets}");
        
        UpdateQuestUI();
        
        OnQuestUpdated?.Invoke();

        if (FoundAssets >= TargetAssets && !_readyForFinalTalk)
        {
            ReadyForFinalTalk();
        }
    }

    private void ReadyForFinalTalk()
    {
        QuestActive = false;
        _readyForFinalTalk = true;
        
        Debug.Log($"Missão completa! Fale com {_currentNPC} para continuar.");
        
        if (_questPanel != null && _questPanel.activeSelf)
        {
            _questTitleText.text = $"Missão Completa: {currentQuestName}";
            _questDescriptionText.text = $"Fale com {_currentNPC} para continuar";
            _questProgressText.text = "Missão Completa!";
            _questProgressText.color = Color.green;
        }
        
        OnQuestReadyForFinalTalk?.Invoke(_currentNPC);
    }

    public void NPCInteracted(string npcName)
    {
        if (IsReadyForFinalTalk() && npcName == _currentNPC && !_finalTalkCompleted)
        {
            CompleteFinalTalk();
        }
    }

    public void CompleteFinalTalk()
    {
        if (!_readyForFinalTalk || _finalTalkCompleted)
            return;

        _finalTalkCompleted = true;
        
        if (_currentNPC == "Padeiro")
        {
            _bakerQuestCompleted = true;
            Debug.Log($"✅ Missão do Padeiro COMPLETA! Status: Padeiro={_bakerQuestCompleted}, Fazendeiro={_farmerQuestCompleted}");
        }
        else if (_currentNPC == "Fazendeiro")
        {
            _farmerQuestCompleted = true;
            Debug.Log($"✅ Missão do Fazendeiro COMPLETA! Status: Padeiro={_bakerQuestCompleted}, Fazendeiro={_farmerQuestCompleted}");
        }
        
        // NOVO: Verificar se ambas as missões foram completadas
        bool allCompleted = _bakerQuestCompleted && _farmerQuestCompleted;
        
        if (allCompleted)
        {
            Debug.Log("🎉🎉🎉 TODAS AS MISSÕES FORAM COMPLETADAS! 🎉🎉🎉");
            OnAllQuestsCompleted?.Invoke();
        }
        
        Debug.Log($"Missão do {_currentNPC} completada!");
        
        if (_questPanel != null && _questPanel.activeSelf)
        {
            _questTitleText.text = $"{currentQuestName}";
            _questDescriptionText.text = $"Teleportando em {teleportDelay}s...";
            _questProgressText.text = "Aguarde...";
            _questProgressText.color = Color.yellow;
        }
        
        OnQuestCompleted?.Invoke();
        
        Invoke(nameof(HideQuestUI), teleportDelay - 0.5f);
        
        Invoke(nameof(TeleportToNextScene), teleportDelay);
    }

    private void TeleportToNextScene()
    {
        if (SceneManager.sceneCountInBuildSettings > questCompleteSceneIndex)
        {
            Debug.Log($"Teleportando para Wordle (cena {questCompleteSceneIndex})");
            SceneManager.LoadScene(questCompleteSceneIndex);
            
            ResetQuest();
        }
        else
        {
            Debug.LogError($"Cena com índice {questCompleteSceneIndex} não existe no Build Settings!");
        }
    }

    // NOVO: Método para voltar ao menu principal
    public void ReturnToMenu()
    {
        Debug.Log($"🏠 Voltando para o Menu Principal (cena {menuSceneIndex})");
        
        if (SceneManager.sceneCountInBuildSettings > menuSceneIndex)
        {
            // Resetar tudo antes de voltar ao menu
            ResetAllQuests();
            
            // Carregar cena do menu
            SceneManager.LoadScene(menuSceneIndex);
        }
        else
        {
            Debug.LogError($"Cena do Menu (índice {menuSceneIndex}) não existe no Build Settings!");
            
            // Tentar carregar a cena 0 como fallback
            if (SceneManager.sceneCountInBuildSettings > 0)
            {
                SceneManager.LoadScene(0);
            }
        }
    }

    // NOVO: Resetar todas as missões (para quando voltar ao menu)
    public void ResetAllQuests()
    {
        Debug.Log("🔄 Resetando TODAS as missões...");
        
        QuestActive = false;
        FoundAssets = 0;
        TargetAssets = 0;
        _readyForFinalTalk = false;
        _finalTalkCompleted = false;
        _currentNPC = "";
        currentQuestName = "";
        questDescription = "";
        
        _bakerQuestCompleted = false;
        _farmerQuestCompleted = false;
        
        UpdateQuestUI();
        Debug.Log("✅ Todas as missões foram resetadas!");
    }

    public void ResetQuest()
    {
        QuestActive = false;
        FoundAssets = 0;
        TargetAssets = 0;
        _readyForFinalTalk = false;
        _finalTalkCompleted = false;
        _currentNPC = "";
        currentQuestName = "";
        questDescription = "";
        
        UpdateQuestUI();
        Debug.Log("Missão resetada");
    }

    public bool IsReadyForFinalTalk()
    {
        return _readyForFinalTalk && !_finalTalkCompleted;
    }

    public bool HasCompletedQuest()
    {
        return _finalTalkCompleted;
    }

    public bool HasCompletedBakerQuest()
    {
        return _bakerQuestCompleted;
    }

    public bool HasCompletedFarmerQuest()
    {
        return _farmerQuestCompleted;
    }

    public bool HasCompletedAnyQuest()
    {
        return _bakerQuestCompleted || _farmerQuestCompleted;
    }

    // NOVO: Método para a Rainha verificar se pode mostrar o diálogo final
    public bool CanShowFinalQueenDialogue()
    {
        return _bakerQuestCompleted && _farmerQuestCompleted;
    }

    public string GetQuestStatusForQueen()
    {
        if (_bakerQuestCompleted && _farmerQuestCompleted)
            return "ambas";
        else if (_bakerQuestCompleted)
            return "padeiro";
        else if (_farmerQuestCompleted)
            return "fazendeiro";
        else
            return "nenhuma";
    }

    public void SetUIPosition(Vector2 newPosition)
    {
        uiPosition = newPosition;
        if (_questPanel != null)
        {
            RectTransform rect = _questPanel.GetComponent<RectTransform>();
            rect.anchoredPosition = uiPosition;
        }
    }

    public void PrintQuestStatus()
    {
        Debug.Log($"=== STATUS DAS MISSÕES ===");
        Debug.Log($"Missão Atual: {currentQuestName}");
        Debug.Log($"Ativa: {QuestActive}");
        Debug.Log($"Itens: {FoundAssets}/{TargetAssets}");
        Debug.Log($"Padeiro completada: {_bakerQuestCompleted}");
        Debug.Log($"Fazendeiro completada: {_farmerQuestCompleted}");
        Debug.Log($"Todas completadas: {AllQuestsCompleted}");
        Debug.Log($"Pronto para falar com NPC: {_readyForFinalTalk}");
        Debug.Log($"NPC atual: {_currentNPC}");
        Debug.Log($"Cena Wordle (Build Index): {questCompleteSceneIndex}");
        Debug.Log($"Cena Menu (Build Index): {menuSceneIndex}");
    }
}