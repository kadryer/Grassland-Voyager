using UnityEngine;
using UnityEngine.InputSystem;

using UnityEngine.UIElements;
using System;
using UnityEngine.SceneManagement;

public class Car_Movement : MonoBehaviour
{
    public float thrustForce = 40f;
    public float rotateSpeed = 80f;
    private float previousRotation = 0f;
    private float totalRotation = 0f;
    public int flipCount = 0;
    Rigidbody2D rb;
    public GameObject shop_manager;
    private Shop_Manager sm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sm = shop_manager.GetComponent<Shop_Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        CalculateFlips();
        RotatePlayer();
        AcceleratePlayer();
    }
    public void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);

        if (totalRotation > 340 || totalRotation < -340)
        {
            flipCount += 1;
            totalRotation = 0;
        }
        previousRotation = currentRotation;
    }
    public void AcceleratePlayer()
    {
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(transform.right * thrustForce * sm.engineUpgradePublicMult * Time.fixedDeltaTime);
        }

        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(transform.right * -thrustForce * sm.engineUpgradePublicMult * Time.fixedDeltaTime);
        }
    }
    public void RotatePlayer()
    {
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddTorque(rotateSpeed * 1.2f * Time.fixedDeltaTime);
        }

        if (Input.GetKey(KeyCode.D))
        {
            rb.AddTorque(-rotateSpeed * Time.fixedDeltaTime);
        }
    }
    public void StopPlayer()
    {
        for (int i = 0; i < transform.parent.childCount; i++)
        {
            Transform child = transform.parent.GetChild(i);
            Rigidbody2D rb2d = child.GetComponent<Rigidbody2D>();
            rb2d.linearVelocity = Vector3.zero;
            child.GetComponent<Reset_Position>().ResetPosition();
            rb2d.angularVelocity = 0;
        }
    }
}
