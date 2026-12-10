using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour {
    [SerializeField] private float speed = 5f;

    private void Start() {
        Destroy(gameObject, 5f);
    }

    private void Update() {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null) {
                player.Die();
            }

            Destroy(gameObject);
        }
    }
}
