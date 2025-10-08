using UnityEngine;
using UnityEngine.UIElements;
using System;

public class Shop_Manager : MonoBehaviour
{
    public GameObject shop_obj;
    public UIDocument shop_ui;
    public GameObject body;
    private float cashEarned = 0;

    // initialize constants
    private int fuelUpgradeLevel = 0;
    private float fuelUpgradeCost = 5f;
    private float fuelUpgradeCostMult = 1.53f;
    private float fuelUpgradeEffectMult = 1.15f;
    public float fuelUpgradePublicMult = 1f;

    private int engineUpgradeLevel = 0;
    private float engineUpgradeCost = 8f;
    private float engineUpgradeCostMult = 1.45f;
    private float engineUpgradeEffectMult = 1.15f;
    public float engineUpgradePublicMult = 1f;

    // initialize ui elements
    private Button fuel_upgrade_button;
    private Button engine_upgrade_button;
    private Button head_out;
    private Label fuel_upgrade_level;
    private Label fuel_upgrade_cost;
    private Label engine_upgrade_level;
    private Label engine_upgrade_cost;
    private Label total_cash;
    private Label warning_label;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // initialize shop elements
        fuel_upgrade_button = shop_ui.rootVisualElement.Q<Button>("fuel_upgrade_button");
        fuel_upgrade_level = shop_ui.rootVisualElement.Q<Label>("fuel_upgrade_level");
        fuel_upgrade_cost = shop_ui.rootVisualElement.Q<Label>("fuel_upgrade_cost");
        engine_upgrade_button = shop_ui.rootVisualElement.Q<Button>("engine_upgrade_button");
        engine_upgrade_level = shop_ui.rootVisualElement.Q<Label>("engine_upgrade_level");
        engine_upgrade_cost = shop_ui.rootVisualElement.Q<Label>("engine_upgrade_cost");
        total_cash = shop_ui.rootVisualElement.Q<Label>("total_cash");
        head_out = shop_ui.rootVisualElement.Q<Button>("play_again_button");
        warning_label = shop_ui.rootVisualElement.Q<Label>("warning");

        fuel_upgrade_button.clicked += UpgradeFuel;
        engine_upgrade_button.clicked += UpgradeEngine;
        head_out.clicked += CloseShop;

        fuel_upgrade_cost.text = "Cost: " + fuelUpgradeCost;
        engine_upgrade_cost.text = "Cost: " + engineUpgradeCost;

        shop_ui.rootVisualElement.style.display = DisplayStyle.None;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenShop()
    {
        shop_ui.rootVisualElement.style.display = DisplayStyle.Flex;
    }

    public void CloseShop()
    {
        shop_ui.rootVisualElement.style.display = DisplayStyle.None;
        body.GetComponent<Round_Manager>().GoToGame();
    }
    public void AccumulateCash(int earned_cash)
    {
        cashEarned += earned_cash;
        total_cash.text = "Cash: " + cashEarned;
    }

    public void UpgradeFuel()
    {
        if (cashEarned > fuelUpgradeCost)
        {
            cashEarned -= fuelUpgradeCost;
            total_cash.text = "Cash: " + cashEarned;
            fuelUpgradeLevel++;
            fuelUpgradeCost *= fuelUpgradeCostMult;
            fuelUpgradeCost = (float)Math.Round(fuelUpgradeCost, 2);
            fuelUpgradePublicMult *= fuelUpgradeEffectMult;
            fuel_upgrade_level.text = "Level: " + fuelUpgradeLevel;
            fuel_upgrade_cost.text = "Cost: " + fuelUpgradeCost;
        }
    }

    public void UpgradeEngine()
    {
        if (cashEarned > engineUpgradeCost)
        {
            cashEarned -= engineUpgradeCost;
            total_cash.text = "Cash: " + cashEarned;
            engineUpgradeLevel++;
            engineUpgradeCost *= engineUpgradeCostMult;
            engineUpgradeCost = (float)Math.Round(engineUpgradeCost, 2);
            engineUpgradePublicMult *= engineUpgradeEffectMult;
            engine_upgrade_level.text = "Level: " + engineUpgradeLevel;
            engine_upgrade_cost.text = "Cost: " + engineUpgradeCost;
        }
        else
        {
            Warning();
        }
    }

    public void Warning()
    {
        warning_label.text = "You can't afford that!";
        Invoke("EndWarning", 2f);
    }
    public void EndWarning()
    {
        warning_label.text = "";
    }
}
