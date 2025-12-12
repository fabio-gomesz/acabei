using UnityEngine;
using UnityEngine.SceneManagement;
public class MenoControle : MonoBehaviour
{
    public void OnStartClick()
    {
        SceneManager.LoadScene("rainha");
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

}
