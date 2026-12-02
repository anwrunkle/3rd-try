using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleMenuManager : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "scene1";

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
