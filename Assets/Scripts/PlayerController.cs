using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private float fallThreshold = -10f;
    [SerializeField] private Vector3 respawnPoint = new Vector3(-8f, 2f, 0f);

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 8f;

    private Rigidbody rb;
    private bool isGrounded;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    private void Update() {
        CheckGround();

        float moveInput = Input.GetAxisRaw("Horizontal");

        Vector3 velocity = rb.velocity;
        velocity.x = moveInput * moveSpeed;
        rb.velocity = velocity;

        if (Input.GetButtonDown("Jump") && isGrounded) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        if (transform.position.y < fallThreshold) {
            Respawn();
        }
    }

    private void CheckGround() {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
    }

    private void OnDrawGizmosSelected() {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }

    public void Respawn() {
        Debug.Log("Player Respawned");

        rb.velocity = Vector3.zero;
        transform.position = respawnPoint;
    }
}
