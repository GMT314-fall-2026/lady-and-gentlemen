
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SplashScreenController : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 2f;

    private VideoPlayer videoPlayer;
    private bool hasFinished = false;

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        fadeGroup.alpha = 0f;

        videoPlayer.loopPointReached += OnVideoFinished;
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

        if (pressed)
        {
            FadeToTitleScreen();
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        FadeToTitleScreen();
    }

    void FadeToTitleScreen()
    {
        if (hasFinished) return;

        hasFinished = true;
        StartCoroutine(LoadTitleScreen());
    }

    IEnumerator LoadTitleScreen()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = 1f;
        SceneManager.LoadScene("TitleScreen");
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}
