using UnityEngine;

// 이 파일은 직접 만드는 게 아니라, 상속받아서 씁니다.
public abstract class PassiveData : ScriptableObject
{
    public string passiveName;
    [TextArea] public string description;
    public Sprite icon;

    // 패시브가 장착될 때 실행될 함수
    public abstract void OnEquip(UnitStats targetStats);

    // 패시브가 해제될 때 실행될 함수 (나중에 필요할 수 있음)
    public abstract void OnUnequip(UnitStats targetStats);
}