using System.Collections;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class HiddenAsset : MonoBehaviour
{
    [Header("Asset Settings")]
    public string assetName;
    public bool revealOnQuestStart = true;
    
    [Header("Interaction Settings")]
    public float interactionRange = 1.5f;
    public KeyCode interactKey = KeyCode.Mouse0; // Botão esquerdo do mouse
    
    [Header("Visual Indicator")]
    public bool showIndicator = true;
    public GameObject indicatorPrefab; // Prefab opcional do indicador
    public string indicatorText = "Pressione Mouse";
    public Color indicatorColor = Color.white;
    public float indicatorHeight = 0.5f;
    public float floatSpeed = 2f;
    public float floatHeight = 0.1f;
    
    // Componentes internos
    private bool _collected = false;
    private bool _playerInRange = false;
    private Renderer[] _renderers;
    private Collider2D[] _colliders;
    private Transform _player;
    private bool _subscribedToQuest = false;
    
    // Indicador visual
    private GameObject _indicatorObject;
    private TextMeshPro _indicatorText;
    private CanvasGroup _indicatorCanvas;
    private Vector3 _indicatorStartPos;

    private void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>(true);
        _colliders = GetComponents<Collider2D>();
    }

    private void Start()
    {
        // Encontrar jogador
        FindPlayer();
        
        // Criar indicador visual
        if (showIndicator)
            CreateIndicator();
        
        // Configurar visibilidade baseado na quest
        if (revealOnQuestStart)
        {
            if (QuestManager.Instance != null)
            {
                SubscribeToQuest();
                if (QuestManager.Instance.QuestActive)
                    ShowAsset();
                else
                    HideAsset();
            }
            else
            {
                HideAsset();
                StartCoroutine(WaitForQuestManager());
            }
        }
        else
        {
            ShowAsset();
        }
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            _player = playerObj.transform;
        else
            Debug.LogWarning("Nenhum objeto com tag 'Player' encontrado na cena.");
    }

    private void CreateIndicator()
    {
        // Se tiver prefab, usar ele
        if (indicatorPrefab != null)
        {
            _indicatorObject = Instantiate(indicatorPrefab, transform);
            _indicatorObject.transform.localPosition = new Vector3(0, indicatorHeight, 0);
            
            // Buscar componentes no prefab
            _indicatorText = _indicatorObject.GetComponentInChildren<TextMeshPro>();
            _indicatorCanvas = _indicatorObject.GetComponent<CanvasGroup>();
            
            if (_indicatorText != null)
                _indicatorText.text = indicatorText;
        }
        else
        {
            // Criar indicador automático
            _indicatorObject = new GameObject("CollectIndicator");
            _indicatorObject.transform.SetParent(transform);
            _indicatorObject.transform.localPosition = new Vector3(0, indicatorHeight, 0);
            _indicatorStartPos = _indicatorObject.transform.localPosition;
            
            // Adicionar TextMeshPro
            _indicatorText = _indicatorObject.AddComponent<TextMeshPro>();
            _indicatorText.text = indicatorText;
            _indicatorText.fontSize = 2;
            _indicatorText.alignment = TextAlignmentOptions.Center;
            _indicatorText.color = indicatorColor;
            _indicatorText.fontStyle = FontStyles.Bold;
            
            // Adicionar outline para melhor visibilidade
            _indicatorText.outlineWidth = 0.15f;
            _indicatorText.outlineColor = Color.black;
            
            // Configurar ordenação
            _indicatorText.sortingOrder = 1000;
        }
        
        // Começar invisível
        if (_indicatorCanvas != null)
            _indicatorCanvas.alpha = 0;
        else if (_indicatorText != null)
            _indicatorText.alpha = 0;
        
        _indicatorObject.SetActive(false);
    }

    private void Update()
    {
        // Verificar distância do jogador
        CheckPlayerDistance();
        
        // Atualizar indicador
        UpdateIndicator();
        
        // Verificar coleta
        if (_playerInRange && !_collected && CanBeCollected() && Input.GetKeyDown(interactKey))
        {
            Collect();
        }
    }

    private void CheckPlayerDistance()
    {
        if (_player == null) 
        {
            _playerInRange = false;
            return;
        }
        
        float distance = Vector2.Distance(transform.position, _player.position);
        _playerInRange = distance <= interactionRange;
    }

    private void UpdateIndicator()
    {
        if (!showIndicator || _indicatorObject == null) return;
        
        // Mostrar/esconder indicador
        if (_playerInRange && !_collected && CanBeCollected())
        {
            if (!_indicatorObject.activeSelf)
                ShowIndicator();
            
            // Animar flutuação
            float newY = _indicatorStartPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            _indicatorObject.transform.localPosition = new Vector3(
                _indicatorStartPos.x,
                newY,
                _indicatorStartPos.z
            );
        }
        else
        {
            if (_indicatorObject.activeSelf)
                HideIndicator();
        }
    }

    private void ShowIndicator()
    {
        if (_indicatorObject != null)
        {
            _indicatorObject.SetActive(true);
            StartCoroutine(FadeIndicator(0, 1, 0.3f));
        }
    }

    private void HideIndicator()
    {
        if (_indicatorObject != null)
        {
            StartCoroutine(FadeIndicator(1, 0, 0.3f));
        }
    }

    private IEnumerator FadeIndicator(float fromAlpha, float toAlpha, float duration)
    {
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(fromAlpha, toAlpha, elapsed / duration);
            
            if (_indicatorCanvas != null)
                _indicatorCanvas.alpha = alpha;
            else if (_indicatorText != null)
                _indicatorText.alpha = alpha;
            
            yield return null;
        }
        
        if (toAlpha == 0 && _indicatorObject != null)
            _indicatorObject.SetActive(false);
    }

    private IEnumerator WaitForQuestManager()
    {
        float timeout = 5f;
        float elapsed = 0f;
        while (QuestManager.Instance == null && elapsed < timeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (QuestManager.Instance != null)
        {
            SubscribeToQuest();
            if (QuestManager.Instance.QuestActive)
                ShowAsset();
            else
                HideAsset();
        }
    }

    private void SubscribeToQuest()
    {
        if (_subscribedToQuest || QuestManager.Instance == null) return;
        QuestManager.Instance.OnQuestStarted += OnQuestStarted;
        QuestManager.Instance.OnQuestCompleted += OnQuestCompleted;
        _subscribedToQuest = true;
    }

    private void UnsubscribeFromQuest()
    {
        if (!_subscribedToQuest || QuestManager.Instance == null) return;
        QuestManager.Instance.OnQuestStarted -= OnQuestStarted;
        QuestManager.Instance.OnQuestCompleted -= OnQuestCompleted;
        _subscribedToQuest = false;
    }

    private void OnDestroy()
    {
        UnsubscribeFromQuest();
    }

    private void OnQuestStarted()
    {
        ShowAsset();
    }

    private void OnQuestCompleted()
    {
        UnsubscribeFromQuest();
    }

    private void ShowAsset()
    {
        foreach (var r in _renderers)
            if (r != null) r.enabled = true;

        foreach (var c in _colliders)
            if (c != null) c.enabled = true;
    }

    private void HideAsset()
    {
        foreach (var r in _renderers)
            if (r != null) r.enabled = false;

        foreach (var c in _colliders)
            if (c != null) c.enabled = false;
    }

    private bool CanBeCollected()
    {
        if (_collected) return false;
        if (!revealOnQuestStart) return true;
        return QuestManager.Instance != null && QuestManager.Instance.QuestActive;
    }

    public void Collect()
    {
        if (_collected) return;
        if (!CanBeCollected()) return;
        
        _collected = true;
        
        // Feedback no console
        Debug.Log($"Coletou: {assetName}");
        
        // Notificar QuestManager
        if (QuestManager.Instance != null)
            QuestManager.Instance.AssetFound();
        
        // Esconder indicador
        HideIndicator();
        
        // Efeito visual antes de desaparecer (opcional)
        StartCoroutine(CollectAnimation());
    }

    private IEnumerator CollectAnimation()
    {
        // Pequeno efeito de escala antes de desaparecer
        float duration = 0.3f;
        float elapsed = 0;
        Vector3 originalScale = transform.localScale;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Escala aumenta um pouco e depois some
            float scale = Mathf.Lerp(1f, 1.2f, t * 2f);
            if (t > 0.5f)
                scale = Mathf.Lerp(1.2f, 0f, (t - 0.5f) * 2f);
                
            transform.localScale = originalScale * scale;
            yield return null;
        }
        
        gameObject.SetActive(false);
        transform.localScale = originalScale; // Restaurar escala
    }

    // Método para forçar coleta por outro script
    public void ForceCollect()
    {
        if (!_collected)
            Collect();
    }

    // Para debug no Editor
    private void OnDrawGizmosSelected()
    {
        // Área de interação
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        // Posição do indicador
        Gizmos.color = Color.cyan;
        Vector3 indicatorPos = transform.position + Vector3.up * indicatorHeight;
        Gizmos.DrawWireSphere(indicatorPos, 0.1f);
        Gizmos.DrawLine(transform.position, indicatorPos);
        
        // Mostrar quando jogador está na área
        if (_playerInRange)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 0.2f);
        }
    }
}