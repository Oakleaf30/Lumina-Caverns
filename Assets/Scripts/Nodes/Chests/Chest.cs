using Lumina.VisualFX;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private GameEvent onChestOpen;
    [SerializeField] private GameObject dropPrefab;
    [SerializeField] private SoundData openSFX;
    [SerializeField] private SoundData spawnSFX;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private ChestData chestData;
    [SerializeField] private ChestData overrideChestData;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (overrideChestData != null)
            InitialiseImmediate(overrideChestData);
    }

    public void InitialiseImmediate(ChestData data)
    {
        //AudioManager.Instance.Play(spawnSFX);

        chestData = data;

        animator.enabled = false;

        AnimatorOverrideController overrideController =
            new AnimatorOverrideController(animator.runtimeAnimatorController);

        overrideController["Placeholder"] = chestData.openAnimation;

        animator.runtimeAnimatorController = overrideController;

        spriteRenderer.sprite = chestData.sprite;
    }

    private void OnEnable()
    {
        onChestOpen.Subscribe(Open);
    }

    private void OnDisable()
    {
        onChestOpen.Unsubscribe(Open);
    }

    private void Open()
    {
        animator.enabled = true;
        AudioManager.Instance.Play(openSFX);
    }

    public void SpawnLoot()
    {
        for (int i = 0; i < chestData.itemAmount; i++)
        {
            var loot = chestData.loot.GetRandomLoot();

            for (int j = 0; j < loot.amount; j++)
            {
                SpawnDrop(loot.item);
            }
        }
    }

    private void SpawnDrop(ItemData item)
    {
        float outerRadius = 1f;
        float innerRadius = 0.5f;

        Vector2 offset = Random.insideUnitCircle.normalized *
                         Random.Range(innerRadius, outerRadius);
        Vector3 spawnLocation = transform.position + new Vector3(offset.x, offset.y, 0);

        GameObject drop = Instantiate(dropPrefab, spawnLocation, transform.rotation);
        drop.GetComponent<ItemDrop>().Initialize(item);
    }
}
