using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;

    [SerializeField] private Text scoreText;
    [SerializeField] private Text deathText;

    private int coinCount;
    private int deathCount;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        }
        else {
            Destroy(gameObject);
            return;
        }

        UpdateScoreUI();
        UpdateDeathUI();
    }

    public void AddCoin() {
        coinCount++;
        UpdateScoreUI();
    }

    public void AddDeath() {
        deathCount++;
        UpdateDeathUI();
    }

    private void UpdateScoreUI() {
        if (scoreText != null) {
            scoreText.text = "Coins: " + coinCount;
        }
    }

    private void UpdateDeathUI() {
        if (deathText != null) {
            deathText.text = "Deaths: " + deathCount;
        }
    }

    public int GetCoins() {
        return coinCount;
    }

    public int GetDeaths() {
        return deathCount;
    }

    public void ResetStats() {
        coinCount = 0;
        deathCount = 0;

        UpdateScoreUI();
        UpdateDeathUI();
    }

}
