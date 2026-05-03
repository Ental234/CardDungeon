using UnityEngine;
using UnityEngine.UI;

public class DashUI : MonoBehaviour
{
    [Header("References")]
    public PlayerController player; // 플레이어 참조
    public Image cooldownImage;     // 어둡게 덮이는 이미지 (Filled Type)

    private void Update()
    {
        if (player == null)
        {
            // 플레이어 자동 찾기 (혹시 연결 안 했을 경우)
            player = FindFirstObjectByType<PlayerController>();
            return;
        }

        if (cooldownImage != null)
        {
            // 플레이어의 쿨타임 비율(0~1)을 가져와서 이미지 채우기
            // 쿨타임이 2초 남았고 전체가 2초면 -> 1 (꽉 참)
            // 쿨타임이 0초면 -> 0 (사라짐)
            cooldownImage.fillAmount = player.CooldownRatio;
        }
    }
}