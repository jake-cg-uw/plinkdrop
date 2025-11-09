using System.Collections;
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Spawn")]
    public GameObject ballPrefab;
    public Transform spawnPoint; // center spawn point
    public float spawnRangeX = 2f;
    public float spawnInterval = 1.0f;

    [Header("Economy")]
    public float startingBaseValue = 1.0f;
    public int startingUpgradeCost = 50;
    public float upgradeMultiplier = 1.2f; // ×1.2 per purchase
    public float upgradeCostScale = 1.2f; // cost *= 1.2 per level

    // runtime state
    public float baseValue;
    public int upgradeLevel;
    public int nextUpgradeCost;
    public float totalPoints; // points available

    private Coroutine spawnRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadState();
    }

    private void Start()
    {
        baseValue = PlayerPrefs.GetFloat("baseValue", startingBaseValue);
        upgradeLevel = PlayerPrefs.GetInt("upgradeLevel", 0);
        nextUpgradeCost = PlayerPrefs.GetInt("nextUpgradeCost", startingUpgradeCost);
        totalPoints = PlayerPrefs.GetFloat("totalPoints", 0f);

        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnBall();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnBall()
    {
        if (ballPrefab == null || spawnPoint == null) return;

        Vector3 pos = spawnPoint.position;
        pos.x += UnityEngine.Random.Range(-spawnRangeX, spawnRangeX);
        Instantiate(ballPrefab, pos, Quaternion.identity);
    }

    public void AddPoints(float points)
    {
        // keep points as float for precision, but display rounded as needed
        totalPoints += points;
        SaveState();
        UIController.Instance?.UpdateScoreText(totalPoints);
    }

    public bool CanAffordUpgrade()
    {
        return totalPoints >= nextUpgradeCost;
    }

    public bool PurchaseUpgrade()
    {
        if (!CanAffordUpgrade()) return false;
        totalPoints -= nextUpgradeCost;
        baseValue *= upgradeMultiplier;
        upgradeLevel += 1;

        // scale cost and round to int
        nextUpgradeCost = Mathf.RoundToInt(nextUpgradeCost * upgradeCostScale);

        SaveState();
        UIController.Instance?.OnUpgradePurchased(baseValue, upgradeLevel, nextUpgradeCost);
        UIController.Instance?.UpdateScoreText(totalPoints);
        return true;
    }

    private void SaveState()
    {
        PlayerPrefs.SetFloat("baseValue", baseValue);
        PlayerPrefs.SetInt("upgradeLevel", upgradeLevel);
        PlayerPrefs.SetInt("nextUpgradeCost", nextUpgradeCost);
        PlayerPrefs.SetFloat("totalPoints", totalPoints);
        PlayerPrefs.Save();
    }

    private void LoadState()
    {
        // initialize defaults only if keys not present
        if (!PlayerPrefs.HasKey("baseValue")) PlayerPrefs.SetFloat("baseValue", startingBaseValue);
        if (!PlayerPrefs.HasKey("upgradeLevel")) PlayerPrefs.SetInt("upgradeLevel", 0);
        if (!PlayerPrefs.HasKey("nextUpgradeCost")) PlayerPrefs.SetInt("nextUpgradeCost", startingUpgradeCost);
        // totalPoints default 0
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        SaveState();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) SaveState();
    }
}