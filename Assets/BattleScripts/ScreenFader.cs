using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Добавлено для отслеживания сцен

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Создаем Canvas
        Canvas canvas = gameObject.GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        // Создаем черную картинку
        Image img = gameObject.GetComponent<Image>();
        if (img == null) img = gameObject.AddComponent<Image>();
        img.color = Color.black;

        // Растягиваем на весь экран
        RectTransform rect = GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // Добавляем прозрачность
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        canvasGroup.alpha = 0f; // Изначально прозрачный
        canvasGroup.blocksRaycasts = false;
    }

    private void OnEnable()
    {
        // Подписываемся на событие загрузки сцен
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Отписываемся, чтобы не было ошибок
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Этот метод срабатывает КАЖДЫЙ РАЗ, когда загружается новая сцена
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // При загрузке новой сцены мы принудительно делаем экран черным 
        // и сразу же запускаем плавное осветление (FadeIn)
        canvasGroup.alpha = 1f; 
        StartCoroutine(FadeIn(0.5f));
    }

    public IEnumerator FadeOut(float time)
    {
        canvasGroup.blocksRaycasts = true;
        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / time);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    public IEnumerator FadeIn(float time)
    {
        canvasGroup.alpha = 1f;
        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / time);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }
}