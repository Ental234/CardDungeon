using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 몬스터에 부착. 체력바 프리팹을 인스턴스화해서 월드에 독립적으로 띄움.
// 프리팹 안에 Slider + TMP_Text(이름)를 포함시켜 스쿼시&스트레치 영향 차단.
public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    public GameObject healthBarPrefab;

    [Header("Position")]
    public Vector3 offset = new Vector3(0f, 0.8f, 0f);

    [Header("Bar Size")]
    [Tooltip("일반 몹: (0.4, 0.4, 1) 권장 (80x8px 기준). 보스: (1, 1, 1) 유지.")]
    public Vector3 barScale = Vector3.one;

    private UnitStats stats;
    private EnemyBase enemyBase;
    private GameObject barInstance;
    private Slider slider;
    private TMP_Text nameText;

    private void Start()
    {
        stats = GetComponent<UnitStats>();
        enemyBase = GetComponent<EnemyBase>();

        if (stats == null || healthBarPrefab == null) return;

        barInstance = Instantiate(healthBarPrefab);
        barInstance.transform.SetParent(null);
        barInstance.transform.localScale = barScale;

        slider = barInstance.GetComponentInChildren<Slider>();
        nameText = barInstance.GetComponentInChildren<TMP_Text>();

        SetupNameText();

        stats.OnHealthChanged += UpdateBar;
        stats.OnDied += DestroyBar;
        UpdateBar();
    }

    private void Update()
    {
        if (barInstance != null)
            barInstance.transform.position = transform.position + offset;
    }

    private void SetupNameText()
    {
        if (nameText == null) return;

        if (enemyBase == null || enemyBase.rarity != EnemyRarity.Named)
        {
            nameText.gameObject.SetActive(false);
            return;
        }

        nameText.gameObject.SetActive(true);
        nameText.text = enemyBase.enemyName;
        nameText.color = new Color(1f, 0.75f, 0f);
    }

    private void UpdateBar()
    {
        if (slider == null || stats == null) return;
        slider.value = stats.currentHealth / stats.GetFinalMaxHealth();
    }

    private void DestroyBar()
    {
        if (barInstance != null) Destroy(barInstance);
    }

    private void OnDestroy()
    {
        DestroyBar();
        if (stats != null)
        {
            stats.OnHealthChanged -= UpdateBar;
            stats.OnDied -= DestroyBar;
        }
    }
}
