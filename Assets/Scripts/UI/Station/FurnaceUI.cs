using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FurnaceUI : StationUI
{
    BaseStorage storage => BaseStorage.Current;

    [Header("Slots")]
    [SerializeField] private InventorySlotUI slotF1;
    [SerializeField] private InventorySlotUI slotF2;
    [SerializeField] private InventorySlotUI slotF3;

    [Header("References")]
    [SerializeField] private Slider slider;
    [SerializeField] private Button button;
    [SerializeField] private RecipeData recipe;

    [Header("SFX")]
    [SerializeField] SoundData smeltStartSound;
    [SerializeField] SoundData smeltEndSound;
    [SerializeField] float endDelay = 0.4f;

    private int quantity;

    protected override void OpenMenu()
    {
        base.OpenMenu();
        SetResources();
    }

    public void SetResources()
    {
        slider.maxValue = Mathf.Min(
            storage.GetQuantity(recipe.ingredients[0].item) / recipe.ingredients[0].requiredAmount,
            storage.GetQuantity(recipe.ingredients[1].item) / recipe.ingredients[1].requiredAmount
            );
        slider.value = 0;
        slider.interactable = true;

        slotF1.SetRequired(recipe.ingredients[0].item, 0);
        slotF2.SetRequired(recipe.ingredients[1].item, 0);
        slotF3.Set(recipe.resultItem, 0);

        UpdateSlider();
    }

    public void UpdateSlider()
    {
        quantity = Mathf.RoundToInt(slider.value);

        slotF1.SetRequired(recipe.ingredients[0].item, recipe.ingredients[0].requiredAmount * quantity);
        slotF2.SetRequired(recipe.ingredients[1].item, recipe.ingredients[1].requiredAmount * quantity);
        slotF3.SetNew(recipe.resultItem, quantity);

        button.interactable = slider.value == 0 ? false : true;
    }

    public void Craft()
    {
        storage.RemoveItem(recipe.ingredients[0].item, recipe.ingredients[0].requiredAmount * quantity);
        storage.RemoveItem(recipe.ingredients[1].item, recipe.ingredients[1].requiredAmount * quantity);
        storage.AddItem(recipe.resultItem, quantity);

        SetResources();
        StartCoroutine(PlaySmeltSounds());
    }

    IEnumerator PlaySmeltSounds()
    {
        AudioManager.Instance.Play(smeltStartSound);
        yield return new WaitForSecondsRealtime(endDelay);
        AudioManager.Instance.Play(smeltEndSound);
    }
}