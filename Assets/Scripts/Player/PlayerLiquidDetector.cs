using UnityEngine;

public class PlayerLiquidDetector : MonoBehaviour
{
    private Collider2D bodyCollider;   // the player's main collider
    [SerializeField] LayerMask liquidMask;      // set to Liquid
    [SerializeField] GameEvent onWaterEnter;
    [SerializeField] GameEvent onWaterExit;

    ContactFilter2D filter;
    readonly Collider2D[] results = new Collider2D[1];
    bool inLiquid;

    void Awake()
    {
        bodyCollider = GetComponent<Collider2D>();

        filter = new ContactFilter2D();
        filter.SetLayerMask(liquidMask);
        filter.useTriggers = true;
    }

    void Update()
    {
        bool now = bodyCollider.Overlap(filter, results) > 0;
        if (now == inLiquid) return;

        inLiquid = now;
        if (now) onWaterEnter.Raise();
        else onWaterExit.Raise();
    }

    void OnDisable()
    {
        if (inLiquid)
        {
            inLiquid = false;
            onWaterExit.Raise();
        }
    }
}