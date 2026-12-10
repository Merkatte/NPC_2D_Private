# Defense

> **씬 삭제 상태 — 2026-12-11:** 본문의 `GuardTest` · `BuildingTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

DefenseTest의 성벽 방어 확장은 기존 NPC queue·stat·navigation·시설 transaction 위에 선택적으로 연결한다. 당시 BuildingTest와 GuardTest는 기존 selector와 자산을 유지했으나, 두 씬은 2026-12-11 삭제되었다.

| 변경 | 먼저 읽을 leaf |
|---|---|
| 검객·궁수·적의 대상 선택, 전투 interrupt, Downed, 도주, 궁수 자리 | [Battlefield and Response](Battlefield_and_Response.md) |
| 성벽·시설 HP, 통로 개폐, 수리·재건·잔해 제거와 건축가 예약 | [Durability and Maintenance](Durability_and_Maintenance.md) |
| 공격·쓰러짐 자세, 자동 도주 말풍선 | [Presentation](Presentation.md) |
| 웨이브, 사건, pause/game-over, HUD와 전용 씬 조립 | [Progression](Progression.md) |

흐름은 Battlefield 등록 → selector의 DefenseResponsePolicy 긴급 판단 → 기존 WorkerNPC queue 실행 → health owner 변경 → Downed/벽 통로/시설 잔해 변경이다. 벽 topology는 [Navigation](../../World/Navigation.md)의 revision을 통해 진행 중 경로에 반영한다. 공유 부지·신축·주택 수명은 [Construction](../../Settlement/Construction/README.md)과 [Housing](../../Settlement/Housing/README.md), HP adapter는 [Combat](../README.md)가 소유한다.

밸런스·완료 조건은 [승인 계획](../../../Archive/Plans/Defense_Implementation_Plan.md), 검사 결과와 미검증 사항은 [PROGRESS](../../../Status/PROGRESS.md)를 따른다. 자동 Play Mode나 화면 검증은 실행하지 않는다.

병사의 기초 훈련 배정·중단·숙련도 지급은 [군사훈련소](Military_Training.md)를 따른다.
