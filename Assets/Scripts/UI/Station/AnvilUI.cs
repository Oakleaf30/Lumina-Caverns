using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnvilUI : TabPanelUI
{
    BaseStorage storage => BaseStorage.Current;
    private int DurabilityPerBar => GameSession.Instance.runState.durabilityPerBar;
    
    private int durabilityRepaired;
    private int cost;

    [Header("UI References")]
    [SerializeField] InventorySlotUI display;
    [SerializeField] private TextMeshProUGUI preview;
    [SerializeField] InventorySlotUI costSlot;
    [SerializeField] Button normal;
    [SerializeField] Button emergency;

    [Header("References")]
    [SerializeField] private ItemData bar;
    [SerializeField] private GameEvent onDurabilityChanged;

    private RunState RunState => GameSession.Instance.runState;

    public override void UpdateDisplay()
    {
        display.Set(RunState.pickaxe, RunState.tierIndex, SlotDisplayMode.Equipment);


        durabilityRepaired = CalculateCost();
        preview.text = $"{RunState.pickaxeDurability}/{RunState.tier.maxDurability} > {RunState.pickaxeDurability + durabilityRepaired}/{RunState.tier.maxDurability}";

        UpdateButtons();
    }

    private int CalculateCost()
    {
        int neededDurability = RunState.tier.maxDurability - RunState.pickaxeDurability;
        cost = Mathf.CeilToInt((float)neededDurability / DurabilityPerBar);

        costSlot.Set(bar, Mathf.Min(storage.GetQuantity(bar), cost));

        if (storage.GetQuantity(bar) < cost)
        {
            return storage.GetQuantity(bar) * DurabilityPerBar;
        } else
        {
            return neededDurability;
        }
    }

    private void UpdateButtons()
    {
        normal.interactable = storage.GetQuantity(bar) > 0 && RunState.pickaxeDurability != RunState.tier.maxDurability;
        emergency.interactable = storage.GetQuantity(bar) == 0 && RunState.pickaxeDurability < 10;
    }

    public void NormalRepair()
    {
        RunState.pickaxeDurability += durabilityRepaired;
        storage.RemoveItem(bar, Mathf.Min(storage.GetQuantity(bar), cost));
        UpdateDisplay();
        onDurabilityChanged.Raise();
    }

    public void EmergencyRepair()
    {
        RunState.pickaxeDurability = 10;
        UpdateDisplay();
        onDurabilityChanged.Raise();
    }
}