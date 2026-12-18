
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TitleScreenController : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 2f;

    private bool isTransitioning = false;

    void Awake()
{
    fadeGroup.alpha = 1f;
}

void Start()
{
    StartCoroutine(StartFadeIn());
}

IEnumerator StartFadeIn()
{
    // Give the background video time to initialize
    yield return new WaitForSecondsRealtime(1f);

    yield return StartCoroutine(FadeIn());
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
            StartCoroutine(LoadMainMenu());
        }
    }

    IEnumerator LoadMainMenu()
    {
        isTransitioning = true;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
