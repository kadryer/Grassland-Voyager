using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System;

public class Round_Manager : MonoBehaviour
{
    

    //restart ui
    public GameObject restart_obj;
    public UIDocument restart_ui;
    private Button restartButton;
    private Button menuButton;
    private Label cash_label;
    private Label distance_label_restart;

    //round ui
    public GameObject round_obj;
    public UIDocument round_ui;
    private Label distance_label_round;
    private ProgressBar gas_ui;


    //shop ui
    public GameObject shop_manager_obj;
    public UIDocument shop_ui;
    private Shop_Manager shop_manager;
    private Car_Movement car_movement;
    
    //constants
    private float gas_rate = 2f;
    private float momentary_distance = 0f;
    private float gas = 100f;
    private int earned_cash = 0;
    private double distance_traveled = 0;
    private double max_distance = 0;
    private bool round_ended = false;

    // reset position stuff
    public GameObject body;
    public GameObject back_wheel;
    public GameObject front_wheel;

    // fuel collider
    public GameObject fuel_manager_obj;
    private Fuel_Manager fuel_manager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initializing Restart UI
        restartButton = restart_ui.rootVisualElement.Q<Button>("restart");
        menuButton = restart_ui.rootVisualElement.Q<Button>("menu");
        restartButton.clicked += GoToGame;
        menuButton.clicked += GoToStore;
        distance_label_restart = restart_ui.rootVisualElement.Q<Label>("distance");
        cash_label = restart_ui.rootVisualElement.Q<Label>("cash");
        restart_ui.rootVisualElement.style.display = DisplayStyle.None;

        // Initializing Round UI
        round_ui.rootVisualElement.style.display = DisplayStyle.Flex;
        gas_ui = round_ui.rootVisualElement.Q<ProgressBar>("gas");
        distance_label_round = round_ui.rootVisualElement.Q<Label>("distance");

        // Retrieving Foreign Components
        car_movement = body.GetComponent<Car_Movement>();
        shop_manager = shop_manager_obj.GetComponent<Shop_Manager>();
        fuel_manager = fuel_manager_obj.GetComponent<Fuel_Manager>();
    }


    // Update is called once per frame
    void Update()
    {
        if (!round_ended)
        {
            momentary_distance = Vector3.Distance(transform.position, body.GetComponent<Reset_Position>().initial_position);
            if (momentary_distance > max_distance)
            {
                max_distance = momentary_distance;
                distance_label_round.text = "Total Distance Traveled: " + (int)Math.Round(max_distance);
            }

            else if(gas > 0f)
            {
                gas -=  Time.fixedDeltaTime * (gas_rate / shop_manager.fuelUpgradePublicMult);
                gas_ui.value = gas;
            }
            else
            {
                FinishRound();
            }
        }
    }

    public void GoToGame()
    {
        //reset constants
        momentary_distance = 0f;
        max_distance = 0f;
        earned_cash = 0;
        distance_traveled = 0;

        //reset ui
        restart_ui.rootVisualElement.style.display = DisplayStyle.None;
        shop_ui.rootVisualElement.style.display = DisplayStyle.None;
        round_ui.rootVisualElement.style.display = DisplayStyle.Flex;
        distance_label_round.text = "Total Distance Traveled: 0";

        //reset player and short pause
        body.GetComponent<Rigidbody2D>().gravityScale = 0;
        back_wheel.GetComponent<Rigidbody2D>().gravityScale = 0;
        front_wheel.GetComponent<Rigidbody2D>().gravityScale = 0;
        car_movement.StopPlayer();
        ResetGas();
        fuel_manager.ResetGasTanks();
        Invoke("StartCar", 2f);
    }

    public void GoToStore()
    {
        shop_manager.OpenShop();
        round_ui.rootVisualElement.style.display = DisplayStyle.None;
        restart_ui.rootVisualElement.style.display = DisplayStyle.None;
    }

    public void ResetGas()
    {
        gas = 100f;
        gas_ui.value = 100;
    }
    public void StartCar()
    {
        body.GetComponent<Rigidbody2D>().gravityScale = 1;
        back_wheel.GetComponent<Rigidbody2D>().gravityScale = 1;
        front_wheel.GetComponent<Rigidbody2D>().gravityScale = 1;
        car_movement.enabled = true;
        round_ended = false;
    }


    public void FinishRound()
    {
        car_movement.enabled = false;
        if (body.GetComponent<Rigidbody2D>().linearVelocity.magnitude <= 0.1 && !round_ended)
        {
            round_ended = true;
            restart_ui.rootVisualElement.style.display = DisplayStyle.Flex;
            round_ui.rootVisualElement.style.display = DisplayStyle.None;

            distance_traveled = (int)max_distance;
            earned_cash = (int)Math.Pow(distance_traveled, 1.1) / 3;
            earned_cash += (int)(50 * car_movement.flipCount);

            distance_label_restart.text = "Distance Traveled: " + distance_traveled;
            cash_label.text = "Cash Earned: " + earned_cash;

            shop_manager.AccumulateCash(earned_cash);
        }
    }
}