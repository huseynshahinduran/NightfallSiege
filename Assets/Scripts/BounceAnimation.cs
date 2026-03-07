using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This script adds a bouncing and rotating animation to a GameObject.
public class BounceAnimation : MonoBehaviour
{
    [SerializeField] private float bounceSpeed = 8f; // Speed of the bounce movement.
    [SerializeField] private float bounceAmplitude = 0.05f; // Height of the bounce movement.
    [SerializeField] private float rotationSpeed = 90f; // Speed of rotation around the Y-axis.

    private float startingHeight; // Initial height of the object.
    private float timeOffset; // Randomized offset to desynchronize animations.

    // Called when the script instance is initialized.
    private void Start()
    {
        // Record the initial Y-scale of the object to use as the starting height.
        startingHeight = transform.localScale.y;

        // Generate a random offset for the bounce animation to create variation.
        timeOffset = Random.value * Mathf.PI * 2;
    }

    // Called once per frame to update the object's position and rotation.
    void Update()
    {
        // Calculate the new height using a sine wave for smooth bouncing.
        float finalHeight = startingHeight + Mathf.Sin(Time.time * bounceSpeed + timeOffset) * bounceAmplitude;

        // Update the object's local position with the calculated height.
        var position = transform.localPosition;
        position.y = finalHeight;
        transform.localPosition = position;

        // Update the object's rotation to create a spinning effect.
        Vector3 rotation = transform.localRotation.eulerAngles;
        rotation.y += rotationSpeed * Time.deltaTime; // Increment Y rotation based on rotation speed.
        transform.localRotation = Quaternion.Euler(rotation.x, rotation.y, rotation.z);
    }
}