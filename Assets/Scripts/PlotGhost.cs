using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotGhost : MonoBehaviour {
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 2f;

    private void Update() {
        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }
}