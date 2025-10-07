using UnityEngine;

public class Fuel_Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void ResetGasTanks()
    {
        foreach (Transform childTransform in transform)
        {
            GameObject child = childTransform.gameObject;
            child.SetActive(true);
        }
    }
}

