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
        Instance = this;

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
        scoreText.text = "Coins: " + coinCount;
    }

    private void UpdateDeathUI() {
        deathText.text = "Deaths: " + deathCount;
    }
}
