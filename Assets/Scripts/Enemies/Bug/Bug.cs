using UnityEngine;

public class Bug : EnemyBase
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float skin = 0.02f;

    private Vector2 direction;
    private ContactFilter2D filter;
    private readonly RaycastHit2D[] hits = new RaycastHit2D[2];

    private static readonly Vector2[] CardinalDirections =
    {
        Vector2.up, Vector2.down, Vector2.left, Vector2.right
    };

    protected override void Awake()
    {
        base.Awake();

        // Respect the Physics2D collision matrix for this object's layer
        filter = new ContactFilter2D
        {
            useTriggers = false,
            useLayerMask = true,
            layerMask = Physics2D.GetLayerCollisionMask(gameObject.layer)
        };

        direction = CardinalDirections[Random.Range(0, CardinalDirections.Length)];
    }

    private void FixedUpdate()
    {
        float step = moveSpeed * Time.fixedDeltaTime;

        if (IsBlocked(direction, step + skin))
            direction = -direction;

        rb.MovePosition(rb.position + direction * step);
    }

    private bool IsBlocked(Vector2 dir, float distance)
    {
        return rb.Cast(dir, filter, hits, distance) > 0;
    }
}