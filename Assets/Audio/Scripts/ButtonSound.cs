using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] SoundData clickSound;
    [SerializeField] SoundData hoverSound;   // optional, leave empty for none

    Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(OnClick);
    }

    void OnClick()
    {
        AudioManager.Instance.Play(clickSound);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.interactable && hoverSound != null)
            AudioManager.Instance.Play(hoverSound);
    }
}