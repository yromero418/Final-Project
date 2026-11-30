using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotCannon : MonoBehaviour {
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    private void Start() {
        InvokeRepeating(nameof(Shoot), 1f, 2f);
    }

    private void Shoot() {
        Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
    }
}