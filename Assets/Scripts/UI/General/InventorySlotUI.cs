using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum SlotDisplayMode
{
    Resource,
    Equipment
}

public class InventorySlotUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI quantityText;
    public ItemData item;

    public void Set(ItemData item, int quantity, SlotDisplayMode mode = SlotDisplayMode.Resource)
    {
        this.item = item;
        icon.sprite = item.icon;
        quantityText.text = mode == SlotDisplayMode.Resource
            ? quantity.ToString()
            : (quantity == 0 ? "" : quantity.ToString());
    }

    public void SetRequired(ItemData item, int amount)
    {
        this.item = item;
        icon.sprite = item.icon;
        quantityText.text = $"{BaseStorage.Current.GetQuantity(item)}/{amount}";
    }

    public void SetNew(ItemData item, int amount)
    {
        this.item = item;
        icon.sprite = item.icon;
        int currentAmount = BaseStorage.Current.GetQuantity(item);
        quantityText.text = $"{currentAmount} > {currentAmount + amount}";
    }

    public void Clear()
    {
        icon.sprite = null;
        quantityText.text = "";
    }
}