using UnityEngine;
using UnityEngine.UI;

public class TabManager : StationUI
{
    [SerializeField] private TabPanelUI firstUI;
    [SerializeField] private TabPanelUI secondUI;

    [SerializeField] private Button firstTabButton;
    [SerializeField] private Button secondTabButton;

    public enum Tab { First, Second }
    private Tab tab = Tab.First;

    public void FirstTab()
    {
        tab = Tab.First;
        UpdateTab();
    }

    public void SecondTab()
    {
        tab = Tab.Second;
        UpdateTab();
    }

    protected override void OpenMenu()
    {
        base.OpenMenu();
        UpdateTab();
    }

    public override void CloseMenu()
    {
        base.CloseMenu();
        firstUI.gameObject.SetActive(false);
        secondUI.gameObject.SetActive(false);
    }

    private void UpdateTab()
    {
        bool firstSelected = tab == Tab.First;

        firstUI.gameObject.SetActive(firstSelected);
        secondUI.gameObject.SetActive(!firstSelected);

        if (firstSelected)
            firstUI.UpdateDisplay();
        else
            secondUI.UpdateDisplay();

        firstTabButton.image.sprite = firstSelected
            ? firstTabButton.spriteState.selectedSprite
            : firstTabButton.spriteState.disabledSprite; // Replace with normal sprite

        secondTabButton.image.sprite = !firstSelected
            ? secondTabButton.spriteState.selectedSprite
            : secondTabButton.spriteState.disabledSprite; // Replace with normal sprite
    }
}
