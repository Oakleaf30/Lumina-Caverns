using UnityEngine;

public class EnchantTooltip : UITooltipTrigger
{
    [SerializeField] private EnchanterUI enchantManager;

    protected override bool CanShow() => enchantManager.enchantActive;
}
