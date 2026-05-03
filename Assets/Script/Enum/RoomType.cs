public enum RoomType
{
    Start,   // 시작 방 — 적 없음, 문이 바로 열려 있음
    Normal,  // 일반 전투 방
    Elite,   // 엘리트 방 — Named 몬스터 포함, 보상 등급 높음
    Boss,    // 보스 방 — bossPrefab 사용
    Reward   // 보상 방 — 적 없음, 아이템/카드 선택
}
