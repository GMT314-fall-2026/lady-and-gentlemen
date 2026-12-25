
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameIntroController : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private string firstLevelScene;

    private VideoPlayer videoPlayer;
    private bool isTransitioning = false;

    void Awake()
    {
        fadeGroup.alpha = 1f;
    }

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.loopPointReached += OnVideoFinished;

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeGroup.alpha = 1f - Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = 0f;
    }

    void Update()
    {
        bool pressed = false;

        #if ENABLE_INPUT_SYSTEM
        pressed = Keyboard.current != null &&
                  Keyboard.current.anyKey.wasPressedThisFrame;
        #endif

        #if ENABLE_LEGACY_INPUT_MANAGER
        pressed |= Input.anyKeyDown;
        #endif

        if (pressed && !isTransitioning)
        {
            StartCoroutine(LoadFirstLevel());
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        if (!isTransitioning)
            StartCoroutine(LoadFirstLevel());
    }

    IEnumerator LoadFirstLevel()
    {
        isTransitioning = true;

        yield return FadeOut();

        SceneManager.LoadScene(firstLevelScene);
    }

    IEnumerator FadeOut()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = 1f;
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}
