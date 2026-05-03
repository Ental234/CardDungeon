using UnityEngine;

// [변경] 이름이 AuraEffect -> SkillEffect로 바뀜!
public abstract class SkillEffect : MonoBehaviour
{
    [Header("Target Filter")]
    public LayerMask targetLayer; 
    protected UnitStats ownerStats; 

    public void Initialize(UnitStats owner)
    {
        this.ownerStats = owner;
    }

    public void TryApplyEffect(UnitStats target)
    {
        if (((1 << target.gameObject.layer) & targetLayer) != 0)
        {
            OnApply(target);
        }
    }

    protected abstract void OnApply(UnitStats target);
}