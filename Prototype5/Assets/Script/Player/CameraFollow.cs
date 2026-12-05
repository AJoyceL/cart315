using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Offset controls the camera's position relative to the player.
    [SerializeField] private Vector3 offset;

    // Controls how smoothly the camera follows the player.
    [SerializeField] private float damping;

    // Reference to the object the camera should follow.
    public Transform target;

    // Stores the camera's current movement velocity for SmoothDamp.
    private Vector3 vel = Vector3.zero;

    private void FixedUpdate()
    {
        // Calculate the camera's target position using the player's position and the offset.
        Vector3 targetPos = target.position + offset;

        // Keep the camera at its original Z position.
        targetPos.z = transform.position.z;

        // Smoothly move the camera towards the target position.
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref vel, damping);
    }
}