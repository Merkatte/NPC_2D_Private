# Navigation

> **씬 삭제 상태 — 2026-12-11:** 본문의 `FarmerTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

## 건축가 배회 위치 조회 — 2026-09-26

`TilemapNavigation.TryGetRandomReachablePosition(start, random, out position)`은 초기화 시 캐시한 이동 가능 ground node 목록에서 주입된 `IRandomSource`로 최대 16개 후보를 추출한다. 현재 위치와 같은 후보를 제외하고 기존 `TryBuildPath`가 성공한 위치만 반환한다. 실패 시 position은 기본값이며 selector가 Idle로 대기한다. Disable 시 후보·임시 경로 cache도 지운다. `INavigationService` 계약과 기존 지역/출입구/차단 규칙은 유지한다. 동적 건물 배치에 따른 그리드 갱신은 추가하지 않았다. 소비자는 [Builder](../Settlement/Construction/Builder.md)다.

## 책임 범위

Tilemap의 지형을 노드 그리드로 만들고 고정 목적지까지 이동할 waypoint를 제공한다.
목적지 선택과 시설 transaction은 기존 selector/provider가, 이동 실행은
[Movement](../NPC/Decision_and_Actions/Movement.md)가 소유한다. 경로 비용은 이동 속도를 바꾸지 않는다.

## 주 소유 production 코드

| 파일 | 책임 |
|---|---|
| `Assets/Scripts/System/Navigation/NavigationGrid.cs` | 불변 셀 비용, 좌표/index 변환과 입력 검증 |
| `Assets/Scripts/System/Navigation/AStarPathfinder.cs` | 8방향 A*, 재사용 workspace, 경로 복원 |
| `Assets/Scripts/System/Navigation/AStarOpenSet.cs` | 내부 indexed binary min heap, decrease-key |
| `Assets/Scripts/Actor/TilemapNavigation.cs` | 씬별 그리드와 지역/출입구/건물 footprint 조립, 경로 질의 |
| `Assets/Data/ScriptableObject/Script/TileNavigationProfile.cs` | TileBase별 통행 가능 여부와 정수 비용 definition |
| `Assets/Scripts/Interface/INavigationService.cs` | 준비 상태와 waypoint 질의 계약 |
| `Assets/Scripts/Enum/NavigationFailure.cs` | 경로 실패 원인 |
| `Assets/Scripts/Enum/NavigationAccess.cs` | Friendly/Enemy 경로 접근 값 |
| `Assets/Scripts/Interface/INavigationRevision.cs` | 진행 중 경로가 관찰하는 topology revision |
| `Assets/Scripts/System/Navigation/NavigationAccessService.cs` | faction 접근을 명시 주입하는 navigation adapter |
| `Assets/Scripts/Actor/NavigationObstacle2D.cs` | disabled geometry와 faction mask 등록 및 통행 변경 알림 |

## 변경 유형별 최소 확인 범위

- 탐색/힙: NavigationGrid, AStarPathfinder, AStarOpenSet, `Assets/TestOnly/Editor/NavigationTests.cs`.
- 씬/지형: TilemapNavigation, TileNavigationProfile과 같은 이름의 asset, `Assets/Scenes/FarmerTest.unity`.
- 이동 연결: INavigationService와 Movement, Selector and Queue, Combat/Guard 문서.

## 알고리즘과 메모리

셀당 노드 하나, 상하좌우 비용 10, 대각 비용 14에 도착 셀 지형 비용을 곱한다.
양쪽 직교 셀이 모두 열려 있을 때만 대각 이동한다. heuristic은 최소 지형 비용을
곱한 octile distance다. F, H, node index 순서로 동점을 처리하므로 결과가 결정적이다.
OpenSet은 index 배열을 가진 이진 최소 힙이다. 전체 목록 정렬이나 중복 삽입을 하지 않는다.
비용은 long이며 NavigationGrid 생성 시 음수와 누적 비용 overflow 가능성을 거부한다.
배열은 그리드 크기별로 재사용하고 반환 List는 호출자가 소유한다. NPC마다 전체 그리드를 복제하지 않는다.

## 지형 definition

`TileNavigationProfile.asset`의 TileBase 참조가 유일한 지형 분류다.
흙 1, 잔디 3, 경계 혼합 타일 2이며 물/물가/빈 셀/미등록 타일은 통행 불가다.
`farm-ground-tileset-02_0.asset`도 Grass(비용3)에 명시 등록한다. DefenseTest의 마을과 북쪽 방어 구역 사이에 쓰인 이 잔디를 누락하면 y8~9의 전체 띠가 통행 불가가 되어 양쪽 경로가 분리된다. 등록되지 않은 다른 타일의 통행 불가 기본값은 유지한다.
파일명과 그림 픽셀은 runtime 판단에 사용하지 않는다. 더 싼 길을 선호하지만 잔디도 통행 가능하다.
중복/누락 참조와 잘못된 비용은 초기화 오류다. 비용 lookup은 scene이 소유하며 SO를 변경하지 않는다.

## 지역과 경로 조립

지역은 BoxCollider2D 범위와 출입 Transform 하나다. 지역 범위를 셀 경계까지 바깥쪽으로 맞춰
부분 셀의 판정 불일치를 막는다. provider의 원래 작업 범위와 seeded random은 바꾸지 않는다.
지역 내부에는 막힌 셀이나 건물 footprint가 없어야 하며 지역끼리 겹칠 수 없다.
출입구가 속한 셀의 중심을 연결점으로 사용한다. 출입 셀 외 지역 셀은 외부 탐색망에서 제외한다.

같은 지역 또는 같은 셀은 목적지 한 점을 반환하고 A*를 호출하지 않는다.
지역 밖 이동은 출발 지역 출입구까지 직선, 외부 그리드 A*, 도착 지역 출입구에서 목표까지 직선이다.
외부 셀에서 시작하는 waypoint 경로는 A* 결과의 출발 셀 중심을 생략하고 다음 인접 셀 중심부터 따른다.
이동 중 재탐색할 때 이미 지나온 출발 셀 중심으로 되돌아가는 왕복을 방지한다. 첫 대각 edge도 A*의
양쪽 직교 셀 통행 가능 조건을 충족하며, 이후 셀 중심과 지역 출입구 경유는 유지한다.
외부 좌표는 실제 셀을 사용하며 도달 불가능한 목표를 가까운 셀로 몰래 교체하지 않는다.
실패 시 output은 비우고 InvalidStart/InvalidDestination/NoPath/InvalidConfiguration을 반환한다.

## Unity 구성과 수명

`FarmerTest/Systems/Navigation`이 기존 root Grid의 Tilemap과 profile을 참조한다.
농장 및 GuardPatrolArea의 NavigationEntrance 자식과 기존 BoxCollider를 지역으로 연결한다.
창고, 여관, 식당, 시청, 초소, 상단의 NavigationFootprint 자식 BoxCollider는 데이터 전용이며 disabled다.
기존 건물과 월드 hierarchy를 유지한다. selector 두 개에서 Navigation 모드와 scene 참조를 지정한다.
NPCGirl prefab과 NPCComponent에는 새 참조가 없다.

Awake 또는 첫 질의에서 snapshot을 만들고 disable 시 비운다. 활성화 후 첫 질의는 다시 초기화한다.
정사각형, 회전 없는 XY Grid만 지원한다. 임의 타일 변경과 NPC 회피는 이번 범위 밖이다.
SearchCount는 실제 A* 요청 수, LocalRouteCount는 직접 경로 수다. 선택 Gizmo는 노드와 출입구를 표시한다.

## 검증

`Tools/NPC/Navigation/Run Checks`는 순수 Dijkstra 비교와 현재 씬 지역/시설 질의를 실행한다.
`TestOnly!!/NavigationProbe`는 지정한 두 Transform의 경로와 카운터를 확인한다.
순수 알고리즘/host 검사와 저장 YAML 검사만으로 실제 Play Mode 행동을 검증했다고 주장하지 않는다.
현재 실행 기록과 결과는 [PROGRESS](../../Status/PROGRESS.md)에서 연결한다.

## Defense의 동적 통행

NavigationObstacle2D는 명시된 BoxCollider2D의 geometry를 등록하며 physics collider가 disabled여도 유효하다. SetBlocked 변경/등록/해제는 TilemapNavigation snapshot을 무효화하고 Revision을 증가시킨다. 다음 질의에서 Friendly/Enemy별 셀 비용·외부 탐색망을 다시 구성한다. 기존 TryBuildPath는 Friendly이며 NavigationAccessService가 Enemy 접근을 주입한다. 자동 친화 통로는 Enemy만 차단한다. 통로 개폐 판단은 [Defense durability](../Combat/Defense/Durability_and_Maintenance.md)가 소유한다.

변경 최소 범위는 위 네 신규 계약과 TilemapNavigation, NPCPathFollower, wall bounds다. 장애물은 기존 local movement area와 겹치지 않게 조립한다. 진행 중 이동은 revision을 읽고 현재 위치에서 다시 경로를 구한다.
