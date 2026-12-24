using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderSound : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Sounds")]
    [SerializeField] SoundData tickSound;      // plays as the value moves
    [SerializeField] SoundData releaseSound;   // optional, plays when let go

    [Header("Tick Settings")]
    [SerializeField] float tickStep = 1f;      // value change needed per tick
    [SerializeField] float lowPitch = 0.8f;    // pitch at the left end
    [SerializeField] float highPitch = 1.4f;   // pitch at the right end

    Slider slider;
    float lastTickValue;
    bool dragging;

    void Awake() => slider = GetComponent<Slider>();

    void OnEnable() => slider.onValueChanged.AddListener(OnChanged);
    void OnDisable() => slider.onValueChanged.RemoveListener(OnChanged);

    public void OnPointerDown(PointerEventData e)
    {
        dragging = true;
        lastTickValue = slider.value;
    }

    public void OnPointerUp(PointerEventData e)
    {
        dragging = false;
        if (releaseSound != null) AudioManager.Instance.Play(releaseSound);
    }

    void OnChanged(float value)
    {
        if (!dragging) return;                                   // ignore changes made by code
        if (Mathf.Abs(value - lastTickValue) < tickStep) return;

        lastTickValue = value;

        float pitch = Mathf.Lerp(lowPitch, highPitch, slider.normalizedValue);
        AudioManager.Instance.Play(tickSound, pitch);
    }
}