using UnityEngine;

public enum ConsumableEffectType
{
    Heal,
    HealMana,
    AddArmor,
    StatBuff
}

[CreateAssetMenu(fileName = "New Consumable", menuName = "Game Data/Item/Consumable")]
public class ConsumableData : ItemData
{
    [Header("Consumable Settings")]
    public ConsumableEffectType effectType;
    public float value = 30f;

    // StatBuff 타입일 때 사용
    public BuffTarget buffTarget;
    public float buffDuration = 10f;
    public bool isPermanent = false;

    public void Use(UnitStats target)
    {
        switch (effectType)
        {
            case ConsumableEffectType.Heal:
                target.Heal(value);
                break;
            case ConsumableEffectType.HealMana:
                target.HealMana(value);
                break;
            case ConsumableEffectType.AddArmor:
                target.AddArmor(value);
                break;
            case ConsumableEffectType.StatBuff:
                target.ApplyBuff(buffTarget, value, buffDuration, isPermanent);
                break;
        }
    }
}
