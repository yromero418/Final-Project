using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Respawn")]
    [SerializeField] private float fallThreshold = -10f;
    [SerializeField] private Vector3 respawnPoint = new Vector3(-8f, 2f, 0f);

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 8f;

    [Header("Jump Assist")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.15f;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private Rigidbody rb;
    private bool isGrounded;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    private void Update() {
        CheckGround();

        HandleMovement();
        HandleJump();
        CheckFallDeath();
    }

    private void HandleMovement() {
        float moveInput = Input.GetAxisRaw("Horizontal");

        Vector3 velocity = rb.velocity;
        velocity.x = moveInput * moveSpeed;
        rb.velocity = velocity;
    }

    private void HandleJump() {
        // Coyote Time
        if (isGrounded) {
            coyoteTimeCounter = coyoteTime;
        }
        else {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Jump Buffer
        if (Input.GetButtonDown("Jump")) {
            jumpBufferCounter = jumpBufferTime;
        }
        else {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Jump
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }
    }

    private void CheckFallDeath() {
        if (transform.position.y < fallThreshold) {
            Die();
        }
    }

    private void CheckGround() {
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundLayer);
    }

    public void Die() {
        Debug.Log("Player Died");

        GameManager.Instance.AddDeath();
        Respawn();
    }

    public void Respawn() {
        Debug.Log("Player Respawned");

        rb.velocity = Vector3.zero;
        transform.position = respawnPoint;
    }

    private void OnDrawGizmosSelected() {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundDistance);
    }
}
