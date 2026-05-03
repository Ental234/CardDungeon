using UnityEngine;

public class UIFollowTarget : MonoBehaviour
{
    [Header("누구를 쫓아다닐까요?")]
    public Transform target; // 여기에 Player를 넣으세요
    
    [Header("머리 위 높이 조절")]
    public Vector3 offset = new Vector3(0, 1.5f, 0); // Y값을 조절해서 높이 맞추기

    // LateUpdate: 플레이어가 다 움직이고 난 뒤에 따라가야 덜덜 떨리지 않음
    private void LateUpdate()
    {
        if (target == null)
        {
            // 타겟이 없으면(죽었거나 설정 안함) 자동으로 플레이어 찾기
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
            return;
        }

        // 1. 위치 이동: 타겟 위치 + 높이(Offset)
        transform.position = target.position + offset;

        // 2. 회전 고정: 플레이어가 굴러도 나는 가만히 있는다 (정면 보기)
        transform.rotation = Quaternion.identity;
    }
}