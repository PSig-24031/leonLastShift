using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public Slider healthBar;
    public TextMeshProUGUI killCountText;

    [Header("Boss Health Bar")]
    public GameObject bossHealthBarGroup;   
    public Slider bossHealthBar;
    public TextMeshProUGUI bossLabel;

    [Header("Alert Banner")]
    public TextMeshProUGUI alertText;       

    [Header("Screens")]
    public GameObject gameOverScreen;
    public GameObject victoryScreen;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
    public void UpdateHealthBar(float current, float max)
    {
        if (healthBar) healthBar.value = current / max;
    }

    public void UpdateKillCount(int kills)
    {
        if (killCountText) killCountText.text = $"Kills: {kills}";
    }

    public void ShowBossHealthBar(bool show)
    {
        if (bossHealthBarGroup) bossHealthBarGroup.SetActive(show);
    }

    public void UpdateBossHealthBar(float current, float max)
    {
        if (bossHealthBar) bossHealthBar.value = current / max;
    }

    public void ShowAlert(string message)
    {
        StopCoroutine(nameof(HideAlertAfterDelay));
        StartCoroutine(HideAlertAfterDelay(message));
    }

    IEnumerator HideAlertAfterDelay(string message)
    {
        if (alertText)
        {
            alertText.gameObject.SetActive(true);
            alertText.text = message;
            yield return new WaitForSeconds(3f);
            alertText.gameObject.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        if (gameOverScreen) gameOverScreen.SetActive(true);
    }

    public void ShowVictory()
    {
        if (victoryScreen) victoryScreen.SetActive(true);
    }
}