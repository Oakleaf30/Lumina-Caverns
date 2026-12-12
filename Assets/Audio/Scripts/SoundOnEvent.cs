using UnityEngine;

public class SoundOnEvent : MonoBehaviour
{
    [SerializeField] GameEvent gameEvent;   // adapt to your event system
    [SerializeField] SoundData sound;

    void OnEnable() => gameEvent.Subscribe(Play);
    void OnDisable() => gameEvent.Unsubscribe(Play);

    void Play() => AudioManager.Instance.Play(sound);
}