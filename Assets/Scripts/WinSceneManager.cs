using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinSceneManager : MonoBehaviour {
    [SerializeField] private Text statsText;

    private void Start() {
        statsText.text = "Coins Collected: " + GameManager.Instance.GetCoins() + "\nDeaths: " + GameManager.Instance.GetDeaths();
    }
}
