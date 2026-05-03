using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    // ▼▼▼ 이 부분(변수 선언)이 빠져서 에러가 났던 것입니다. ▼▼▼
    [Header("UI Reference")]
    public GameObject gameOverUI; 
    // ▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲▲

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 시작할 때 UI 끄고 시간 정상화
        if (gameOverUI != null) gameOverUI.SetActive(false);
        Time.timeScale = 1f;
    }

    // UnitStats에서 플레이어가 죽었을 때 호출
    public void OnPlayerDied()
    {
        Debug.Log("Game Over!");
        
        // 1. UI 켜기
        if (gameOverUI != null) gameOverUI.SetActive(true);

        // 2. 시간 멈추기
        Time.timeScale = 0f;
    }

    // (UI 버튼에 연결) 재시작 함수
    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}