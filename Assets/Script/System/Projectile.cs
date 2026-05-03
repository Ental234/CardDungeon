using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;
    public int damage = 10;
    
    public bool isEnemyBullet = false; 

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // [수정 1] 투사체끼리 충돌은 무시 (서로 비껴감)
        if (collision.GetComponent<Projectile>() != null) return;

        // [수정 2] 트리거(이벤트 존) 같은 것들도 무시
        if (collision.isTrigger && collision.GetComponent<UnitStats>() == null) return;

        // 1. 적이 쏜 총알
        if (isEnemyBullet)
        {
            // 플레이어 태그인지 확인
            if (collision.CompareTag("Player"))
            {
                HitTarget(collision);
            }
        }
        // 2. 플레이어가 쏜 총알
        else
        {
            // 적 태그인지 확인
            if (collision.CompareTag("Enemy"))
            {
                HitTarget(collision);
            }
        }
        
        // 벽에 맞으면 삭제 (Wall 태그가 있거나, 레이어가 Ground인 경우 등)
        if (collision.CompareTag("Wall")) Destroy(gameObject);
    }

    // 데미지 주는 로직을 함수로 분리 (중복 제거)
    private void HitTarget(Collider2D collision)
    {
        UnitStats targetStats = collision.GetComponent<UnitStats>();
        
        // [수정 3] 확실하게 UnitStats가 있을 때만 데미지 줌
        if (targetStats != null)
        {
            targetStats.TakeDamage(damage);
            Destroy(gameObject); // 명중했으니 총알 삭제
        }
    }
}