using UnityEngine;
using System.Collections;

public abstract class BossPattern : MonoBehaviour
{
    [Tooltip("패턴 실행 후 다음 실행까지 대기 시간(초)")]
    public float cooldown = 3f;

    [Tooltip("RandomWeighted 모드에서 선택 가중치 (높을수록 자주 선택)")]
    public float weight = 1f;

    private float lastExecuteTime = float.NegativeInfinity;

    public bool IsReady => Time.time >= lastExecuteTime + cooldown;

    // BossController에서 호출하는 진입점. Execute() 완료 후 쿨타임 타이머 시작.
    public IEnumerator Run(BossController ctx)
    {
        yield return StartCoroutine(Execute(ctx));
        lastExecuteTime = Time.time;
    }

    protected abstract IEnumerator Execute(BossController ctx);
}
