using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {
    public void PlayGame() {
        if (GameManager.Instance != null) {
            GameManager.Instance.ResetStats();
        }
        SceneManager.LoadScene("Level1");
    }

    public void PlayAgain() {
        if (GameManager.Instance != null) {
            GameManager.Instance.ResetStats();
        }
        SceneManager.LoadScene("Level1");
    }

    public void QuitGame() {
        Application.Quit();
    }
}
