using UnityEngine;

public class BaseLadder : MonoBehaviour
{
    [SerializeField] private GameEvent onLadderUsed;
    [SerializeField] private SoundData SFX;

    private void OnEnable()
    {
        onLadderUsed.Subscribe(LoadMines);
    }

    private void OnDisable()
    {
        onLadderUsed.Unsubscribe(LoadMines);
    }

    private void LoadMines()
    {
        AudioManager.Instance.Play(SFX);
        ScreenFader.Instance.TransitionToScene("Mine");
        GameSession.Instance.runState.currentFloor++;
    }
}
