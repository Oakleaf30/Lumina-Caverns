using TMPro;
using UnityEngine;
using System.Collections;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private GameEvent onPlayerDeath;

    private void OnEnable() => onPlayerDeath.Subscribe(Show);
    private void OnDisable() => onPlayerDeath.Unsubscribe(Show);

    [SerializeField] private float showDelay = 1.5f;

    private void Show() => StartCoroutine(ShowAfterDelay());

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSecondsRealtime(showDelay);
        if (GameSession.Instance.runState.amuletActive)
            text.text = "The amulet has saved your items from being lost";
        else
            text.text = "All the items in your inventory have been lost";
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continue()   // hook up to the button's OnClick
    {
        Time.timeScale = 1f;
        panel.SetActive(false);
        GameSession.Instance.ExitMines();
    }
}