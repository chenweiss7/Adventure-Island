using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneTransitionController : MonoBehaviour
{
    public static SceneTransitionController Instance { get; private set; }

    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TransitionTo(string sceneName)
    {
        if (isTransitioning) return;

        _ = TransitionToAsync(sceneName);
    }

    public async Task TransitionToAsync(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene '{sceneName}' is not available in Build Settings.");
            return;
        }

        isTransitioning = true;
        try
        {
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName);
            while (!loadOperation.isDone)
                await Task.Yield();
        }
        finally
        {
            isTransitioning = false;
        }
    }
}
