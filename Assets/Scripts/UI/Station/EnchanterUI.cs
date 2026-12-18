using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnchanterUI : StationUI
{
    [Header("UI Elements")]
    [SerializeField] private GameObject enchantPanel;
    [SerializeField] private InventorySlotUI equipmentSlot;
    [SerializeField] private InventorySlotUI oreSlot;
    [SerializeField] private InventorySlotUI gemSlot;
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private Button button;
    [SerializeField] private Button diamondButton;
    [SerializeField] private Button switchButton;

    [Header("References")]
    [SerializeField] private ItemData[] gems;
    private int index = 0;

    private BaseStorage Storage => BaseStorage.Current;
    private RunState RunState => GameSession.Instance.runState;

    private EnchantData enchant;
    private EnchantSlot selectedSlot;

    public bool enchantActive;

    private void UpdateDisplay(ItemData gem)
    {
        enchantActive = RunState.equippedEnchants.ContainsKey(selectedSlot) && !button.interactable;

        enchantPanel.SetActive(true);

        enchant = EnchantDatabase.GetEnchant(selectedSlot, gem);

        oreSlot.SetRequired(enchant.requiredMagicOre, enchant.magicOreAmount);
        gemSlot.SetRequired(gem, 1);

        infoText.text = enchant.description;
        button.interactable = CanEnchant();
        diamondButton.interactable = CanUseDiamond();
    }

    private bool IsAlreadyFresh()
    {
        return RunState.equippedEnchants.TryGetValue(selectedSlot, out var active) &&
               active.data == enchant &&
               active.runsRemaining == enchant.runsPerEnchant;
    }

    private bool CanEnchant()
    {
        if (Storage.GetQuantity(enchant.requiredMagicOre) < enchant.magicOreAmount)
            return false;

        if (Storage.GetQuantity(enchant.requiredGem) < 1)
            return false;

        if (IsAlreadyFresh())
            return false;

        return true;
    }

    private bool CanUseDiamond()
    {
        if (button.interactable)
            return false;

        if (Storage.GetQuantity("diamond") < 1)
            return false;

        if (IsAlreadyFresh())
            return false;

        return true;
    }

    public void NormalEnchant()
    {
        Storage.RemoveItem(enchant.requiredGem, 1);
        Enchant();
    }

    public void UseDiamond()
    {
        Storage.RemoveItem("diamond", 1);
        Enchant();
    }

    private void Enchant()
    {
        Storage.RemoveItem(enchant.requiredMagicOre, enchant.magicOreAmount); // Since requires magic ore either way
        RunState.equippedEnchants[selectedSlot] = new ActiveEnchant
        {
            data = enchant,
            runsRemaining = enchant.runsPerEnchant
        };
        UpdateDisplay(enchant.requiredGem);
    }

    public void SwitchGems()
    {
        index = (index + 1) % gems.Length;
        UpdateDisplay(gems[index]);
    }

    public void OnPickaxeTabSelected()
    {
        selectedSlot = EnchantSlot.Pickaxe;
        equipmentSlot.Set(RunState.pickaxe, 0, SlotDisplayMode.Equipment);
        UpdateDisplay(gems[index]);
    }

    public void OnArmourTabSelected()
    {
        selectedSlot = EnchantSlot.Armour;
        equipmentSlot.Set(RunState.armour, 0, SlotDisplayMode.Equipment);
        UpdateDisplay(gems[index]);
    }

    public void OnSwordTabSelected()
    {
        selectedSlot = EnchantSlot.Sword;
        equipmentSlot.Set(RunState.sword, 0, SlotDisplayMode.Equipment);
        UpdateDisplay(gems[index]);
    }

    public override void CloseMenu()
    {
        base.CloseMenu();
        enchantPanel.SetActive(false);
    }

    public void BackToSelection()
    {
        menuPanel.SetActive(true);
        enchantPanel.SetActive(false);
    }
}
