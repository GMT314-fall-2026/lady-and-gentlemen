
using UnityEngine;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Menu Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    private bool isTransitioning = false;

    void Awake()
    {
        fadeGroup.alpha = 1f;
    }

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        yield return Fade(1f, 0f);
    }

    IEnumerator Fade(float start, float end)
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(start, end, timer / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = end;
    }

    public void ShowMain()
    {
        StartCoroutine(SwitchPanel(mainPanel));
    }

    public void ShowHowToPlay()
    {
        StartCoroutine(SwitchPanel(howToPlayPanel));
    }

    public void ShowSettings()
    {
        StartCoroutine(SwitchPanel(settingsPanel));
    }

    public void ShowCredits()
    {
        StartCoroutine(SwitchPanel(creditsPanel));
    }

    IEnumerator SwitchPanel(GameObject targetPanel)
    {
        if (isTransitioning) yield break;

        isTransitioning = true;
        yield return Fade(0f, 1f);

        mainPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);

        targetPanel.SetActive(true);

        yield return Fade(1f, 0f);
        isTransitioning = false;
    }

    public void PlayGame()
    {
        if (!isTransitioning)
            StartCoroutine(LoadGameIntro());
    }

    IEnumerator LoadGameIntro()
    {
        isTransitioning = true;
        yield return Fade(0f, 1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameIntro");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}
