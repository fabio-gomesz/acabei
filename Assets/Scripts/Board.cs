using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[DefaultExecutionOrder(-1)]
public class Board : MonoBehaviour
{
    private Row[] rows;
    private int rowIndex;
    private int columnIndex;

    private string word; 

    private readonly string[] allowedSolutions = new string[] {
        "galinha",
        "farinha"
    };

    private const int WORD_LENGTH = 7;

    private static readonly KeyCode[] SUPPORTED_KEYS = new KeyCode[] {
        KeyCode.A, KeyCode.B, KeyCode.C, KeyCode.D, KeyCode.E, KeyCode.F,
        KeyCode.G, KeyCode.H, KeyCode.I, KeyCode.J, KeyCode.K, KeyCode.L,
        KeyCode.M, KeyCode.N, KeyCode.O, KeyCode.P, KeyCode.Q, KeyCode.R,
        KeyCode.S, KeyCode.T, KeyCode.U, KeyCode.V, KeyCode.W, KeyCode.X,
        KeyCode.Y, KeyCode.Z,
    };

    [Header("Tiles")]
    public Tile.State emptyState;
    public Tile.State occupiedState;
    public Tile.State correctState;
    public Tile.State wrongSpotState;
    public Tile.State incorrectState;

    [Header("UI")]
    public GameObject tryAgainButton;
    public GameObject invalidWordText;
    public GameObject allQuestsCompleteText;

    private void Awake()
    {
        rows = GetComponentsInChildren<Row>();
    }

    private void Start()
    {
        NewGame();
    }

    public void NewGame()
    {
        ClearBoard();
        invalidWordText.SetActive(false);
        
        if (allQuestsCompleteText != null)
            allQuestsCompleteText.SetActive(false);

        // Verificar se ainda há missões disponíveis
        List<string> availableWords = GetAvailableWords();
        
        if (availableWords.Count == 0)
        {
            Debug.Log("Todas as missões já foram completadas!");
            
            // Mostrar mensagem de todas as missões completadas
            if (allQuestsCompleteText != null)
                allQuestsCompleteText.SetActive(true);
            
            enabled = false;
            
            if (tryAgainButton != null)
                tryAgainButton.SetActive(false);
                
            return;
        }

        // Escolher palavra aleatória entre as disponíveis
        int randomIndex = Random.Range(0, availableWords.Count);
        word = availableWords[randomIndex];
        word = word.ToLower().Trim();

        Debug.Log($"Palavra selecionada: {word}");
        Debug.Log($"Missão disponível: {(word == "galinha" ? "Fazendeiro" : "Padeiro")}");

        enabled = true;
        
        if (tryAgainButton != null)
            tryAgainButton.SetActive(false);
    }

    private List<string> GetAvailableWords()
    {
        List<string> available = new List<string>();

        // Se não há QuestManager, todas as palavras estão disponíveis
        if (QuestManager.Instance == null)
        {
            Debug.LogWarning("QuestManager não encontrado! Todas as palavras estão disponíveis.");
            available.AddRange(allowedSolutions);
            return available;
        }

        // Verificar cada palavra/missão
        // "galinha" = missão do Fazendeiro
        // "farinha" = missão do Padeiro
        
        bool bakerCompleted = QuestManager.Instance.HasCompletedBakerQuest();
        bool farmerCompleted = QuestManager.Instance.HasCompletedFarmerQuest();

        Debug.Log($"Status missões: Padeiro={bakerCompleted}, Fazendeiro={farmerCompleted}");

        // Adicionar somente as missões NÃO completadas
        if (!farmerCompleted) // "galinha" = Fazendeiro
        {
            available.Add("galinha");
        }
        
        if (!bakerCompleted) // "farinha" = Padeiro
        {
            available.Add("farinha");
        }

        Debug.Log($"Palavras disponíveis: {available.Count} ({string.Join(", ", available)})");

        return available;
    }

    public void TryAgain()
    {
        ClearBoard();
        invalidWordText.SetActive(false);
        
        // Verificar se ainda há missões disponíveis
        List<string> availableWords = GetAvailableWords();
        
        if (availableWords.Count == 0)
        {
            Debug.Log("Todas as missões já foram completadas!");
            
            if (allQuestsCompleteText != null)
                allQuestsCompleteText.SetActive(true);
            
            enabled = false;
            
            if (tryAgainButton != null)
                tryAgainButton.SetActive(false);
        }
        else
        {
            // Reutilizar a mesma palavra (não mudar para outra missão)
            Debug.Log($"Tentando novamente a mesma palavra: {word}");
            enabled = true;
            
            if (tryAgainButton != null)
                tryAgainButton.SetActive(false);
        }
    }

    private void Update()
    {
        if (!enabled) return;

        Row currentRow = rows[rowIndex];

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            columnIndex = Mathf.Max(columnIndex - 1, 0);
            currentRow.tiles[columnIndex].SetLetter('\0');
            currentRow.tiles[columnIndex].SetState(emptyState);
            invalidWordText.SetActive(false);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (columnIndex == WORD_LENGTH)
                SubmitRow(currentRow);

            return;
        }

        if (columnIndex < WORD_LENGTH)
        {
            for (int i = 0; i < SUPPORTED_KEYS.Length; i++)
            {
                if (Input.GetKeyDown(SUPPORTED_KEYS[i]))
                {
                    char letter = char.ToLower((char)SUPPORTED_KEYS[i]);
                    currentRow.tiles[columnIndex].SetLetter(letter);
                    currentRow.tiles[columnIndex].SetState(occupiedState);

                    columnIndex++;
                    return;
                }
            }
        }
    }

    private void SubmitRow(Row row)
    {
        string guess = row.word.ToLower().Trim();

        if (guess.Length != WORD_LENGTH)
        {
            invalidWordText.SetActive(true);
            return;
        }

        invalidWordText.SetActive(false);

        char[] remaining = word.ToCharArray();

        for (int i = 0; i < WORD_LENGTH; i++)
        {
            Tile tile = row.tiles[i];

            if (tile.letter == word[i])
            {
                tile.SetState(correctState);
                remaining[i] = '*';
            }
        }

        for (int i = 0; i < WORD_LENGTH; i++)
        {
            Tile tile = row.tiles[i];

            if (tile.state == correctState)
                continue;

            bool found = false;

            for (int j = 0; j < WORD_LENGTH; j++)
            {
                if (remaining[j] == tile.letter)
                {
                    found = true;
                    remaining[j] = '*';
                    break;
                }
            }

            tile.SetState(found ? wrongSpotState : incorrectState);
        }

        if (guess == word)
        {
            enabled = false;

            // Verificar qual missão foi selecionada
            if (word == "galinha")
            {
                Debug.Log("Palavra 'galinha' acertada! Indo para missão do Fazendeiro...");
                
                // Verificar se a missão já foi completada (precaução)
                if (QuestManager.Instance != null && QuestManager.Instance.HasCompletedFarmerQuest())
                {
                    Debug.LogError("ERRO: Tentando iniciar missão do Fazendeiro que já foi completada!");
                    NewGame(); // Voltar ao jogo
                    return;
                }
                
                // Carregar cena da missão do Fazendeiro
                SceneManager.LoadScene(1);
            }
            else if (word == "farinha")
            {
                Debug.Log("Palavra 'farinha' acertada! Indo para missão do Padeiro...");
                
                // Verificar se a missão já foi completada (precaução)
                if (QuestManager.Instance != null && QuestManager.Instance.HasCompletedBakerQuest())
                {
                    Debug.LogError("ERRO: Tentando iniciar missão do Padeiro que já foi completada!");
                    NewGame(); // Voltar ao jogo
                    return;
                }
                
                // Carregar cena da missão do Padeiro
                SceneManager.LoadScene(0);
            }

            return;
        }

        rowIndex++;
        columnIndex = 0;

        if (rowIndex >= rows.Length)
        {
            enabled = false;
            Debug.Log("Tentativas esgotadas!");
            
            if (tryAgainButton != null)
                tryAgainButton.SetActive(true);
        }
    }

    private void ClearBoard()
    {
        foreach (Row row in rows)
        {
            foreach (Tile tile in row.tiles)
            {
                tile.SetLetter('\0');
                tile.SetState(emptyState);
            }
        }

        rowIndex = 0;
        columnIndex = 0;
    }

    private void OnEnable()
    {
        if (tryAgainButton != null)
            tryAgainButton.SetActive(false);
            
        if (allQuestsCompleteText != null)
        {
            List<string> availableWords = GetAvailableWords();
            allQuestsCompleteText.SetActive(availableWords.Count == 0);
        }
    }

    private void OnDisable()
    {
        // Só mostrar o botão "Tentar Novamente" se o jogo terminou por tentativas esgotadas
        // e ainda há missões disponíveis
        if (tryAgainButton != null)
        {
            List<string> availableWords = GetAvailableWords();
            bool canTryAgain = (availableWords.Count > 0) && (rowIndex >= rows.Length);
            tryAgainButton.SetActive(canTryAgain);
        }
    }
}