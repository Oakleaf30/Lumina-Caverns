using UnityEngine;

[CreateAssetMenu(fileName = "New Sound", menuName = "Sound")]
public class SoundData : ScriptableObject
{
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 1f;
    public Vector2 pitchRange = new Vector2(0.9f, 1.1f);
    public float cooldown = 0.05f;

    [Header("Pitch Ramp (optional)")]
    public bool rampPitch = false;
    [Tooltip("Semitones added per consecutive play")]
    public float rampSemitones = 1f;
    [Tooltip("Max number of steps before it stops climbing")]
    public int rampMaxSteps = 12;
    [Tooltip("Seconds without a play before the ramp resets")]
    public float rampResetTime = 0.6f;
}