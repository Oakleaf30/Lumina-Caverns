using UnityEngine;
using UnityEngine.EventSystems;

public abstract class StationUI : MonoBehaviour
{
    [Header("UI Link")]
    [SerializeField] protected GameObject menuPanel;

    [Header("Game Events")]
    [SerializeField] private GameEvent onStationUsed;
    [SerializeField] private GameEvent onUIOpen;
    [SerializeField] private GameEvent onUIClose;

    // Standard Unity lifecycle hooks handle the event setup automatically
    protected virtual void OnEnable()
    {
        onStationUsed.Subscribe(OpenMenu);
    }

    protected virtual void OnDisable()
    {
        onStationUsed.Unsubscribe(OpenMenu);

        CloseMenu();
    }

    private bool isOpen;

    protected virtual void OpenMenu()
    {
        isOpen = true;
        if (menuPanel != null) menuPanel.SetActive(true);
        Time.timeScale = 0f;
        EventSystem.current.SetSelectedGameObject(null);
        onUIOpen.Raise();
    }

    public virtual void CloseMenu()
    {
        if (!isOpen) return;
        isOpen = false;

        if (menuPanel != null) menuPanel.SetActive(false);
        Time.timeScale = 1f;
        onUIClose.Raise();
    }
}