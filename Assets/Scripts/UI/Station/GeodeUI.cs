using System.Collections;
using Lumina.VisualFX;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GeodeUI : TabPanelUI
{
    [Header("UI Settings")]
    [SerializeField] private float lootInterval = 0.3f;
    [SerializeField] private int openAmount = 16;

    [Header("UI References")]
    [SerializeField] private InventorySlotUI geodeSlot;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform lootContainer;

    [Header("References")]
    [SerializeField] private GeodeData geode;
    [SerializeField] private SoundData openSFX;
    [SerializeField] private SoundData popSFX;
    [SerializeField] private SoundData rareSFX;
    [SerializeField] private SoundData claimSFX;


    BaseStorage Storage => BaseStorage.Current;
    private int GeodePity
    {
        get => GameSession.Instance.runState.geodePity;
        set => GameSession.Instance.runState.geodePity = value;
    }

    private bool showingOpen = true;

    public override void UpdateDisplay()
    {
        geodeSlot.Set(geode, Storage.GetQuantity(geode));

        button.interactable = Storage.GetQuantity(geode) == 0 && showingOpen ? false : true;
    }

    public void ButtonClicked()
    {
        if (showingOpen)
        {
            StartCoroutine(OpenGeodes());
            SetButtonState(false);
            AudioManager.Instance.Play(openSFX);
        }
        else
        {
            ClaimLoot();
            SetButtonState(true);
            AudioManager.Instance.Play(claimSFX);
        }
    }

    private void SetButtonState(bool opening)
    {
        showingOpen = opening;
        buttonText.text = opening ? "Open" : "Claim";
    }

    private IEnumerator OpenGeodes()
    {
        button.interactable = false;

        for (int i = 0; i < openAmount; i++)
        {
            var loot = geode.lootTable.GetRandomLoot();
            loot = CheckPity(loot);
            CheckSFX(loot);
            GameObject slot = Instantiate(slotPrefab, lootContainer);
            slot.GetComponent<InventorySlotUI>().Set(loot.item, loot.amount);
            Storage.AddItem(loot.item, loot.amount);

            yield return new WaitForSecondsRealtime(lootInterval);
        }

        SetButtonState(false);
        Storage.RemoveItem(geode, openAmount);
        UpdateDisplay();
    }

    private void ClaimLoot()
    {
        SetButtonState(true);
        UpdateDisplay();
        for (int i = lootContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(lootContainer.GetChild(i).gameObject);
        }
    }

    private ItemAmount CheckPity(ItemAmount loot)
    {
        GeodePity = loot.item != geode.lootTable.pityTargetItem ? GeodePity + 1 : 0;

        if (GeodePity < geode.lootTable.pityThreshold)
            return loot;

        GeodePity = 0;
        return geode.lootTable.pityReward;
    }

    private void CheckSFX(ItemAmount loot)
    {
        if (loot.item.category == ItemCategory.Gem)
            AudioManager.Instance.Play(rareSFX);
        else
            AudioManager.Instance.Play(popSFX);
    }
}
