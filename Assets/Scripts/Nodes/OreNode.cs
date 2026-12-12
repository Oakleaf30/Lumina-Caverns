using Lumina.VisualFX;
using UnityEngine;

public class OreNode : MonoBehaviour
{
    [SerializeField] private Vector3Event onLadderCheck;
    [SerializeField] private GameObject dropPrefab;
    [SerializeField] private SoundData damageSFX;
    [SerializeField] private SoundData breakSFX;

    private CircleCollider2D circleCollider;
    private SpriteRenderer spriteRenderer;
    private OreData oreData;

    public int currentHitPoints;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    public void InitialiseImmediate(OreData data)
    {
        oreData = data;

        currentHitPoints = oreData.maxHitPoints;
        spriteRenderer.sprite = oreData.nodeSprites[Random.Range(0, oreData.nodeSprites.Length)];
        circleCollider.radius = oreData.hitboxSize;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHitPoints -= damageAmount;
        StartCoroutine(VFX.Flash(spriteRenderer, Color.white));
        AudioManager.Instance.Play(damageSFX);

        if (currentHitPoints <= 0)
        {
            BreakNode();
        }
    }

    public void BreakNode()
    {
        CalculateDrops();
        AudioManager.Instance.Play(breakSFX);

        onLadderCheck.Raise(transform.position);
        Destroy(gameObject);
    }

    private void CalculateDrops()
    {
        int amount = Random.Range(oreData.minDropCount, oreData.maxDropCount);

        for (int i = 0; i < amount; i++)
        {
            SpawnDrop(oreData.dropData);
        }

        foreach (var optional in oreData.optionalDrops)
        {
            if (Random.value < optional.dropChance)
                SpawnDrop(optional.dropData);
        }
    }

    private void SpawnDrop(ItemData item)
    {
        Vector2 offset = Random.insideUnitCircle * 0.5f;
        Vector3 spawnLocation = transform.position + new Vector3(offset.x, offset.y, 0);

        GameObject drop = Instantiate(dropPrefab, spawnLocation, transform.rotation);
        drop.GetComponent<ItemDrop>().Initialize(item);
    }
}