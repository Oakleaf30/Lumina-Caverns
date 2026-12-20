using UnityEngine;
using UnityEngine.EventSystems;

public class UITooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string header;
    [TextArea][SerializeField] private string body;

    protected virtual bool CanShow() => true;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanShow()) return;
        TooltipManager.Instance.Show(header, body, transform.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.Instance.Hide();
    }

    private void OnDisable()
    {
        if (TooltipManager.Instance != null)   // Unity-aware check
            TooltipManager.Instance.Hide();
    }
}