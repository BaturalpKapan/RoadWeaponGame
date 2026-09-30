using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthHUD : MonoBehaviour
{
    [SerializeField] private VehicleHealth playerHealth;
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthText;
    [SerializeField, Min(0f)] private float transitionDuration = 0.3f;

    private Coroutine fillAnimation;

    private void OnEnable()
    {
        playerHealth.OnHealthChanged += UpdateHealthBar;
        SetInitialFill();
    }

    private void Start()
    {
        // VehicleHealth.Awake tamamlandıktan sonra başlangıç değerini eşitle.
        SetInitialFill();
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateHealthBar;
        StopFillAnimation();
    }

    private void SetInitialFill()
    {
        StopFillAnimation();

        healthFill.fillAmount = GetRatio(
            playerHealth.CurrentHealth,
            playerHealth.MaxHealth
        );

        UpdateHealthText(
            playerHealth.CurrentHealth,
            playerHealth.MaxHealth
        );
    }

    private void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        UpdateHealthText(currentHealth, maxHealth);
        StopFillAnimation();

        float targetFill = GetRatio(currentHealth, maxHealth);

        if (transitionDuration <= 0f)
        {
            healthFill.fillAmount = targetFill;
            return;
        }

        fillAnimation = StartCoroutine(AnimateFill(targetFill));
    }

    private IEnumerator AnimateFill(float targetFill)
    {
        float startFill = healthFill.fillAmount;
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / transitionDuration
            );

            healthFill.fillAmount = Mathf.Lerp(
                startFill,
                targetFill,
                Mathf.SmoothStep(0f, 1f, progress)
            );

            yield return null;
        }

        healthFill.fillAmount = targetFill;
        fillAnimation = null;
    }

    private void StopFillAnimation()
    {
        if (fillAnimation == null)
            return;

        StopCoroutine(fillAnimation);
        fillAnimation = null;
    }

    private void UpdateHealthText(float currentHealth, float maxHealth)
    {
        healthText.text =
            $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
    }

    private float GetRatio(float currentHealth, float maxHealth)
    {
        return maxHealth > 0f
            ? Mathf.Clamp01(currentHealth / maxHealth)
            : 0f;
    }
}