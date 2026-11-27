using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GoalFlag : MonoBehaviour {
    [SerializeField] private GameObject levelCompleteText;
    [SerializeField] private string nextSceneName;
    [SerializeField] private float delayBeforeLoading = 3f;

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            levelCompleteText.SetActive(true);
            PlayerController controller = other.GetComponent<PlayerController>();
            if (controller != null) {
                controller.enabled = false;
            }
            StartCoroutine(LoadNextLevel());
        }
    }

    private IEnumerator LoadNextLevel() {
        yield return new WaitForSeconds(delayBeforeLoading);
        if (!string.IsNullOrEmpty(nextSceneName)) {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}