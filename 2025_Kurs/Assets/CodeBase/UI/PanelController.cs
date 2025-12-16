using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PanelController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float displayTime = 3f;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI coinText;

    private int currentCoins;
    private Coroutine hideCoroutine;

    void Start()
    {
        // Инициализация прозрачности
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;

        // Подписка на события сбора предметов
        Coin.OnCoinCollected += OnItemCollected;
        // Добавьте другие события для разных предметов
        // Item.OnItemCollected += OnItemCollected;
    }

    void OnDestroy()
    {
        // Отписка от событий
        Coin.OnCoinCollected -= OnItemCollected;
        // Item.OnItemCollected -= OnItemCollected;
    }

    private void OnItemCollected(int value)
    {
        // Обновляем количество монет
        currentCoins += value;
        coinText.text = "Монетки " + currentCoins.ToString();

        // Показываем панель
        ShowPanel();
    }

    private void ShowPanel()
    {
        // Останавливаем предыдущую корутину скрытия
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        // Устанавливаем полную непрозрачность
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Запускаем корутину скрытия
        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        // Ждем указанное время
        yield return new WaitForSeconds(displayTime);

        // Плавно скрываем панель
        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

}
