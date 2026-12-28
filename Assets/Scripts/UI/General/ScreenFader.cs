using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    [SerializeField] private float fadeDuration = 0.5f;

    private CanvasGroup group; // Attach a CanvasGroup component to the black panel
    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        group = GetComponent<CanvasGroup>();
    }

    // For fades that don't change scene
    public IEnumerator FadeRoutine(System.Action onBlack)
    {
        yield return Fade(1f);
        onBlack?.Invoke();
        yield return null;
        yield return Fade(0f);
    }

    public void TransitionToScene(string sceneName)
    {
        if (!isTransitioning)
            StartCoroutine(SceneRoutine(sceneName));
    }

    private IEnumerator SceneRoutine(string sceneName)
    {
        isTransitioning = true;
        group.blocksRaycasts = true;

        yield return Fade(1f);
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return null;   // let the new scene settle
        yield return Fade(0f);

        group.blocksRaycasts = false;
        isTransitioning = false;
    }

    private IEnumerator Fade(float target)
    {
        while (!Mathf.Approximately(group.alpha, target))
        {
            yield return null;
            float step = Mathf.Min(Time.unscaledDeltaTime, 1f / 30f) / fadeDuration;
            group.alpha = Mathf.MoveTowards(group.alpha, target, step);
        }
        group.alpha = target;
    }
}