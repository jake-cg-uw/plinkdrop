using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIController : MonoBehaviour
{
    public static UIController Instance { get; private set; }

    [Header("UI refs")]
    public Text scoreText;
    public Button upgradeButton;
    public Text upgradeButtonText;
    public RectTransform popupParent;
    public GameObject scorePopupPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        UpdateScoreText(GameManager.Instance.totalPoints);
        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
            RefreshUpgradeButton();
        }
    }

    public void UpdateScoreText(float points)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Points: {Mathf.RoundToInt(points)}";
        }
        RefreshUpgradeButton();
    }

    public void RefreshUpgradeButton()
    {
        if (upgradeButtonText == null || GameManager.Instance == null) return;
        upgradeButtonText.text = $"Upgrade x1.2\nCost: {GameManager.Instance.nextUpgradeCost}";
        upgradeButton.interactable = GameManager.Instance.CanAffordUpgrade();
    }

    private void OnUpgradeButtonClicked()
    {
        bool bought = GameManager.Instance.PurchaseUpgrade();
        if (bought)
        {
            StartCoroutine(FlashButtonSuccess());
            RefreshUpgradeButton();
        }
    }

    public void OnUpgradePurchased(float newBaseValue, int newLevel, int nextCost)
    {
        // optional visual feedback for upgrade
        RefreshUpgradeButton();
    }

    private IEnumerator FlashButtonSuccess()
    {
        Color original = upgradeButton.image.color;
        upgradeButton.image.color = Color.green;
        yield return new WaitForSeconds(0.2f);
        upgradeButton.image.color = original;
    }

    public void SpawnScorePopup(Vector3 worldPos, float amount)
    {
        if (scorePopupPrefab == null || popupParent == null) return;

        GameObject go = Instantiate(scorePopupPrefab, popupParent);
        Text t = go.GetComponentInChildren<Text>();
        if (t != null) t.text = $"+{Mathf.RoundToInt(amount)}";

        // convert world to screen pos
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        go.transform.position = screenPos;

        Destroy(go, 1.25f);
    }
}