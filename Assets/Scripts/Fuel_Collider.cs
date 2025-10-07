using UnityEngine;
using UnityEngine.UIElements;

public class Fuel_Collider : MonoBehaviour
{
    public GameObject body;
    public GameObject fuelEffect;
    public GameObject self;
    private Round_Manager round_manager;
    public Vector3 initial_position;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initial_position = transform.position;
        round_manager = body.GetComponent<Round_Manager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Instantiate(fuelEffect, transform.position, transform.rotation);
        this.gameObject.SetActive(false);
        round_manager.ResetGas();
    }
}
