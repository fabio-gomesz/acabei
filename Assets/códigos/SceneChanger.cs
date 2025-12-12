using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string sceneToLoad;
    public Vector2 newPlayerPosition;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ChangeScene();
        }
    }
    
    private void ChangeScene()
    {
        Debug.Log($"SceneChanger: Carregando cena '{sceneToLoad}'");
        
        // Mover o jogador para a nova posição (se necessário)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && newPlayerPosition != Vector2.zero)
        {
            player.transform.position = newPlayerPosition;
        }
        
        // Carregar a cena diretamente, SEM fade
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("SceneChanger: Nenhuma cena definida para carregar!");
        }
    }
    
    // Método público para mudar cena via código (opcional)
    public void ChangeToScene(string sceneName)
    {
        sceneToLoad = sceneName;
        ChangeScene();
    }
}