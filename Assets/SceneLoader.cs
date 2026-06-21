using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string targetScene = "New Scene";

    public void LoadTargetScene()
    {
        if (string.IsNullOrWhiteSpace(targetScene))
        {
            Debug.LogWarning("Target scene name is empty.");
            return;
        }

        SceneManager.LoadScene(targetScene);
    }
}
