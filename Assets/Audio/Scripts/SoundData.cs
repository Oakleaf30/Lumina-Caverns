using UnityEngine;

[CreateAssetMenu(fileName = "New Sound", menuName = "Sound")]
public class SoundData : ScriptableObject
{
    public AudioClip[] clips;            // one or more variations, one is picked at random
    [Range(0f, 1f)] public float volume = 1f;
    public Vector2 pitchRange = new Vector2(0.9f, 1.1f);
    public float cooldown = 0.05f;       // minimum seconds between plays, prevents spam
}