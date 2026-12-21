using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUI : TabPanelUI
{
    private BaseStorage Storage => BaseStorage.Current;

    [Header("UI References")]
    [SerializeField] private InventorySlotUI ingredientSlot;
    [SerializeField] private InventorySlotUI ingredientSlot2;
    [SerializeField] private InventorySlotUI itemSlot;

    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private TabManager tabManager;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI infoText;

    [Header("Event References")]
    [SerializeField] private GameEvent onPotionCountChanged;
    [SerializeField] private GameEvent onBombCountChanged;

    private RecipeData currentRecipe;
    private int itemCraftLimit;

    public override void UpdateDisplay() {} // SetResources() is the replacement in this UI

    private void SetResources(RecipeData recipe)
    {
        craftingPanel.SetActive(true);

        ingredientSlot.Set(recipe.ingredients[0].item, Storage.GetQuantity(recipe.ingredients[0].item));

        bool hasSecondIngredient = recipe.ingredients.Length > 1;
        ingredientSlot2.gameObject.SetActive(hasSecondIngredient);

        if (hasSecondIngredient)
            ingredientSlot2.Set(recipe.ingredients[1].item, Storage.GetQuantity(recipe.ingredients[1].item));

        itemSlot.Set(recipe.resultItem, Storage.GetQuantity(recipe.resultItem));

        currentRecipe = recipe;
        SetItemLimit();
        UpdateText();

        button.interactable = CanCraft();
    }

    private void SetItemLimit()
    {
        switch (currentItem)
        {
            case SelectedItem.Potion:
                itemCraftLimit = 5;
                break;
            case SelectedItem.Bomb:
                itemCraftLimit = 3;
                break;
            case SelectedItem.Amulet:
                itemCraftLimit = 1;
                break;
        }
    }

    private void UpdateText()
    {
        switch (currentItem)
        {
            case SelectedItem.Potion:
                infoText.text = "Restores 30% max health over 10 seconds\n" +
                                "Max carry capacity of 5\n" +
                                "Press 1 to drink";
                break;
            case SelectedItem.Bomb:
                infoText.text = "Destroys nodes in a small radius\n" +
                                "Max carry capacity of 3\n" +
                                "Press 2 to use";
                break;
            case SelectedItem.Amulet:
                infoText.text = "Prevents you from losing items when you die\n" +
                                "Breaks upon use\n";
                break;
        }
    }

    private bool CanCraft()
    {
        if (Storage.GetQuantity(currentRecipe.resultItem) >= itemCraftLimit)
            return false;

        foreach (var ingredient in currentRecipe.ingredients)
        {
            if (Storage.GetQuantity(ingredient.item) < ingredient.requiredAmount)
                return false;
        }
        return true;
    }

    public void Craft()
    {
        Storage.RemoveItem(currentRecipe.ingredients[0].item, currentRecipe.ingredients[0].requiredAmount);
        if (currentRecipe.ingredients.Length > 1)
            Storage.RemoveItem(currentRecipe.ingredients[1].item, currentRecipe.ingredients[1].requiredAmount);
        Storage.AddItem(currentRecipe.resultItem, 1);

        SetResources(currentRecipe);
    }


    private enum SelectedItem { Potion, Bomb, Amulet }
    private SelectedItem currentItem = SelectedItem.Potion;

    [SerializeField] private RecipeData[] recipes;   // order must match the enum: Potion, Bomb, Amulet

    private static readonly int ItemCount = System.Enum.GetValues(typeof(SelectedItem)).Length;

    public void Next() => Select((SelectedItem)(((int)currentItem + 1) % ItemCount));
    public void Previous() => Select((SelectedItem)(((int)currentItem - 1 + ItemCount) % ItemCount));

    private void Select(SelectedItem item)
    {
        currentItem = item;
        SetResources(recipes[(int)item]);
    }

    // Tabs now just pick an item, no recipe parameter needed
    public void OnPotionTabSelected() => Select(SelectedItem.Potion);
    public void OnBombTabSelected() => Select(SelectedItem.Bomb);
    public void OnAmuletTabSelected() => Select(SelectedItem.Amulet);

    public void CloseMenu()
    {
        tabManager.CloseMenu();
        craftingPanel.SetActive(false);
    }

    public void BackToSelection()
    {
        craftingPanel.SetActive(false);
    }
}