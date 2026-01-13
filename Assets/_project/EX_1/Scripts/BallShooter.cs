using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallShooter : MonoBehaviour
{
    [Header("Ball Settings")]
    [SerializeField] private GameObject _ballPrefab;
    [SerializeField] private float _shootVelocity = 7;
    [SerializeField] private float _ballLifeTime = 2.5f;
    [SerializeField] private float _sphereRadius = 0.5f;
    [SerializeField] private float _maxDistance = 20f;
    [SerializeField] private LayerMask _noHitLayer;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Raggio dalla camera al punto mouse
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Debug.DrawRay(ray.origin, ray.direction * _maxDistance, Color.red, 1f); // Mirino temporaneo

            // Eseguo un controllo per il muro da evitare
            if (Physics.SphereCast(ray, _sphereRadius, out RaycastHit hit, _maxDistance, _noHitLayer))
            {
                Debug.Log("Are u 'trynna hit that damn wall dude?");
                return;
            }
            ShootBall(ray);
        }
    }

    private void ShootBall(Ray ray)
    {
        GameObject ball = Instantiate(_ballPrefab, ray.origin, Quaternion.identity); // Istanzio

        Rigidbody _rb = ball.GetComponent<Rigidbody>(); // Rigidbody, direzione e velocita'
        _rb.velocity = ray.direction * _shootVelocity;

        Destroy(ball, _ballLifeTime); // Distruggo la ball dopo tot tempo
    }
}
