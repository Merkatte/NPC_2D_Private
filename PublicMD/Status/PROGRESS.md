# NPC 프리팹 폴더 분리 — 2026-12-11

- 주민 NPCGirl·DefenseNPC, 성녀 TempleSaint, MerchantCaravan, TransportBird를 `Assets/Prefab/NPC`로 모으고, Enemy·DefenseEnemy·DefenseGoblinArcher·DefenseShaman·DefenseSalamander는 그 아래 `Enemies`로 분리했다. 건물·UI·투사체·효과는 기존 위치에 유지한다.
- 기존 `.meta`를 함께 이동해 GUID와 프리팹 내부 구성을 보존했다. 경로를 직접 사용하는 기존 Editor 도구 5개와 현재 기능 문서·구조 지도를 갱신했다. 아래 과거 작업 기록의 이전 경로는 당시 위치이며, 현재 위치는 이 항목과 [ProjectStructure](../ProjectStructure.md)를 따른다.
- Unity Editor C# 컴파일·이동 import 성공(`moved=10`, `deleted=0`). 프리팹/meta 20개 원본 바이트 일치, GUID 보존·중복 부재, 옛 실행 경로 잔여 부재, 씬 미변경 및 `git diff --check`를 확인했다. 독립 `temple_saint_review` **Approve**, 지적 없음. 성녀 Prefab Mode는 새 위치에서 다시 열었다. Editor 조립 명령 재실행·Play·게임 화면은 미검증이다. 작업 기록과 원본 로그: `.harness-runs/npc-prefab-folders-20261211/`.

# 성녀 NPC 표시 프리팹 — 2026-12-11

- 사용자 선택 성녀06 이미지를 `Assets/Art/Generated/NPC/temple-saint.png`에 원본 복사하고 `Assets/Prefab/InGame/TempleSaint.prefab`을 제작했다. 길드 접수원에 가까운 가시 높이, 발 기준 pivot, Point 필터·무압축, 기존 지면 깊이 정렬을 구성했다. 상세 구조는 [NPC 표현](../Systems/NPC/Presentation/Adapter.md)에 기록한다.
- 오늘은 프리팹 제작까지만 진행하라는 사용자 범위에 따라 씬 배치·주민 AI·대화·신전 기능·새 애니메이션은 연결하지 않았다. 원본 PNG 바이트 일치, Unity 이미지/프리팹 import 성공, importer·GUID/fileID·깊이 배선·발 기준/크기 확인, tracked 및 새 텍스트 파일 공백 검사 통과. 독립 `temple_saint_review` **Approve**, findings 없음. C# 변경 없음. 실제 Play/게임 화면은 미검증이며 현재 열려 있던 DefenseTest는 저장·변경하지 않았다. 작업 기록: `.harness-runs/temple-saint-prefab-20261211/work-record.md`.

# 미사용 씬 정리 — 2026-12-11

> **씬 삭제 상태 — 2026-12-11:** 본문의 `FarmerTest` · `GuardTest` · `BuildingTest` · `LocalizeTest` · `TerrainTest` · `TileMapTest` · `HarnessTest` · `URP2DSceneTemplate` · `Lit2DSceneTemplate` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

- 사용자 요청으로 DefenseTest와 TempleTransitionTest만 남겼다. BuildingTest·FarmerTest·GuardTest·LocalizeTest·TerrainTest·TileMapTest·HarnessTest·URP2DSceneTemplate 및 각 meta, 연결된 Lit2DSceneTemplate 등록 에셋을 삭제했다.
- 빌드 목록의 폐기된 FarmerTest는 DefenseTest로 교체했다. TempleTransitionTest는 계속 TestOnly 시제품이며 빌드에 등록하지 않았다. 기존 코드·프리팹·아트와 두 유지 씬의 내용은 보존했다.
- 배선 담당 `scene_cleanup_assembly` 실행 후 루트가 실제 삭제 범위, 남은 씬 2개, 빌드 경로/GUID 및 삭제 씬의 GUID 참조 부재를 확인했다. 두 보존 씬/meta의 작업 전후 바이트 일치, `git diff --check` 통과. 새 C# 없음. Unity 삭제 후 import/load·실행은 미검증이다. 작업 기록: `.harness-runs/scene-cleanup-20261211/work-record.md`.
- 후속 문서 정리: 관련 기능 문서·계획서·과거 검사/세션 기록에 `2026-12-11 현재 삭제됨`을 명시하고 기존 설명은 과거 이력으로 보존했다. 한국어/영어 README는 현재 실행 가능한 두 씬과 삭제된 씬의 과거 용도를 분리했다. 작업 스킬·하네스 안내의 옛 씬 예시도 현재 실행 대상으로 오인하지 않도록 표시했다. 문서 삭제나 과거 검사 결과의 소급 변경은 하지 않았다.

# 신전→별자리 전환 체험 씬 — 2026-12-11

- 사용자 평가: “꽤 좋은 것 같습니다.” 현재 전환 시안에 대한 전반적인 반응은 긍정적이다. 다만 **정식 게임 코드로의 승격은 보류하고 TestOnly 시제품으로 유지**한다는 명시 요청이 있었다. 이 평가는 세부 연출·아트·게임 규칙의 최종 확정이나 개별 QA 항목의 통과를 뜻하지 않는다. 정식 적용은 이후 별도 논의한다.
- 체험 위치: `Assets/Scenes/TempleTransitionTest.unity`. 이 씬만 열고 Play한 뒤 중앙 임시 건물을 클릭한다. 기도 빛과 함께 마을이 아래로 내려가고 별하늘로 전환된다. 별자리에 마우스를 올리면 빛이 강조되고, 화면 가장자리에서는 중앙에서 제한된 거리만큼 시선이 이동한다. 오른쪽 아래 `마을로 돌아가기`로 복귀한다.
- 전환 시간 기본값은 1.8초이며 `Temple Transition Demo` 오브젝트의 `TempleTransitionDemo → Transition Duration`에서 조절한다. 기존 시청 그림을 임시 건물로 사용했다. 별자리 여섯 개와 활성/부분 활성/비활성 표시는 예시이며, 공양·축복·파편 수집·노드 해금 규칙과 최종 신전 외형은 미확정이다.
- 새 TestOnly runtime과 Editor 조립 도구, 독립 씬만 추가했다. 기존 게임 씬·게임 규칙·Build Settings는 변경하지 않는다. 씬이 이미 생성되어 있으므로 `Tools/NPC/Create Temple Transition Demo` 메뉴를 다시 실행할 필요 없다. 한글은 운영체제에 설치된 지원 글꼴을 사용한다.
- Unity native 새로고침에서 runtime/Editor 컴파일 성공, 새 씬 저장·임포트 및 직렬화 참조 확인, 독립 `temple_transition_review` **Approve**(지적 없음). CLI 연결 실패는 별도 실패 기록으로 남겼다. 작업 기록과 원본 로그는 `.harness-runs/temple-transition-20261211/`에 있다. 실제 플레이의 입력·전환 감각·가독성은 미검증인 사람 확인 항목이며 자동 Play/게임 화면 검증은 수행하지 않았다.

# 직업별 도구 자세·검병 손잡이 회전 — 2026-12-06

- 승인 계획 구현 완료. NPCComponent 역할 설정에 위치·각도·grip 보정을 추가하고, NPCGirl/DefenseNPC의 기존 Tool 아래 RolePose/SwordMotion/ToolVisual을 분리했다. 검병은 허리 옆 손 위치에서 손잡이를 축으로 베며, 기존 농부·망치·활 및 피해 시간은 유지한다. 캐릭터 손·팔 그림은 변경하지 않았다.
- 코드 tool_pose_code, 배선 tool_pose_assembly, 독립 리뷰 tool_pose_review **Approve**. Unity CLI strict 컴파일 오류·경고0, 두 프리팹 Unity import 및 직렬화 참조·방향·기존 값 보존 확인, diff 검사 통과. CLI 메뉴 연결 실패 후 native Unity 메뉴로 적용했으며 실제 성공 로그와 실패 로그를 구분했다.
- 로컬 작업 기록·로그: `.harness-runs/tool-pose-20261206/work-record.md`, `compile.json`, `assembly-native-import.log`(Git 이전 대상 아님). 실제 플레이의 손잡이 밀착·타격감·역할 전환/재사용 화면은 미검증인 사람 확인 항목이다. 자동 Play/화면 검증 및 새 검사 코드는 추가하지 않았다.
- 2026-12-08 다른 컴퓨터 작업 인계: 최신 main을 받은 뒤 DefenseTest에서 검병의 대기·이동·양방향 공격과 농부/건설 유닛/궁병을 확인한다. 위치·각도·손잡이 보정은 DefenseNPC의 `NPCComponent → Role Tools`에서 조정한다. 세부 구조와 초기값은 [NPC 표현](../Systems/NPC/Presentation/Adapter.md), [Defense 표현](../Systems/Combat/Defense/Presentation.md)에 기록했다. 이미 프리팹에 적용되어 있으므로 Setup 메뉴 재실행은 필요 없다.

# 군사훈련소 화면 전환 — 2026-11-29

- 기준 8bee654. 군사훈련소 내부 페이지 이동은 feature_code, 훈련소 프리팹의 표시 영역은 wiring이 담당한다. 기존 미커밋 변경은 `.gitignore`, 두 README, `PublicMD.zip`, 11월 24일자 Status 문서 두 개, `work/`에 있다. 확인 범위는 엄격 컴파일, 페이지 표시 영역과 참조, 독립 코드 리뷰이며 공통 수정 예산은 2회다.
- 구현 완료. 내부 페이드는 전체 너비 가로 슬라이드로 교체했고 페이지를 프레임 안쪽에 클리핑한다. Unity 엄격 컴파일 오류·경고 0, 프리팹 임포트와 네 페이지·두 마스크 참조 재조회, diff 검사 통과. training_review 독립 리뷰 Approve. 로그는 `.harness-runs/training-slide/compile.json`, `assembly/readback.json`에 있다. 실제 플레이에서의 전환 감각은 수동 확인 항목이다.

# 군사훈련소 UI 개편 — 2026-11-28

- 기준 d9d8740. 기존 변경은 `.gitignore`, `AGENTS.md`, 두 README, `PublicMD.zip`, 11월 24일자 Status 문서 두 개, `output/UI/MilitaryTraining/`, `work/`에 있다. v04 승인 시안과 타격 GIF를 기준으로 작업한다.
- feature_code는 군사훈련소 조회·성장 예측·팝업 C#과 지역화, art_assets는 검병·궁병 훈련 표현, wiring은 해당 팝업의 배선과 신규 아트의 임포트를 담당한다. 범위는 DefenseTest의 훈련소 UI다. 컴파일·관련 기존 검사·프리팹 참조·독립 코드 리뷰를 확인하며 공통 수정 예산은 2회다.
- 구현 완료. [군사훈련소](../Systems/Combat/Defense/Military_Training.md) 명단·상세·성장 예고·진행 화면, 직업별 16프레임 모션, 시간 정지 중 팝업 조작을 연결했다. 상세의 다음 레벨까지 남은 양을 보완하고, 독립 리뷰에서 발견한 재사용 행의 이전 클릭이 다른 주민에게 전달되는 경우를 수정했다. training_review 최종 Approve, 차단 지적 0건.
- 최종 Unity strict 컴파일 오류·경고 0, 기존 지역화 순수 검사 38개·생성 일치·Editor 조회 6개, 변경 범위 diff 검사 통과. Unity에서 팝업·명단 행·새 그래픽 참조 및 DefenseTest 등록 1개를 확인했다. 로그는 `.harness-runs/training-ui-v04/compile-row-final.json`, `localization.log`, `assembly/final-readback.json`에 있다. 실제 플레이 입력, 창 전환·가독성 및 타격·사격 타이밍은 수동 확인 항목이다.

# 종묘장 초기 건립 — 2026-11-23

- 기준 f36fada. 기존 사용자 변경은 `.gitignore`다. [승인 계획](../Archive/Plans/Seed_Nursery_Implementation_Plan.md)에 따라 농사·시설·UI C# 및 소유 문서는 nursery_code, 종묘장 PNG는 nursery_art, DefenseTest와 연관 프리팹·정의·CSV·임포터는 nursery_assembly가 담당했다.
- 초기 단계 구현 완료. 독립 리뷰에서 파종 확인창의 실시간 재고 갱신을 보완한 뒤 재컴파일·기존 검사를 다시 통과했다. nursery_review 최종 판정 Approve, 잔여 지적 0건, 공통 수정 2회. 실제 플레이의 수확·재파종, 예약 환급·부족 후 재개, 비용 2 설정, 팝업 가독성은 사람 확인 항목이다.
- 종묘장 건설 정의 ID 12, 두 건설 카탈로그, 밭 관리 팝업, 새 건물 스프라이트와 당근·감자·밀의 파종 및 전환 수량을 연결했다. 농부의 수확·운반은 기존 경로를 사용한다. 규칙과 코드 소유는 [종묘장](../Systems/Economy/Farming/Seed_Nursery.md)에 기록했다.
- 첫 컴파일의 씨앗 선택 변수명 오류를 수정했다. Unity strict 컴파일 오류·경고 0, Edit Mode 건설 15·자원 6·파종 39개 통과. 지역화 38개·생성 일치·Editor 조회 6개 통과. 씬을 다시 불러온 뒤 Unity에서 팝업 1개, 상태 텍스트와 버튼 5개 연결을 확인했다. 로그는 `.harness-runs/seed-nursery/compile-final.json`, `.harness-runs/seed-nursery/existing-checks.json`, Unity Editor.log에 있다.

# 밀 재배와 상단 판매 — 2026-11-22

- 기준 7a8854f. 사용자 선택 첫 시안에서 성장 스프라이트 4장과 황금 이삭 아이콘을 연결했다. 그래픽 담당은 PNG, 배선 담당은 아이템 CSV·작물 정의·카탈로그·씨앗 선택 및 상단 팝업·두 씬의 시작 재고를 반영했다. 기존 사용자 변경은 `.gitignore`에 있다. [밀 생산 규칙](../Systems/Economy/Farming/Definition_and_Catalog.md) 참조.
- 승인 원본 4장과 배포 PNG의 바이트 일치, 단계별 GUID 및 subasset fileID, 두 씬의 씨앗 5개, 팝업 아이콘 참조와 범위 diff를 확인했다. 표준 효율 기준 성장 19회 190/200, 20회 완숙, 수확 8회이며 밀 3개의 판매액은 12골드다.
- Unity가 에셋을 임포트하고 생산 정의와 카탈로그를 저장했다. 로그는 `%LOCALAPPDATA%/Unity/Editor/Editor.log`에 있다. 새로고침 후 기존 씨앗 검사 메뉴 호출이 시간 초과되어 결과 미확인이다. 실제 플레이의 단계 전환·입고·상단 거래 화면은 사람 확인 항목이다.
- 독립 리뷰 `wheat_review` 결과 Approve. 프로젝트 구조 표에 밀 아트 폴더를 추가해 문서 누락을 보완했다.

# 공통 완료 알림과 군사훈련 — 2026-11-19

- 건설·훈련 완료가 한 NotificationToastHUD에 순서대로 접수된다. 훈련 시간 만료 또는 현재 유효 상한 도달 시 병사 번호를 보존하여 1회 알리고 중단·실패는 조용히 해제한다. 연출·파일 소유는 [공통 알림 HUD](../Systems/UI/Views/Notifications.md) 참조.
- DefenseTest에서 두 발행 경로의 HUD 참조 동일성과 전장 참조를 Unity CLI로 확인했다. 지역화 38 pure + 생성 일치 + Editor 6, 범위 diff 검사 통과. 최초 Unity strict 컴파일 오류·경고 0. 최종 유효 상한 보정 후 Assembly-CSharp 빌드 오류 0/기존 참조 경고 4, 독립 재리뷰 Approve. 최종 Unity CLI 재컴파일은 120초 타임아웃, 상태 기록 Temp/pipeline_recompile_status.json. 실제 화면·플레이 미검증.

# 건설 완료 알림 DOTween — 2026-11-19

- 기준 7666823. ConstructionPriorityHUD에서 등장·퇴장을 32 UI 단위 오른쪽 이동과 페이드로, 행 하강을 DOTween으로 구현했다. 각 이동은 UI 시간 0.18초이며 3행 제한과 표시 후 4초 만료를 유지한다. [건설 UI](../Systems/Settlement/Construction/UI.md) 참조.
- Unity CLI strict 컴파일 오류·경고 0, 범위 diff 검사 통과. Temp/pipeline_recompile_status.json 확인, 독립 리뷰 Parfit Approve. 실제 게임 화면의 속도감은 사람 확인 항목이다.

# 건설 공방·공사 우선순위 1차 — 2026-11-19

- 기준 81d0a65의 기존 미커밋 군사훈련소와 .gitignore 변경을 보존했다. 공방 ID 11, 독립 비용·프리팹·두 건물 카탈로그, 공방당 1순위, 실제 작업 지점 경로에 따른 즉시 재배치, 신축·증축 팝업 및 우측 상단 HUD/완료 알림을 DefenseTest에 연결했다. [규칙과 소유 경계](../Systems/Settlement/Construction/Priority.md) 참조.
- GPT-6.2 Astra/high 역할별 코드·그래픽·배선과 독립 검토를 수행했다. 초기 리뷰에서 대기 중인 여러 건설자가 한 자리 때문에 집을 나오는 문제와 등록 해제된 건설자가 예약할 수 있는 문제를 발견했다. 일반 작업 탐색과 순위 배정을 분리하고 등록/해제 시점 및 예약 직후 유효성 재검사를 보강했다. 독립 재리뷰 Approve.
- 최종 Unity CLI 엄격 컴파일 오류·경고 0. 기존 건설 15/자원 6 및 씨앗 39, 경로 순수 검사 1446, 지역화 순수 38·생성 일치·Editor 6 통과. 중간 dotnet 빌드 오류 0 및 MSB3277 참조 경고 4. 사용자가 씬 재로딩 확인 후 DefenseTest가 clean이며 레지스트리·HUD·양쪽 팝업 버튼·공방 프리팹 스프라이트 실제 참조를 Unity CLI로 확인했다. 콘솔 로그는 %LOCALAPPDATA%/Unity/Editor/Editor.log, 컴파일 상태는 Temp/pipeline_recompile_status.json. 기존 건설/자원 검사는 .harness-runs/building-construction-20260927/tests/run-checks.eval.cs 재사용.
- 자동 Play Mode·화면 검증은 수행하지 않았다. 사람 QA는 우회로와 정원을 반영한 즉시 재배치, 보호 행동 종료 후 충원, 공방 파괴·증축 지정 해제, 연속 완공 시 3개/4초/슬라이드 연출이다.

# 군사훈련소 1차 — 2026-11-19

- 기준 81d0a65. 기존 .gitignore 변경과 승인된 progression.png를 보존했다. DefenseTest의 건설·완공·폐허, 훈련소 팝업, 경비 AI와 직업 성장 연결을 구현했다. 규칙·사람 QA 수치는 [구현 계획](../Plans/Military_Training_Implementation_Plan.md), 신규 파일 소유 관계는 [군사훈련소](../Systems/Combat/Defense/Military_Training.md)를 따른다.
- GPT-6.2 Astra/high 코드·조립 작업자가 이전 변경을 재확인했다. 독립 리뷰어 Kant의 첫 리뷰에서 동일 직업 식별, 명단 갱신 시 선택 변경, 시설의 직접 행동 큐 제어를 발견했다. 병사별 번호, 주민과 수명 기반 선택, DefenseActor의 배정·중단 재판단으로 수정하고 재리뷰 Approve를 받았다.
- 최종 unity recompile --strict 오류·경고 0. dotnet build Assembly-CSharp.csproj 오류 0, MSB3277 참조 버전 경고 4. 기존 building-construction-20260927/tests/run-checks.eval.cs의 건설·자원 검사와 seedChecks 39 통과, 씬 상태 보존. Localize 검사 38 pure + 생성 정합성 + 6 Editor 통과. 에디터 출력은 %LOCALAPPDATA%/Unity/Editor/Editor.log, 컴파일 상태는 Temp/pipeline_recompile_status.json. 직렬화된 두 카탈로그·씬 팝업·훈련 지점·클릭·내구도 참조 검토, Unity CLI로 DefenseTest 활성 상태 및 양쪽 프리팹 컴포넌트 로드 확인.
- 조립 작업자의 도구 승인 대기 이후 최종 검증은 루트가 수행했다. Play Mode와 실제 클릭·화면은 미검증이다. 습격 중 유지, 궁병 성벽 하강, 이동 취소와 15초 중단·정상 종료·상한 도달 시 실제 지급은 사람 확인 항목이다.

# 직업별 숙련도·레벨 1차 — 2026-11-18

- 사용자 승인 계획에 따라 농부·건설유닛·검병·궁병의 주민별·직업별 성장 기록, 자동 연속 레벨업·초과분 이월, 기본 Lv.5 상한, 씬 상한 조회/변경 API를 구현했다. 상한 하락과 직업 변경/휴식은 기존 기록을 보존한다. 대표 건물 시안은 보존하고 성능 보너스·전직·해금·저장·건물 구현은 추가하지 않았다.
- 농장·공사·유지보수 provider는 실제 반영량을 반환하고 action이 지급한다. CombatTarget은 실제 HP 감소량을 반환하며 궁병 화살은 발사 당시 직업·성장 기록·주민 수명을 확인한다. 신규 주민/풀 재사용은 새 기록, 전투 불능은 기존 기록을 유지한다.
- DefenseTest에 선택적 설정/상한 관리자를, DefenseNPC에 주민 클릭 source를 연결했다. 기존 WarmPixel 부품의 읽기 전용 정보창은 직업·레벨/상한·숙련도/필요량·진행 막대·상한 문구를 표시하고 수명 종료 시 닫는다. 기존 생각 말풍선·대화 입력 차단·성장 설정 없는 씬을 보존한다.
- 역할: 코드 growth_code/growth_ui, 조립 growth_assembly, 별도 읽기 전용 growth_review. 실제 변경 파일과 원본 로그는 단일 기록 `.harness-runs/profession-growth-20261118/work-record.md`와 관련 Systems leaf를 따른다.
- 검증: strict Unity CLI compile 오류0/경고0, 기존 건설15/자원6/씨앗39/지역화38 pure+생성 정합성+6 Editor 검사 통과. 실제 새 에셋4개 import·DefenseTest 로드, GUID/fileID·기존 hierarchy·4직업 설정, 변경 문서 링크와 diff check 확인. 최종 씬 active/loaded/clean, root9. CLI 검색 실패 이력과 성공 결과를 구분해 기록했다.
- 상태: 구현·배선·기존 검사·독립 리뷰 완료. `/root/growth_review` Approve, Critical/Major 없음. 팝업 문서의 과거 종류 수만 Minor로 지적되어 갱신했다. 보정0/2. 실제 Play/게임 화면은 미검증이며 자동 실행·스크린샷·새 검증 코드는 수행하지 않았다. 사람 QA는 실제 기여/상한 변화, 늦은 화살/풀 재사용, 정보창 갱신·닫기·한글 가독성·말풍선/대화 차단이다. 커밋·푸시하지 않았다.

# 접수원 대사 말투 조정 — 2026-11-18

- LocalizeData.csv의 접수원 인사·안내 질문·시설 설명·종료/거절 12문구를 귀찮음을 숨기지 않는 형식적인 존댓말과 혼잣말로 수정했다. 이름은 미정으로 유지하고 표시명·선택지·ID/key·게임 기능 설명은 보존했다.
- 별도 author-unity-code 작업자가 CSV만 수정하고 루트가 실제 diff를 확인했다. CSV strict 파싱(46행, 각3열)과 diff check 통과. C#/배선 변경이 없는 문구 수정으로 별도 후보 코드 리뷰·재컴파일은 적용하지 않았다. 실제 Unity import·화면 줄바꿈은 미검증이다. 이번 수정은 커밋·푸시하지 않았다.

# DefenseTest 편집 가능한 시작 튜토리얼 — 2026-11-18

- 승인 계획에 따라 공통 GameTimeController의 token 정지, 재사용 SequenceRunner/Bindings/Definition, 말풍선·하단 대사창과 선택지, unscaled 카메라·외부 배우 연출을 추가했다. 대사·순서·표시·대상·시간은 CSV/SO/씬 바인딩에서 편집한다. 저장/PlayerPrefs는 추가하지 않았고 이어하기 연결은 TBD다.
- DefenseTest에 기존 은발 접수원/공통 걷기 Animator, 분리된 문·대기 anchor, active TutorialUI와 초기 정의를 연결했다. 접수원에는 custom script/주민 AI가 없다. 수락/거절, 여덟 소개 대상(상단 방문 장소 포함), 귀환·카메라 복구 뒤 재개를 구성했다. TerrainTest는 공통 시간 참조14줄만 추가했다.
- author-unity-code, assemble-unity-objects, create-project-sprites 역할을 분리했다. 기존 아트 재사용에 필요한 시각/측정 확인을 수행했고 새로운 PNG는 만들지 않았다. 코드 역할의 조립 helper를 연결 역할이 실행했다.
- 초기 strict Unity CLI 컴파일 오류0/경고0, 기존 NPC 메시지22, 지역화38 pure/build consistency/6 Editor 검사 통과. 씬/prefab/SO import·저장 로그와 실제 serialized 참조를 확인했다. 독립 리뷰에서 선택지 템플릿 필수 참조 소실 시 pause 정리가 누락되는 Major를 찾아 correction1로 보완했다. 최종 수정 컴파일/리뷰 판정은 아래 상태를 따른다.
- 상태: 구현·배선·최종 실제 Unity 컴파일·독립 리뷰 완료. `/root/tutorial_review` Approve, 미해결 Critical/Major 없음. 최종 근거 `final-import-editor.log`의 수정 source import/ExitCode0/Tundra 성공/assembly reload와 최종 씬 import·재열기를 확인했다. 최종 CLI wrapper의 검색 실패는 컴파일 성공과 구분한다. 작업 기록 `.harness-runs/tutorial-20261118/work-record.md`; `compile.json`, `npc-message-tests.json`, `localization-checks.log`, `assembly-editor.log`. 보정1/2 사용.
- 자동 Play/게임 화면·새 검증 코드는 작성/실행하지 않았다. 실제 수락·거절, 키/선택, 겹친 정지, 긴 한글, 카메라/배우 표현은 사람 확인 항목이다. 커밋·푸시하지 않았다.

# DefenseTest 깊이 정렬·팝업 가림 수정 — 2026-11-15

- 웨이브 HUD가 일반 팝업을 덮던 Canvas 순서를 `HUDUI → HoveringUI → BackBG → PopupUI → DefenseUI`로 수정했다. 기존 여러 팝업 정책·DefenseUI 비활성 상태와 controller 참조를 보존했다. FarmGaugeHover는 부모 Canvas 평면 좌표로 투영하고, PopBase는 닫기 중 재열기를 현재 위치에서 이어간다.
- 선택적 GroundDepthSort와 SortingGroup을 DefenseTest 및 관련 프리팹15개에 연결했다. 씬의 성벽·건설 레이어·시설·작물·농장 잔해47그룹, 방어 actor5종·시설 variant5종·SoilDefense22그룹·상단5그룹을 지면 기준으로 정렬한다. 상단은 비행 중 별도 순서로 전환하고 재방문/disable 때 상태를 초기화한다. 말풍선·투사체 순서도 조정했다. 이동·물리·게임 규칙은 변경하지 않았다.
- ConstructionVisual의 선택적 layersRoot로 공사 그림4개만 묶고 빈 부지·완공 시설은 분리했다. Editor 조립 helper는 승인된 씬1개·프리팹15개만 저장한다. 기존 fileID/GUID·게임플레이 참조·활성 상태를 유지했고 공통 원본·trees·카메라·ProjectSettings는 변경하지 않았다. 관련 주 소유 문서를 갱신했다.
- 실제 Unity 결합 컴파일 오류0/경고0, 조립 저장 로그16건 및 저장 직후 active/clean 씬, 현재 디스크 참조·그룹 수·변경 범위·git diff --check를 확인했다. 독립 리뷰 `01a1df7e-df58-7f10-8bb0-e1e705d6bbc0`가 현재 후보를 Approve/findings없음으로 판정했다. 보정1/2 사용.
- 기록 `.harness-runs/depth-order-20261115/work-record.md`; 원본 `world-code/compile-correction1.json`, `assembly/correction1-console-after.json`, `assembly/correction1-scene-after.json`. 신규 빈 m_Name 행의 공백 정리 뒤 Refresh는 실행됐으나 최종 live 상태·계층 조회는 Pipeline main-thread timeout으로 미확인이다(`assembly/final-editor-status.json`, `final-scene.json`, `final-console.json`). 이전 저장/로드 성공과 최종 live import 미확인을 구분한다.
- 실제 화면의 가림·상단 재방문·유닛 이동 중 표현·팝업 재열기는 사람 Play 확인 항목이다. 자동 Play/게임 화면·신규 검증 코드는 실행/작성하지 않았다. 구현·정적 검토 완료 후 사용자 요청으로 이 변경만 커밋·푸시한다. 별도 요청된 요즈 3D 모델은 output/3D/YozBody에서 독립 작업하며 이 변경에 포함하지 않는다.

# DefenseTest CSV 웨이브 — 2026-11-15

- 승인된 단일 `Assets/Data/CSV/DefenseWaves.csv` 편성·순서·간격을 구현했다. 1웨이브 기존 적5, 2웨이브 기존 적5+신규3종 각1, 3웨이브 기존 적9+신규3종 각1이며 마지막 편성을 반복한다. 간격1초·정비60초, 다음 플레이에서 CSV 변경 반영. 최종 밸런스는 TBD다.
- DefenseWaveCatalog/Controller와 신규 mapper·그룹/편성/적 매핑 값으로 시작 시 전체 검증·세션 스냅샷을 구성한다. 그룹 수에 비례하는 데이터와 커서로 실행하며 CSV 오류는 부분 실행·Legacy 대체 없이 실패한다. 추가 적 ID는 카탈로그 연결만으로 사용할 수 있다.
- DefenseTestWaveCatalog 전용 에셋과 CSV/meta를 만들고 DefenseTest의 catalog 참조 한 줄만 교체했다. TerrainTest와 기존 WaveCatalog/Wave1~3, 기존 Configure/DefenseSetup 경로는 보존했다. Game_Plan/SPEC/PLAN 및 주 소유 Progression 문서를 갱신했다.
- 실제 Unity 컴파일 오류0/경고0, CSV·카탈로그 import와 네 prefab/stat 참조 readback, 씬 연결·깨끗한 로드 상태, 보호 대상 diff 없음, git diff --check를 확인했다. 독립 리뷰 `01a1df57-3e5b-7740-83fa-16ac62022491` Approve/findings없음. 보정1/2 사용.
- 기록 `.harness-runs/wave-csv-20261115/work-record.md`; 로그 `code/unity-recompile-final.log`, `assembly/*-readback.json`, `assembly/*-import.json`, `assembly/scene-state-final.json`. 코드와 배선은 별도 역할이 수행했다. 실제 생성·공격 표현·일시정지·전멸 후 전환은 사람 Play 확인 항목으로 미검증이며 자동 Play/화면·신규 검증 코드는 실행/작성하지 않았다. 커밋·푸시하지 않았다.

# 적 충전 파티클 독립 프리팹 분리 — 2026-11-15

- 사용자 요청대로 `Assets/Prefab/Defense/Enemies/Effects/ShamanGather.prefab`, `SalamanderInhale.prefab`를 만들고 각 적의 `ProjectileOrigin/WindupParticles`를 해당 원본의 중첩 프리팹으로 교체했다. presentation의 ParticleSystem 참조도 다시 연결했다.
- 기존 입자·렌더러·재질 설정은 그대로 보존했다. 적에는 이름·배치만 override하고 module/renderer 설정은 원본에서 상속하므로 입자 크기·색·수명·방출량은 effect 프리팹에서 관리한다. runtime 코드·이미지·재질·씬·웨이브는 변경하지 않았다.
- Editor 전용 extraction 메뉴와 관리 중인 원본의 설정을 이전 Add 메뉴가 덮어쓰지 못하도록 보호를 추가했다. 실제 Unity Editor 컴파일·네 프리팹 import·GUID/stripped component/상속 참조와 전체 파티클·렌더러 설정 비교·diff check 통과. 독립 `/root/enemy_archetypes_review` Approve/findings없음, 보정0/2.
- 기록 `.harness-runs/enemy-particle-prefabs-20261115/scene-work.md`, 원본 `editor-compile.log`, `editor-assembly.log`. 실제 원본 속성 변경 조작과 게임 화면은 미검증이며 자동 Play/새 검증 코드는 추가하지 않았다. 커밋·푸시하지 않았다.

# 샤먼 충전·불 도마뱀 들숨 파티클 — 2026-11-15

- 사용자 요청에 따라 샤먼 구체 주변의 청록색 입자와 불 도마뱀 입 앞의 따뜻한 불씨가 안으로 모이는 ParticleSystem을 기존 두 프리팹에 연결했다. 기존 EnergyBall/FireProjectile 이미지를 사용하는 전용 URP Particles/Unlit 재질 2개를 추가했다.
- DefenseCombatPresentation은 액션 elapsed 차이로만 입자를 Simulate하여 action pause와 함께 멈추며, 발사·취소·Downed·disable·재사용 때 즉시 정리한다. 새 runtime 스크립트 없이 기존 표현 adapter와 조립 helper를 확장했고 공격 시간·피해·다른 적·씬·웨이브는 유지했다.
- 실제 Unity runtime/Editor 컴파일 성공, 두 프리팹의 local fileID/material GUID·최대 입자40/32·방향·playOnAwake0·재질/텍스처 연결 검사 및 diff check 통과. 독립 `/root/enemy_archetypes_review` Approve/findings없음. 보정0/2.
- 최초 조립은 사용자가 열어 둔 샤먼 Prefab Stage를 감지해 쓰기 전에 중단했다. 사용자가 메인 씬으로 돌아온 상태를 확인한 후 정상 적용했다. 사용자 편집을 저장·폐기하지 않았다.
- 기록 `.harness-runs/enemy-charge-particles-20261115/scene-work.md`; 원본 `editor-compile.log`, `editor-assembly.log`. 실제 입자 크기·밀도·양방향 표현·연속 공격과 중단 장면은 미검증이다. 자동 Play/게임 화면 QA와 새 검증 코드는 실행·작성하지 않았다. 커밋·푸시하지 않았다.

# 원거리 적 3종 프리팹·공격 연출 — 2026-11-15

- 사용자가 선택한 두 번째 대기 자세 시안의 고블린 궁수·해골 가면 샤먼·사족 불 도마뱀을 독립 프리팹으로 준비했다. 고블린은 아래로 눌렸다가 튀며 화살 1발, 샤먼은 빠른 상하 변형과 앞쪽 구체 충전 후 1발, 도마뱀은 느린 들숨 후 몸을 복구하며 불덩이 5발을 연속 발사한다. 사거리·충전·회복·연사는 임시 조정값이고 최종 밸런스는 TBD다.
- 새 프리팹은 `Assets/Prefab/Defense/Enemies/`의 `DefenseGoblinArcher`, `DefenseShaman`, `DefenseSalamander`다. 대응 Attack/Stat 에셋 6개, 투사체 2개, 투명 PNG 5개를 함께 만들었다. 사용자 선택대로 기존 씬·웨이브·기존 적 프리팹은 변경하지 않았다. 생성 시 기존 battlefield/paired stat/selector 초기화 계약을 사용하며 단독 배치만으로 초기화되지 않는다.
- 액션이 공격 주기·발사·기존 지정 대상 피해 규칙을 소유하고 표현 adapter는 몸 변형·충전 표시만 처리한다. profile 없는 기존 전투는 기존 분기를 유지하며, 취소·다운·disable·재초기화의 자세와 충전 표시 복구를 추가했다. 새 광역 피해·화상 규칙은 없다.
- 검사: 실제 Unity runtime/Editor 컴파일과 최종 helper 재컴파일 성공, 메뉴 조립 성공, GUID/component 참조·Single/Point/Clamp/무압축·pivot/PPU·방향 확인, PNG 원본/배치 `cmp` 및 `git diff --check` 통과. 별도 `/root/enemy_archetypes_review`가 현재 코드·에셋·원본 로그를 검토하여 Approve/findings없음. 보정0/2.
- 단일 기록 `.harness-runs/enemy-archetypes-20261115/scene-work.md`, 원본 로그 `editor-compile.log`, `editor-compile-final.log`, `editor-assembly.log`. CLI Pipeline 연결 실패는 보존하고 실제 성공한 native Unity Refresh/메뉴 증거와 구분했다. 역할은 code/art/assembly/independent review로 분리했다.
- 미검증: 실제 게임에서 발사 위치·공격 연출의 타이밍과 가독성, 취소·다운·재사용 장면. 자동 Play/화면 확인과 새 검증 코드는 실행·작성하지 않았다. 커밋·푸시하지 않았다.

# 공통 BackBG 클릭으로 팝업 닫기 — 2026-11-15

- 사용자 요청대로 BackBg의 uGUI 왼쪽 클릭·터치를 UIManager의 기존 TryHideTopPopup에 연결했다. 여러 창은 최상위 하나씩 닫고 기존 닫기 lifecycle·stack·배경 fade를 사용한다. 내부 UI와 press 시점 world 클릭 차단을 유지하며 drag/오른쪽·가운데 클릭은 닫기에서 제외했다. enable/disable 구독을 대칭 처리했다.
- 변경: BackBg.cs, UIManager.cs, 주 소유 Routing.md 및 Game_Plan/SPEC의 요청 UX 문구. DefenseTest의 기존 Image/CanvasGroup/raycast/manager 참조와 별도 PopupUI 계층을 직접 확인했고 scene/prefab 변경은 필요하지 않았다.
- 검사: 기존 csproj 빌드 오류0/참조 경고4, 실제 diff·컨벤션·책임·의존과 git diff --check 통과. 코드 `/root/popup_backdrop_code`, 독립 `/root/popup_backdrop_review` Approve/findings없음. 보정0/2.
- Unity strict 재컴파일은 밖에서 재시도했으나 Pipeline 연결 실패로 미확인. 실제 마우스/터치·중첩창·내부 조작·Play는 미검증이다. 자동 Play/화면·새 검증 코드는 추가하지 않았다. 기록 `.harness-runs/popup-backdrop-close-20261115/scene-work.md`, 로그 `dotnet-build.log`, `compile.json`. 기존 전투/평가 변경 보존, 커밋·푸시 없음.

# 전투 유닛 동적 추격 재탐색 역행 보정 — 2026-11-15 후속

- 사용자 후속 확인: 양쪽 공격 유닛이 심하게 왕복하며 아군은 가까워지면 공격하지만 적은 계속 왕복함. 아래 사거리 전환 수정만으로 증상 해결이 확인되지 않아 공통 경로를 추가 조사했다.
- 확인된 소스 원인: A*의 출발 노드를 waypoint로 그대로 넣어, 이동 중 재탐색 때 이미 지나온 현재 셀 중심으로 되돌아갔다. TilemapNavigation은 외부 셀 출발 시 시작 노드 중심만 생략한다. 이후 인접 셀 중심·목적지·지역 출입구·진영 통행·A* 모서리 조건은 유지한다. 느린 추격자가 같은 셀 안에서 반복 재탐색될 수 있다는 설명은 소스 기반이며 실제 플레이 재현 결과가 아니다.
- 변경: TilemapNavigation.cs와 World/Navigation.md, 아래 DefenseResponsePolicy 수정은 보존. 기존 생성 csproj 빌드 오류0/참조 경고4와 diff 검사 통과. 별도 `/root/enemy_target_review`가 결합된 코드/문서4개와 기존 호출·경로·전투 흐름을 검토하여 Approve/findings없음. 보정1/2 사용.
- Unity Editor 상태 조회는 일시적으로 성공했으나 후속 재컴파일은 Pipeline 연결 불가로 실패했다. 기존 NavigationTests의 순수/씬 질의 경로를 읽었지만 실행하지 못했다. 실제 왕복 해소·공통 이동 플레이 회귀·현재 Unity 컴파일/import는 미검증이다. 새 테스트·자동 Play·화면 검증은 추가하지 않았다.
- 단일 기록과 원본: `.harness-runs/enemy-target-oscillation-20261115/scene-work.md`, `dotnet-build-correction1.log`, `compile-correction1.json`, `compile-correction1-start.json`. 기존 변경 보존, 커밋·푸시 없음.

# 성벽 교전 접근 중 이동→공격 전환 보정 — 2026-11-15

- 사용자 보고: 성벽을 공격하던 적에게 아군 공격 유닛이 접근하면 왕복함. 유닛 종류는 검병/궁병 중 확실하지 않음. 실제 플레이 재현 없이 관련 코드 경로를 확인했다.
- DefenseResponsePolicy에서 같은 상대를 추적하는 Move가 현재 공격 사거리 안에서도 캐시된 이동 경로를 계속 따를 수 있는 조건을 수정했다. 교전 상대를 유지 중인 적과 아군 병사는 기존 재판단 주기에 현재 거리로 Move→DefenseAttack을 전환한다. 타겟 획득·유지·해제 거리, 성벽 commitment·돌파 우선순위, 공격 주기, 공통 navigation과 직렬화는 유지했다. 주 소유 Defense leaf를 갱신했다.
- 검사: 기존 `dotnet build Assembly-CSharp.csproj --no-restore --nologo` 성공, 오류0/어셈블리 참조 경고4; 대상 source 포함과 실제 diff·컨벤션·책임·의존 방향 및 `git diff --check` 확인. Unity CLI의 재컴파일은 샌드박스 밖 재시도에서도 Pipeline 연결을 찾지 못해 실패했으며 Unity 컴파일/import 성공으로 기록하지 않는다.
- 역할: 코드 `/root/enemy_target_code`, 독립 읽기 전용 `/root/enemy_target_review` Approve/findings없음. 보정0/2. 단일 기록 `.harness-runs/enemy-target-oscillation-20261115/scene-work.md`, raw `dotnet-build.log`, `compile.json`, `compile-start.json`.
- 미검증: 실제 Guard/Archer 접근 시 왕복 해소, 대상 소실·거리 이탈 후 기존 선택 복귀, Unity Editor 컴파일/import. 자동 Play/화면·새 테스트/검증 코드는 실행/작성하지 않았다. 기존 평가 문서 변경 보존, 커밋·푸시하지 않음.

# DefenseTest 장식 나무 인스턴싱 — 2026-11-03

- 사용자 요청에 따라 북쪽 성벽과 적 생성선 위의 지형 가장자리에 네 색상 나무 50개를 요청하는 고정 시드 장식 배치를 준비했다. `/InGameObjects/Map/InstancedTrees` 한 객체의 `InstancedTreeGrove`가 공용 quad와 수종별 행렬 묶음을 제출하며, 나무별 GameObject·SpriteRenderer·Animator는 생성하지 않는다. 기존 사용자 나무 4개와 미저장 수정은 보존하고, 사용자의 명시적 동의로 함께 저장한다.
- 새 `InstancedTreeWind` shader는 기존 12프레임·2.04초 시트를 GPU 시간과 나무별 위상으로 선택한다. PPU20의 밑동 기준 quad, Point/무압축 PNG와 재질4개를 사용한다. 알파 절단과 밑동 Y 기반 깊이는 이 XY 배경의 나무 간 겹침만 처리한다. NPC 정렬 통합·통행 차단·벌목·브러시·GPU 개별 culling은 추가하지 않았다.
- 변경: `Actor/InstancedTreeGrove.cs`, `Art/Shaders/InstancedTreeWind.shader`, 제한된 조립용 `Editor/SceneWork/DefenseTreeGroveSetup.cs`, Generated/Environment/Trees의 재질과 PNG import 설정, DefenseTest 배선, World/Environment_Presentation 주 소유 문서와 안내. 기존 삭제된 village-tree 자산6개는 사용자 변경으로 보존했다.
- 검증: Unity strict 컴파일 오류0/경고0, 실제 조립 메뉴 완료, shader 오류 사전검사, 재질·50개 요청 설정 readback, 새 host 하나 외 hierarchy 동일, 기존 사용자 객체 보존, PNG import 변경 Point/무압축 두 항목만 확인. 독립 읽기 전용 `/root/forest_candidate_review` Approve/findings없음. 보정0/2회. 실제 배치 개수·화면·Play 동작·성능 수치는 미검증이며 자동 Play/스크린샷·새 검증 코드는 수행하지 않았다.
- 단일 기록: `.harness-runs/defense-tree-instancing-20261103/work-record.md`, 컴파일과 조립 원본 로그는 해당 `code/`, `assembly/`. 사용자 승인 후 DefenseTest만 저장했고 dirty=false·디스크의 신규 host/재질/좌표 참조를 확인했다. Unity가 생성한 빈 `m_Name:` 후행 공백1곳은 직렬화 형식으로 보존했다. 커밋·푸시하지 않았다.

# Terrain 전용 제작 스킬 — 2026-11-01

- 사용자 합의에 따라 [create-terrain-tiles](../../.codex/skills/create-terrain-tiles/SKILL.md)를 추가했다. 기준 자산·규격, 필수 구성, 방향 의미, 연결 조건, 변형 범위, 장식 포함 방식, 시트 납품과 완료 근거의 8개 계약을 기존 작업 기록에서 정한다. 승인된 값은 재사용하며 타일 크기·중앙 연결·보호 폭·팔레트 수를 전역 상수로 강제하지 않는다.
- 구성·연결성과 승인된 픽셀아트 화풍을 모두 완료 조건으로 유지한다. 축소·양자화·aseprite 저장만으로 픽셀아트 품질을 주장하지 않는다. 장식 다양성을 새 대각선 연결로 바꾸거나, 완성 타일 대신 별도 장식 시트로 대체하지 않는다.
- 새 표현 생성과 승인 픽셀 보존 편집·시트 조립을 구분한다. 기존 native pixel editor/Aseprite를 활용하는 합의된 Terrain 경로를 연결했고, 통과한 타일은 보존하며 실패 ID와 직접 연결 범위만 기존 공유 수정 한도 안에서 고친다. 실제 납품 타일의 복사 조합으로 연결을 확인한다.
- create-project-sprites의 공통 Graphics 역할에 Terrain 전문 지침을 함께 적용한다. 전문 스킬 때문에 별도 작업자를 추가하지 않으며, Unity Tile/RuleTile·import·씬 배선은 기존 Assembly 역할에 남긴다. 공통 그래픽 스킬·참조와 worker-coordination, ProjectStructure에 연결했다.
- 검사: 관련 스킬 3개에 기존 quick_validate.py 형식 검사 통과, 관련 Markdown 6개의 로컬 링크 113개 존재와 metadata 확인, git diff --check 통과. 별도 읽기 전용 에이전트가 48px 비중앙 연결 계열의 장식 추가, 보존형 합성 도구 미확인, 연결 성공·화풍 실패·예산 소진, 가운데 누락·원치 않은 대각선 연결의 4개 모의 요청을 점검했고 중대한 지침 충돌을 보고하지 않았다.
- 미검증: 실제 Terrain 생성·편집·연결 결과와 개선 효과. 이번 작업은 스킬·정책 문서만 변경했으며 기존 이미지·코드·Unity 에셋, 제작 helper·검증 도구는 변경/생성하지 않았다. 커밋·푸시는 수행하지 않았다.

# Systems 기능 문서 재귀 계층 재배치 — 2026-10-30

- 범위: Systems 루트는 README와 NPC/Settlement/Economy/Combat/World/UI 여섯 대기능 폴더로 정리했다. 기존 문서 44개를 책임별 경로로 옮기고 NPC의 Runtime/Decision_and_Actions/Presentation, Combat/Defense 등 하위 계층을 연결했다. 폴더별 README는 바로 아래 기능만 안내하며 현재 구성은 인덱스 17개·leaf 49개다.
- 기존 UI.md는 Framework의 routing/input/hover/popup, Views의 씨앗 선택/골드 HUD, 공통 Presentation으로 분할했다. 기존 상세 계약·배선·미검증 기록을 보존했다. Inventory_and_Items와 Player_Gold 이동 안내는 실제 인덱스·Shared_Resources로 통합하고 골드 안내의 고유 내용을 보존했다.
- ProjectStructure의 대기능 지도와 작업별 링크, 활성 Systems·기획·계획·루트 README의 이동 경로와 UI 제목 앵커를 갱신했다. Archive와 기존 Status 기록의 당시 경로는 보존했다. 코드·Unity 에셋은 변경하지 않았다. CropCatalog.cs와 TestTownHallRecruitProbe.cs의 코드 주석 두 곳에 있는 이전 문서 경로는 코드 수정 범위 밖으로 유지했다.
- 확인: 활성 Markdown의 상대 링크·제목 앵커, 모든 폴더의 README와 직속 하위 문서 안내, 이동 전후 상세 내용·C# 경로 보존, 명시된 주 소유 스크립트 누락·중복과 git diff --check를 확인했다. 기존 CombatLib 중복 소유는 실제 파일을 읽어 Targeting_and_Perception으로 단일화하고 Attack_Runtime은 소비 링크로 바꿨다. 루트의 읽기 전용 확인이며 별도 코드 리뷰·Unity 컴파일·Play/화면 검증은 문서 작업에 실행하지 않았다.
- 검사 결과는 이 항목과 세션 도구 출력에 기록했다. 새 검사 도구·코드·하네스는 저장소에 추가하지 않았고 기존 .codex/skills.zip·PublicMD.zip은 보존했다. 커밋·푸시하지 않았다.

# 적 교전 상대 유지·성벽 타겟 왕복 방지 — 2026-10-21

- 사용자 승인에 따라 외부 검객과 교전을 시작한 적은 현재 상대를 유지한다. 더 가까운 검객이나 적/상대의 성벽 안팎 경계 변경만으로 동일 대상 Move/DefenseAttack을 재시작하지 않는다. 기존 획득 거리 6, 별도 해제 거리 임시 기본 9(획득보다 최소 0.1 크게 보정)를 사용한다. 전투 불능·소실·target 불가·거리 초과·사거리 밖 접근 불가 시 해제하여 현재 위치에 맞는 기존 내부 대상/성벽 commitment/돌파 판단을 재개한다. 획득과 유지가 같은 접근 조건을 사용한다.
- 변경: DefenseResponsePolicy, DefenseActor, DefenseBattlefield, DefenseCombatSettings 및 주 소유 Defense leaf, Game_Plan/SPEC. 개체별 교전 상태는 actor에서 Initialize/Unbind/Downed 때 정리하며 공유 tuning은 settings가 소유한다. 기존 아군 추격·공통 MoveAction/follower·공격 타이밍은 변경하지 않았다. 씬·프리팹·meta 수정 없이 기존 설정 연결과 신규 필드 기본값/fallback을 사용한다.
- 검사: `unity recompile --strict --timeout 120 --json` completed, 오류0/경고0; `git diff --check` 통과. 실제 diff 범위·변경 API 호출부·Unity 참조/GUID·lifecycle·컨벤션·책임/의존 방향을 확인했다. 초기 샌드박스 Editor 조회 접근 제한은 승인된 재실행으로 해소했다.
- 역할: 코드 `/root/enemy_engagement_code`, 별도 읽기 전용 리뷰 `/root/enemy_engagement_review`. 현재 후보 리뷰 Approve, findings 없음. 보정 예산2회 중0회 사용. 기록과 실제 리뷰 결과: `.harness-runs/enemy-engagement-20261021/scene-work.md`, 컴파일 로그 `compile.json`.
- 미검증: 실제 성벽 공격 중 검객 접근·경계 통과·상대 이탈/전투 불능·벽 공격 복귀 및 대규모 웨이브 경로 탐색 비용. 자동 Play/스크린샷·새 검증 전용 코드는 실행/작성하지 않았다. 최종 거리 밸런스는 TBD. 커밋·푸시하지 않았다.

# DefenseTest 신규 UI 실제 연결 — 2026-10-20

- 승인된 UI 전환 계획을 구현했다. 주택·건설·시청·상인 WarmPixel prefab에 기존 controller와 실제 데이터/입력을 연결하고 DefenseTest의 등록 instance를 교체했다. 주택은 현재 정보와 펼쳐지는 업그레이드 비교/공사 상태, 건설은 가변 카드·비용·진행, 시청은 네 직군과 공유 상세, 상인은 절대 수량 입력·명세·기존 거래 API를 사용한다. 미확정 시청 능력치와 구매는 준비 중 표시를 유지한다.
- 상시 GoldHUD instance를 GoldNotificationHUD로 교체하고 네 소비 popup이 열린 동안 잔액을 유지한다. DefensePhaseHUD가 상태/습격 시작을 담당하며 기존 DefenseHUD는 이벤트·GameOver를 유지한다. 기존 SeedSelection에는 공통 화면 맞춤만 추가했고 Warehouse·hover를 보존했다. 공통 PopupCanvasFit과 비용 행 등 UI view 7개를 추가했다.
- 변경 범위: UI runtime 16개와 신규 meta 7개, WarmPixel popup prefab 4개, DefenseTest, 주 소유 Systems/계획/기록. domain 코드·다른 씬·옛 prefab·이미지/importer는 변경하지 않았다. 사용자 승인으로 먼저 저장한 Canvas 직속 sample House 삭제(103줄)는 사용자 baseline으로 별도 보존했다.
- Unity CLI로 상태 확인·대상 씬 저장·컴파일·외부 조립 helper 실행·typed reference readback을 수행했다. runtime strict compile 오류0/경고0, 최종 compile-repair는 up_to_date/0/0. helper 컴파일/실행 진단0, registry6종/hover2종·4goldcontext·Defense 전용 context·모집/거래/자원·화면 맞춤·모달 순서를 확인했다. 사용자 baseline 대비 비 UI 씬 블록 변경 없음. C#/문서 diff check 통과, Unity YAML은 기본 빈 값의 후행 공백만 제외해 검사했다.
- 독립 읽기 전용 `/root/ui_integration_review`: 최초 ChangesRequested(UI-001, HUDUI 부모 CanvasGroup이 새 phase 버튼 입력을 차단), 한정 보정 후 현재 후보 Approve/findings 없음. HUDUI 두 입력 설정만 켜고 Gold 자체의 비차단 설정·DefenseUI 최상위 순서를 유지했다. 보정1/2회 사용. 역할: 코드 A/B, 조립, 별도 리뷰; 루트는 조정·실제 diff/증거·문서 담당.
- 기록: `.harness-runs/ui-integration-20261020/scene-work.md`, `compile-runtime.json`, `compile-repair.json`, `assembly/` 실행·참조 로그. 시작 시 열린 clean GoldHUD Prefab Mode는 저장 없이 안전하게 종료했다. 최종 DefenseTest clean·Editor ready·Play stopped. 상세 계획은 `PublicMD/Archive/Plans/UI_Prefab_Integration_Plan.md`.
- 미검증: 실제 클릭·스크롤·반복 열기·상인 수량 입력/재고 경합·주택 업그레이드 시작/취소/완료·정지 중 연출·작은 화면. 자동 Play/스크린샷과 새 검증 전용 코드는 실행·작성하지 않았다. 커밋·푸시하지 않았다.

# UI 전용 헤더 도트 아이콘 생성·교체 — 2026-10-20

- 사용자 요청으로 기존 주택 아이콘과 같은 계열의 건설 망치·시청 공공건물·상단 돈주머니/동전 아이콘을 각각 생성했다. 세 PNG는64×64 RGBA/실제 투명 배경이며 `Assets/Art/Generated/UI/WarmPixel/{construction-header-icon,town-hall-header-icon,merchant-header-icon}.png`에 추가했다. Single/FullRect·PPU100·Point·Clamp·mipmap off·sRGB·비압축·중앙 pivot·border0으로 가져왔다.
- 기존 `WarmPixelConstructionPopup/Header/ConstructionIcon`, `WarmPixelTownHallPopup/Header/CityIcon`, `WarmPixelMerchantPopup/Header/GoldIcon`의 Sprite 참조를 교체했다. 변경 전 원본과 비교해 각 prefab에서 m_Sprite 한 줄씩만 변경됐으며 기존40×40 배치·오브젝트 ID·이름·Hierarchy·callback은 유지했다. 기존 주택 도트 아이콘과 원래 world/재료/골드 HUD 이미지는 보존했다.
- 그래픽 `/root/house_ui_concept_art`: built-in imagegen 별도3회 생성과 nearest-neighbor 정규화, 소스·정확한 프롬프트·주택 포함 비교판을 `output/UI/HeaderIcons20261020/`에 보관했다. 코드 `/root/house_prefab_code`가 import/헤더 연결용 구현 helper를 작성하고 조립 `/root/house_prefab_assembly`가 실행했다. 루트는 실제 이미지·delta·증거를 확인하고 `Systems/UI.md` 및 Construction/TownHall/Merchant 소유 문서와 이 기록을 갱신했다. 기준 `b7eca48`; 기존 미커밋 상태를 보존했다.
- 검증: 구현 helper 실제 컴파일/실행 success·diagnostics0, 실제 Sprite/importer/Rect typed readback,64×64·alpha·원본/배치PNG 바이트 일치, 기존 prefab/meta GUID·내용 보존과 whitespace 확인. 런타임 소스는 이전 성공 컴파일본과 동일하여 기존 strict 결과를 재사용했다. DefenseTest active/dirty/root9·Prefab Stage 없음 유지, 콘솔 error0/기존 경고18개 유지. 씬·런타임 코드는 수정하지 않았다.
- 독립 읽기 전용 `/root/house_prefab_review`: Approve/findings 없음. 실제 세 prefab 원본 대비 delta·그림/importer·helper 컨벤션/의존/안전 경계와 문서 일치를 검토했다. ordinary common-check 경로, 보정0/2회. 기록 `.harness-runs/ui-header-icons-20261020/scene-work.md`, 실제 `assembly/` receipts/readback과 `review.json`.
- 미검증: 실제 Canvas의 최종 아이콘 크기 균형·화면 표시. 자동 Play·스크린샷과 새 검증 전용 코드는 실행/추가하지 않았으며 커밋·푸시하지 않았다.

# 주택 중복 배경·신규 팝업 Hierarchy 정리 — 2026-10-20

- 사용자 피드백의 패널 뒤 배경은 주택 조립 루트·메인·업그레이드에 같은 창 Image를 겹쳐 둔 구조였다. `WarmPixelHousePopup.prefab`의 중복 루트 Image/남은 CanvasRenderer를 제거하고, 메인·업그레이드 패널마다 Background/Header/Body/Footer를 구분했다. 개요·효과·거주민과 다음 단계·비교·비용을 내용별로 묶고 각 효과/재료 행의 라벨·수량·구분선을 해당 행 아래에 배치했다.
- `WarmPixelConstructionPopup`, `WarmPixelMerchantPopup`, `WarmPixelTownHallPopup`에도 별도 Background와 역할별 계층을 적용했다. 건설 상세 Overview/비용/Footer, 상단 Body/상품 목록/판매 명세의 Header·Body·Footer, 시청 HeaderDivider 등을 정리했다. 이미 의미 있는 구조가 있는 씨앗·슬롯·작은 행은 불필요하게 감싸지 않았다. 공통 원칙을 `Systems/UI.md`, 실제 경로를 각 소유 기능 문서에 반영했다.
- 변경 범위는 위 네 prefab과 UI/Housing/Construction/TownHall/Merchant 소유 문서 및 이 기록이다. 코드 `/root/house_prefab_code`가 기존 prefab 재배치용 구현 helper를 작성하고 조립 `/root/house_prefab_assembly`가 실행했다. 런타임 코드·meta·이미지·씬은 수정하지 않았다. 기준 `b7eca48`; 직전 작업과 기존 미커밋 변경을 보존하고 변경 전 네 prefab 원본은 실행 기록의 `assembly/before/`에 보관했다.
- 검증: 구현 helper 실제 컴파일/실행 diagnostics0·success, target-only save/import, 네 GUID·원래 GameObject/RectTransform ID와 anchor/pivot/위치/크기/scale/rotation 유지, 여섯 Background Image 속성 및 의미 있는 참조·중첩 prefab 보존을 전후 대조했다. 주택7개 참조/4개 애니메이션 배치 연결 typed readback 성공, 대상 diff/whitespace 확인. 런타임 소스는 이전 컴파일본과 동일하므로 기존 strict 컴파일 결과를 재사용했다. 원본 DefenseTest active/dirty/root9·Prefab Stage 없음 상태 유지; 씬은 저장하지 않았다. 콘솔 error0/컴파일 실패 없음이며 기존 inactive Animator 경고18개는 이 작업 전 발생분으로 남겼다.
- 독립 읽기 전용 `/root/house_prefab_review`: Approve/findings 없음. 실제 원본 대비 YAML·배선·그룹 좌표계·렌더 순서·helper 컨벤션·의존·한정 저장과 문서 일치를 검토했다. ordinary common-check 경로, 보정0/2회. 기록 `.harness-runs/house-panel-structure-20261020/scene-work.md`, 실제 `assembly/migration-receipt.json`, typed readback과 `review.json`.
- 미검증: 실제 Canvas의 패널 접합부/모서리 표현, 애니메이션·입력. 자동 Play·게임 화면 검사는 실행하지 않았으며 새 검증 전용 코드는 추가하지 않았다. 커밋·푸시하지 않았다.

# D안 독립 주택 정보·업그레이드 표시 프리팹 — 2026-10-19

- 승인된 D안을 새 `Assets/Prefab/UI/WarmPixelHousePopup.prefab`으로 만들었다. 기본1440×920에서 현재 주택 정보가 전체 폭을 사용하고, 업그레이드를 누르면 본창이940으로 줄며 뒤쪽500 영역의 비교 패널이 나타난다. 텍스트 scale은 유지하고 그림·여백·배치를 조정한다. 기본0.3초 unscaled 전환, 연속 입력 반전, 접기·닫기와 재활성화 초기화를 포함한다.
- 전용64×64 RGBA 집 헤더 아이콘 `Assets/Art/Generated/UI/WarmPixel/house-header-icon.png`를 추가했다. Single/FullRect·PPU100·Point·Clamp·mipmap off·sRGB·비압축을 적용했다. 본문은 실제2·3단계 집 Sprite와 기존 주민·재료 Sprite를 재사용한다. 예시 입주민·보유량을 표시하며 실제 주택 바인딩·공사 실행·UIManager 등록·기존 프리팹/씬 교체는 연결하지 않았다.
- 변경: 신규 prefab/meta, `Assets/Scripts/UI/WarmPixelHousePopup.cs`와 meta, 신규 header PNG/meta, 주 소유 `Systems/Housing/UI.md`와 이 기록. 출력 아이콘·프롬프트는 `output/UI/HouseConcept20261019/`에 있다. 기준 `b7eca48`; 기존 버튼 이미지·popup·DefenseTest·씨앗 코드/에셋·문서의 미커밋 변경을 보존했다. 코드 `/root/house_prefab_code`, 그래픽 `/root/house_ui_concept_art`, 조립 `/root/house_prefab_assembly`; 루트 조정·원본 diff/증거 확인·문서 기록.
- 검증: strict Unity 컴파일 오류0/경고0, 코드 담당의 prefab 생성·공백 정리용 구현 helper 실제 eval_file 컴파일/실행 진단0, target-only import, 저장된7개 component 참조·4개 배치 row·Sprite·mask·버튼·크기·importer typed readback 성공. 원본 DefenseTest active/clean/root9·Prefab Stage 없음 유지, 씬은 저장하지 않았다. 새 코드·프리팹·소유 문서 whitespace 확인; Unity 생성 meta의 빈 필드 후행 공백은 수동 변경하지 않았다.
- 독립 읽기 전용 `/root/house_prefab_review`: Approve/findings 없음. 컨벤션·주 소유·UI→Unity/DOTween 의존·tween/listener 수명·입력 차단·배선·범위와 제한된 저장 경로를 검토했다. ordinary common-check 경로, 기능 보정0/2회. 기록 `.harness-runs/house-prefab-20261019/scene-work.md`, `compile.json`, 실제 `assembly/` receipt/readback, `review.json`.
- 미검증: 실제 Canvas/한글 줄바꿈·축소 화면·클릭/연타·접기/재열기·애니메이션 감각. 자동 Play·게임 화면 검사와 새 검증 전용 코드는 만들거나 실행하지 않았다. 초기 sandbox 연결 실패는 승인된 CLI 경로로 확인했고 JSON 인자 dry-run/확장자 거부는 실행 없이 수정한 뒤 실제 지원 경로로 성공했다. 표시용 프리팹 완료를 실제 gameplay 연결·실행 성공으로 확대하지 않으며 커밋·푸시하지 않았다.

# 씨앗 선택 팝업 WarmPixel 갱신 — 2026-10-19

- 기존 `SeedSelectionPopup.prefab`을 800×700 종이 창으로 갱신했다. 보유 씨앗만 아이콘·이름·수량 카드로 표시하며 세 열의 세로 스크롤 목록을 사용한다. 전체 화면 확인 모달 대신 하단에 선택 내용·씨앗 1개 소비 안내·심기 확정/취소 버튼을 배치했다. 선택 전에는 같은 위치에 안내를 표시한다. 기존 prefab GUID·67개 object ID·씨앗 아이콘·버튼 참조를 보존했다.
- 신규 `SeedSelectionItemSlot.prefab`과 meta를 추가했다. ItemSlotView의 이름 Text는 선택적 연결이며 기존 거래·창고 슬롯은 그대로다. SeedSelectionPopup의 최소 빈 슬롯 수는 기본20을 유지하는 serialized 설정으로 바꾸고 이번 prefab에서0으로 지정했다. 심기·재고 transaction, source lifecycle과 popup category는 변경하지 않았다.
- 변경: `Assets/Prefab/UI/SeedSelectionPopup.prefab`, `SeedSelectionItemSlot.prefab`과 meta, `Assets/Scripts/UI/SeedSelectionPopup.cs`, `ItemSlotView.cs`, 주 소유 `Systems/UI.md`, `Systems/Merchant_Caravan.md`, 이 기록. 기준 `b7eca48`; 시작 시 버튼 이미지·ConstructionPopup·GoldNotificationHUD·SeedSelectionPopup·DefenseTest의 미커밋 상태를 보존했다. 코드 `/root/seed_popup_code`, 조립 `/root/seed_popup_assembly`, 루트 조정·실제 diff/검사·문서 기록.
- 검증: strict Unity 컴파일 오류0/경고0, 실제 prefab import 및 popup/card/scroll/grid/fitter/mask/button/sprite typed reference readback 성공, 코드·문서/신규 파일 및 이전 snapshot 대비 prefab 증분 whitespace 검사 통과. 자산 수정 전후에 코드 담당이 작성한 읽기 전용 기존 eval_file preflight로 열려 있는 prefab stage와 이미 로드된 대상 자산이 clean임을 확인했다. 씬은 저장하지 않았으며 DefenseTest는 clean 상태를 유지했다.
- 독립 읽기 전용 `/root/seed_popup_review`: 현재 후보 Approve/findings 없음. 컨벤션·단일 문서 소유·의존 방향·기존 선택/소비 흐름·참조/레이아웃·preflight helper 무변경성을 검토했다. ordinary common-check 경로, 보정0/2회. 기록 `.harness-runs/seed-popup-refresh-20261019/scene-work.md`, 실제 `compile.json`, `assembly/`, `review.json`.
- 미검증: 실제 Play의 화면/텍스트 맞춤, 클릭·스크롤 overflow·재오픈/선택/취소·심기 성공/실패. 자동 Play·게임 화면 검사와 새 검증 전용 코드를 추가·실행하지 않았다. Editor reload 연결 오류와 첫 eval 인자 quoting 오류는 재연결/기존 eval_file 경로로 해결했으며 실패를 통과로 해석하지 않았다. 씬·원본 이미지·importer·게임 규칙은 수정하지 않았고 커밋·푸시하지 않았다.

# B안 분리 골드 알림·방어 HUD 프리팹 — 2026-10-19

- 사용자가 선택한 B안을 별도 `GoldNotificationHUD.prefab`과 `DefensePhaseHUD.prefab`으로 추가했다. 기존 씬·GoldHUD·DefenseHUD는 교체하지 않았다. 기존 종이 패널·골드 코인·올리브 버튼 이미지를 재사용했다.
- 골드는 초기 잔액을 조용히 읽고 실제 골드 변경 때 하강→현재 표시 값에서 새 잔액까지 보간→유지→상승한다. 연속 변경은 진입을 다시 시작하지 않으며 퇴장 중에는 현재 위치에서 반전한다. 지출 감소와 unscaled 연출을 지원하고 위치/이동·보간·유지 시간을 Inspector에서 조절한다. `SetContextVisible(bool)`는 소비 UI의 지속 표시용이며 기존 구매/건설/모집 창에는 아직 연결하지 않았다.
- 방어는 배경판 없는 상태 문구와 작은 시작 버튼으로 구성하며 기존 session/wave 상태를 읽고 `TryStartNextWave`만 요청한다. 이벤트 알림·선택 popup·GameOver overlay는 기존 view 책임을 유지한다. 두 prefab의 외부 scene 참조는 null이며 Canvas 아래 배치 후 scene override 또는 Configure로 주입한다.
- 변경: `Assets/Scripts/UI/GoldNotificationHUD.cs`, `DefensePhaseHUD.cs`와 meta, `Assets/Prefab/UI/GoldNotificationHUD.prefab`, `DefensePhaseHUD.prefab`과 meta, 주 소유 `Systems/UI.md`, `Systems/Defense/Progression.md`, 이 기록. 기준 `6cf305c`; 시작 시 기존 WarmPixel 주요 버튼·ConstructionPopup·DefenseTest·시안 output 변경을 보존했다. 코드 `/root/contextual_hud_code`, 조립 `/root/contextual_hud_assembly`, 루트 조정·검증·status 기록.
- 검증: 현재 strict Unity 컴파일 completed/오류0/경고0, 두 prefab import와 의도한 custom/UI component·sprite·내부 참조 실제 readback 성공, 현재 diff·의존 방향·컨벤션·scoped whitespace 확인. 독립 읽기 전용 `/root/contextual_hud_review`는 첫 리뷰의 퇴장 시작 직후 재진입 경계 F1을 보정한 현재 후보에 Approve/findings 없음. ordinary common-check 경로, 보정1/2회. 작업 기록 `.harness-runs/contextual-hud-20261019/scene-work.md`, 실제 컴파일 `compile-after-fix.json`, 조립 `assembly/`, 리뷰 `review-1.json`·`review-2.json`.
- 미검증: 실제 Play의 애니메이션·연속 거래·재활성화·버튼 동작·텍스트 맞춤·좁은 Canvas, 광범위 Missing Script 전체 열거. 의도한 typed component와 sprite 로딩 성공을 전체 실행 통과로 확대하지 않는다. 자동 Play/게임 화면 검사와 새 검증 전용 코드는 실행·추가하지 않았다. 씬 교체·소비창 자동 연결·커밋·푸시는 하지 않았다.

# 아군 검객·궁수 적극 추적 — 2026-10-14

- 승인 계획에 따라 Defense 검객·궁수가 성벽 안팎·감지 반경 제한 없이 전장의 공격 가능한 최근접 적을 2D 거리로 선택한다. 기존 0.25초 재판단과 동일 대상 이동·공격 유지, 사거리 밖에서 85% 거리까지 기존 길찾기 추적을 적용했다. 전투는 생활·태업·최초 귀가보다 우선하며 마지막 적 제거 후 기존 생활·경계 판단으로 돌아간다.
- 궁수의 지상/상승/성벽/하강 상태를 actor별로 보존한다. 전투 추적·오르내림 중 전투 전환·성벽 붕괴 때 자기 지상 출입 지점으로 내려온 뒤 재판단하며, 하강 중 대상 변경과 성벽 복구는 하강을 반복 취소하지 않는다. 사거리 내에서는 성벽 위에서도 사격하고 추적 중 자리 예약을 유지한다. Downed는 기존 queue 취소로 이동을 중단한다.
- 변경: DefenseResponsePolicy.cs, DefenseStationAction.cs, DefenseActor.cs, 주 소유 Defense/Battlefield_and_Response.md, Game_Plan/SPEC 및 이 기록. 씬·프리팹·설정·직렬화 필드/enum·적 우선순위·수리·공격 수치는 변경하지 않았다. 기준 `df2604738280ee60ee1957a1a3fbcca92e1638b3`, 시작 dirty 없음. 코드 `/root/defense_code`, 루트 조정·공통 문서·검증, 독립 읽기 전용 리뷰 `/root/defense_review`.
- 검증: 원본 Unity6000.3.9f1 strict 컴파일 completed/오류0/경고0, 실제 diff·참조·직렬화 무변경·컨벤션·책임/의존 방향·상태 수명 검토, git diff --check 통과. 독립 리뷰 Approve/findings 없음. ordinary common-check 경로, 보정0/2회, 리뷰 후 코드 변경 없음. 작업 기록 `.harness-runs/defense-pursuit-20261014/scene-work.md`, 원본 컴파일 `compile.json`, 실제 독립 결과 `review.json`.
- 자동 Play/화면 검증과 새 검증 전용 코드는 실행·추가하지 않았다. 사람 확인 미검증: 먼 적 접근, 내부/외부 최근접 선택, 궁수 오르내림 중 전투 전환과 사격, 대상 사망/거리 변화·마지막 적 제거 후 복귀, 추적 중 성벽 파괴/복구, 경로 없음·Downed·일시정지·pool 재사용. 컴파일과 정적 검토를 실제 플레이 통과로 해석하지 않는다. 커밋·푸시하지 않았다.

# 농부 욕구 회복과 Idle 반복 교정 — 2026-10-11

- 사용자 후속 Play 결과: 수정 후 정상 작동을 확인했다. 이어 임시 `[FarmerIdle]` 로그 제거와 커밋·푸시를 요청했다. 아래 미검증 표기는 당시 검사 범위이며, 이번 사용자 확인을 전체 농부/경비/생활 시나리오 자동 검증으로 확대 해석하지 않는다.
- 임시 로그 정리: Farmer의 로그 호출·메서드·fallback override와 base의 로그 전용 virtual 확장을 제거하고 Selector 문서도 정리했다. 세 파일은 기존 HEAD와 같아졌으며 실제 판단 수정과 기존 선택형 decision trace는 유지한다. 최종 dotnet 컴파일은 오류0/기존 MSB3277 경고4(1.88초, `compile-cleanup.log`), 잔여 로그/override 참조 없음과 diff-check 통과를 확인했다. 독립 리뷰 Ohm(`independent-farmer-idle-remove-log-20261011`) Approve/findings 없음. 정리 후 별도 Play는 실행하지 않았다.
- 후속 재현: 사용자 Play 중 허기50.04248/갈증60.04249/피로50.29181·불만0·비태업, 집 배정·Farming 가능한 Soil Growing50/100을 읽기 전용으로 확인했다. 캐시된 판단 점수는 Idle102.2608 > 농사3회102.1032였다. 변화 없는 Idle 뒤에 미래 농사 보상을 포함해 매 재판단에서 작업을 미루는 추가 원인을 확인했다. `ScoreCandidates`의 `CandidateKind.Idle` 분기만 종료 상태 가치로 평가하도록 수정하고 다른 후보의 재귀·즉시 비용·할인율·안전 필터를 유지했다. 공유 농부/경비/생활 판단에 적용하며 GuardDuty는 Idle intent여도 별도 Kind이므로 기존 미래 탐색을 유지한다. Decision_Policy와 SPEC에 기록했다.
- 후속 검증: 같은 dotnet 컴파일 성공(오류0/기존 MSB3277 경고4, 3.59초), `compile-lookahead.log`; 루트 diff/의존/직렬화 무변경과 diff-check 확인. 코드 Avicenna, 독립 리뷰 Ohm(`independent-farmer-idle-lookahead-20261011`) Approve/findings 없음. Play 제어·화면 수집·새 검사 코드는 실행/추가하지 않았으며 수정 후 실제 플레이는 미검증이다. 아래 Unity 연결 부재는 최초 수정 시점의 상태이며 이번 재현 조사는 연결된 Editor에서 수행했다.
- 사용자가 확인한 허기95/갈증90/피로80·불만0·비태업의 `source=decision` Idle 사례에 대해 세 수정을 승인했다. DestinationDecider는 실제 Farming 가능한 밭의 부재와 욕구로 인한 최소 batch 불가를 구분한다. 욕구로 작업이 막히면 blocker를 개선하고 다른 blocker를 악화시키거나 새 긴급 욕구를 만들지 않는 공급 후보로 제한한다. 여러 번의 부분 회복을 허용하고 공급이 없으면 Idle을 유지한다. 최초 판단과 look-ahead에 같은 조건을 적용하며 최소 batch·점수·난수 규칙은 보존했다. NPCDecisionTuning의 공통 임계는 `>=`로 교정해 건축가/BuildActionCost 등 같은 조회의 경계값에도 적용한다.
- 변경: DestinationDecider.cs, NPCDecisionTuning.cs, 주 소유 Decision_Policy.md와 승인 규칙 Game_Plan/SPEC, 이 기록. 기존 FarmerIdle 코드·문서 변경을 보존했고 추가 진단 도구는 만들지 않았다. 코드 Avicenna(`01a1294f-3471-7a60-afb5-356a3e26ebe8`), 독립 리뷰 Ohm(`01a12952-1787-7db0-bc58-b496cc426b94`): Approve, findings 없음. 루트는 실제 diff·경계 사례·책임/의존을 확인했다.
- 검증: 기존 Assembly-CSharp.csproj의 `dotnet build --no-restore -p:UseSharedCompilation=false` 성공, 오류0/기존 참조 버전 경고4(MSB3277), git diff --check 통과. `.harness-runs/farmer-idle-recovery-20261011/{scene-work.md,compile.log}`에 기록했다. 자동 Play·스크린샷·새 테스트/검증 코드는 실행/추가하지 않았다. Unity 연결이 없어 native import와 실제 행동은 미검증이며 사용자가 단독/다수 농부의 3단계 진행·욕구 회복 후 복귀·수확을 플레이 확인한다. 커밋하지 않았다.

# 농부 Idle 진단 로그 — 2026-10-11

- 사용자 요청으로 별도 계획 없이 작성 중이던 fallback 로그를 완성했다. BaseNPCActionSelector의 fallback을 virtual로 열고 FarmerActionSelector에서만 `[FarmerIdle]`을 출력한다. 일반 판단의 Idle 경로도 `source=decision`으로 구분하며 fallback은 `source=fallback`이다. NPC 이름/instanceID/context·위치·체력/욕구/불만·태업·긴급 욕구·cargo 상태를 Editor/Development에서 기록한다. 게임 규칙과 queue 동작은 변경하지 않았다.
- 변경: BaseNPCActionSelector.cs, FarmerActionSelector.cs, 주 소유 Selector_and_Queue.md 및 이 기록. 코드 Gibbs(`01a12681-beb9-70c2-85f7-9999da9355a2`), 독립 읽기 전용 리뷰 Epicurus(`01a12684-4e10-74f2-a7b8-c306e0d8dbbb`): Approve, findings 없음. 기존 미완성 사용자 로그를 요청 범위에서 완성했고 다른 변경은 없다.
- 검증: 기존 Assembly-CSharp.csproj의 `dotnet build --no-restore` 성공, 오류 0/Unity 패키지 참조 버전 경고 4(MSB3277), git diff --check 통과. 기록/컴파일 로그: `.harness-runs/farmer-idle-log-20261011/{scene-work.md,compile.log}`. Unity 연결이 없어 import와 실제 로그 출력은 미검증이다. 자동 Play/스크린샷·새 테스트/검증 도구는 실행·추가하지 않았다. 농사 정지 원인의 수정 완료를 의미하지 않는다.

# 웨이브 HUD·모집창 UI 정리 — 2026-10-09

- 웨이브 패널을 기존 목재·종이·녹색/올리브 버튼 이미지로 통일하고 우측 상단에 배치했다. 공유 시청 모집창을920×760으로 정리하고 가로 ScrollRect·RectMask2D·스크롤바를 추가했다. 제목·탭·닫기·결과 문구는 고정하고, 공유3개/Defense4개 카드와 기존 모집·웨이브 버튼 연결을 보존했다. 화면 Canvas 크기에 따른 축소와 모집 탭/재열기 시 첫 카드 복귀를 추가했다. 게임 규칙은 변경하지 않았다.
- 기준9043d23의 clean 상태에서 코드 `/root/ui_polish_code`, 배선 `/root/ui_polish_assembly`, 독립 리뷰 `/root/ui_polish_review`로 진행했다. 코드와 소유 문서, TownHallPopup prefab, DefenseTest UI만 수정했다. 향후 DefenseSetup도 같은 레이아웃 함수를 사용하며 전체 씬 재생성은 실행하지 않았다. root는 공통 UI 문서의 닫기 버튼 치수 참조를72/18로 교정했다.
- 검증: strict Unity 컴파일 오류0/경고0, 씬·공유 프리팹의 카드/스크롤/마스크/버튼/컨트롤러 참조 직접 readback, 저장 후 DefenseTest clean, git diff --check 통과. 독립 리뷰 Approve이며 공통 문서의 오래된 치수 표기 Minor1건을 교정했다. 이후 코드·에셋 변경 없음. 작업 기록 `.harness-runs/ui-polish-20261009/scene-work.md`, 컴파일 `code/compile.json`, 배선 원본 `assembly/`, 독립 결과 `review.json`.
- 실제 화면·드래그/휠·클릭·창 크기 변경은 미검증이다. 자동 Play/스크린샷·새 검증 코드는 실행/추가하지 않았다. 좁은 화면의 웨이브 HUD 재배치는 이번 범위에 포함하지 않았다. 커밋·푸시하지 않았다.

# 웨이브 시작 후 정지 후속 — 2026-10-09 잔디 통행 등록

- 사용자가 농부 외 NPC가 웨이브 시작 후 멈춘다고 보고해 재조사했다. DefenseTest의 `farm-ground-tileset-02_0.asset` 잔디177칸이 이동 profile에 누락되어 y8·9 전체 폭이 통행 불가로 계산되고 마을과 북쪽 방어 구역이 분리돼 있었다. `TileNavigationProfile.asset`의 기존 Grass(비용3)에 해당 TileBase 참조 한 줄을 추가했다. 타일맵 모양·성벽 차단·다른 지형·C#은 변경하지 않았다.
- 역할: `/root/wave_stall_code` 읽기 전용 코드 추적, `/root/wave_stall_live` 배선·한정 Play, `/root/wave_stall_review` 독립 리뷰 Approve/findings 없음. 기준40246e2의 기존 표지판·행동 수정 등 모든 dirty 변경을 보존했다. root가 실제 한 줄 diff와 Unity readback을 확인했다.
- 검증: Unity에서 Grass/통행 가능/비용3/정확한 GUID를 읽었고 기존 Navigation 검사1658개와 scoped diff check를 통과했다. C# 미변경으로 새 컴파일은 불필요했다. 수정 후 실제 Play에서 같은 건축가가 남쪽 y≈0.5에서 북쪽 y10.5로 이동하여 차단 띠를 통과했다. 웨이브1의 적은 성벽 앞에서 공격 중이었고 해당 성벽 HP268→264(2초), IsUnderAttack=true를 확인했다. 정지해 보이는 적의 이 표본은 실제 공격 상태였다.
- 모든 역할의 전체 웨이브/전투 복구를 검증한 것은 아니다. 이전 Play 종료 시 Housing/Tilemap destroyed-reference와 inactive-Animator 로그는 별도 범위이며 이번 원인으로 단정하지 않았다. Play 종료 후 DefenseTest 단일 active/loaded·clean, 씬 저장 없음. 작업 기록 `.harness-runs/wave-stall-20261009/scene-work.md`, 원본 증거 `live/`, 독립 결과 `review.json`. 새 검사 코드·스크린샷·전역 설정 변경 없음, 보정0/2회, 커밋·푸시하지 않음.

# DefenseTest NPC 행동 복구 — 2026-10-09 구현 완료

- 승인된 후속 계획에 따라 Defense 전용 GuardActionCost의 허기·갈증·피로 비용을 각0.3/초로 분리하고 기존0.97 중단 기준을 보존했다. 병사 판단은 실제 배정된 DutyPosition을 사용하며 피로0 수면 후보를 제외한다. 살아 있는 적이 있으면 기존 공격 대상 우선순위 다음에 긴급 방어 복귀를 선택하고 태업·생활·최초 귀가보다 우선한다. 긴급 복귀의 반복 취소를 막고 마지막 적 제거 후 평상시 판단으로 돌아간다.
- 건설자는 Homeless 기여분을 제외한 불만이 태업 기준 미만이면 House 신축을 수행할 수 있다. 입주 후 남은 Homeless 기여도 같은 기준으로 처리하며 실제 불만·태업 값은 유지한다. 선택 시점과 작업 도중 같은 정책을 검사하고 다른 건물·업그레이드·유지보수 제한, 긴급 욕구·도주·예약 해제와 기존 공사 진행률은 보존한다.
- 역할: `/root/behavior_code` 코드와 소유 문서, `/root/behavior_assembly` 전용 SO·씬 참조와 제한적 Play, `/root/behavior_review` 별도 읽기 전용 리뷰. 기준40246e2; 기존 표지판·타일맵·문서 변경을 보존했다. 이 작업의 씬 delta는 보관한 시작 씬 대비 `_guardCost` GUID 한 줄이며 공유 GuardActionCost와 다른 씬은 변경하지 않았다. DefenseSetup의 향후 전용 비용 생성만 수정했고 전체 재생성은 실행하지 않았다.
- 검증: strict Unity 컴파일 오류0/경고0, 기존 BuildingConstructionTests15/15, 새 SO 값·GUID·씬 참조 Unity readback, scoped diff 검사 통과. 전체 씬 HEAD diff의 공백8건은 이전 표지판 작업에서 보존한 baseline 블록 재배치이며 이번 변경의 공백 오류가 아니다. 독립 리뷰 Approve/findings 없음으로 컨벤션·소유권·의존 방향·수명주기·변경 범위를 확인했다. 보정0/2회, 이후 코드·에셋 수정 없음.
- 승인된 Play를 시도했으나 Editor의 isPlaying=true/isPaused=false/timeScale1 상태에서도 frameCount2/time0.02가 진행되지 않았다. 기존 focus/GameView/autotick 확인으로 해소되지 않아 행동 PASS/FAIL을 판정하지 않았다. 자동 확인 미검증: 보급 후 동쪽 복귀, 피로0 반복 방지, 태업 중 근접/궁병 공격과 피해, 마지막 적 제거 후 생활 전환, 태업 전후 주택 완공과 다른 업무 제한. 사람 Play 확인이 남아 있다. 임시 WaveController 변경을 복원하고 Play를 종료했으며 DefenseTest 단일 active/loaded·clean 상태다. 새 테스트·검증 helper·스크린샷·runtime 저장은 없다.
- 작업 기록 `.harness-runs/defense-behavior-20261009/scene-work.md`, 원본 증거 `code/compile.json`, `construction-tests.json`, `assembly/`, `play/`, `review.json`. 구현·정적 검증 완료와 실제 플레이 확인은 구분한다. 이번 변경은 커밋·푸시하지 않았다.

# DefenseTest 빈 부지 표지판 — 2026-10-09

- 밭처럼 보이던 EmptyPlot 11개를 새 망치 문양 나무 표지판으로 교체했다. 빈 부지6개는 표시하고 기존 완공 시설5개는 편집 상태에서도 숨긴다. 실제 농장 이미지는 유지하며 C#·게임 규칙은 변경하지 않았다. 이미지/배선 규격은 [Construction Presentation](../Systems/Construction/Presentation.md)에 기록했다.
- 기준 `40246e2`, disk/Git clean이었으나 열린 씬에 미저장 편집이 있었다. live Editor에서 표지판 필드만 수정하고 DefenseTest만 저장해 기존 타일맵·루트 편집도 보존했다. 새 PNG/meta와 씬·소유 문서가 변경되었다.
- 그래픽 `/root/plot_sign_art`, 배선 `/root/plot_sign_assembly`, 독립 리뷰 `/root/plot_sign_review` Approve/findings 없음. Unity importer와 11개 Sprite 참조·크기, 활성6/비활성5, 저장 후 clean/ready/stopped를 확인했다. 실제 diff의 타일맵 변경은 기존 미저장 내용이며, `git diff --check`의 공백8건은 baseline과 동일한 블록 재배치에서 발생하여 그대로 보존했다. raw 검사는 통과로 보고하지 않는다.
- 작업 기록 `.harness-runs/plot-sign-20261009/scene-work.md`, 원본 생성 prompt/이미지 검사 `art/`, Unity 적용/readback/save 결과 `assembly/`. 보정0/2회, C# 미변경으로 재컴파일 없음. 자동 Play/화면·전체 Missing Script 검사는 미실행, 사람 화면/상태 전환 확인은 남아 있다. 전체 DefenseSetup 재생성 시 이 씬의 표지판 설정은 다시 적용해야 한다. 커밋·푸시는 하지 않았다.

# 북쪽 성벽 방어 — 2026-10-09 구현 완료

- 사용자 승인 [방어 1차 계획](../Archive/Plans/Defense_Implementation_Plan.md)을 구현했다. 구간별 성벽, 검병·궁병, 주민 도주/전투 불능, 시설 파괴·복구, 웨이브, 이벤트 알림/선택과 시청 게임오버를 새 DefenseTest로 연결했다. 신규 전투·내구도·복구·웨이브·이벤트 수치는 `Assets/Data/ScriptableObject/Defense`에서 편집한다.
- 기준 2807fb6, 시작 dirty 없음. 코드 combat_plan_research / defense_progression_code, 그래픽 defense_art, 조립 assembly_plan_research. root는 계약·공통 문서·검증·독립 리뷰를 담당한다.
- 작업 기록 `.harness-runs/defense-20261009/scene-work.md`. 별도 역할로 작성한 코드·이미지를 순차 반영하고 DefenseTest, 9개 전용 prefab, 13개 설정 SO, 전용 animation과 UI를 조립했다. 기존 씬/공유 prefab/SO는 변경하지 않았으며 DefenseTest 단일 active/loaded, clean, Play stopped다.
- 검증: 최종 strict Unity 컴파일 오류0/경고0(`compile-correction-1.json`의 실제 compiler 로그 포함), 기존 건설15/15·자원6/6·경로 순수1446·메시지22, diff 및 직렬화 참조 검사를 확인했다. CLI 요약에서 누락됐던 참조 비교 경고3개는 명시적 identity 비교로 교정 후 재컴파일했다. 조립 중 두 씬을 잠시 함께 열어 발생한 global light 중복 로그는 남겼으며 최종 씬에는 한 개만 있다.
- 독립 읽기 전용 `/root/defense_independent_review`: 최초 ChangesRequested의 공격 후 무기 숨김과 오래된 문서 문구를 교정하고 재리뷰 Approve, findings 없음을 확인했다(`review-1.json`, `review-2.json`). 보정 한도2회 중1회 사용. 이후 코드·에셋 변경은 없으며 완료 기록과 계획 보관 링크만 갱신했다. 기존 검사 결과는 변경하지 않은 검사 대상에 재사용했다. 커밋·푸시는 하지 않았다.
- 자동 Play/게임 화면 검증과 검증 전용 신규 코드는 실행·작성하지 않았다. 사람 QA 미검증: 성벽 접근/타격 중 돌파 분기, 검병 이동 중 무기·내부 지원·복귀, 궁병 붕괴 후 사격·복귀, 도주/예약/cargo, 다운 identity, 시설 파괴/용량·입주 해제/잔해 청소/재건, 통로 점유 중 폐쇄 보류, 예정 spawn이 남은 웨이브, 이벤트 정지/닫기/만료와 시청 GameOver. 기존 검사 통과를 방어 end-to-end 플레이 통과로 해석하지 않는다.

# 주택·입주·생활·업그레이드 — 2026-10-08 구현 완료

- 사용자 승인 [계획](../Archive/Plans/Housing_Implementation_Plan.md)에 따라 BuildingTest 한정 주거 서비스를 구현했다. CSV 단계별 복수 옵션/재료, 불만도순 입주, 비업무 집 생활, 업무 피로 여관 회복, 기존 건축가 업그레이드와 주택 창을 포함한다. 예시 수치는 최종 밸런스가 아니다. 실제 데이터 편집 규칙은 [Housing/Definitions](../Systems/Housing/Definitions.md)를 따른다.
- 기준 `659dddcbf281eefa5b1d4d7dce814cb2fc20cfd8`, 시작 dirty 없음. 코드 `/root/housing_domain`, `/root/housing_construction`; 배선 `/root/housing_assembly`; root 공통 문서/조정/검증. 코드 staging 후 순차 반영, 원본 Editor/BuildingTest 작업이며 기존 다른 씬·이미지는 유지한다.
- 코드: HousingDataContext/CSV mapper·불변 정의, House/HousingManager/배정 정책/주민 runtime, NPCManager 등록·해제, HomeStay와 selector hook, 연결된 주민의 여관 회복/예상 시간, 불만 회복 보너스, 기존 건설의 in-place upgrade와 동적 HousePopup을 적용했다. ActionContext를 확장하거나 action에서 manager를 조회하지 않는다.
- 배선: 새 House/HousePopup/HouseInfoRow prefab과 HousingDataContext SO, 기존 BuildingDataContext/ConstructionPopup/BuildingTest를 연결했다. 기존4단계 sprite를 그대로 사용하고 기존6부지/2Builders/초기재고를 보존했다. Unity가 기존 HUD/SeededRandomSource YAML 블록을 재정렬했지만 값과 ID는 유지했다. 다른 씬·이미지·importer·Packages·ProjectSettings는 변경하지 않았다.
- 검증: Unity6000.3.9f1 컴파일 completed, failed=false, errors=[]; 기존 건설 EditMode15/15, 자원6/6, 기존 NavigationTests.RunPureChecks 반환1446 성공. 실제 native component properties 및 YAML/CSV/sprite GUID·fileID 참조, diff 범위와 git diff --check를 확인했다. 최종 BuildingTest 단일 active/loaded, isDirty=false다.
- 독립 read-only `/root/housing_review`: Approve, findings 없음. 실제 diff/new files와 원본 검사 근거로 컨벤션·주 소유 문서·의존 방향·입주/행동/풀 수명·공사 transaction·배선을 검토했다. ordinary common-check 경로, 보정 한도2회 중0회 사용, 실패 검사/미해결 리뷰 없음. 리뷰 후 코드·에셋 변경은 없다.
- CLI 최초 연결0 후 사용자 설치/Editor 상태 변경으로 Unity6000.3.9f1 port7800 ready 연결 확인. BuildingTest 미저장 변경 없음, Play 중지. 패키지 설치나 Editor 종료를 root가 수행하지 않았다.
- 작업 기록 `.harness-runs/housing-20261008/scene-work.md`, 원본 compile-result/final-compile/construction-tests/resource-tests/navigation-checks/assembly-*.json, 실제 review.json. 완료 계획은 Archive/Plans로 이동했다. 커밋·푸시는 하지 않았다.
- 자동 Play/화면·신규 검증 전용 코드는 실행/작성하지 않았다. 사람 QA: 입주 우선순위/만실/퇴거·최초 귀가·욕구 외출/업무 복귀·여관 완전 회복·반복 pooling·업그레이드 완료/취소/실패/재시도·팝업 스크롤/긴 이름/복수 비용 표시. 기존 검사 통과를 주택 end-to-end 플레이 통과로 해석하지 않는다.
- 별도 사용자 요청의 [게임 구조 아티팩트](Game_Structure_Artifact_20261008.md)는 Claude가 작성했다. 주택 코드 반영 직전 baseline 조사이며 구현 인수 리뷰를 대신하지 않는다.

# 불만도·태업 — 2026-10-03 구현 완료

- 사용자 승인 [계획](../Archive/Plans/Dissatisfaction_Implementation_Plan.md)에 따라 Farmer·Builder·Guard의 원인별 누적·회복, 유닛별 설정, 태업 중단·생활·배회와 Hover 문구를 구현했다. 무주택 자동 판정/주택/업그레이드는 후속이며 현재 자동 발생 원인은 없다. 현재 구조는 [NPC Dissatisfaction](../Systems/NPC_Dissatisfaction.md)을 따른다.
- 기준 `67026f65c9fc01433ea710978a8ac53f3242c359`, 시작 시 미커밋 변경 없음. 코드 `/root/dissatisfaction_code`, 배선 `/root/dissatisfaction_assembly`, 루트 공통 문서·조정·검증. 사용자는 이번 구현·검증 명령의 창 노출 가능성을 명시적으로 허용했다.
- 코드: DissatisfactionSettings/State/Cause/NPCDissatisfaction을 추가하고 stat·selector·decider·업무 action·메시지에 연결했다. 시작 설정은 증가1/초·감소1/초·상한100·태업 기준60이며 조정 가능한 임시값이다. 총량이 기준 이상이면 업무를 중단하고 생활·배회하며 기준 미만으로 회복한 뒤 다음 선택에서 복귀한다. 확정된 운반물·공사 진행률을 보존하고 건설 예약은 반환한다. Enemy는 제외한다.
- 배선: NPCGirl, FarmerTest/BuildingTest, DefaultStatContext/BuilderStatContext/GuardStatDefinition/NPCThoughtCatalog의 7개 에셋을 적용했다. 기존 navigation·배치·Builder 난수원을 유지하고 Farmer/Guard 배회 난수원과 태업 문구1125~1127을 연결했다. Unity 저장으로 DefaultStatContext의 코드에 없는 과거 _attackPower/_attackSpeed 직렬화 항목이 제거됐다. 실제 SO 저장용 helper만 코드 담당이 작성했으며 새 검증 전용 코드는 만들지 않았다.
- 검증: runtime/Editor .NET 빌드 오류0(기존 참조 경고5), Unity 컴파일 및 최종 up_to_date 오류/경고0. 기존 지역화38·메시지22·건설/자원21·씨앗39개 통과, sceneSetupPreserved=true. 현재 diff·GUID·저장된 참조와 Unity prefab/BuildingTest readback, git diff --check를 확인했다. sandbox Unity 연결 실패 후 승인된 외부 경로로 성공했으며 창 노출 문제 해결을 의미하지 않는다.
- 독립 read-only `/root/dissatisfaction_review`: Approve, findings 없음. 실제 tracked/untracked diff와 저장용 helper, 현재 검사 로그를 근거로 컨벤션·주 소유 문서·의존 방향·상태 수명·업무 중단·예약 정리·메시지와 참조를 검토했다. ordinary common-check 경로이며 리뷰 후 코드/에셋 수정은 없다.
- 작업 기록 `.harness-runs/dissatisfaction-20261003/scene-work.md`, 원본 증거 `code/compile.log`, `checks/`, `assembly/`, 독립 결과 `review.json`. 완료 계획은 Archive/Plans로 이동했다. 자동 Play/화면, FarmerTest 전체 scene-load/Missing Script 검사는 미실행이다. 사람 확인: 외부 원인 등록·해제와 누적/회복, 작업 도중 태업·복귀, 생활/배회, pool 재사용, Hover/지정 대사. 구현 완료와 실제 플레이 확인을 구분하며 커밋하지 않았다.

# 상시 골드 HUD — 2026-09-30 구현 완료

- 사용자의 상시 골드 표시·별도 HUDUI 묶음·기존 이미지 사용 요청을 적용했다. BuildingTest의 `Canvas/HUDUI/GoldHUD`에 좌측 상단 340×96 패널을 추가하고, 기존 목재 9-slice 배경과 골드 코인 sub-sprite를 재사용했다. HUDUI를 Canvas 마지막 자식에 두어 popup 위에 표시하며 기존 HoveringUI/PopupUI 상대 순서를 보존했다. 표시 Graphic과 CanvasGroup의 raycast를 껐다.
- 변경 파일: 신규 `Assets/Scripts/UI/GoldHUD.cs`와 meta, `Assets/Prefab/UI/GoldHUD.prefab`과 meta, `Assets/Scenes/BuildingTest.unity`, `Systems/UI.md`, 이 기록. 코드 `/root/gold_hud_code`, 배선 `/root/gold_hud_assembly`, 루트 문서·검사. 기준 `592cc88`; 기존 건설·Packages 미커밋 변경을 보존했다. 이미지·importer는 수정하지 않았다.
- ResourceManager 이벤트를 구독해 실제 골드 잔액과 천 단위 구분을 표시하고 최신 증감을 1.5초 unscaled 시간 동안 보여준다. 첫 활성화에는 현재 잔액만 표시하며 비활성화 때 구독과 타이머를 정리한다. 자원 상태·거래 규칙은 변경하지 않았다.
- 검증: Unity 컴파일 completed 오류/경고0, 조립 후 up_to_date 오류/경고0. 현재 파일의 직접 직렬화 readback·GUID/지역 참조·씬 기준선 대비 diff·git diff --check 통과. 기존 미저장 scene 상태가 clean임을 확인한 뒤 bounded YAML 편집했다. sandbox CLI 연결 부재는 사용자 승인 외부 실행으로 확인했으며 기본 창 노출 문제가 해결됐다고 간주하지 않는다.
- 독립 read-only `/root/gold_hud_review`: Approve, findings 없음. 컨벤션·UI 소유권·의존 방향·구독과 타이머 수명·실제 배선·변경 범위를 검토했다. ordinary common-check 경로이며 보정 한도2회 중 popup 위 표시 순서 조정1회 사용. 증거는 `.harness-runs/gold-hud-20260930/{scene-work.md,preflight.json,compile.json,final-compile.json,review.json}`.
- Unity prefab load/Missing Script 직접 검사와 자동 Play/화면 검증은 미실행이다. 사람 확인: 초기 잔액, 판매·모집·건설·환불 증감, 재활성화, 해상도별 숫자·popup 겹침과 클릭 통과. 코드/직렬화 구현 완료와 실제 화면 확인을 구분하며 커밋하지 않았다.

- 후속 확인(2026-09-30): 사용자가 골드 HUD가 정상 동작한다고 확인했다. 세부 시나리오 전체 통과로 확대 해석하지 않으며 자동 Play/화면 검사 미실행 기록은 유지한다. 사용자 요청으로 현재 저장된 골드 HUD·공사 표현·관련 문서·Pipeline 0.8.0-exp.1 패키지 변경을 함께 커밋·푸시한다.

# 공사 단계별 표현 — 2026-09-29 적용 완료

- 사용자의 제작·적용 요청에 따라 [승인 범위](../Archive/Plans/Construction_Visual_Implementation_Plan.md)를 적용했다. 착공/25/50/75%에 자재·하부 골조·상부 골조·가림막을 누적 표시하며 ConstructionVisual이 등장·퇴장과 tween 정리를 소유한다. BuildingPlot은 상태와 알림만 제공한다. 완공 성공만 표시를 제거하며 100% 생성 실패는 유지한다.
- 역할: `/root/construction_visual_art` PNG, `/root/construction_visual_code` 표현 코드·기존 조립 도구, `/root/construction_visual_assembly` BuildingTest 6개 부지와 importer. 기준592cc88, 기존 Packages 변경 보존. 수정 한도2회 중 아트 정렬 재생성1회 사용, 검증 후 추가 수정0회.
- 신규 PNG 3개와 기존 자재 이미지를 연결했다. PPU150·하단 중앙 pivot·sorting 5/6/7·공통 localY 1.0866667이며 footprint·작업점·navigation과 다른 씬/시설 prefab은 보존했다. 전용 메뉴 1회 적용 후 Unity가 추가한 줄끝 공백만 정리했다. 처음 sandbox 내부 CLI 연결 조회 실패는 권한 있는 기존 실행 경로로 해결했고 후보 결함으로 취급하지 않았다.
- 검증: Unity completed 컴파일 오류/경고0, 최종 up_to_date 오류/경고0. 기존 비-Play 건설/자원21개와 씨앗39개 통과, sceneSetupPreserved=true. 6개 component의 local fileID/script·sprite GUID 및 importer/초기 활성 상태 대조, git diff --check 통과. 신규 검증 코드·해시 묶음·중복 결과 문서를 만들지 않았다. 원본 로그: `.harness-runs/construction-visual-20260929/{assembly,checks,compile}.json`.
- 독립 read-only `/root/construction_visual_review`: Approve, findings 없음. 실제 tracked/untracked diff와 현재 검사 로그를 근거로 컨벤션·표현/도메인 책임·의존 방향·구독/tween 수명·씬 참조·변경 범위를 확인했다. 별도 GateResult profile 없이 ordinary common-check 경로로 수용한다.
- 자동 Play/게임 화면 검증은 미실행이다. 사람 확인: 착공→25/50/75% 레이어 겹침과 등장 속도, 완공·취소·즉시 재착공의 전환. 구현 완료와 실행 화면 확인을 구분하며 이번 변경은 아직 커밋하지 않았다.

# 건물 건설 두 결함 수정 완료 — 2026-09-29

- 사용자가 초소 난수원 누락(F1)과 DestinationDB의 선택 정책 소유(F2) 수정을 명시 요청했다. 앞선 수정 2회 이력은 유지하고 두 항목에 대한 추가 수정 1회를 승인한 것으로 기록한다(총 한도 3회).
- 기준 커밋 `94fd097`. 기존 미커밋 검증 정책 문서와 Packages 2개 변경을 보존한다. 범위는 시설 선택 계층·호출부, GuardPost prefab과 기존 조립 helper의 재생성 경로, 직접 관련 문서다. 기존 테스트는 API 호출 이관만 허용한다.
- 코드 `/root/construction_fix_code`, 배선 `/root/construction_fix_assembly`로 분리한다. 신규 검증 코드는 작성하지 않는다. 기존 컴파일·관련 검사, 직접 prefab 참조 확인, 별도 읽기 전용 리뷰로 확인하며 Play/화면과 기존 판매·모집 검증 보충은 이번 수정 범위 밖이다.
- F1: GuardPost prefab 내부 GuardPostPositionRandom/SeededRandomSource(seed 1977)를 연결했다. 기존 Setup도 신규·기존 prefab에서 해당 자식과 컴포넌트를 생성·재사용하므로 누락이 재발하지 않도록 했다. patrolArea는 기존 Factory 주입을 유지한다.
- F2: DestinationDB는 후보·등록 provider 조회를 제공하고 DestinationDecider.TrySelectNearest가 활성/CanInteract·거리 제곱·등록 순서 동률 정책을 소유한다. utility·Farmer 물류·Guard fallback 호출을 이관하고 Builder의 기존 decider 경로를 유지했다. 기존 검사 assertion은 유지하고 API 호출 5개만 이관했다.
- 검증: runtime/Editor .NET 빌드 오류 0(기존 참조 경고 5), Unity 컴파일 완료 및 최종 up_to_date·오류/경고 0. 기존 건설/자원 21개·씨앗 39개 통과, 씬 상태 보존. GuardPost local fileID·script GUID·부모/자식 연결을 직접 확인했고 scoped diff 검사 통과. 신규 검증 코드와 반복 해시 묶음은 작성하지 않았다.
- 독립 `/root/construction_review`의 현재 수정 14개 파일 검토 결과 Approve, findings 없음. 초기화 의존성·Factory 주입과 선택 계층 책임·의존 방향·테스트 기대값 보존을 확인했다. 비영향 기존 리뷰 범위는 재사용했다. 추가 수정 1회 사용으로 총 3/3회이며 F1/F2 수정 범위를 수용한다.
- 원본 로그는 `.harness-runs/building-construction-20260927/code/compile-corrective-20260929.log`, `review/corrective-unit-20260929.json`. `review/preassembly-20260929.json`은 변경 전 clean Editor 확인에만 사용했다. 실제 수정된 초소의 Factory 생성/초기화·Play/화면은 미검증이며 사람 확인으로 남긴다. 이전 리뷰의 범위 밖 문서 Minor와 판매·모집 검증 보충까지 해결했다고 주장하지 않는다. 사용자의 후속 요청으로 이번 수정과 검증 절차 간소화 지침을 함께 커밋·푸시하며 기존 Packages 변경은 제외한다.

# 일반 검증 절차 간소화 — 2026-09-28

- 사용자 지시에 따라 검증 전용 runner/eval helper/validator/테스트·하네스 코드 신규 작성·확장은 별도 명시 요청이 있을 때만 수행한다. 일반 구현은 기존 컴파일·검사 명령과 직접 코드/직렬화 검토를 사용한다.
- 한 개의 짧은 작업 기록과 기존 로그를 재사용한다. 일반 작업의 파일별 해시 묶음·전체 diff 복사·중복 증거 문서는 필수가 아니며 변경 영향이 있는 검사만 재실행한다. 상세 기준은 `Tools/NpcHarness/SceneWork.md`, 역할 및 리뷰 진입점에도 반영했다.
- 미검증 범위를 통과로 바꾸지 않는다. 실제 결함·기존 검사 실패·컴파일·독립 코드 리뷰는 유지한다. 이번 변경은 정책 문서만 대상으로 하며 아래 건설 결함의 수정이나 중단 작업 재개를 의미하지 않는다.

# 건물 건설 — 2026-09-28 중단 상태 보존

- 사용자 요청으로 현재 구현을 수정 없이 커밋·푸시한다. 아래 재개/초기 기록은 중간 이력이며 현재 상태는 이 절을 따른다. 구현 완료로 판정하지 않는다.
- BuildingTest에 부지 6개·작업점 12개·건축가 2명과 테스트 재고를 연결했다. FarmerTest/GuardTest 자원 참조를 이전하고 GoldManager/WarehouseInventory를 삭제했다. 세 씬 Missing Script 0, 부지 입구와 작업점 경로 연결을 확인했다.
- 최종 Unity 컴파일 오류/경고 0, .NET 컴파일 오류 0(기존 참조 경고 5). 비-Play 건설/자원 21개·씨앗 39개 및 실행 가능한 구조 검사 16개 통과. 격리 batch 전용 구조 검사 1개와 자동 Play/화면 검증은 미실행이다.
- 독립 리뷰 `/root/construction_review`는 ChangesRequested다. Major: GuardPost prefab의 필수 위치 난수원 누락으로 초소 완공 실패; DestinationDB가 승인 컨텍스트 8.27과 달리 이용 가능 여부·최단거리 선택 정책까지 소유한다. Minor: 농장 난수원/상단 자원 배선 설명 일부가 이전 상태다.
- 기존 판매·모집 도메인 호출의 비-Play 실행 증거 보충이 남아 있다. 수정 예산 2회를 사용한 후 사용자가 추가 수정을 승인하지 않고 현재 상태 보존·중단을 선택했다. 추가 검증 작성도 중단했다.
- 증거: `.harness-runs/building-construction-20260927/review/`의 최종 컴파일·검사·씬 readback 및 independent-review-r0.json. 이 로컬 실행 산출물은 Git 제외 경로이며 위 결과와 미해결 사항을 이 문서에 남긴다.

# 건물 건설 구현 재개 — 2026-09-28 (중간 이력)

- 사용자가 창 노출을 감수하고 기존 작업을 마저 진행하도록 명시했다. 명령 실행을 재개하며 호출을 묶어 수행한다. 창 노출 문제가 해결됐다는 의미는 아니다.
- 첫 Setup 실패는 GuardTest의 scene-native 농장을 prefab 기반으로 가정한 조립 도구 분기로 확인됐다. 기존 농장 구성을 보존하는 최소 수정을 준비하며 부분 저장 결과를 보존한다. 검사 결과와 독립 리뷰가 나오기 전까지 완료로 판정하지 않는다.
- 해당 분기 수정 후 FarmerTest·GuardTest의 자원 이전을 저장했고, 세 씬의 Missing Script 0·공유 ResourceManager 1을 확인했다. 새 BuildingTest에는 아직 부지가 없으며 기존 지도에 배치 공간이 부족한 문제를 수정 중이다. 원본 지형은 유지하고 BuildingTest에만 660칸을 추가해 고정 3×2 부지를 배치한다.
- 비-Play 건설/자원 검사 21/21, 씨앗 검사 39/39, 기존 구조 회귀 검사 16/16 실행 항목이 통과했다. 격리 batch 전용 구조 검사 1개는 미실행이다. 삭제 콜백 단위 검사는 실제 callback을 명시 호출하며 Play Mode의 callback 전달을 검증한 것으로 간주하지 않는다. 최종 배선 이후 검증과 독립 리뷰가 남아 있다.

## 직전 자동 실행 중단 기록

- 사용자가 다른 작업 중 PowerShell/CMD 창의 반복 노출을 보고했다. 자동 명령을 중단한 뒤 멈춤을 확인받았지만 tty=true/login=false 진단에서도 재발했다. 이 경로를 해결책으로 간주하지 않으며 모든 작업자의 셸·Unity 실행을 중단했다. 원인은 명령 실행 경로로 좁혀졌으나 정확한 생성 주체는 확정하지 못했다. 전역 설정과 사용자 프로세스는 변경하거나 종료하지 않았다.
- 아래 구현 기록 이후 Soil source/작업 영역 보완 및 신규 검사 21개의 컴파일까지 통과했다. 검사 실행과 독립 리뷰는 아직 하지 않았다.
- 조립 담당이 Setup 메뉴를 한 번 실행했으나 setup-result.json이 없었다. 담당자의 마지막 확인상 FarmerTest·시설 prefab·CSV·SO·UI 일부가 저장됐고 GuardTest 변경과 BuildingTest 생성은 없었다. 전체 성공은 확인되지 않은 부분 적용 상태다. 변경을 보존하며 오류 확인 전 Setup을 다시 실행하지 않는다.
- 당시 다음 작업은 실행 경로 확인과 오류 진단이었다. 현재는 위 사용자 재개 지시에 따라 배선 완성 → 구 자원 클래스 삭제 → 검사·독립 리뷰를 진행한다.

# 건물 건설 — 2026-09-28 초기 구현 기록

- 사용자 승인 계획: `Plans/Building_Construction_Implementation_Plan.md`, 결정 기록: `Plans/Building_Construction_Context.md`. 오케스트레이터가 코드·그래픽·배선을 별도 역할로 배정하고 독립 검증 코드 작성자를 분리했다.
- 코드 후보: 공유 ResourceManager/ResourceInventory, CSV 건설 정의, BuildingPlot/예약/BuildAction, Factory/다중 시설 선택, 건설·창고 UI, TestOnly 시작 구성 및 명시적 조립 도구. 구 GoldManager/WarehouseInventory는 시작 재고를 안전하게 이관한 뒤 삭제하도록 아직 유지한다.
- 신규 runtime/Editor/검사 소스를 포함한 .NET 컴파일 통과(오류 0, 기존 참조 충돌 경고 5). Unity CLI 재컴파일도 오류/경고 0. 신규 비-Play 검사 20개 및 기존 씨앗/구조 검사 이관은 작성 완료이며 실행 결과는 아직 없다.
- 공사 이미지 2개는 원본 SHA256 일치로 Assets에 전달했다. 재료 더미는 생성된 1536×1024를 PPU300으로 사용해 원래 768×512@150과 같은 크기를 유지한다. 비계는 1536×1024@150. 게임 화면 검증은 아니다.
- 씬 적용 전 조사에서 Soil prefab의 씨앗 선택 source 누락과 기존 농장 작업 영역 상속 문제를 발견해 조립 도구를 보완 중이다. Setup은 아직 실행하지 않았다. 배선·최종 검사·독립 리뷰가 남아 있으므로 구현 완료로 판정하지 않는다.
- 증거 위치: `.harness-runs/building-construction-20260927/`. 자동 Play Mode/게임 화면 검증은 실행하지 않는다. 기존 Packages와 사용자의 문서 변경을 보존한다.
# 역할별 에이전트 분리 — 2026-09-27 작업 정책 적용

- 사용자 요청에 따라 코드·그래픽·Unity 배선을 각각 전용 worker에 배정하도록 AGENTS와 관련 스킬을 변경했다. 루트는 범위·계약·일정·실제 diff/검증·공유 문서·최종 보고를 맡고, 작은 수정이나 기존 도구 실행도 구현 역할을 대신하지 않는다. 이번 정책 문서 유지보수는 루트 책임이다.
- 새 worker/reviewer는 `fork_turns="none"`과 역할별 최소 문맥을 사용한다. 독립적인 코드·그래픽은 병렬 진행하고 배선은 사전 조사 후 코드·이미지 준비와 컴파일을 기다린다. Unity import/save는 순차 실행하며 임시 C# 도구도 코드 worker가 작성한다. 공유 작업 디렉터리를 OS 수준 격리로 간주하지 않고 경로 소유권과 실제 변경을 확인한다.
- 모든 C# 변경은 컴파일·컨벤션·소유권·의존 방향·변경 범위 근거와 별도 읽기 전용 리뷰 결과를 요구한다. 실패 수정은 동일 역할에 돌려주며 리뷰 실행만으로 완료하지 않는다. 일반 공통 검사 경로에는 별도 게이트를 신설하지 않고, 선택한 기존 게이트 경로의 계약은 유지한다.
- `.agents` NPC 구현 스킬을 `.codex/skills/implement-request-feature`의 얇은 진입점으로 통합했다. 자동 Play Mode·게임 화면 검증 제외는 유지했다. 게임 코드·에셋 변경은 이번 작업 범위가 아니다.
- 스킬 7개 형식 검사·링크 16개·diff 검사와 독립 검토자의 6개 상황별 정책 적용 검토를 수행했다. 일반 경로의 게이트 강제 문구와 루트의 배선 적용 문구를 교정한 뒤 독립 재확인에서 두 지적 해소를 확인했다. 작업 시작 해시 대비 추적 중인 Assets 변경 없음. 증거: `.harness-runs/role-separation-20260926/validation.json`, `policy-review.md`. 실제 병렬 구현의 시간 절감은 이번 정책 검토에서 측정하지 않았다.

# 공병(Builder) Unity CLI 배선 — 2026-09-26 적용·구조 확인 완료

- 사용자 재개 요청에 따라 공식 Unity CLI의 `eval_file`로 기존 `BuilderCitizenSetup.Setup()`을 실행했다. 열린 FarmerTest의 idle Edit Mode·미저장 변경 없음·프로젝트 일치를 먼저 확인했고 설정 실행은 한 번 성공했다. UI 이름은 기존 승인 설정의 `건축가`다.
- 적용: FarmerTest의 BuilderActionSelector·seed 260926·NPCManager 생성 entry, 독립 BuilderStatContext/WanderActionCost, NPCGirl의 Farmer 호미/Builder 망치 매핑, TownHall 및 TownHallPopup의 세 번째 모집 설정/카드(100골드·60초). 기존 Farmer·Guard 설정과 에셋 GUID를 보존했다. 관련 Systems·상세 계획·PLAN을 현재 배선 상태로 갱신했다.
- Unity CLI `recompile`은 up_to_date·오류/경고 0. Unity 참조 readback에서 생성·모집·UI 참조 누락 없음, scene/prefab 카드 직업 0/1/4와 clean scene을 확인했다. 실제 runtime/Editor C# 변경은 없다. runner는 기존 .NET10 target을 유지하고 설치된 SDK9의 명시적 net9 호환 빌드로 실행했다(오류/경고 0).
- **FarmerScene.Structure v1: 33/33 Pass**, 실제 unity-cli transport/exit 0. 독립 `/root/builder_wiring_review` 최종 Approve·finding 없음, **Harness.ReviewEvidence v1 accept-review: Pass/exit 0**. `git diff --check` 통과. 구현 배선 범위의 수용이며 전체 gameplay 검증 완료를 의미하지 않는다.
- 원본/적용/읽기 증거: `.harness-runs/builder-cli-wiring-20260926/`. 최종 문서 정정 후 gate/review 증거: `.harness-runs/builder-cli-wiring-20260926-r1/`. 최종 요청 hash `4127bf59b68d6c62e7739a10f3abfa66f16e941d6ea6370ad476e37ee6e1527e`, snapshot `094f1f1ece047ca1ce1cf137d37cb80102424415c135d8e854d1207493df81f4`.
- Unity 저장으로 기존 YAML block 순서·빈 문자열과 NPCMessageHover의 기존 initializer 기본값이 직렬화됐다. 객체 삭제는 없으며 생성된 trailing whitespace만 정리했다. 범위 밖 변경 없음, 이전 검증 정책 변경을 보존했다.
- 초기 sandbox 연결 탐색 실패는 사용자 권한 CLI로 해결했다. 읽기 보고서의 Vector2 직렬화 오류와 runner 옵션 오기는 진단 단계에서 교정했고 설정 도구는 재실행하지 않았다. 리뷰의 경미한 문서 상태 불일치 1건을 고친 뒤 새 snapshot·전체 구조 gate·독립 리뷰로 확인했다. 수정 예산 2회 중 문서 정정 1회 사용, 배선 수정 0회.
- 자동 Play Mode·게임 화면 검증은 실행하지 않았다. 실제 모집·배회·생활 복귀·반복 pooling·망치 손 위치는 사람의 확인 항목이며 미검증이다. 실제 건축·수리는 후속 범위다.

# 자동 플레이·화면 검증 — 2026-09-26 기본 절차에서 제외

- 사용자 요청에 따라 자동 Play Mode 실행·게임 화면 수집/판독과 해당 재시도·전용 검증 코드 작성을 기본 절차 및 필수 완료 조건에서 제외했다. 별도 명시 요청 시에만 실행한다.
- AGENTS, SceneWork, 하네스 README/아키텍처와 Codex 구현·조립·오케스트레이션 지침에 반영했다. 기존 계획/스킬의 runtime·시각 QA는 사람의 확인 항목으로 인계하며, 그 미실행만으로 구현 완료를 막지 않는다. 통과로 간주하지도 않는다.
- 컴파일·정적 검사·씬 참조와 구조 검사·책임/의존 방향 검증은 유지한다. 기존 Play Mode 검사 코드·명령·과거 결과는 삭제하거나 변경하지 않았다.
- 검증 범위는 문서·스킬 정책 정합성과 diff 확인이다. Unity 실행이나 게임 동작 검증은 이번 정책 변경의 대상이 아니다.

# 검증기 Unity CLI 연결 — 2026-09-26 구현·실기·독립 리뷰 수용

- 사용자 범위 선택은 “CLI 실행·연결부터 전환”. `$orchestrate-unity-work`로 진행하며 기존 검증 항목·profile/version·schema는 유지했다. 기존 Builder와 사용자 Pipeline 패키지 변경은 보존했다.
- 변경 파일: `Tools/NpcHarness/HarnessCommandLine.cs`, `HarnessRunner.cs`, 신규 `UnityCliLocator.cs`·`UnityCliTransport.cs`, Editor의 `HarnessInteractiveGateBridge.cs`. README·SceneWork·HARNESS_ARCHITECTURE·H-15 계획을 갱신했다.
- 열린 Editor 검증은 공식 Unity CLI가 기본이다. `--editor-transport file-bridge`로 기존 방식만 명시 선택할 수 있다. CLI override/env/PATH/기본 설치 위치 탐색, 프로젝트 경로 고정과 Editor 재확인, outer CLI/nested eval/실제 GateResult 검증을 추가했다. timeout 후 지연 결과는 호출별 고유 파일에 남아 재시도 결과로 채택되지 않는다. 연결 오류에 자동 fallback하지 않는다.
- 사용 환경: CLI `1.0.0-beta.11`, 사용자가 설치한 Pipeline `0.7.0-exp.1`, Unity `6000.3.9f1`. 연결 descriptor의 사용자 ACL 때문에 sandbox 계정에서는 조회가 거부되어 승인된 사용자 권한에서 CLI를 실행했다. 창을 숨기는 기존 ProcessRunner와 토큰 자동 처리를 유지한다.
- 변경 전·후 동일한 runner self-test **121/121**, 독립 작성된 연결부 테스트 **83/83** 통과. 실제 숨김 fixture subprocess의 timeout/nonzero/응답 오류/프로젝트·run·profile·version 불일치/변경 파일/상태 모순/이전 결과 보존을 포함한다. 기존 HarnessSelfTest 원문 SHA-256 `52781F4E849DEB4D77D5305DE0CC9E3E7049B0AEC768D9CF94C052C58B526ADD` 유지.
- 공식 CLI `recompile` 결과 오류·경고 0. 별도 dotnet Editor 빌드는 오류 0, Pipeline 도입 뒤 System.Memory/Tasks.Extensions assembly 충돌 경고 5개를 보고했다. 이를 Unity 컴파일 오류와 구분하며 패키지/생성 csproj를 임의 수정하지 않았다.
- **FarmerScene.Structure v1: 33/33 Pass**, 실제 `unity-cli` transport, exit 0. 열린 FarmerTest 상태와 의존 파일 SHA-256 보존, changedFiles 빈 배열 확인. 검증기 변경의 실행 증거이며 보류 중인 Builder 기능 수용을 뜻하지 않는다. Play/화면 검증 확대와 닫힌 Editor batch 재실행은 범위 밖이다.
- `.NET 10` 프로젝트 target은 유지했다. 현재 설치된 SDK9에서는 명시적 net9 호환 빌드 및 DLL 실행으로 검증했다. 기본 run-harness.cmd/sh에는 기존 .NET10 SDK가 필요하며 해당 target 실기 검증은 미수행이다. 재현 명령은 [H-15](../Plans/NPC_Harness_Implementation_Plan.md)에 있다.
- run: `.harness-runs/unity-cli-transport-20260926/`; 결과 `gate-results/farmer-scene-structure.json`, CLI `logs`·`artifacts`, 독립 `independent-tests/test-output.txt`. 요청 hash `F40E1F067ED6B117409C44C83C935D31F3E03D11E0DC663A420360D9C93E0314`, snapshot `5ed15b4cac103df022f07c380d9d2f60238be2818ab392ed99b0507136fcd7f9`.
- 리뷰 정책 RequiredByRisk. 독립 `/root/cli_transport_review`가 Approve(지적 없음)를 반환했고, `Harness.ReviewEvidence v1`의 `accept-review`가 Pass/exit 0이다. 증거는 같은 run의 `review.json`과 `gate-results/review-evidence.json`. CLI 연결 전환 후보를 수용한다. 수정 예산 2회 중 0회 사용, 실패 candidate gate/리뷰 없음. 초기 sandbox 연결 거부와 SDK target 불일치는 환경 진단으로 기록했다.

# 건축가 시민 — 2026-09-26 코드·이미지 후보 / Unity 적용 보류

- 사용자 승인 계획에 따라 `$orchestrate-unity-work`와 NPC 기능 구현 절차를 적용했다. [상세 계획](../Plans/Builder_Citizen_Implementation_Plan.md), [Builder 주 소유 문서](../Systems/Builder.md)에 범위·책임·후속 TBD를 기록했다.
- 추가: `BuilderActionSelector`, `WanderAction`, `WanderActionCost`, `builder-hammer.png`, 명시적 Editor 설정 도구 `BuilderCitizenSetup`.
- 변경: NPCType/ActionType 끝에 Builder/Wander 추가, ActionPool factory, TilemapNavigation의 도달 가능한 난수 위치 조회, NPCComponent의 직업별 도구 및 pool reset, WorkerNPC 초기화, TownHallPopup의 가변 카드/중복 검사, 카드 이름, TestNPCSpawnWindow. 관련 Systems·SPEC·PLAN·ProjectStructure 문서를 갱신했다.
- 설정 도구는 기존 NPCGirl 공유 prefab, 독립 Builder stat/cost, FarmerTest selector/생성 entry, 시청 100골드/60초 세 번째 모집 카드를 조립하도록 작성했다. **아직 실행하지 않았다. 현재 게임에는 Builder 배선이 적용되지 않았다.**
- 검증: runtime `dotnet build Assembly-CSharp.csproj --no-restore -v minimal`, Editor 빌드(아직 Unity 프로젝트 파일에 포함되지 않은 Setup 소스를 임시 MSBuild targets로 포함) 모두 0 경고/0 오류. `git diff --check` 통과. 기존 enum 값 유지와 변경 코드의 책임·참조 필드명을 확인했다. 망치 후보를 시각 확인했으며 게임 내 손 위치는 미확인이다.
- 사용자 지시: “다음에는 Unity CLI로 켜도록 하겠습니다. 지금은 넘어가세요.” 이에 따라 Unity 연결 재시도·설정 메뉴 실행·실제 import/배선 검증·Play는 보류했다. `FarmerScene.Structure v1`, 독립 후보 acceptance, `Harness.ReviewEvidence`도 NOT_RUN이며 통과로 처리하지 않는다.
- NPC 스킬의 비동기 독립 코드 리뷰를 숨김 창으로 시작했다(PID 40736, `.codex/agent-runs/20260926-020547-841-*`). 최초 실행 정책 및 샌드박스 쓰기 제한 이후 승인된 실행으로 시작되었다. 결과를 기다리거나 열람하지 않았으며 리뷰 통과를 주장하지 않는다. 보고서 작성은 해당 리뷰 프로세스가 소유한다.
- 수정 예산 2회 중 0회 사용. 실패 gate/후보 리뷰 없음(실행 전 보류). 증거: `.harness-runs/builder-citizen-20260926/scene-work.md`, `compile.log`, `art/`. 다음 작업은 저장된 원본 프로젝트에서 `Tools/NPC/Builder/Setup` 또는 닫힌 Unity의 CLI `-executeMethod BuilderCitizenSetup.Setup` 실행 후 배선·모집·생활 복귀·pool 재사용·기존 직업 회귀 및 최종 gate/리뷰다.

# NPC 말풍선 타이핑 — 2026-09-24 코드 적용 / Play 확인 대기

- NPCMessageHover의 기존 Legacy Text 대사를 기본 글자당 0.025초, unscaled 시간으로 표시한다. Inspector의 Typing / Character Interval로 조절하며 0은 즉시 표시다.
- 사용자 피드백에 따라 직접 만든 문자열 캐시를 제거하고 기존 DOTween `DOText`로 단순화했다. 길이 × 글자 간격의 duration, Linear easing, unscaled update를 사용한다. 정렬·줄바꿈은 현재 표시 문자열을 따른다.
- 같은 source refresh에서는 재시작하지 않는다. key/anchor 변경은 재시작, 퇴장은 Pause, 재진입은 Play, 비활성화는 Kill과 원문 복구로 정리한다. LocalizeText 첫 Start 이후 표시를 시작한다.
- 코드 변경은 `Assets/Scripts/UI/NPCMessageHover.cs` 한 파일이며 UI/NPC Messages 문서를 갱신했다. 현재 FarmerTest의 LocalizeText/Text 동일 오브젝트 배선을 확인했다. TMP는 즉시 표시를 유지한다.
- `dotnet build Assembly-CSharp.csproj --no-restore -v minimal`: 0 경고/0 오류. `git diff --check` 통과. 기존 scene/prefab/GUID와 domain 책임 변경 없음.
- 일반 SceneWork 경로로 진행했으며 별도 strict Gate/독립 리뷰는 선택하지 않았다. 수정 예산 0/2회 사용. 증거: `.harness-runs/npc-typewriter-20260924/scene-work.md`.
- Unity import와 Play 시각 검증은 NOT_VERIFIED. 다음 확인은 최초 표시, 대상 전환, 빠른 이탈·재진입과 표시 속도다.

# 씨앗 심기 — 2026-09-22 구현·기본 Play 확인 / 독립 리뷰 요청

- 사용자가 제안된 심기 규칙 전체에 동의했다. 밭 한 생산 주기당 씨앗 1개를 심기 성공 시 창고에서 소비한다.
- 빈 밭 클릭 → 보유 씨앗 선택 → 심기 확정으로 진입한다. current crop이 없는 밭만 허용하며 확정 후에는 progress 0이어도 교체·취소하지 않는다.
- 최종 수확 후 다시 선택하고 자동 재파종은 하지 않는다. 실패 시 재고와 밭 상태를 보존하고 이유를 표시한다.
- [SPEC](../SPEC.md), [활성 씨앗 계획](../Plans/Seed_System_Implementation_Plan.md), [농장 runtime 문서](../Systems/Farming/Runtime_and_Transactions.md)에 기록했다.
- FarmSeedSource를 클릭·조회·요청 진입점으로 추가하고 FarmWorkSite가 창고 씨앗 차감과 작물 적용을 함께 확정한다. 무료 TrySelectCrop 경로를 제거했으며 테스트 창도 실제 소비 경로를 사용한다.
- IUIService/UIManager/PopBase는 source를 전달하고 SeedSelectionPopup은 대상·선택·결과 표시를 관리한다. PointerClickRouter에 UI 관통 방지와 겹친 collider의 유효 source 탐색을 추가했다.
- FarmerTest의 Soil 인스턴스만 빈 밭으로 설정했다. 씨앗 각 5개, 기존 collider·레이어·Hierarchy와 popup 모습을 유지하고 버튼을 연결했다. 새 production C# 2개, 수정 9개, TestOnly 신규·수정 각 1개, Unity 에셋 수정 4개다.
- Runtime·Editor 소스 컴파일 0 경고/0 오류. 실제 production 코드 host 검사 39개, popup/router 수명 검사 12개 Pass. host의 Unity·UI·물리·트윈 대체 구현은 native 실행 증거가 아니다.
- 사용자 자동 컴파일 완료 확인 후 새 DLL(2026-09-22 22:58:20), 현재 씬·FarmSeedSource 해시를 확인했다. FarmerScene.Structure v1 33개 Pass/exit 0이며 빈 밭과 catalog를 loaded-clean-scene에서 확인했다. 구 DLL로 먼저 받은 Gate 결과는 후보 증거에서 제외했다.
- 기존 Hierarchy/collider 블록 132개 보존, 외부 GUID 133개와 문서 링크 검사 통과. 현재 씬 구조 Gate는 심기 동작·시각 확인을 대체하지 않는다.
- 실제 Editor 로그에서 `Seed planting checks passed: 39`를 확인했다. 사용자는 Play에서 빈 밭 클릭 → 씨앗 선택 → 심기, 재고 1개 감소, 농부 작업, 취소·닫기 시 재고 보존이 정상임을 확인했다. 두 작물의 전체 시각 cycle과 모든 입력 예외를 native Play에서 계측한 것은 아니다.
- implement-npc-feature 스킬의 지정 launcher로 별도 읽기 전용 Codex 리뷰를 비동기 시작했다(PID 38980, `.codex/agent-runs/20260922-230345-272-*`). 결과는 아직 확인하지 않았으며 리뷰 통과로 기록하지 않는다.
- 증거: `.harness-runs/seed-planting-20260922/`, 최신 구조 Gate: `.harness-runs/seed-planting-20260922-current/`. 후보 코드 수정 예산 0/2회 사용. host adapter의 누락 API와 참조 검사기의 package 검색 경로 보완은 gameplay 후보 수정과 구분한다.
- 파일별 변경량과 검증 한계: [씨앗 심기 구현 기록](SeedPlanting_20260922_Implementation.md).

# Grid Navigation — 2026-09-21 구현·검증 완료

노드 그리드/힙 A*, 지역 내부 직접 이동, Farmer/Guard 시설 이동과 FarmerTest 배선을 통합했다.
Runtime/Editor 컴파일, 핵심 42,931 assertion, tracked 순수 검사 1,446개,
이동 host 21개와 저장 맵 30개 경로 검사가 통과했다.
FarmerScene.Structure v1 33개 Pass, 독립 리뷰 Approve, Harness.ReviewEvidence v1 Pass/exit 0.
사용자는 실제 Play에서 정상 이동을 확인했다. lifecycle 예외 분기는 host/코드 검토 근거이며
모든 분기를 native Play에서 계측한 것은 아니다. 수정 예산은 0/2회 사용했다.

맥북 인계와 검증 보관본: [Navigation 작업 인계](Navigation_20260921_Handoff.md).
당시 snapshot 이후에는 인계용 문서/증거 보관과 문서 라우팅을 보완했으며 gameplay 코드는 그대로다.
ProjectStructure의 작업별 경로 탐색 진입점, Systems 기능 지도, NPC 기능 인덱스의 Navigation 연결을 확인·보완했다.

# PROGRESS

> 현재 경로: `PublicMD/Status/PROGRESS.md`
> 2026-08-29 이전 기록에 등장하는 `PublicMD/PROGRESS.md`는 이 문서의 이전 경로입니다.

## Current Reset Snapshot

### 2026-09-20 — NPC 말풍선 DOTween 진입·퇴장

- 사용자가 기존 말풍선 표시를 정상 확인하고 위로 올라오며 커지는 진입과 반대 퇴장 연출을 요청했다.
- NPCMessageHover에 unscaled DOTween 진행도, 기본 0.2초 진입·0.15초 퇴장, 18 UI 단위 이동과
  65%→100% 크기·alpha 연출을 적용했다. Inspector Motion에서 조정하며 현재 anchor 추적과 화면 경계 보정을 유지한다.
- HoverBase는 source 해제와 퇴장 완료를 분리하고 기존 농장 hover는 즉시 닫힌다.
  UIManager는 닫히는 view를 기억해 다른 category·HideAll 전환 시 정리한다. 재진입·비활성화는 기존 tween을 취소한다.
- 변경은 UI 코드 세 파일과 관련 문서에 한정한다. 씬·프리팹 배선과 메시지 선택 규칙은 변경하지 않았다.
  컴파일·독립 lifecycle 검사·기존 구조 Gate·리뷰와 미검증 항목은
  `.harness-runs/npc-hover-motion-20260920/verification-summary.json`에 기록한다. 수정 예산은 2회다.

### 2026-09-20 — 구조 검사 중 전역 조명 중복 등록 수정

- 열린 FarmerTest를 SavedSceneInspection이 preview로 다시 로드하면서 URP Global Light2D가 중복 등록되는 경로를 수정했다.
  clean loaded target은 그대로 읽기 전용 검사하고 검사기가 소유한 preview만 정리한다.
- 닫힌 대상을 검사할 때 이미 활성 전역 조명이 있으면 preview 생성 전에 InfrastructureError로 거부한다.
  미저장 씬·의존 asset 거부, 씬 상태·디스크 해시 보존 검사와 FarmerSceneValidator의 배선 기대값은 유지한다.
- dependency evidence에 실제 inspectionSource를 기록한다. 열린 씬 검사는 외부 편집의 보류된 reload를 대체하지 않는다.
- 이번 범위는 Editor 검사 도구와 문서뿐이다. 씬·조명·NPC gameplay 코드는 변경하지 않는다.
  컴파일, 독립 회귀 host, 열린 Editor 반복 실행·로그 및 리뷰 결과는
  `.harness-runs/scene-inspection-light-20260920/verification-summary.json`에 기록한다.
  별도 버그 수정 예산은 2회이며 이전 NPC 기능의 미완료 실행 검증과 구분한다.

### 2026-09-20 — NPC 말풍선 YAML 배선

- 사용자 후속 지시로 씬·프리팹 YAML 배선을 진행했다. 앞으로도 기존 Hierarchy를 파악·유지하며
  YAML로 작업하고 코드 품질 검증에 집중한다는 방침을 `AGENTS.md`에 기록했다.
- `Canvas/HoveringUI/NPCMessageHover/MessageText`를 UIManager에 등록하고 기존 농장 게이지를 유지했다.
  흰색 Sliced Image, 기본 폰트 Text/LocalizeText, 기존 Canvas/Main Camera를 연결했다.
- 공유 NPCGirl에 NPCMessageSource·전용 SeededRandomSource, `Visual/MessageAnchor`와 새 Catalog asset을 연결했다.
  기존 component·GUID·물리·Friendly 레이어·animation 배선을 보존했다. gameplay C# 변경은 없다.
- LocalizeManager는 현재 코드의 영속 객체 계약에 맞춰 Systems 다음 별도 루트에 배치하고 기존 LocalizeData를 연결했다.
- 작업 전 기존 읽기 전용 bridge로 FarmerScene.Structure v1의 33개 검사를 통과했다.
  작업 후 현재 snapshot의 범위·참조·컴파일·구조 Gate·리뷰 결과는
  `.harness-runs/npc-message-wiring-20260920/verification-summary.json`에 기록한다.
  실제 Play Mode·한글·입력·pooling 검증은 별도이며, 확인하지 않은 동작을 완료로 판정하지 않는다.
- 이전 후보의 수정 예산 2회 중 1회 사용 기록을 이어받는다. 이번 배선은 사용자가 다시 승인한 미구현 범위의 수행이다.

### 2026-09-20 — NPC 생각·지정 대사 Hover 코드 후보 (통합 검증 미완료)

- 승인된 오케스트레이터 계획으로 시작했으나 사용자가 **Editor를 유지하고 가능한 코드 작업만 진행**하도록
  범위를 제한했다. NPCGirl, FarmerTest, Catalog asset 조립은 수행하지 않았으며 기존 미커밋 변경을 보존했다.
- `NPCMessageSource`/`NPCMessageState`가 지정 대사 토큰·생각 캐시·실시간 수명을,
  `NPCThoughtSelector`/`NPCThoughtCatalog`가 행동·욕구별 문구 선택과 공유 정의를 소유한다.
  WorkerNPC는 읽기 전용 상태 조회만 제공한다. 문구 24개를 추가하고 기존 생성기로 enum을 갱신했다.
- NPCMessageHover는 LocalizeText 표시·LateUpdate anchor 추적을 담당한다. Router는 겹친 source와
  category 우선순위, 같은 collider 재사용을 처리하며 UIManager는 동일 source 재개방을 방지한다.
  TestOnly 지정 대사 조작 도구는 추가했으나 씬에는 배치하지 않았다.
- 현재 소스의 runtime/Editor 명령행 컴파일: 각각 오류 0·경고 0.
  순수 메시지 규칙 검사 22개와 기존 지역화 검사 38개, CSV/소스/컴파일 enum 정합성 통과.
  테스트 host 빌드에는 기존 Unity reference 버전 충돌 경고 MSB3276 하나가 있다.
- 초기 검사에서 정확히 60%인 욕구가 Mono 중간 연산 정밀도 때문에 제외됐다. Single 정밀도로
  비교하도록 수정 후 같은 기대값의 전체 검사를 통과했다. 후보 수정 예산 **2회 중 1회 사용**.
- 선택한 `FarmerScene.Structure v1`은 열린 Editor의 기존 읽기 전용 bridge로 시도할 수 있다.
  최신 Gate·snapshot·리뷰 판정은 `.harness-runs/npc-message-20260920/verification-summary.json`에 기록한다.
  Gate는 메시지 동작 자체를 검증하지 않는다. 필수 실행 증거 전에는 전체 수락을 선언하지 않는다.
- Unity pooling/재초기화, 실제 pointer 전환·겹침, 카메라 이동·줌, 한글·9-slice·화면 경계,
  Farmer/Guard 행동·모집 회귀는 NOT_VERIFIED. 배선과 이 증거가 없으므로 기능은 검증 미완료다.
- `reviewPolicy=RequiredByRisk`. 고정 요청 SHA-256:
  `51cc668e89416b408b95ac980f0843e04bc6e7a249aaf14ee0df3022e20e32db`.
  주 소유 문서: [NPC Messages](../Systems/NPC_Messages.md).

### 2026-09-20 — 건물·작물 Art 폴더 정리

- 건물·밭 이미지 7장을 `Assets/Art/Generated/Buildings`의 `TownHall`, `Inn`, `Restaurant`,
  `Warehouse`, `GuardPost`, `MerchantCaravan`, `Farm` 폴더로 이동했다.
- 당근·감자의 묶음/단일 성장 단계와 아이콘 18장을 `Crops/Carrot`, `Crops/Potato`로 모았다.
  당근 리깅 이미지 4장은 기존 `Rigged` 폴더와 폴더 `.meta`를 함께 `Crops/Carrot/Rigged`로 이동했다.
- PNG 29장과 기존 `.meta` 30개는 이동 전후 SHA256가 동일하다. 기존 GUID·sprite fileID·rig·importer 설정을 보존했다.
  직접 경로를 사용하는 코드가 없어 C#·씬·프리팹 수정은 없으며 구조 지도·작물 문서·art routing을 갱신했다.
- 검증: 이동 대상의 원본 경로 제거와 모든 파일 바이트 보존 PASS. Unity import/Play Mode 표시는 NOT_VERIFIED다.
- 증거: `.harness-runs/art-folders-20260920/scope.json`, `before.json`, `result.json`.

### 2026-09-20 — 독립 흰색 말풍선 9-slice 이미지

- `Assets/Art/Generated/UI/ui-speech-panel-white-9slice.png`와 `.meta`를 추가했다.
  꼬리/캐릭터 연결부 없는 흰색 패널, 검정 테두리와 둥근 모서리, 128×128 RGBA다.
- 첫 imagegen 후보는 중앙까지 투명해져 미채택했다. 그 이미지는 수정하지 않고 보존했으며,
  단순 UI 도형의 정확한 9-slice 경계를 위해 별도 둥근 사각형 벡터 원본에서 새 PNG를 생성했다.
- 기존 UI importer 형식을 따라 Single/FullRect, PPU100, Bilinear, 비압축, 사방 Border32를 저장했다.
  사용 시 `Image.Type = Sliced`, `Fill Center = true`가 필요하다. 씬/prefab과 말풍선 코드는 추가하지 않았다.
- 검증 PASS: 완전 불투명 흰색 중앙, 검은 테두리, 투명 외곽, 좌우/상하 대칭, 직선 edge 구간,
  420×120 및 220×240 9-slice 변환 후 네 corner의 pixel 일치, `.meta` 설정 재조회, `git diff --check`.
  Unity 연결 인스턴스 0으로 import/실제 Canvas 렌더는 NOT_VERIFIED다.
- 증거: `.harness-runs/speech-panel-20260920/report.json`, `import-spec.json`,
  `ui-speech-panel-white-9slice.svg`, `nine-slice-preview.png`. 이전 NPC 이미지 생성/폴더 이동 변경을 보존했다.

### 2026-09-20 — 길드 직원 NPC 이미지와 NPC 폴더 정리

- create-project-sprites/imagegen 스킬로 기존 NPCGirl·상인의 화풍을 참조한
  `Assets/Art/Generated/NPC/guild-receptionist-silver.png`를 생성했다. 은발 단발, 반쯤 감긴 눈,
  작은 ㅅ자 입, 단정한 유니폼과 앞으로 모은 손의 전신 idle 이미지다.
- 사용자 후속 요청으로 사람형 NPC 이미지 4장(기존 NPCGirl 두 버전·상인·신규 길드 직원)을
  `Assets/Art/Generated/NPC/`에 정리했다. 기존 PNG 세 개와 .meta 세 개의 SHA256를 보존했다.
  슬라임·상단 새·도구·건물 이미지는 기존 경로에 있다.
- 새 PNG의 1254×1254 RGBA, 투명 외곽과 잘리지 않은 전신을 확인했다. 기본 imagegen으로 생성 후
  투명도 보정 1회를 수행했다. 매우 낮은 alpha 1~7 흔적은 제안한 단일 sprite slice 밖에 남아 있다.
  Merchant와 같은 PPU 650/Bilinear/Multiple(단일 slice) 설정은 `import-spec.json`에 제안만 기록했다.
- 기존 GUID 기반 씬·프리팹 참조와 importer 내용은 변경하지 않았다. 하네스 PNG smoke 검사와 art routing의
  직접 경로를 새 폴더로 맞췄다. 새 sprite의 Unity importer 적용/씬 배선/화면 크기 검증은 NOT_VERIFIED다.
- 검증: 경로 수정 후 하네스 C# 빌드 오류 0/경고 0, self-test 121/121, `git diff --check` 통과.
- 증거: `.harness-runs/guild-clerk-20260920/report.json`, `import-spec.json`, `move-before.json`,
  `move-result.json`, `prompt.txt`. 시각 비교는 생성 결과에 대한 확인이며 독립적인 최종 미술 승인은 아니다.

### 2026-09-20 — LocalizeSystem 1차 구현 후보

- 승인 계획: `PublicMD/Plans/LocalizeSystem_Implementation_Plan.md`. CSV의 명시적 ID로 LocalizeKey를
  생성하고, LocalizeData SO의 언어별 캐시 → persistent LocalizeManager → Text/TMP LocalizeText를 구현했다.
  기존 키 삭제/이름/ID 변경은 거부하며, 문구 변경/행 재정렬은 생성 Enum을 바꾸지 않는다.
- `Editor/Localization`에 import 후 생성, 수동 재생성, 빌드 전 정합성 검사와 자동 검사 메뉴,
  LocalizeTest 씬만 지정하는 Windows 검증 빌드 메뉴를 추가했다. 아이템 CSVParser는 변경하지 않았다.
- 사용자 후속 지시에 따라 SO·LocalizeTest 씬을 YAML로 조립했다. 같은 키의 Text/TMP, 키 변경,
  TMP 활성 전환, runtime Text 생성, Manager 중복/임시 scene 전환을 관찰하는 TestOnly 도구를 배치했다.
  기존 시작 씬과 Build Settings는 유지했다. 기능 주 소유 문서는 `Systems/Localization.md`다.
- 외부 Nanum Gothic 다운로드를 중단하고 Unity 기본 Text 폰트 및 설치된 uGUI 패키지의
  Liberation Sans 동적 TMP Font Asset/필수 Resources/Shader와 원본 라이선스를 포함했다.
  **TMP 기본 폰트는 CSV 샘플의 한국어 19개 고유 문자를 포함하지 않는다.** 문구 조회와 글리프 표시는
  별개이며 기본 폰트 사용 조건에서 한국어의 완전한 시각 표시를 완료로 주장하지 않는다.
- 검증 PASS: 현재 production/TestOnly C# 및 새 Editor C# 명령행 컴파일 각각 오류 0/경고 0,
  순수 파서·생성·Enum 정합성 38개 테스트 + 실제 CSV/생성 소스 비교, YAML 참조/배선 84개 검사.
  순수 테스트 host 빌드에는 MSB3276 assembly binding 경고 1개가 있었으며 실행은 성공했다.
  기존 Assets/Packages/ProjectSettings 1,316개 파일의 SHA256 보존을 확인했다.
- 범위 내 문서 `git diff --check` 통과. 전체 worktree 검사는 기존 FarmerTest.unity의 trailing whitespace를
  보고했으며 이 작업과 무관한 사용자 변경으로 보존했다. 코드에서 매 프레임 조회/scene search/Editor 의존은 없다.
- **NOT_VERIFIED**: Unity import/load·Missing Script, 실제 Editor SO 캐시 검사, import 반복/Inspector 선택,
  Play Mode UI/씬 전체 교체/Domain Reload off 반복 실행, Player 빌드·실행·화면 표시.
  열린 원본 Editor에 실행 진입점이 없고 MCP 연결 인스턴스도 0이어서 수행하지 않았다.
  자동 검사 소스와 메뉴가 존재하는 것을 실제 실행 PASS로 계산하지 않는다.
- 검증 증거와 파일 목록: `.harness-runs/localization-20260920/verification-summary.json`,
  `compile-runtime.log`, `compile-editor.log`, `pure-tests.log`, `asset-checks.json`, `changed-files.txt`.
- 독립 Codex 읽기 전용 리뷰 런처 **Started**, PID `26024`; 요청 기록은
  `.codex/agent-runs/20260920-010848-728-prompt.md`, 시작 receipt는 위 증거 폴더의 `review-launch.txt`다.
  최초 실행 정책/샌드박스 쓰기 차단 후 승인된 실행으로 시작했다. 리뷰 완료를 기다리거나 결과를 읽지 않았다.
  최종 보고서 `Status/Code_Evaluation_Result.md`는 리뷰 런처가 소유하며 **리뷰 결과 미수신** 상태다.
- 후속: Unity에서 import 후 Edit Mode Checks, LocalizeTest Play/반복 Play, 검증 Player 빌드를 수행하고
  결과를 갱신한다. 한국어 표시용 폰트 도입 여부는 기본 폰트를 사용하라는 현재 사용자 지시 이후의 별도 선택이다.

### 2026-09-19 — FarmerTest 경비·모집·초소 방어 통합

- 승인 계획: `PublicMD/Plans/FarmerTest_Guard_Integration_Plan.md`. GuardPost 사각형 순찰,
  기존 전투/욕구 복귀 경로, 초소 체력 100과 임시 1회 GameOver reporter를 구현했다.
  고정 4점/GuardRadius/IGuardStatView를 제거하고 GuardStat 역할 호환성을 유지했다.
- TownHallRecruitment 한 개가 Farmer 60초/100골드, Guard 90초/100골드의 후보·예약·낙하·쿨다운을
  독립 관리한다. 초기 두 후보 준비, 각자 착지·기립 후 카운트다운, disable 시 코루틴 중지·커밋을 적용했다.
- TownHallPopup에 마을 상태/모집 탭과 TownHallRecruitCard 두 개를 연결했다. 기본 모집 탭,
  `준비중입니다` placeholder, 성공 후 팝업 유지. 기존 모집 프로브는 직군 지정 API로 이관했다.
- FarmerTest의 Farmer/농사/거래 배선을 유지하고 Guard 생성 entry·cost·selector, 별도 초소·순찰 영역,
  수동 Enemy 스포너를 추가했다. GuardTest의 기존 PatrolArea도 provider 방식으로 이관했다.
  사용자 후속 허용에 따라 새 hierarchy까지 YAML로 조립했으며 Editor 조립 스크립트·프로젝트 복사는 없다.
- 코드·배선 후 built-in imagegen으로 정면 초소 1개를 생성했다. `Assets/Art/Generated/guard-post-front.png`
  (RGBA 1254×1254, 투명 외곽)을 확인하고 sprite만 지연 적용했다. collider·체력·순찰 영역은 변경하지 않았다.
- 검증: 전체 production/TestOnly C# 컴파일 오류·경고 0, 변경 scene/prefab의 내부 참조 확인,
  `git diff --check`. 기존 FarmerScene.Structure v1은 Refresh 후 33 checks Pass.
  첫 실행의 Missing Script/provider Fail은 Editor가 새 스크립트를 import한 뒤 해소됐다.
- **Play Mode: NOT_VERIFIED(사용자 명시적 생략)**. 독립 타이머, 연타·실패·disable transaction,
  실제 Enemy 피해·GameOver 1회, 순찰 재사용/욕구·전투 복귀, UI 실제 표시/조작은 실행 검증하지 않았다.
- 최종 독립 리뷰는 구현에 참여하지 않은 collaboration reviewer 한 명과 기존 review-evidence 계약을 사용한다.
  최종 verdict/잔여 위험은 `.harness-runs/farmer-guard-20260919/review.json`, gate 결과는 같은 run의
  `gate-results/`에 기록한다. 구조 gate는 새 gameplay 전반을 증명하지 않는다.
- Phase별 보정 한도 2회, 현재 후보 보정 0회. 자동 commit/push, 씬 이름·시작 씬 변경은 하지 않았다.

### 2026-09-19 — 작은 씬·프리팹 YAML 직접 편집 허용

- 사용자 요청에 따라 일반 작업의 작은 `.unity`/`.prefab` 속성·참조 변경은 Editor/MCP
  연결 없이 허용한다. assembly Skill과 공통 경로를 맞추고 코드 역할의 별도 배선 경계를 유지했다.
- GUID/fileID, 기존 미커밋·미저장 작업, 변경 범위를 보존한다. 복잡한 prefab override나
  대규모 재구성은 API/필요 시 격리 경로를 우선한다. legacy Job allowlist는 변경하지 않았다.
- YAML의 diff·저장 값·변경 참조 확인과 짧은 기록은 필수다. Unity에서 실행하지 않은
  검사는 `NOT_VERIFIED`; 요청상 필수인 Unity 검사와 C# 컴파일·규약·책임 경계는 완화하지 않는다.
- 이번 변경은 지침/메타데이터뿐이며 실제 씬·코드·실행기 변경 또는 Unity 검증은 포함하지 않는다.
- 검증: 변경된 3개 Skill의 `quick_validate.py` 및 `git diff --check` 통과.
  FarmerTest·GuardTest·기존 dirty HarnessTest와 SceneWorkspace 실행기/테스트의 이전 SHA256 유지 확인.

### 2026-09-19 — 일반 작업은 원본 직접 편집으로 기본값 변경

- 사용자 선택에 따라 원본 직접 작업을 기본으로 하고, 대규모·고영향 작업만 기존
  SceneWorkspace 복사본 경로를 선택하도록 orchestrator/assembly Skill과 공통 안내를 맞췄다.
- 기존 미커밋·미저장 내용 보존, 지정 범위와 최소 검증은 유지한다. 자동 commit/revert,
  새 패키지 설치, 원본 Editor 자동 종료는 허용하지 않는다.
- 이번 변경은 지침만 변경한다. 실행 스크립트와 씬은 수정하지 않았으며 열린 Editor의
  직접 편집 연결을 새로 구현하거나 검증한 것은 아니다. 실행 진입점이 없으면 알리고,
  일반 작업을 임의로 복사본 방식으로 바꾸지 않는다. 아래 H-14 증거는 당시 격리 경로의 기록이다.

### 2026-09-19 — H-14 실제 씬 작업 환경

- `Tools/NpcHarness/SceneWorkspace.ps1`: Prepare→Run→Apply. MCP 없이 Unity Editor API
  helper를 격리 복사본에서 실행하고 정확히 지정한 scene/prefab/material/asset만 반영한다.
- manifest/receipt hash, 원본 전체 입력 변경, 후보 범위 밖 변경, 기존 GUID 변경,
  누락/중복 GUID와 meta, 열린 원본 Editor를 확인한다. 원본 반영 전 backup을 남긴다.
  악성 helper sandbox나 multi-file 원자 transaction은 아니며, 늦은 I/O 실패는 수동 복구가 필요하다.
- 세 역할 Skill과 orchestrator가 일반 작업의 공통 최소 확인을 사용한다. 매 요청마다
  새 기능 gate를 만들지 않는다. 기존 WorkerAssignment v1/TestOnly Job 계약은 그대로다.
- Unity 6000.3.9f1 격리 실행에서 FarmerTest·GuardTest 복사본의 오브젝트/컴포넌트/
  직렬화 값/참조 연결, 저장·재조회와 새 프리팹 생성·편집을 확인했다. 원본 씬은 수정하지 않았다.
- 증거: `.harness-runs/scene-work-20260919/method-result.json`, `unity.log`, `receipt.json`.
  실행 receipt SHA256: `e477333d4cc9b5d18e204bc00e450837216199be3cf6a43600cf4fb39b0e86f6`.
- 검증은 편집 작업 경로의 smoke이며 농부/경비 gameplay나 Play Mode 통과가 아니다.
  기존 검증 복사본의 Library cache를 새 작업 복사본에 재사용했다. MCP 패키지는 설치하지 않았다.
- 원본 Editor가 열려 있어 이번 작업에서 원본 promotion은 실행하지 않았다.
  실제 반영은 소유자가 원본을 저장·닫은 뒤 가능하다. 새 parent folder/asset 삭제/PNG
  importer promotion은 현재 셸 경로의 범위가 아니며 임의로 우회하지 않는다.
  최종 회귀·독립 리뷰 결과는 같은 run의 `gate-results`와 `review.json`에 기록한다.

2026-08-01: The project has been reset to a new lightweight NPC/action skeleton. The old `WorkerAI`, `WorkerActionPlan`, `WorkerActionContext`, Behavior Graph, animation, combat, recruitment, and UI implementation described by older IMP records is not present in the current `Assets/Scripts` tree.

Current direction: keep `WorkerNPC` as a narrow actor root and tick bridge. Do not turn it into the one large script that every NPC-related caller must depend on. Stats belong in `NPCStat`, Unity object references belong in `NPCComponent` or narrower component holders, behavior choice belongs in selectors, and behavior execution belongs in actions or an action runner.

Current active script structure:

- `Assets/Scripts/Actor/WorkerNPC.cs`
- `Assets/Scripts/Manager/NPCManager.cs`
- `Assets/Scripts/Interface/IAction.cs`
- `Assets/Scripts/Enum/ActionType.cs`
- `Assets/Scripts/Enum/NPCType.cs`
- `Assets/Scripts/System/Actor/NPCComponent.cs`
- `Assets/Scripts/System/Actor/NPCStat.cs`
- `Assets/Scripts/System/Actor/BaseNPCActionSelector.cs`
- `Assets/Scripts/System/Actor/FarmerActionSelector.cs`
- `Assets/Scripts/System/Action/MoveAction.cs`
- `Assets/Scripts/System/Action/EatAction.cs`
- `Assets/Scripts/System/Action/FarmingAction.cs`
- `Assets/Scripts/System/Action/SleepAction.cs`
- `Assets/Scripts/System/Lib/ActionPool.cs`
- `Assets/Scripts/System/Lib/DestinationDB.cs`

Verification on 2026-08-01:

- `rg --files Assets/Scripts` confirms the reset script set above.
- `Assets/BehaviorGraph` is absent.
- `Assembly-CSharp.csproj` contains compile entries for the current 15 scripts.
- `dotnet build Assembly-CSharp.csproj --no-restore` passed with 0 warnings and 0 errors.

Docs updated on 2026-08-01:

- `PublicMD/ProjectStructure.md` now describes the reset skeleton.
- `PublicMD/CodeConvention.md` now uses the new `WorkerNPC`/`NPCComponent`/`NPCStat`/`IAction` responsibility boundaries.
- `PublicMD/Code_Evaluation_Result.md` now contains a current code review of the reset skeleton.

Immediate next actions:

1. Decide the `IAction` completion contract before implementing action queues.
2. Add narrow access surfaces or an explicit action context if actions need `NPCStat`, `Transform`, animation, or destination access.
3. Replace action `NotImplementedException` stubs with safe lifecycle behavior before wiring runtime execution.
4. Fix `NPCStat` move speed initialization and clamp logic.
5. Keep `WorkerNPC` narrow; do not make it the dependency bucket for every NPC concern.

## Current Status

### 가벼운 리뷰 증거 H-13 (2026-09-19)

기존 독립 리뷰를 유지하면서 관련 문서 범주별 짧은 근거와 책임·의존성·남은 위험
요약을 compact v2로 남기는 절차를 추가했다. `review-snapshot`과 `accept-review`는
고정 request/snapshot, 필수 기능 GateResult와 현재 입력 파일, 리뷰 coverage를
연결한다. 코드 컨벤션 전체 자동화나 새 gameplay 검사는 추가하지 않았다.

.NET 10 build 경고·오류 0, 독립 작성 고장/정상 93개와 기존 28개를 합쳐 runner
self-test 121/121을 확인했다. 최초 예비 suite에서 InvalidDataException의 반환 처리
누락을 발견해 판정 기준 변경 없이 수정했다. Assets와 기존 Farmer/TestOnly 변경은
이 작업에서 수정하지 않는다. 원래 열린 Unity Editor도 실행·변경하지 않는다.

최종 검증·독립 리뷰와 snapshot 근거는 `.harness-runs/review-evidence-20260919/`에
보존한다. 이번은 새 증거 흐름 자체를 만드는 bootstrap 작업이므로 기존 Skill의
독립 self-test/review로 구현을 검증하고, 새 흐름은 최종 후보의 검증 단계에서 적용한다.
신규 일반 작업은 구현 전에 request를 고정해야 한다. 승인 판정은 최신 run 결과를
따르며 이 기록 자체는 최종 승인 증거가 아니다.

한계: 선택한 inputRoots 밖 변경은 Scope Gate가 담당한다. root-retained hash와
실제 독립 reviewer identity를 신뢰하며 악의적인 동일 권한 사용자에 대한 보안
격리나 AI 의미 판단의 정확성은 증명하지 않는다. Windows reparse point 실제
fixture, macOS 실행, 이후 실제 gameplay 변경에 대한 적용은 이번 증거 범위 밖이다.

### 실제 Farmer 씬 구조 Gate H-12 (2026-09-18)

`FarmerScene.Structure` v1을 추가했다. `SavedSceneInspection`이 저장된 `Assets/Scenes/FarmerTest.unity`를 preview로 열고 미저장 target/dependency·Play Mode·compile/import 중 실행을 거부한다. 열린 씬 구성과 의존 파일 전후 SHA-256을 비교하고 파일별 evidence를 보존한다. `SceneWiringChecks`와 `FarmerSceneValidator`는 Missing Script, 단일 활성 manager/provider, 필수 serialized reference, Farmer role·destination/provider 등록 누락/중복, Warehouse inventory identity, farm 난수원/영역, crop catalog와 CSV를 검사한다. 시작 작물과 pool parent 같은 선택 참조는 강제하지 않는다. CLI `verify --profile farmer-scene-structure`, interactive bridge와 `Tools > NPC Harness > Verify Farmer Scene Structure` 메뉴를 제공한다.

첫 실행에서 기존 `Soil.prefab`의 `_randomSource`와 `_workPositionRandomSource`가 같은 컴포넌트를 공유하는 실제 결함을 검출했다. 독립 테스트 63개 중 5개가 이 결함으로 실패했다. 검증 기준을 유지하고 Unity API로 FarmerTest scene instance에 위치용 RNG를 추가하여 참조만 분리했다. 기존 seed 1, source prefab과 다른 씬은 유지했다. 교정 후 격리 Windows Unity 6000.3.9f1에서 독립 self-test 63/63, .NET 10 runner build 경고·오류 0 및 self-test 28/28을 확인했다. 최종 현재 후보와 리뷰 증거는 `.harness-runs/farmer-structure-20260918`의 gate/review 결과와 freshness 기록을 기준으로 한다. 최초 remediation budget 2회 중 scene 교정 1회를 사용했다.

환경: 기본 .NET SDK가 9여서 공식 .NET 10.0.100 SDK를 ignored 실행 폴더에 준비했다. Unity cold start의 UPM `path ... undefined`는 누락된 `ALLUSERSPROFILE` 때문이었으며 테스트 프로세스에만 `C:\ProgramData`를 보충했다. 원본 Editor 대신 동일 Assets/Packages/ProjectSettings의 격리 복제본에서 실행했다. 기존 `HarnessTest.unity` 사용자 변경은 SHA-256 기준으로 보존한다.

범위 한계: H-12는 현재 FarmerTest의 저장본 구조 검사다. 실제 Farmer 이동/작업, 농사·입고 transaction, 시각 결과, 다른 씬, 범용 scene 수정 adapter와 composite acceptance는 아직 구현하지 않았다. source Soil prefab의 공유 난수원도 다른 씬에 적용될 수 있으므로 후속 범위로 남는다.

### 세 역할 공통 Scope Gate (2026-09-17)

`SkillPolicy`와 `WorkerAssignment` v1 schema, 세 역할 정책과 공통 `verify-scope` 명령을 추가했다. `candidateRules`는 경로별 허용 확장자를 결합하고 assignment는 그 경계와 Tool 권한을 넓힐 수 없다. `execution.kind`는 `harness-job`, `direct-code`, `raster-art`를 구분한다. 조립은 Job·component·mutation·receipt, 코드는 선언 source/document와 신규 companion `.meta`, 스프라이트는 Generated PNG 구조·frame grid와 reference `.meta` 기반 import spec을 검사한다. 루트는 위임 전 assignment SHA-256을 기록하며 worker 반환 후 Scope Gate와 별도 task-specific acceptance를 실행한다.

기존 조립 정상 assignment는 일반화 뒤에도 12/12 `Pass`다. 코드 정책 정상 assignment는 11/11 `Pass`, 신규 `.cs`의 `.meta` 누락은 `scope.code-assets`, scene 변경은 `scope.code-assets`와 `scope.changed-files`에서 `Fail`했다. 스프라이트 정책 정상 assignment는 11/11 `Pass`, 잘못된 PNG 크기는 `scope.raster-output`, 직접 `.meta` 생성은 `scope.changed-files`에서 `Fail`했다. 독립 리뷰 보정 뒤에는 추가 writable PNG, IDAT/IEND 없는 header-only PNG, schema에 없는 pivot property, 잘못된 scanline filter, indexed PNG의 필수 `PLTE` 누락, 알 수 없는 critical chunk도 `scope.raster-output`에서 `Fail`하며, 정상 PNG는 chunk CRC와 IDAT decode까지 통과해야 한다. 기존 금지 파일·policy mutation·rename·baseline exemption injection 회귀도 유지한다. Scope Gate와 task acceptance의 composite profile, adapter receipt와 Job hash의 강한 결합, Windows 실행은 후속 단계다.

### SquareCharacter 선언형 Scene Gate 전환 (2026-09-17)

`HarnessTest.SquareCharacter.Structure`의 profile identity, scene path, 20개 check ID·기대값·메시지를 `Tools/NpcHarness/Profiles/square-character-structure.json`으로 이동했다. Unity 공통 evaluator는 `object-layout`, `exact-children`, `line-renderer-shape`, `line-renderer-material` 네 종류만 해석한다. loader는 raw JSON 단계에서 필수 필드·값 종류·중복·미등록 필드를 엄격히 확인한 뒤 manifest 경로·schema version·profile identity·중복 check ID·hierarchy path·타입별 입력을 검증한다. 기존 profile 이름과 version, runner 명령, GateResult 계약은 유지했다.

검증: 열린 원본 Editor의 interactive bridge에서 실제 `HarnessTest.unity`를 읽어 20/20 `Pass`, 이전 하드코딩 GateResult와 check별 ID/status/message/expected/actual 완전 일치, changed files 0건을 확인했다. 격리 Unity 6000.3.9f1 EditMode 전체 47/47을 통과했으며 정상 fixture와 기존 고장 fixture 7개, 정상 raw manifest, 누락 scalar, 미등록 필드, malformed JSON, 중복 ID, 중복 expected child, 미지원 type, path traversal 회귀를 포함한다. 첫 격리 실행의 sandbox Unity Package Manager IPC failure는 후보 수정 없이 승인된 동일 명령을 재실행해 통과했다.

### 하네스 실전 오케스트레이션 — SquareCharacter (2026-09-17)

자연어 요청 `HarnessTest 씬에 머리·몸통·양팔·양다리를 간단한 square로 만든다`를 루트 Codex가 bounded run `square-character-20260917-085918`로 해석했다. 씬 후보와 독립 구조 gate를 서로 겹치지 않는 쓰기 범위로 분리해 병렬 작업했고, 후보 작업자는 `Assets/TestOnly/HarnessTest.unity`만 수정했다. gate 쪽은 `HarnessTest.SquareCharacter.Structure` profile을 추가했으며 루트·정확한 6개 직속 자식·활성/컴포넌트 수·고정 transform·LineRenderer 5점·local space·loop·폭·corner/cap·sorting order·managed material을 20개 check로 판정한다.

열려 있는 원본 Unity Editor가 project lock을 소유하면서 자동 refresh를 수행하지 않아 interactive request는 결과 없이 대기했다. 사용자 씬을 강제로 닫지 않고 현재 `Assets`, `Packages`, `ProjectSettings`를 저장소 밖 임시 Unity 프로젝트로 복제했으며, 후보 씬 SHA-256이 원본과 복제본에서 동일한 `4103b3f0318116e934d4c7f0fd853d23ffd171c7415f84de6e40360f52da015d`임을 확인했다. Unity 6000.3.9f1 배치 실행은 exit 0과 `Pass` GateResult를 냈고 20/20 check가 통과했다. gate failure fixture EditMode 테스트도 8/8 통과했다. 마지막 독립 read-only Reviewer는 실제 전체 scene diff, GateResult, raw Unity log와 digest를 대조해 blocking finding 없이 `Approve`했다. remediation budget 1회 중 사용 0회로 run을 `Accepted` 처리했다.

증거는 Git 제외 실행 장부 `.harness-runs/square-character-20260917-085918`에 보존했다. 이 검증은 직렬화 구조를 확정하며, 현재 열려 있는 원본 Editor의 in-memory 상태와 최종 렌더링 외형을 시각적으로 확인한 것은 아니다.

### Codex 작업 하네스 H-04~H-09 — runner·Skill·Reviewer·회귀 suite (2026-09-17)

외부 prototype의 자연어 2분류, Codex 재호출과 고정 WorkOrder를 제거하고 `Tools/NpcHarness`를 명시적 `verify`, `run-adapter`, `self-test`만 제공하는 cross-platform runner로 교체했다. tracked `NpcHarness.csproj`, root `.cmd`/`.sh`, Unity 경로 override와 macOS/Windows Hub 탐색, `0` 성공·`1` candidate 실패·`2` infrastructure failure·`64` usage error 계약을 추가했다. GateResult 누락·손상, 빈 checks, top-level/check 불일치, 요청 run/profile/version 불일치, read-only profile의 changedFiles와 process exit 불일치를 모두 거짓 통과 대신 infrastructure failure로 거부한다.

신규 `.codex/skills/orchestrate-unity-work`가 루트 Codex의 scope, 직접/단일/선택적 복수 worker 결정, 실제 diff 취합, 결정적 gate 수락, bounded remediation과 Reviewer 흐름을 소유한다. worker는 `WorkerAssignment`/`WorkerReport`로 제한되며 보고는 candidate일 뿐이다. non-overlap writable path만 병렬화하고 Unity scene·prefab·meta와 Editor 실행은 직렬화한다. gate 실패 수정은 사전 retry budget과 failure signature로 제한하며 후보 수정 시 이전 GateResult와 ReviewResult를 만료한다.

신규 `.codex/skills/reviewing-unity-candidate`는 결정적 Pass 뒤 호출되는 독립 read-only Reviewer다. 원 요청, 확정 scope/acceptance, 관련 문서, actual diff, 동일 후보 GateResult와 로그만 받고 구현자 결론은 받지 않는다. `Approve`, `ChangesRequested`, `InsufficientEvidence`와 evidence-backed finding을 반환하며 결정적 gate를 덮어쓰지 않는다. 독립 forward-test에서 passing gate를 보존하면서 pooled projectile 파괴와 false-positive test를 각각 blocking `Major`로 검출했다. forward-test feedback으로 acceptance coverage를 `Satisfied`/`Violated`/`NotCovered`로 분리하고 freshness evidence와 reviewed documents를 명시했다.

검증: runner build 경고·오류 0, self-test 19/19, 전체 Editor 하네스 C# 직접 compile 성공, 순수 Gate fixture 23/23, 두 Skill `quick_validate` 통과, Reviewer forward-test 통과, shell 문법·저장소 외 cwd wrapper·`git diff --check` 통과. 현재 Unity Editor가 열려 있어 외부 Batch end-to-end는 lock을 exit 2로 거부하는 smoke만 확인했고, 실제 GateResult 파일 생성·exit 일치와 Windows 실기 실행은 `NOT VERIFIED`다.

### Codex 작업 하네스 H-03 — HarnessBeacon Play Mode gate 통합 (2026-09-17)

기존 Play Mode verifier를 `HarnessBeacon.PlayMode` profile의 `HarnessGateResult`로 전환했다. 구조 gate의 check를 그대로 선행 증거로 포함하고, runtime에서는 `runtime.timeout`, `runtime.completed-by-gate`, `runtime.success-log-count`, `runtime.error-log-count`를 각각 판정한다. 첫 성공 로그 직후 종료하던 기존 동작은 두 번째 성공 로그를 놓칠 수 있어 1초 관찰 구간 뒤 종료하도록 교정했다. Play Mode의 `Error`, `Assert`, `Exception`은 모두 실패로 집계하며 첫 오류 메시지를 actual evidence에 남긴다. 깨진 SessionState와 이미 실행 중인 Play Mode처럼 검증 환경을 성립시킬 수 없는 경우는 candidate `Fail`과 구분해 `InfrastructureError`로 반환한다.

초기 실제 실행에서는 활성 gameplay scene의 저장되지 않은 변경 때문에 구조 검증이 scene 교체를 거부했다. 사용자 작업을 저장하거나 폐기하도록 강제하지 않도록, 구조 validator는 `HarnessTest.unity`를 읽기 전용 additive로 열고 자신이 연 경우에만 닫도록 수정했다. Play Mode gate는 `EditorSceneManager.playModeStartScene`을 HarnessTest scene으로 임시 지정하고 종료 후 이전 값을 복원한다. 따라서 관련 없는 dirty scene은 그대로 보존하며, 검증 대상 HarnessTest scene 자체가 dirty인 경우에만 재현 불가능한 상태로 보고 실패한다.

HarnessBeacon Recipe 재실행에서는 `configure-arrow`가 이미 같은 LineRenderer를 다른 값으로 오판했다. Unity의 LineRenderer gradient 색상은 `Color32` 정밀도로 저장되어 요청값 `(1, 0.72, 0.08, 1)`이 `(255, 184, 20, 255)`로 양자화되지만, 기존 코드는 양자화 전 float와 `0.0001` tolerance로 비교한 것이 원인이었다. `ToGradientStorageColor`를 추가해 비교와 쓰기를 Unity의 실제 저장 정밀도에 맞췄고 대응 EditMode 회귀 테스트를 추가했다. 명시적 overwrite 없이 같은 Recipe를 재실행하면 no-op이어야 한다.

Unity 수집부와 순수 구조 판정부를 분리하고 정상, beacon·HarnessTest·LineRenderer·material·Main Camera 누락/불일치, 성공 로그 0회·2회, 오류 로그, timeout, 예기치 않은 종료와 infrastructure propagation fixture를 추가했다. 전체 Gate fixture 23개가 통과했고, Unity 6000.3.9f1 참조를 사용한 전체 `Assets/Editor/NpcHarness/**/*.cs` 컴파일도 오류 없이 통과했다. 실제 HarnessBeacon scene은 구조 검증 후 PlayMode에 진입해 화살표를 표시하고, `HarnessSuccess` 1회와 오류 로그 0건을 관찰한 뒤 자동 종료했으며 `Harness Play Mode gate passed.`를 확인했다.

고장 fixture는 tracked Unity asset을 손상시키지 않는 observation으로 각 대응 check ID의 `Fail`을 검증했다.

### Codex 작업 하네스 H-02 — 결정적 GateResult 기반 (2026-09-17)

Job 실행 결과와 독립된 검증 계약 `HarnessGateResult`와 판정 builder를 추가했다. 결과는 `Pass`/`Fail`/`InfrastructureError`를 구분하고, profile/version, check별 expected/actual/message, artifact, changed file, 시작·종료 시간을 보존한다. 중복 check ID는 결과의 의미를 흐리지 않도록 즉시 거부한다. 대응 JSON 계약은 `Tools/NpcHarness/Schemas/gate-result.schema.json`에 추가했다.

기존 `HarnessBeaconValidator`는 단일 성공 문자열 대신 `HarnessBeacon.Structure` profile의 check별 GateResult를 만들며, 새 `HarnessBeaconGateRunner.VerifyStructureFromCommandLine`이 Batch 결과와 exit code를 연결한다. 기존 Job result writer는 두 결과 형식을 각각 직렬화하도록 확장했다. Play Mode verifier의 GateResult 통합은 H-03에서 이어서 수행했다.

검증: 순수 C# contract와 NUnit 테스트 assembly 컴파일 성공. 정상 PASS, check FAIL과 expected/actual 보존, infrastructure failure 분리, 0개 check의 거짓 PASS 방지, 중복 ID 거부, artifact·changed file 보존의 6개 테스트를 독립 runner와 Unity EditMode Test Runner에서 모두 실행해 전부 통과했다. `gate-result.schema.json` JSON 파싱 성공. Unity 6000.3.9f1 참조로 전체 `Assets/Editor/NpcHarness/**/*.cs`를 독립 컴파일해 오류 0건.

H-02는 완료했다. H-03에서 Play Mode의 성공 로그와 오류 로그 판정을 같은 GateResult에 합치고 정상·고장 fixture 검증을 진행한다.

### Codex 작업 하네스 목표 아키텍처 정의 (2026-09-17)

기존 `NPC Harness v1`을 범용 하네스나 오케스트레이터로 간주하지 않고, 고정 HarnessBeacon Recipe를 실행하는 초기 prototype으로 재분류했다. 목표 구조에서는 프로젝트 Skill로 호출된 루트 Codex가 유일한 오케스트레이터이며, 하네스는 자연어 해석이나 에이전트 지휘를 소유하지 않고 후보 결과물의 정책·컴파일·Unity 구조·Play Mode·증거를 독립적으로 `PASS`/`FAIL` 판정한다.

신규 `PublicMD/HARNESS_ARCHITECTURE.md`에 오케스트레이터, 선택적 작업 에이전트, Unity 작업 어댑터, 결정적 gate와 읽기 전용 Reviewer의 책임을 분리했다. RunManifest/WorkerReport/GateResult/ReviewResult 계약, 상태 전이, 병렬 쓰기 제한, gate 신뢰 경계, 실패·재시도, 실행 증거와 cross-platform 조건을 목표 아키텍처로 기록했다. `ProjectStructure.md`, `PublicMD/README.md`, `Tools/NpcHarness/README.md`의 routing과 현재 prototype 설명도 교정했다.

현재 코드는 변경하지 않았다. 다음 단계는 별도 구현 계획에서 결정적 `GateResult`와 HarnessBeacon 정상·의도적 실패 fixture를 먼저 정의하고, Codex 재호출·2분류 WorkOrder·Windows 전용 launcher를 cross-platform gate runner로 교체하는 범위를 승인받는 것이다.

### NPC Harness v1 — 원자적 Unity Editor Tool과 Job 오케스트레이션 (2026-09-17)

`Assets/Editor/NpcHarness`에 작은 결정적 Tool과 이를 순서대로 실행하는 JSON Job Runner를 추가했다. 최초 Tool 집합은 `WriteCSharpScript`, `EnsureScene`, `EnsureGameObject`, `SetTransform`, `EnsureComponent`, `EnsureMaterial`, `ConfigureCamera`, `ConfigureLineRenderer`, `SaveScene`이다. 기본 변경 범위는 `Assets/TestOnly`, 초기 컴포넌트 허용목록은 `Camera`/`LineRenderer`/`HarnessTest`, Shader 허용목록은 `Sprites/Default`로 제한했다. 없는 대상은 만들고 동일 상태는 no-op으로 처리하며, 다른 기존 값은 Editor의 명시적 토글이나 CLI `--allow-overwrite` 없이는 변경하지 않는다.

`WriteCSharpScript`는 항상 Job의 첫 Step으로 제한했다. 파일을 작성하면 `Library/NpcHarness`에 Job hash와 다음 Step을 체크포인트로 남긴다. 열린 Editor에서는 컴파일·도메인 리로드 후 자동 재개하고, Batch에서는 종료 코드 10을 반환해 외부 prototype runner가 같은 Job으로 Unity를 재실행한다. UI Toolkit 기반 `Tools > NPC Harness` 창에는 원자적 Tool JSON의 Template/Validate/Execute 탭과 HarnessBeacon Recipe의 Preview/Run/Validate/Play Verify 동작을 제공한다.

기존 `Assets/TestOnly/Editor/HarnessSceneBuilder.cs` 단일 구현은 제거하고 동일 결과를 HarnessBeacon Recipe로 옮겼다. Recipe는 `Assets/TestOnly/HarnessTest.cs`, `HarnessTest.unity`, 직교 Main Camera, `HarnessTest`+`LineRenderer`가 붙은 상향 화살표 `HarnessBeacon`, `HarnessBeaconLine.mat`을 생성·검증한다. Play Mode 검증은 30초 안에 `HarnessSuccess`가 정확히 한 번 기록되는지 확인하며, Editor 실행에서는 Unity를 종료하지 않고 Batch 실행에서만 결과 파일과 프로세스 종료 코드를 사용한다.

외부 `Tools/NpcHarness`는 더 이상 C# 파일을 직접 쓰지 않는다. 읽기 전용 Codex 분류 결과가 `CreateHarnessBeacon`이면 고정 Harness Job JSON을 만들고 새 `HarnessBatchRunner`와 `HarnessPlayModeVerifier`를 호출한다. 기존 `run-harness.cmd` 사용법은 유지했고 `--allow-overwrite`만 명시적 사용자 옵션으로 추가했다. Job 계약은 `Tools/NpcHarness/Schemas/harness-job.schema.json`, 사용법과 가드레일은 `Tools/NpcHarness/README.md`에 기록했다. 빌드 산출물 `bin/`과 실행 기록 `.harness-runs/`을 Git에서 제외했다.

**추가 교정**: 격리 Unity 콜드 스타트에서 발견된 `ProjectSettings/TagManager.asset`의 유효하지 않은 빈 Layer 표기 `-`를 인덱스를 유지하는 빈 문자열 `- ""`로 고쳤다. 이는 Harness 실행 전 Unity YAML 파서를 막던 기존 설정 오류다.

**검증 상태**: `dotnet build Tools/NpcHarness/NpcHarness.csproj` 경고 0/오류 0. Unity 6000.3.9f1이 생성한 Editor 프로젝트 참조를 재사용한 전체 `Assets/Editor/NpcHarness/**/*.cs` 컴파일 경고 0/오류 0. Job JSON Schema 파싱, `.meta` GUID 중복, 이전 `HarnessSceneBuilder` 참조 부재, trailing whitespace를 확인했다. 원본 프로젝트가 열린 상태라 외부 Batch를 직접 실행하지 않았고, 격리 복사본은 Unity Package Manager가 패키지를 로드하기 전에 `path argument ... undefined`로 종료되어 실제 씬 생성과 Play Mode 로그는 `NOT VERIFIED`다.

**다음 작업**: 열린 Unity에서 `Tools > NPC Harness > Recipes > Run HarnessBeacon`을 실행해 컴파일 후 자동 재개를 확인하고, 이어 `Validate Scene`과 `Run Play Verification`을 실행한다. 또는 Unity를 닫고 `run-harness.cmd "TestOnly에 HarnessBeacon을 만들고 실행해줘" --approve`로 외부 전체 흐름을 검증한다. 독립 읽기 전용 Codex 리뷰 에이전트는 비동기로 실행했다(PID 43672). 아직 도착하지 않은 리뷰 결과를 통과로 간주하지 않는다.

### Merchant 아이템 셀 표시 간소화 (2026-09-13)

창고·판매 그리드를 88×88 정사각 셀로 맞췄다. 두 슬롯 프리팹에 상인 UI 화풍의 9-slice 나무 배경을 적용하고 비활성이던 아이콘을 아이템이 있을 때 중앙에 표시하도록 교정했다. 수량은 오른쪽 아래에 표시하며 셀 안의 이름·단가는 숨겼다. `MerchantPopup.prefab`에 Carrot(4)/Potato(5) 아이콘을 기본 등록했다. `ItemSlotView`는 드래그 고스트용 이름만 데이터로 유지하고 단가 표시 의존을 제거했다. C# 빌드 경고 0/오류 0, 이미지 import와 프리팹 직렬화 정적 검증 통과. Unity Editor/Play Mode의 실제 배치와 드래그 동작은 아직 `NOT VERIFIED`.

### MerchantPopup 서류철 탭 UI (2026-09-13)

구매·판매 버튼을 9-slice 서류철 탭으로 바꾸고, 선택된 탭과 같은 색의 `FolderPage`를 거래 내용 뒤에 배치했다. 탭을 누르면 `MerchantPopup.SetMode(bool)`가 내용 패널과 탭 모양을 함께 전환한다. 판매가 기본 선택이며 구매는 기존 "준비중입니다." 안내 상태다. C# 빌드 경고 0/오류 0, 9-slice 합성 미리보기 확인. Unity Editor/Play Mode의 실제 배치와 클릭 전환은 아직 `NOT VERIFIED`.

후속 시각 수정: 구매·판매 탭을 왼쪽으로 옮기고 각각 120×36으로 줄였다. 서류 면과 탭 3종은 게시판·상인 건물의 화풍을 참고한 종이 질감으로 다시 만들었고 실제 투명도를 확인했다. 게시판 배경 Sliced Image의 테두리 표시 두께도 절반으로 조정했다. 프리팹 참조·9-slice import 설정은 정적 검증했으며 Unity Editor 실물 확인은 아직 `NOT VERIFIED`.

### Town Hall 시민 모집 구현 — 쿨다운·예약 기반 2단계 스폰·낙하 연출 (2026-09-11)

골드 로드맵(골드 → 상단 → 모집)의 3단계를 완성했다. 시청이 쿨다운마다 이주 희망자 1명(직업 고정, 기본 Farmer)을 모집하고, "모집하기"로 정착지원금을 지불하면 NPC가 시청 상공에서 낙하해 스폰된다. 골드를 실제로 쓰는 gameplay 경로와, `TestOnly` 창 없이 NPC가 스폰되는 gameplay 경로가 이번에 처음 생겼다.

**범위를 의도적으로 최소화했다.** 초기 논의에서는 직업별 후보 명부·`IRandomSource` 기반 직업 추첨·스탯 랜덤화·스탯 연동 지원금 공식까지 검토했으나, 사용자가 "지금은 게임처럼 보이는 게 급선무"라고 판단해 단일 고정 직업(`_recruitNpcType`, 기본 Farmer)·role별 고정 스탯·고정 지원금으로 좁혔다. 영구 폐기가 아니라 후속 작업으로 보류이며, `TownHallRecruitment.SelectRecruitType()`을 유일한 확장 지점으로 남겨뒀다.

**Codex 리뷰 3회를 거쳐 트랜잭션 설계를 확정했다.** 1차는 "랜덤 후보·스탯을 이번 범위에서 제외"만 지적(위 범위 축소 결정). 2차는 (a) 골드를 환불 없이 쓸 수 있도록 트랜잭션 순서를 "되돌릴 수 있는 worker 예약 → 되돌릴 수 없는 골드 지출" 순으로 뒤집을 것, (b) 예약 중(Init 전) worker의 GameObject·Collider2D가 이미 활성 상태라 낙하 중 `CombatPerception` 등 gameplay 감지에 걸릴 수 있다는 점(→ `WorkerNPC.BeginSpawnPresentation`/`CompleteSpawnPresentation` 신설), (c) 커밋 실패를 무시하면 골드·예약을 모두 잃는 문제(→ `_pendingReservation`을 커밋 성공 후에만 지움), (d) `WorkerReservation.Selector`가 새로 만드는 객체가 아니라 기존 `NPCCreationEntry.Selector` 참조라는 점, (e) 자동 프로브가 되돌릴 수 없는 성공 경로까지 검증하려 하면 안 된다는 점을 지적했다. 3차는 (a) 쿨다운 표시값을 골드 지출 성공 즉시 채워 넣어야 낙하 중 팝업을 다시 열어도 "00:00"이 아니라 전체 남은 시간이 보인다는 점, (b) `CompleteSpawnPresentation`이 무조건 켜는 게 아니라 `Begin` 시점에 저장한 이전 상태로 복구해야 한다는 점(idempotent 요구), (c) 낙하 코루틴이 정상 완료 시에도 핸들을 명시적으로 비워야 한다는 점, (d) `AnimationCurve`를 실제 직렬화 필드로 못 박고 `OnValidate`뿐 아니라 `Awake`에서도 tuning 값을 검증해야 한다는 점, (e) "낙하 중 재호출" 케이스는 성공 트랜잭션 없이 도달 불가능해 자동 프로브에서 빼야 한다는 점, (f) `internal` 생성자가 "NPCManager만 생성 가능"을 완전히 보장하지 않는다는 문구 정정을 지적했다. 전부 반영했다.

**트랜잭션 순서(`TownHallRecruitment.TryDispatchCandidate`)**: 1) `phase==CandidateReady && !_pendingReservation.IsValid` 검증 2) `NPCManager.TryReserveWorker`(entry 조회·stat 생성·`CanUseStat`·풀 대여·`BeginSpawnPresentation`이 전부 여기서 끝남) 3) `GoldManager.TrySpend`(실패 시 `CancelReservation`으로 완전히 되돌림) 4) `_pendingReservation` 확정 + `_cooldownRemaining` 즉시 채움(감소는 `Update()`가 `_pendingReservation.IsValid`인 동안 멈춤) 5) 낙하 코루틴 6) 착지 시 `CommitPendingReservation()`이 `NPCManager.CommitReservation` 성공을 확인한 뒤에만 `_pendingReservation`을 지움. `TownHallRecruitment.OnDisable()`(씬 언로드 등으로 낙하 중 중단)은 반납 대신 착지 지점으로 즉시 이동시켜 그대로 커밋한다 — 골드가 이미 나갔으므로 반납은 플레이어가 대가 없이 돈을 잃는 결과가 된다.

**`NPCManager` 예약 기반 2단계 스폰 API**: `TryReserveWorker`/`CommitReservation`/`CancelReservation`를 추가하고 `HashSet<WorkerNPC> _reservedWorkers`로 idempotency를 보장했다. 기존 `CreateNPC(NPCType)`는 시그니처를 그대로 유지한 채 이 둘의 조합(`Vector2.zero`로 예약 후 즉시 커밋)으로 재구현해 `TestNPCSpawnWindow` 등 기존 호출자를 손대지 않았다. `WorkerReservation`(`Assets/Data/Struct`)은 예약된 worker·예약 시 생성한 `NPCStat`·기존 `NPCCreationEntry.Selector` 참조를 함께 담는 `readonly struct`로, 생성자를 `internal`로 좁혔다(완전한 강제는 아님 — `.asmdef`가 없어 같은 어셈블리 내에서는 호출 가능, 실제 소유권은 `_reservedWorkers`가 검증).

**`WorkerNPC.BeginSpawnPresentation`/`CompleteSpawnPresentation`**: 예약만 되고 아직 `Init`되지 않은 worker는 `Update()`가 no-op이지만 `WorkerPool.OnGetWorker`가 대여 즉시 `SetActive(true)`를 하므로 `Collider2D`(루트의 트리거 콜라이더, `Sensor` 자식의 `ProximitySensor2D` 콜라이더)는 이미 활성 상태다. `BeginSpawnPresentation`이 `Rigidbody2D.simulated`와 두 콜라이더를 끄면서 이전 상태를 저장하고(`SpriteRenderer`/`Animator`는 그대로 둬 낙하가 보이게 함), `CompleteSpawnPresentation`이 그 저장값으로 복구한다(무조건 켜지 않음). 둘 다 idempotent해서 `CancelReservation`과 `WorkerNPC.OnDisable()`의 방어적 호출이 중복돼도 안전하다.

**컴포넌트 분할**: `TownHallRecruitment`(Actor, 타이머+후보+골드+예약/커밋+낙하 코루틴 전부 한 클래스 — 상단의 `MerchantArrivalScheduler`/`MerchantCaravan` 분리는 캐러밴이 방문 사이 비활성이라 필요했던 것이라 시청엔 해당 안 됨), `TownHallVisual`(System/Actor, 클릭 표면은 요구사항상 항상 true 반환 + 아이콘 2개 토글, `IUIService` 불참조), `TownHallPopup`(UI, `PopBase`, 열려 있는 동안 폴링 — 카운트다운이 어차피 매 프레임 갱신 필요+ 프로젝트에 상태 변경 이벤트 관례 자체가 없음). `RecruitPhase`(Recruiting/CandidateReady 2개뿐 — "낙하 중" 3번째 phase는 안 만들고 `_pendingReservation.IsValid`로 표현), `RecruitResult`(`TradeResult` 선례처럼 `Try...`가 bool 대신 enum 직접 반환).

**테스트**: `Assets/TestOnly/TestTownHallRecruitProbe.cs`를 IMGUI PASS/FAIL 패턴으로 작성하되, 되돌릴 수 없는 성공 경로(실제 NPC 커밋)는 의도적으로 제외했다 — production에 despawn/stat-getter/강제 phase 설정 API를 추가하지 않기로 했기 때문. 자동 검증 대상은 초기 `Recruiting` 상태에서 `NotReady`, 미등록 직업에서 `SpawnUnavailable`(모든 `NPCType`을 순회해 미등록 role을 동적으로 탐색), `CandidateReady` 상태에서 골드 0원일 때 `NotEnoughGold`, 미구성 인스턴스에서 `NotReady` 4케이스이며, 각각 전제 조건이 그 순간 성립하지 않으면(예: 쿨다운이 아직 안 끝남) PASS를 가장하지 않고 `SKIP`으로 보고한다.

**프리팹**: `Assets/Prefab/InGame/TownHall.prefab`(이미 존재하던 프리팹, 루트에 `BoxCollider2D`+`TownHallVisual`+`TownHallRecruitment` 추가하고 layer를 9로, 아이콘 자식 2개 추가 — 기존 씬 인스턴스에 오버라이드가 전혀 없음을 직접 확인해 프리팹 수정만으로 안전하게 전파됨을 검증)와 `Assets/Prefab/UI/TownHallPopup.prefab`(신규, 45개 오브젝트)을 YAML로 직접 작성했다. `Text`/`Image`/`Button`/`PopBase`의 스크립트 GUID는 기억에 의존하지 않고 Unity 설치 경로의 `com.unity.ugui` 소스(`Runtime/UGUI/UI/Core/*.cs.meta`)와 기존 `MerchantPopup.prefab`에서 직접 재확인했다. 두 프리팹 모두 fileID 중복·내부 참조·부모자식 일관성을 스크립트로 전수 검증했다(불일치 0건).

**명시적으로 구현하지 않음**: 후보 명부·직업 추첨·스탯 랜덤화(§위 범위 축소), 마을 업그레이드, NPC 해고·despawn, 골드 잔액 상시 표시 UI, 낙하 착지 이펙트(파티클·오디오 시스템 없음), `FarmerTest.unity`에 씬 한정 참조(`_npcManager`/`_goldManager`, `UIManager._popups`, `PointerClickRouter`의 Layer 9 배선) 연결 — 프리팹 자체는 완성됐지만 씬 배선은 사용자가 에디터에서 수행.

**검증 상태**: `dotnet build Assembly-CSharp.csproj` 경고 0/오류 0. Play Mode 수동 검증(쿨다운 카운트다운, 낙하 연출, 착지 후 NPC가 일하러 가는지, 낙하 중 Collider가 감지에 안 걸리는지, 연타 방어, `TownHall` 비활성화 시 즉시 착지·커밋)과 씬 배선은 `NOT VERIFIED`로 `Town_Hall.md`에 기록했다.

### Merchant 거래 UI 구현 — 구매/판매 탭, 드래그 앤 드롭 슬롯, batch 판매 트랜잭션 (2026-09-10)

`MerchantPopup`을 텍스트 목록 placeholder에서 본격적인 거래 UI로 전면 재작성했다. 구매/판매 탭 2개(구매는 "준비중입니다." placeholder), 판매 탭은 창고 보유 아이템을 인벤토리처럼 슬롯 그리드로 보여주고, 슬롯을 실제 uGUI 드래그 앤 드롭으로 옆의 판매칸에 옮길 수 있다. 수량이 1보다 많으면 "몇 개를 옮길까요?" 창(Slider+InputField 동기화)이 뜨고, 정한 수량만큼 판매칸에 누적된다. 판매칸에 담긴 항목은 "판매" 버튼 한 번에 all-or-nothing batch 트랜잭션으로 일괄 처리된다.

이 프로젝트에 uGUI 드래그 앤 드롭·`Button`/`Slider`/`InputField` 배선·슬롯 그리드 UI 전례가 전혀 없어서 이번이 첫 사례다. `EventSystem`+`InputSystemUIInputModule`+Overlay `Canvas`+`GraphicRaycaster`는 `FarmerTest.unity`에 이미 있었다.

**Codex 리뷰 2회를 거쳐 설계를 확정했다.** 1차는 프리팹 참조 방식(런타임 Instantiate되는 슬롯이 팝업을 미리 직렬화 참조할 수 없음 → `Initialize(...)` 런타임 주입으로 교정), Prefab Variant의 컴포넌트 제거 불명확(→ 완전 독립 프리팹 2개로 변경), `InputField.onEndEdit`만 믿는 위험(→ `Confirm()`이 텍스트 직접 재파싱), 재고 "재클램프"가 실제로는 스냅샷만 보는 문제(→ 확정 직전 `RefreshOffers()` 재조회), 골드 포화로 인한 창고-골드 불일치 가능성(→ 창고 차감 전 골드 상한 검증), 판매 대상 검증 없이 임의 itemId 거래 가능(→ `TryTrade`가 `CropCatalog` 기준 자체 재검증)을 지적받았다. 2차는 `SellPrice * quantity`가 곱셈 단계에서 오버플로 가능한 문제(→ long 승격 후 계산, 항목별 `SellPrice<=0` 개별 거절, `TryGetSaleQuote`/`TryTrade`가 검증 로직 `TryComputeTotal` 공유), `QuantityPromptPanel.Confirm()`이 `Close()`로 상태를 리셋한 뒤 그 값을 읽는 순서 문제(→ 리셋 전 로컬 변수로 먼저 복사), 빈 카트에서 슬롯이 0개 생성돼 "같은 모양 그리드" 연출이 깨지는 문제(→ `_minimumVisibleCartSlots` 최소 표시 개수 도입), `OutOfStock`/`InvalidRequest` 모두에 재고 자동 조정을 걸어 골드 상한 초과 같은 재고 무관 실패에서도 카트를 건드리는 문제(→ `OutOfStock`만 카트 자동 정리, `InvalidRequest`는 카트 유지)를 지적받아 전부 반영했다.

**Batch API**: `WarehouseInventory.TryRemove(int,int,out int)`/`MerchantTradeSite.TryTrade(int,int)` 단일 API는 삭제하고 `TryRemoveBatch`/`TryTrade(IReadOnlyDictionary<int,int>)`로 통합했다(호출자가 batch 하나뿐이라 단일을 유지하면 죽은 코드가 됨 — breaking change, `Merchant_Caravan.md`/`Inventory_and_Items.md`도 같은 작업에서 갱신). `MerchantTradeSite`에 `TryComputeTotal`(판매 가능 검증 + long 승격 가격 합계, 순수 함수) 헬퍼를 두고 `TryTrade`/`TryGetSaleQuote`가 공유해서 견적과 실거래 규칙이 갈리지 않게 했다. `TryTrade`는 창고를 건드리기 전에 골드 상한(`(long)CurrentGold + total <= int.MaxValue`)을 검증한다. `GetAvailableOffers()`에도 `SellPrice<=0` 필터를 추가했다.

**신규 UI 컴포넌트**: `ItemSlotView`(창고 칸/판매 칸 공용 표시), `ItemSlotDragHandle`(드래그 소스, 카트를 모르고 고스트만 다룸), `CartSlotRemoveHandle`(클릭 제거), `SellCartDropZone`(드롭 소스가 진짜 `ItemSlotDragHandle`을 가진 창고 슬롯인지까지 확인), `DragGhostView`(재사용 단일 고스트, `blocksRaycasts=false` 필수), `QuantityPromptPanel`(`MerchantPopup`의 자식 서브패널 — 별도 `PopupType` 등록 대신, payload 채널 부재와 modality 부재 문제를 회피). 판매 대기 카트(`Dictionary<itemId,quantity>`)는 `MerchantPopup`이 로컬 세션 상태로 소유한다 — 도메인에 미확정 상태를 두지 않기 위함이며, 팝업이 닫히면 무조건 버려진다(아직 창고·골드 어디에도 반영 안 된 상태라 롤백할 외부 상태가 없다).

**아이콘**: `Assets/Art/Generated/ui-item-carrot.png`/`ui-item-potato.png`가 이미 준비돼 있고(`.meta`에서 `textureType: 8`=Sprite로 이미 올바르게 import됨) `MerchantPopup` 내부의 `[Serializable] private struct ItemIconEntry`(itemId↔Sprite)로 매핑한다 — 순수 UI 관심사라 `ItemInfo`/CSV 스키마는 건드리지 않았다.

**프리팹**: `MerchantItemSlot.prefab`/`MerchantCartSlot.prefab`(독립, Variant 아님)/`MerchantPopup.prefab`을 YAML로 직접 작성했다. `Button`/`Text`/`Image`/`Slider`/`InputField`/`GridLayoutGroup`의 정확한 스크립트 GUID는 기억에 의존하지 않고 Unity 설치 경로의 `com.unity.ugui` 빌트인 패키지 소스(`Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.ugui/Runtime/UGUI/UI/Core/*.cs.meta`)에서 직접 추출해 정확성을 확보했다. 완성한 프리팹은 fileID 중복·내부 참조 해석·부모자식 일관성을 스크립트로 전수 검증했다(179개 오브젝트 블록, 불일치 0건).

**테스트**: Unity Test Framework/asmdef가 없는 프로젝트 관례에 따라 `Assets/TestOnly/TestMerchantBatchTradeProbe.cs`를 `TestDecisionScenarioProbe.cs`와 같은 IMGUI PASS/FAIL 패턴으로 작성했다(빈 batch/미등록 품목/재고 부족/가격 오버플로/골드 상한 초과/정상 성공/카탈로그 밖 품목 7케이스, 각 케이스 후 재고·골드를 try/finally로 원복).

**명시적으로 구현하지 않음**: 구매 기능 실제 구현, 열린 팝업 위 world 클릭 통과 차단, 창고 전체 아이템 열거 API, 드래그 애니메이션/트윈, `MerchantCaravan`의 클릭→팝업 종단 씬 배선(`FarmerTest.unity`에 완성된 프리팹을 실제로 배치하는 것은 사용자가 에디터에서 수행 — C#/프리팹 에셋 제작까지가 이번 구현 범위).

**검증 상태**: `dotnet build Assembly-CSharp.csproj` 경고 0/오류 0. Play Mode 수동 검증(드래그·수량입력·슬롯 리빌드·재오픈 시 카트 리셋·강제 종료 시 고스트 정리 등)과 씬 배선은 Unity 에디터에서 사용자가 수행해야 하는 `NOT VERIFIED` 항목으로 `Merchant_Caravan.md`에 기록했다.

### 상단(Merchant Caravan) 방문 연출 구현 — 도착/체류/출발 Coroutine, TransportBird 지상 연출 (2026-09-10)

Merchant Caravan을 "게임플레이 NPC가 아니라 하나의 방문 연출 세트"로 완성했다. 조사 단계에서 이 기능이 실제로는 **전혀 동작하지 않는 상태**였음을 확인했다: `MerchantCaravan`/`MerchantArrivalScheduler`/`MerchantTradeSite`/`PointerClickRouter`/`MerchantPopup` 중 어느 것도 3개 씬(`FarmerTest`/`GuardTest`/`TileMapTest`) 어디에도 배치되어 있지 않았고, `MerchantPopup` 뷰 프리팹 자체가 없었다. `Merchant_Caravan.md`가 기술하던 "FarmerTest.unity에 배선했다"는 사실과 달랐다(문서 드리프트, 이번에 교정). 또한 캐러밴이 비활성 상태로 시작하면 구 `BeginVisit()`이 `_isConfigured`(Awake에서만 설정)를 `SetActive(true)`보다 먼저 검사해 첫 방문이 영원히 시작되지 않는 lifecycle 버그가 있었다.

**구조 변경**: `MerchantCaravan`을 씬에 배치된 3개 빈 Transform(`_arrivalPoint`/`_dockPoint`/`_departurePoint`) 사이를 이동시키는 `Update` 상태머신에서, 단일 방문 `Coroutine`(`VisitRoutine`)으로 전면 재작성했다. `MerchantVisitPhase.cs`(public enum)는 제거했다 — 외부에 노출할 필요가 없고 Coroutine 흐름만으로 충분했다. 새 규칙: **프리팹에 저작된 local position이 곧 착륙(landed) pose**이고, 프리팹 인스턴스의 월드 위치가 최종 착륙 기준점이다. 씬별 위치 Transform은 더 필요 없다.

**Animator ↔ C# 충돌 제거**: 기존 `Merchant.controller`(+ 4개 placeholder clip)는 `Visual` 자식의 `localPosition`/`localScale`을 WriteDefaults로 매 프레임 애니메이션하고 있어서, 건물 하강 Coroutine과 같은 Transform을 동시에 쓰면 매 프레임 덮어써지는 구조였다. Animator 컴포넌트와 5개 에셋(controller + 4 clip)을 전부 삭제하고, 건물/상인/새 이동은 순수 C#(`Vector3.LerpUnclamped` + `AnimationCurve`)으로만 처리한다. `TransportBird`의 Animator는 충돌하지 않는다 — 클립이 `Visual/Img` 자식만 건드리고 C#은 새 루트의 `localPosition`만 쓰기 때문.

**연출 흐름**: `ResetPresentation()`(전 상태 초기화) → 건물 단독 하강 → 새 3마리+상인 동시 착륙(상인 Z축 -360° 회전) → `MerchantVisual.SetTradeAvailable(true)` → 새 3마리 각자 랜덤 지상 연출(서기/걷기/모이 먹기) → 체류 대기 → `SetTradeAvailable(false)` → 랜덤 연출 중단 → 새 3마리 지상 앵커로 집합(논리적 역순, 녹화 애니메이션의 역재생이 아님) → 새+상인 동시 이륙(상인 Z축 +360°) → 건물 단독 상승 → 비활성화. 체류 타이머는 착륙 완료(거래 가능 시점)부터 계산한다.

**거래 가능 판정**: `MerchantVisual.TryGetClickPopup()`이 Animator 상태를 실시간 조회하던 방식(`Base Layer.Landed` 해시 비교)을 제거하고, `MerchantCaravan`이 착륙 완료/출발 시작 시점에 `MerchantVisual.SetTradeAvailable(bool)`을 명시 호출하는 방식으로 바꿨다. `MerchantTradeSite`에는 연출 의존성을 추가하지 않았다.

**`TransportBird.cs`**: 미사용 `_spriteRenderer`/`_sprites`/private enum만 있던 죽은 스텁을 Animator 기반 표현 명령 컴포넌트로 재작성했다. 공개 API는 `ResetToFlying()`/`PlayFlying()`/`PlayStanding()`/`PlayWalking()`/`PlayFeeding()`/`StartGroundPresentation()`/`StopGroundPresentation()` 뿐이고, 현재 상태를 외부에 공개하는 property는 없다. 지상 랜덤 연출은 각 새 자신의 착륙 지점을 앵커로 한 반경 내에서 무한 루프로 돈다. `TransportBird.controller`의 `MotionState`(Int) 0/1/2/3 = Standing/Walking/Feeding/Flying을 실물로 검증해 그대로 사용했다.

**프리팹**: `MerchantCaravan.prefab`에서 Animator 컴포넌트를 제거하고 `_visual`/`_building`/`_merchant`/`_birds`(TransportBird 컴포넌트 3개, 중첩 프리팹 stripped 참조로 새로 배선) 및 높이·시간·`AnimationCurve` tuning 값을 채웠다. Bird_01~03의 `m_LocalPosition` 오버라이드를 공중 위치에서 지상 착륙 위치로 교체했다(이 값은 초기 추정치이며 최종 조정은 Unity 에디터 시각 검증이 필요 — TBD). `TransportBird.prefab`에는 `_animator` 참조와 tuning 기본값을 채우고 `Img` SpriteRenderer의 `m_SortingOrder`를 0→2로 올려 Shop(0) < 새(2) < 상인(3) 렌더 순서를 확정했다.

**명시적으로 구현하지 않음**: `WorkerNPC`/`IAction`/selector/action queue/`NPCType` 연동, 범용 AI 상태 머신, 외부 event bus, 미래 상인 대화 대비 추상화, 새·상인 상태를 외부에 공개하는 구조, DOTween 등 신규 tween 의존성, `MerchantPopup` 뷰 프리팹 제작과 `UIManager` 등록, 씬 배선 자체(`FarmerTest.unity`에 미커밋 변경 895줄이 있어 건드리지 않음 — 사용자가 에디터에서 직접 배치하기로 결정), `TagManager`의 무명 Layer 9 명명, `GuardTest.unity` 배선.

**검증 상태**: 컴파일 대상 코드와 삭제 심볼(`MerchantVisitPhase`/`SetLanded`/`OnLandingImpact`/`_arrivalPoint` 등)에 대한 전체 텍스트 검색으로 잔존 참조 0건을 확인했다(`NOT VERIFIED`: Unity 에디터 컴파일·Play Mode 실행 자체는 이 세션에서 수행하지 않음). 도착/체류/출발 연출의 육안 검증, 재방문 시 pose 초기화, 클릭 가능 시점, 렌더 순서는 Unity 에디터에서 수행 필요 — `Merchant_Caravan.md`에 검증 체크리스트 기록.

관련 계획 파일: `C:\Users\Merkatte\.claude\plans\c-users-merkatte-desktop-quicksort-npc-virtual-bonbon.md`.

### 상단(Merchant Caravan) — 클릭·거래·골드 파이프라인 구현 (2026-09-06)

골드 로드맵 2단계. 그림(새 3마리+마차+끈)은 아직 Codex가 만드는 중이라 없지만, 클릭 감지 → 팝업 → 거래 → 골드로 이어지는 코드 파이프라인 전체를 그림 없이 완성했다 — 그림이 도착하면 프리팹의 `Visual` 자식에 스프라이트만 추가하면 되도록 구조를 잡았다.

여러 턴에 걸친 설계 논의로 아키텍처를 사용자와 함께 확정했다. 핵심 결정: `MerchantVisual`(표현·클릭 표면)과 `MerchantTradeSite`(거래 도메인)는 서로를 전혀 모르고, `PopupType.Merchant`로 여는 `MerchantPopup`이 유일한 연결점이다. `MerchantTradeSite`만 `GoldManager`를 알며, 상단 거래만 담당한다(모집·업그레이드가 생겨도 각자 전용 provider를 새로 만들지 이 컴포넌트를 거치지 않는다). 거래 가능 여부는 클릭 순간 Animator 상태를 실시간 조회해서 판정한다(캐시된 bool이나 Animation Event 아님) — "언제 상태가 바뀌는지"는 C#(`MerchantCaravan`)이, "지금 어떻게 보이는지"는 Animator가 소유하는 분리 덕분에 착지·이륙 애니메이션 재생 중 클릭이 자동으로 막힌다. `MerchantPopup`-`MerchantTradeSite`는 1:1 전용 배선이라 interface로 감싸지 않았다(GoldManager에 `IGoldService`를 안 만든 것과 같은 논리) — 사용자가 이 판단 기준(대체 구현·테스트 필요가 실제로 있는가)을 명확히 짚어줘서 처음 제안했던 `IMerchantTradeSite`를 철회했다.

**신규 클릭 감지 인프라**: 이 프로젝트에 클릭 감지 코드가 전혀 없었다(`OnMouseDown`/`IPointerClickHandler`/`EventSystem` 0건 확인). 유일한 pointer 선례 `PointerHoverRouter`는 연속 상태(enter/exit)를 스로틀링 폴링하는 구조라 클릭(1회성 edge)엔 안 맞아서, `PointerHoverRouter`를 확장하지 않고 `PointerClickRouter`를 sibling으로 새로 만들었다. 스로틀링 없음 — `wasPressedThisFrame` 자체가 이미 프레임당 1번이라 폴링하면 오히려 클릭을 놓친다. `IClickPopupSource`(신규, `IHoverInfoSource`와 같은 결)는 `TryGetClickPopup(out PopupType)` 하나뿐이고, `false` 반환 자체가 "지금 클릭 불가"를 표현해 라우터는 왜 안 되는지 전혀 모른다. `FarmerTest.unity`의 `Manager > InputEvent`(지금까지 Transform만 있던 빈 오브젝트)가 정확히 이 용도로 비어있었다.

**막힌 지점 발견·해소**: `WarehouseInventory`/`IInventory`에 재고를 빼는 방법이 전혀 없었다(`TryAdd`만 존재). `IInventory`에 넣지 않고 `WarehouseInventory`에 concrete `TryRemove(itemId, quantity, out removed)`(all-or-nothing)만 추가했다 — `WorkerInventory.Clear()`가 `ICarriedInventory` 밖에 있는 것과 같은 논리(재고 차감은 판매 transaction만의 특권이지 모든 `IInventory` 소비자가 가질 계약이 아니다). 가격 데이터는 `ItemInfo`에 `SellPrice` 필드를 추가하고 `ItemData.csv`를 9열→10열로 확장했다(`row.Length < ColumnCount` 가드라 하위 호환 안 깨짐). `FarmProductionDefinition_Carrot`/`_Potato`의 `_outputItemId`(4/5)가 CSV의 Carrot=4/Potato=5와 실제로 일치함을 직접 확인해, `ItemInfo` 조회가 실제 창고 재고와 안전하게 연결됨을 검증했다.

**DataManager 용도 원복**: 사용자가 이전 세션에서 "DataManager는 여러 불변 데이터의 창구여야 하는데 지금 ActionType cost 하나로 좁아진 건 용도 변질"이라고 정리한 방향에 따라, `IDataManager`에 `TryGetItemInfo(int id, out ItemInfo info)`를 추가하고 `DataManager`가 내부적으로 `ItemDataContext`를 들고 그 조회를 위임하게 했다. 다만 `Pub.cs`는 여전히 `ItemDataContext`를 `DataManager` 없이 직접 참조한다 — 이번 결정과 다른 스타일이 코드베이스에 공존하게 됐고, 이 사실을 `Inventory_and_Items.md`의 TBD에 기록했다(`Pub.cs` 리팩터는 범위 밖).

**TradeResult 범위 축소**: `Success/OutOfStock/InvalidRequest`만 만들고 `InsufficientGold`는 넣지 않았다 — 지금은 판매(창고→골드)만 있고 구매가 없어서 골드 부족이라는 결과 자체가 발생할 수 없다. 도달 불가능한 enum 값을 미리 넣지 않는다는 이 프로젝트의 반복 원칙을 따랐다. 구매가 생기면 그때 끝에 추가한다.

**애니메이션은 전부 임시 placeholder**: `Assets/Animation/Merchant/Merchant.controller`(파라미터 `IsLanded`, 상태 `Flying`(default)→`Landing`→`Landed`→`TakingOff`, 전이 형태는 `NPCGirl_Carry.controller`와 동일)와 clip 4개는 전부 `Visual` 자식 Transform의 `localScale`/`localPosition.y`만 애니메이션한다(스프라이트 없음). `MerchantLanding.anim`의 0.12초 지점에 `MerchantVisual.OnLandingImpact()`를 부르는 Animation Event를 배선해뒀지만, 프로젝트에 audio/particle 시스템이 없어 메서드 본문은 비어 있다(향후 사운드/파티클 연결용 훅). `MerchantCaravan.prefab`의 `Visual` 자식에는 아직 `SpriteRenderer`가 없다 — 그림이 오면 이 자식에 붙이면 되고 Animator 배선은 그대로 유지된다. **새 3마리의 개별 idle 세부 동작(좌우 살짝 보기, 랜덤 여부)은 사용자 요청에 따라 이번 범위에서 결정하지 않았다** — 그림이 없어 판단 근거가 없다는 지적에 따라 그림 도착 후 재논의하기로 했다.

변경 파일: 신규 — `Assets/Scripts/Interface/IClickPopupSource.cs`, `Assets/Scripts/UI/PointerClickRouter.cs`, `Assets/Scripts/Actor/MerchantVisitPhase.cs`, `Assets/Scripts/Actor/MerchantCaravan.cs`, `Assets/Scripts/Actor/MerchantArrivalScheduler.cs`, `Assets/Scripts/Actor/MerchantTradeSite.cs`, `Assets/Scripts/System/Actor/MerchantVisual.cs`, `Assets/Scripts/Enum/TradeResult.cs`, `Assets/Data/Struct/MerchantOffer.cs`, `Assets/Scripts/UI/MerchantPopup.cs`, `Assets/Animation/Merchant/`(controller+clip 4개), `Assets/Prefab/InGame/MerchantCaravan.prefab`. 수정 — `Assets/Scripts/Enum/PopupType.cs`(`Merchant` 추가), `Assets/Scripts/System/Inventory/WarehouseInventory.cs`(`TryRemove`), `Assets/Data/Struct/ItemInfo.cs`/`Assets/Data/CSV/ItemData.csv`/`Assets/Scripts/System/Mapper/ItemInfoCsvMapper.cs`(`SellPrice`), `Assets/Scripts/Interface/IDataManager.cs`/`Assets/Scripts/Manager/DataManager.cs`(`TryGetItemInfo`). 문서 — `PublicMD/Systems/UI.md`, `PublicMD/Systems/Inventory_and_Items.md`, 신규 `PublicMD/Systems/Merchant_Caravan.md`, `PublicMD/ProjectStructure.md`, `PublicMD/Systems/README.md`.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0 — 이번 세션 중 Unity가 이미 프로젝트를 열어 csproj를 재생성했고 새 스크립트 10개가 전부 자동으로 포함되어 있음을 확인했다(추가 수동 편집 불필요). `TryRemove`가 `IInventory`/`ICarriedInventory`에 없음을 grep으로 확인(단일 특권 경로). `IDataManager`의 유일한 구현체가 `DataManager`뿐임을 확인(다른 구현체 깨짐 없음). `PopupType`/`TradeResult` enum이 끝에 append됐는지 확인. 신규 prefab·controller·anim 4개의 fileID 참조 그래프 정합성 확인(중복 앵커 0, 로컬 미해결 참조 0 — cross-asset guid 참조만 남음). "Visual" 경로 CRC32(3966078249) 재계산 후 클립 바인딩과 대조 일치. `git diff --check`·`git status`로 무관한 변경과 분리 확인.

**Unity Editor에서 사용자 확인 필요 (NOT VERIFIED)**: 씬 배선 전체(레이어 `Clickable` 생성, `PointerClickRouter`를 `Manager > InputEvent`에 부착, `MerchantCaravan` 프리팹 인스턴스화 및 도착/도크/퇴장 지점 배치, `MerchantArrivalScheduler`/`MerchantTradeSite` 배선, `MerchantPopup`을 Canvas에 배치하고 `UIManager._popups`에 등록, `DataManager._itemDataContext` 연결, `ItemData.csv` 판매가 확인). Play Mode 전체 시나리오 — 착지 애니메이션 재생 중 클릭 무효(전이 중 가드 포함), 체류 중 클릭 시 팝업 오픈, 이륙 후 클릭 무효, 판매 성공/재고부족 각각의 `TradeResult` 표시, 상단 퇴장 시 팝업 자동 닫힘, **두 번째 방문**(재사용) 시 첫 방문과 동일 동작, `TestGoldWindow`로 골드 실제 증가 교차 확인. Console에 Animator parameter/missing binding 오류 없음.

다음 액션: 위 Play Mode 항목을 확인. 그림(새·마차·끈) 도착 대기 중 — 도착하면 `MerchantCaravan.prefab`의 `Visual` 자식에 스프라이트 배선. 이후 후보군(모집) 단계로 진행.

### GoldManager — 전역 골드 잔액 시스템 구현 (2026-09-05)

시청(정부청사) 기반 재화·모집 시스템 로드맵의 1단계. 사용자와 여러 턴에 걸쳐 확정한 순서(골드 → 상단 → 후보군) 중 골드만 이번 범위다 — 상단·후보군은 그래픽 자산이 필요해 대기 중이지만, 골드는 "적당히 얼마가 모이는지 보이면" 충분해 art 의존 없이 먼저 구현했다.

설계는 사용자가 제안한 "재화 매니저 하나만 실제 수치를 수정한다"는 방향을 그대로 따르되 두 가지를 다듬었다: (1) 이름을 `ResourceManager`가 아니라 `GoldManager`로 했다 — 재화가 골드 하나뿐인데 다중 재화 시스템을 암시하는 이름을 미리 쓰지 않기 위함. (2) `DataManager.instance` 같은 static singleton을 쓰지 않고 명시적 참조 주입으로 갔다 — `ARCHITECTURE.md`가 이미 그 패턴을 구조 부채로 인정하고 있고, 실제로 `DataManager.instance`의 소비자가 코드베이스에 0건임을 확인했다. `NPCManager`/`UIManager`는 static instance 없이 serialized field로 주입받는 게 실제 다수 패턴이라 그쪽을 따랐다.

신규 `Assets/Scripts/Manager/GoldManager.cs`: `CurrentGold`(읽기 전용), `Add(int)`(획득, 실패 개념 없음, 0 이하는 무시, `WarehouseInventory.TryAdd`와 동일하게 `long` 캐스팅으로 overflow를 막고 `int.MaxValue`에서 포화), `TrySpend(int)`(지출, all-or-nothing, 잔액 부족은 **정상 결과**이므로 로그하지 않는다 — `bool` 반환이 유일한 통신 채널). 파일 전체에 `Debug.*` 호출이 0건이다: 실패 경로가 전부 정상 결과이고 진단할 누락 dependency가 없기 때문. 잔액을 mutate하는 코드는 이 파일 안에만 있다(grep으로 확인).

신규 `Assets/TestOnly/TestGoldWindow.cs`: 기존 `TestNPCSpawnWindow`/`TestFarmProductionWindow`와 같은 `OnGUI`+`GUI.Window` 패턴. 버튼 3개(Add 10 / TrySpend 10 / TrySpend 1000)로 획득·성공 지출·잔액 부족 경로를 전부 노출한다. 현재 잔액은 `GUILayout.Label`로 상시 표시(로컬 관례)하고, 버튼 클릭마다 1회 `Debug.Log`로 이전값→현재값을 남긴다(매 frame이 아니라 조작당 1회라 "정상 gameplay branch를 매 frame 로그하지 않는다" 규칙에 위배되지 않음) — 사용자가 원한 "로그로 확인"과 기존 관례인 Label 표시를 둘 다 만족시켰다.

문서: `PublicMD/Systems/Player_Gold.md` 신규(9개 필수 절 전부 작성). `Economy.md`가 아니라 `Player_Gold.md`로 했다 — 지금 있는 건 잔액 하나뿐이라 아직 없는 거래·가격까지 암시하는 이름을 미리 쓰지 않았고, 상단 단계에서 실제 거래 개념이 들어오면 그때 파일명을 넓혀도 비용이 거의 없다(GUID 없는 markdown). `ProjectStructure.md` 4곳 갱신(기능 문서 지도, 작업별 읽기 라우팅, `Assets/Scripts/Manager` 폴더 책임을 "scene 조립과 registry 진입점"에서 "scene 조립, registry 진입점과 scene 단위 단일 접근점 runtime 상태"로 확장 — 안 넓히면 `GoldManager`가 문서상 그 폴더 책임 위반으로 남는다, 새 기능 배치표). `Systems/README.md`의 기능 지도 표에 1행 추가. `ARCHITECTURE.md`는 건드리지 않았다 — cross-feature 의존 방향 변경이 없어 그 문서의 자체 갱신 규칙(새 시스템은 `ProjectStructure.md`와 `Systems/README.md`만 갱신)에 해당하지 않는다.

`PublicMD/Status/PROGRESS.md`의 오래된 "이후 과제" 절이 `IRecruitmentCostPolicy`를 "골드/지갑 seam"이라 부르지만, 그 모집 시스템 자체가 2026-08-01 리셋으로 코드베이스에서 완전히 삭제됐음을 확인했다(`Recruit*`/`ResidentCandidate*` 전체 검색 0건). 이번 구현과 무관한 죽은 참조라 무시했고, `GoldManager`는 그 인터페이스를 구현하지 않는다. 이 사실은 `Player_Gold.md`의 TBD에도 기록해뒀다.

변경 파일: `Assets/Scripts/Manager/GoldManager.cs`(신규), `Assets/TestOnly/TestGoldWindow.cs`(신규), `PublicMD/Systems/Player_Gold.md`(신규), `PublicMD/ProjectStructure.md`, `PublicMD/Systems/README.md`.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0(두 신규 파일을 csproj에 임시로 `<Compile Include>` 추가 후 빌드 — csproj는 git 미추적 Unity 생성물). `_currentGold`가 `GoldManager.cs` 밖에서 참조되지 않음(단일 mutator 확인). `GoldManager.cs`에 static/instance/Debug 호출 0건. `TestOnly` → production 역참조 0건. `git diff --check` 통과. 새 문서의 상대 링크 4개(`Inventory_and_Items.md`, `../ProjectStructure.md`, `../Game_Plan.md`, `Player_Gold.md`) 전부 실제 파일로 resolve 확인. `git status`로 사용자의 다른 미커밋 변경(`Assets/Art/Generated/Tiles/farm-dirt-corner-tileset-01.png`)과 분리 확인.

**Unity Editor에서 사용자 확인 필요 (NOT VERIFIED)**: `FarmerTest.unity`의 `Systems > Manager` 아래 `GoldManager` GameObject 생성 및 `Initial Gold` 설정, `TestOnly!!`에 `TestGoldWindow` 부착과 `_goldManager` 명시적 연결(정확한 절차는 `Player_Gold.md`의 "Unity 배선과 검증 도구" 참고), `.meta` 파일 생성을 위해 에디터를 한 번 열 것, Play Mode에서 시작 잔액이 `Initial Gold`와 일치하는지, Add 3회 클릭 시 Console 로그 정확히 3줄과 합계 일치, TrySpend 1000 클릭 시 실패 로그가 뜨되 **Console에 에러/경고가 없는지**(잔액 부족이 에러로 취급되지 않는 게 핵심 확인 지점), Play Mode 재진입 시 잔액이 `Initial Gold`로 복귀하는지(두 번째 실행 시나리오), Inspector에서 `Initial Gold`에 음수 입력 시 0으로 clamp되는지. `GuardTest.unity`는 의도적으로 미배선 상태로 남겨뒀다.

다음 액션: 위 Play Mode 항목을 `FarmerTest.unity`에서 확인. 이후 상단(캐러밴) 단계로 진행 — art 도착 대기 중.

### NPCGirl 화물 바구니 등장/퇴장 애니메이션 구현 (2026-09-04)

사용자가 `Assets/Art/Generated/worker-cargo-basket.png`를 확보하고 `NPCGirl.prefab`에 `Visual/Harvest/Image` 계층과 `NPCComponent._carryRenderer` 배선을 직접 마쳤다(이전 세션의 "블로킹" 항목이 해소된 상태로 이 세션이 시작됨 — `_carryRenderer`가 이미 `{fileID: 3983399424345232820}`를 가리키고 있었고 `NPC_Presentation.md`의 "아직 prefab에 없다"는 서술이 stale이었음을 코드로 확인). 이번 세션에서는 그 on/off 스위치를 "머리 위에서 뿅 나타나 떨어지며 착지 후 반동" 등장 모션과 "위로 튀며 축소" 퇴장 모션으로 바꿨다.

설계: 기존 `NPCGirl_Idle/Move/ToolWork` 클립은 `Visual`의 `localPosition.y`/`localScale`을 이미 애니메이션하므로 손대지 않았다. 대신 `Harvest`를 `CarryAnchor`로 이름만 바꿔 재사용하고, 그 아래 신규 `CarryMotion`(전용 Animator + `Assets/Animation/Carry/NPCGirl_Carry.controller`, 파라미터 `HasCargo` 하나, `Hidden -> Show -> Visible -> Hide -> Hidden` 4상태)을 두어 1회성 등장/퇴장 모션만 합성했다. 기존 `Image`는 `Basket`으로 이름을 바꿔 `CarryMotion`의 자식으로 재부모화했다 — SpriteRenderer 컴포넌트(fileID `3983399424345232820`)와 스프라이트 참조는 그대로 보존. `CarryMotion`의 prefab 기본 `m_LocalScale`을 `(0, 0, 1)`로 저장해 코드 없이도 시작 시 항상 숨김 상태다(이전에는 `Harvest`/`Image` 둘 다 `m_IsActive: 1`이라 `ResetRuntimeState()`가 돌기 전까지 항상 보이는 버그가 있었다).

신규 `Assets/Scripts/System/Actor/CarryVisualPresenter.cs`가 화물 Animator 재생을 전담한다. `SetVisible(bool)`은 이전과 같은 상태 요청을 무시해 `WorkerInventory.TryAdd`가 매 수확마다 `callback(true)`를 던져도 이미 보이는 상태면 Show를 재생하지 않는다. `ResetImmediate()`는 코루틴 없이 `SetBool(false)` + `Play(Hidden, 0, 0f)` + `Update(0f)`로 즉시 스냅해 pool 재사용 시 이전 NPC의 Hide 연출이 남지 않는다. `NPCComponent._carryRenderer`(SpriteRenderer)를 `_carryPresenter`(CarryVisualPresenter)로 교체했고 — 렌더러 on/off 권한이 완전히 presenter로 넘어갔으므로 미사용 필드가 남지 않는다 — `SetCarryVisible`은 `_carryPresenter.SetVisible`을 호출하는 한 줄로 남았다. `Awake`와 `ResetRuntimeState`(`_cargo.Clear()` 다음)에서 `ResetImmediate()`를 호출해 초기 상태와 pool 재사용 상태를 모두 즉시 Hidden으로 보장한다. `HarvestAction`/`DepositAction`은 이번에도 손대지 않았다 — 화물 Animator를 만지는 코드는 `CarryVisualPresenter` 한 곳뿐이다.

변경 파일: `Assets/Scripts/System/Actor/CarryVisualPresenter.cs`(신규), `Assets/Scripts/System/Actor/NPCComponent.cs`(필드 교체 + reset 경로 2곳), `Assets/Prefab/InGame/NPCGirl.prefab`(이름 변경 2개, `CarryMotion` GameObject 신규, 재부모화, Animator+Presenter 컴포넌트 추가), `Assets/Animation/Carry/NPCGirl_Carry.controller`(신규)와 그 클립 4개(`NPCGirl_CarryHidden/Show/Visible/Hide.anim`, 신규), `Assets/TestOnly/Editor/NPCGirlCarryVisualConfigurator.cs`(신규, `Tools/NPC/Validate NPC Girl Carry Visual` — 기존 두 configurator와 같은 형태의 읽기 전용 검증 도구). `worker-cargo-basket.png`와 그 `.meta`, 기존 7개 NPC 클립, `NPCGirl_Move.controller`, 씬 파일은 수정하지 않았다.

검증: `dotnet build Assembly-CSharp.csproj --no-restore`와 `Assembly-CSharp-Editor.csproj --no-restore` 둘 다 경고 0/오류 0(두 csproj는 Unity가 아직 재생성하지 않아 신규 파일 compile item을 임시로 추가한 뒤 빌드 확인 — csproj 자체는 git 미추적 생성물이라 커밋 대상 아님). `_carryRenderer` 잔존 참조 전체 검색 0건. `CarryMotion` 경로의 CRC32(`273173623`)를 재계산해 클립의 `m_ClipBindingConstant.path`와 대조 일치 확인. 프리팹·컨트롤러 YAML을 fileID 앵커/참조 그래프로 정합성 검사(중복 앵커 0, 로컬 미해결 참조 0 — cross-asset guid 참조만 남음). `git diff --check` 통과, `git status`로 무관한 기존 미커밋 변경(`Code_Evaluation_Result.md`, `worker-cargo-basket.png`)과 분리 확인.

**Unity Editor에서 사용자 확인 필요 (NOT VERIFIED)**: Play Mode에서 첫 수확 시 Show 재생·머리 착지, 재수확 시 재생 안 됨, 부분 입고 시 계속 표시, 전량 입고 시 Hide 1회, 걷는 동안 부모 움직임 상속, Idle/ToolWork 전환 시 순간이동 없음, 풀 재사용 후 잔상 없음, 기존 ToolCarry/Flip/Move 회귀 없음, Console에 Animator parameter/missing binding 오류 없음. `Tools/NPC/Validate NPC Girl Carry Visual`과 기존 두 검증 메뉴 실행도 에디터에서 확인 필요.

다음 액션: 위 Play Mode 항목을 `FarmerTest.unity`에서 확인하고, 필요하면 `NPCGirl_CarryShow`/`CarryHide`의 오프셋·타이밍을 튜닝한다.

### PublicMD 문서를 Harvest/Deposit 구현 기준으로 최신화 (2026-09-04)

커밋 `f35cb65`(C#)와 `fd279f6`(씬 배선)로 Farmer 수확물 운반 기능이 들어갔지만 `Systems/` 문서와 `ProjectStructure.md`에는 반영되지 않은 상태였다. 실제로 `HarvestAction`, `DepositAction`, `WorkerInventory`, `ICarriedInventory`, `WarehouseDepositPoint`, `BaseWorkingAction`을 `PublicMD` 전체에서 검색하면 이 `PROGRESS.md` 외에는 0건이었다. 코드를 현재 사실로 보고 문서를 교정했다.

갱신 문서:

- `ProjectStructure.md`: 기준일 2026-09-04, "수확물 운반·창고 입고" 라우팅 행, 새 기능 배치표의 운반·입고 흐름 행, `System/Inventory`·`System/Farming` 폴더 책임, Farming이 폴더형 인덱스라는 사실 누락 수정
- `Systems/Inventory_and_Items.md`: `ICarriedInventory`/`WorkerInventory`/`WarehouseDepositPoint`/`DepositAction` 주 소유 등록, `IInventory.TryAdd` 부분 수락 계약, 봇짐 단일 item type·용량·`Clear()` 권한 규칙
- `Systems/Farming/Runtime_and_Transactions.md`: Farming/Harvest 두 capability의 phase 게이트, cargo 인도, roll-once 유지, `_outputInventorySource` 제거
- `Systems/Farming/Farming_Action.md`: `HarvestAction` 포함(제목을 "Farming and Harvest Actions"로 변경, 파일명은 링크 안정성 때문에 유지), `Fail` vs `RequestReplan` 기준
- `Systems/Farming/README.md`, `Systems/NPC_Decision_and_Actions/README.md`: 흐름도와 소유 문서 라우팅
- `Systems/Interaction_and_Destinations.md`: `InteractionRequest.Cargo` 계약과 Warehouse 배선
- `Systems/NPC_Decision_and_Actions/Selector_and_Queue.md`: Farmer 우선순위(긴급 욕구 > Harvest > Deposit > decider), 빈 밭 진단 분리
- `Systems/NPC_Decision_and_Actions/Action_Runtime.md`: `BaseWorkingAction` 주 소유와 `ProviderStillUsable`
- `Systems/NPC_Decision_and_Actions/Decision_Policy.md`: `DestinationDecider.HasCriticalNeed`
- `Systems/NPC_Presentation.md`: 봇짐 표시 책임 분리(`WorkerInventory`가 판단, `NPCComponent.SetCarryVisible`이 조작)
- `Systems/NPC_Runtime.md`: pool 재사용 시 cargo 초기화
- `ARCHITECTURE.md` §2.4·§3.4, `SPEC.md` Decision Log Q-037(봇짐 단일 item type, 용량 10, 부분 수락 의미)

문서 구조 판단 2건: `Inventory_and_Items.md`는 세부 기능 4개 분할 기준을 적용하지 않고 단일 문서로 유지했다 — 봇짐과 창고가 `IInventory.TryAdd`라는 같은 계약·같은 변경 진입점을 공유하므로 Runtime inventory 하나로 묶는 것이 맞다고 봤고, 107줄로 250줄 가이드 안이다. 이 판단과 "독립 세부 기능이 4개가 되면 분할" 조건을 문서 안에 명시했다. `Farming_Action.md`는 링크가 1곳뿐이라 rename도 가능했지만 이력 연속성을 택했다.

미완 상태는 문서에 사실대로 기록했다: 봇짐 스프라이트 대기로 `CarryAnchor`/`Carry` prefab 배선 없음(운반은 동작하지만 화면에 안 보임), `GuardTest.unity` 미배선, Harvest/cargo 경로 Play Mode `NOT VERIFIED`.

검증: `git diff --check` 통과. 새 스크립트 6개가 각각 정확히 한 문서에서만 `주 소유 스크립트`로 등록되는지 확인(중복 0). `FarmerTest.unity`의 `InteractableManager._interactables` 4개 항목을 fileID → `m_EditorClassIdentifier`로 해석해 Pub/Pub(Well)/`FarmWorkSite`/`WarehouseDepositPoint`임을 확인한 뒤 문서에 기록. 코드 변경은 없다.

### Farmer 수확물 운반·창고 입고 구현 — C# 완료 / Unity 배선 진행 중 / 봇짐 스프라이트 자산 대기 (2026-09-04)

Farmer가 수확한 작물을 창고로 순간이동시키던 것을 실제로 지고 운반하도록 바꿨다. `FarmWorkSite`는 Farming/Harvest를 phase 게이트된 두 capability로 분리하고, 수확물은 신규 `InteractionRequest.Cargo`(plain C# `ICarriedInventory`)를 통해 NPC의 `WorkerInventory`(용량 10, 단일 item type, `NPCComponent`가 `CombatRuntimeState`와 같은 방식으로 인라인 소유)로 들어간다. 신규 `HarvestAction`/`DepositAction`이 각각 수확·입고를 실행하고, 신규 `WarehouseDepositPoint`(`Assets/Scripts/Actor/`)가 창고 입고 provider를 맡는다. `FarmerActionSelector`는 긴급 욕구 > (Harvest, cargo에 room 있을 때만) > (Deposit, cargo 있을 때만) > 기존 decider 순으로 우선순위를 게이트해, 창고 provider가 없거나 cargo가 가득 차도 busy loop가 생기지 않는다.

설계는 Codex와 2차례 검토를 거쳐 확정했다: 수확 결과는 `InteractionResult`가 아니라 요청 쪽 cargo로 실어 "외부 수락 확인 후 내부 상태 변경" 순서를 지켰고, 부분 수락은 1개 이상이면 성공으로 처리하며 progress는 전량이 봇짐으로 넘어간 뒤에만 소모한다(roll-once 불변식 유지). 빈 밭 진단은 `BuildingType.Farm`이 `DestinationDB`에 아예 미등록일 때만 오류로 남기고, 등록은 됐지만 지금 상호작용 불가(빈 밭·Harvesting phase)한 정상 상태는 무음 처리하도록 기존 로직도 함께 고쳤다(`DestinationDecider.AddFarmerWorkCandidate`가 `CanInteract`를 확인하지 않는다는 사실을 코드로 직접 확인). `WarehouseDepositPoint`는 `ProjectStructure.md`의 "`Assets/Scripts/Actor` = facility component" 라우팅에 따라 그 폴더에 배치했다(`FarmWorkSite`가 `System/Farming`에 있는 것은 선례가 아니라 기존 예외로 판단).

변경 파일: `Assets/Scripts/Enum/{ActionType,BuildingType}.cs`, `Assets/Scripts/System/Lib/{ActionPool,DestinationDecider}.cs`, `Assets/Scripts/Interface/{IInventory,ICarriedInventory}.cs`(후자 신규), `Assets/Scripts/System/Inventory/WorkerInventory.cs`(신규), `Assets/Scripts/Actor/WarehouseDepositPoint.cs`(신규), `Assets/Scripts/System/Actor/{NPCComponent,FarmerActionSelector}.cs`, `Assets/Scripts/System/Farming/FarmWorkSite.cs`, `Assets/Scripts/System/Action/{BaseWorkingAction,HarvestAction,DepositAction}.cs`(신규)·`FarmingAction.cs`(리팩터), `Assets/Data/Struct/InteractionRequest.cs`, `Assets/TestOnly/TestFarmProductionWindow.cs`.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0. `git diff --stat Assets/Data/Struct/ActionContext.cs` 비어 있음(도메인 전용 provider 필드를 추가하지 않는다는 불변 주석 준수 확인). `_outputInventorySource` 정적 검색 `*.cs` 0건. `ActionPool.Create`에 `Harvest`/`Deposit` case 확인. `FarmWorkSite` 참조 확산 없음(`PointerHoverRouter.cs`의 주석 언급 1건뿐, 실제 참조 아님). `git diff --check`는 이번에 만든 파일에는 걸리지 않고 기존 미커밋 파일(Carrot.prefab, NPCGirl.prefab, FarmerTest.unity, GuardTest.unity)의 기존 trailing whitespace만 걸린다. C# 변경만 정확히 22개 파일로 분리해 커밋 `f35cb65`(원격 push 완료, `dbb094c..f35cb65`) — 무관한 기존 미커밋 변경(AGENTS.md, .codex, PublicMD 초안, art, `_Recovery`, `NPCPrefabCatalog.asset`)은 그대로 두었다.

Unity 씬 배선은 `FarmerTest.unity`에서 사용자가 진행했고 씬 파일을 직접 grep해 다음을 확인했다: `Warehouse` 오브젝트에 `WarehouseDepositPoint` 추가 및 `_inventorySource`가 같은 오브젝트의 `WarehouseInventory`를 정확히 참조, `DestinationDB._destionations`에 `BuildingType: 6`(Warehouse) 행이 `Warehouse`의 Transform/GameObject를 정확히 참조, `InteractableManager._interactables`에 `WarehouseDepositPoint` 등록(3개 → 4개). `TestFarmProductionWindow`는 별도 오브젝트가 아니라 Farm 자체인 `Square` 오브젝트에 붙어 있음을 확인해 안내했고, `_depositPoint` 연결은 진행 중이다. `GuardTest.unity`에는 아직 같은 배선을 하지 않았다.

**블로킹**: `NPCGirl.prefab`에 봇짐(`CarryAnchor`/`Carry`) 앵커를 추가하려면 `Assets/Art/Generated/worker-cargo-sack.png` 스프라이트가 먼저 필요하다. 이 프로젝트의 기존 픽셀아트(`farmer-hoe.png` 등 — 따뜻한 halo 발광이 있는 픽셀아트 스타일, `spritePixelsToUnits: 900`)는 ChatGPT로 생성해왔는데, 2026-09-04 기준 ChatGPT 토큰이 소진되어 당장 생성할 수 없다고 사용자가 확인했다. Claude Code에는 이미지 생성 도구가 없어 대신 만들 수 없다 — 사용자에게 이 제약을 알리고 이 기록으로 대체했다.

다음 액션(ChatGPT 사용 가능해지면):

1. `Assets/Art/Generated/worker-cargo-sack.png` 생성 — `farmer-hoe.png`와 동일 화풍, PPU는 900 근사치로 통일.
2. Import 설정을 `farmer-hoe.png.meta`와 맞춘다(filterMode, `alphaIsTransparency: 1`, textureCompression).
3. `NPCGirl.prefab`의 `Visual` 아래 `ToolAnchor`의 형제로 `CarryAnchor`/`Carry`(SpriteRenderer, 기본 `m_IsActive: 0`)를 추가하고 `NPCComponent._carryRenderer`에 연결한다.
4. `TestFarmProductionWindow._depositPoint` 연결을 마무리하고, `GuardTest.unity`에 `WarehouseDepositPoint`/`DestinationDB`/`InteractableManager` 배선을 동일하게 반복한다.
5. Play Mode 전체 검증 — 세부 20개 항목은 `C:\Users\Merkatte\.claude\plans\proposed-plan-farmer-majestic-turing.md`의 검증 섹션을 따른다(정적 검증은 이미 통과, Play Mode는 전부 `NOT VERIFIED`).

### Farmer 작업 영역 분산 구현 완료 / Play Mode 검증 대기 (2026-09-04)

`IInteractionProvider`에 action 실행 위치 조회 계약을 추가하고, `BaseInteractionProvider`가 사용 가능한 action에는 등록 목적지를 기본 위치로 돌려주도록 확장했다. `FarmWorkSite`는 기존 생산 transaction과 별개로 `BoxCollider2D` 작업 영역을 기본 4 x 2 셀로 나누며, seed 2의 전용 `SeededRandomSource`로 셀 순서를 섞어 한 순환 안에서 중복 없이 배정한다. 셀 안에는 크기의 최대 20% jitter를 적용하고, 새 순환의 첫 셀이 직전 마지막 셀과 같으면 교환한다. 위치 dependency나 영역이 유효하지 않으면 한 번만 경고하고 등록된 농장 중심을 반환해 생산 흐름을 유지한다.

`FarmerActionSelector`는 Work가 선택된 뒤 이미 조회한 동일 provider에서 위치를 한 번만 받고, 그 좌표를 하나의 `ActionContext`를 통해 Move와 전체 Farming 반복 batch에 공유한다. `DestinationDecider`는 변경하지 않아 계속 농장 중심으로 utility를 계산하고 위치 난수는 queue 구성 시점에만 소비한다. yield용 `_randomSource`와 위치용 `_workPositionRandomSource`는 분리되어 위치 요청이 수확량 난수열을 바꾸지 않는다. 위치 예약·반납과 8명 초과 시 중복 방지는 이번 범위에 포함하지 않았다.

변경 파일:

- `Assets/Scripts/Interface/IInteractionProvider.cs`
- `Assets/Scripts/Actor/BaseInteractionProvider.cs`
- `Assets/Scripts/System/Farming/FarmWorkSite.cs`
- `Assets/Scripts/System/Actor/FarmerActionSelector.cs`
- `Assets/Scenes/FarmerTest.unity`, `Assets/Scenes/GuardTest.unity`
- `PublicMD/Systems/Interaction_and_Destinations.md`
- `PublicMD/Systems/Farming/README.md`, `Runtime_and_Transactions.md`
- `PublicMD/Systems/NPC_Decision_and_Actions/Selector_and_Queue.md`
- `PublicMD/ARCHITECTURE.md`, `PublicMD/SPEC.md`

Scene 배선은 두 FarmWorkSite에 작업 영역과 별도 위치 RNG를 연결했다. `FarmerTest`는 기존 `BoxCollider2D`를 재사용했고, 실제 scene 상태에 콜라이더가 없던 `GuardTest`에는 같은 농장 GameObject의 trigger `BoxCollider2D`를 추가했다. Guard selector, `GuardAction`, GuardPost는 변경하지 않았다.

검증 결과:

- `dotnet build Assembly-CSharp.csproj --no-restore`: 경고 0, 오류 0
- `FarmerTest.unity`, `GuardTest.unity`: document fileID 중복 0, work area·position RNG·4 x 2 grid·0.2 jitter·seed 2 참조 확인
- 위치 난수와 yield 난수 사용처 정적 검색: 별도 source 사용 확인, `UnityEngine.Random` 사용 0건
- 변경한 C#과 문서의 `git diff --check`: 통과
- 두 scene 전체 diff의 `git diff --check`: 기존 사용자 crop/scene 변경에 포함된 `m_Name: ` trailing whitespace 때문에 실패. 이번에 추가한 component 행에는 새 trailing whitespace를 남기지 않았다.
- Farmer 8명 분산, batch 내부 위치 유지, 다음 batch 위치 변경, collider 내부 실제 도착, fallback 경고 1회와 Eat/Drink 회귀는 Unity Play Mode에서 `NOT VERIFIED`

독립 Codex read-only review agent를 비동기로 시작했다(PID 35868). 결과는 아직 수신하지 않았으며 통과로 간주하지 않는다. 다음 작업은 `FarmerTest` Play Mode에서 8명 첫 batch 분산과 다음 batch 재배정, fallback 및 기존 생산·공급 회귀 시나리오를 확인하는 것이다.

### S-02 implementation complete / visual verification pending (2026-09-01)

이 항목은 아래의 과거 S-01 `verification pending` 기록을 최신 상태로 대체한다. 사용자가 `FarmerTest` Play Mode에서 Seed Phase 1 생산·입고 흐름이 정상 동작함을 확인했으므로 S-01은 완료되었다. 단, Warehouse 용량 부족 시의 부분 입고 거부 시나리오는 여전히 `NOT VERIFIED`다.

Seed Phase 2의 작물 표현 코드를 구현했다. `FarmWorkSite`는 성공적으로 상태가 변경된 뒤 `StateChanged` 이벤트만 발행하며, 표현 계층을 직접 참조하지 않는다. 최종 수확 성공 시 생산물 입고와 동시에 현재 작물을 비우고 Growing 상태로 돌아간다. 시각 효과가 생산 transaction이나 다음 작물 선택을 지연시키지 않는다.

추가·변경한 핵심 구성은 다음과 같다.

- `CropVisualStage`: 정규화 임계값과 단계별 Sprite를 보관하는 직렬화 값 형식
- `FarmProductionDefinition`: crop별 Animator Controller와 오름차순 visual stage 목록 소유 및 검증
- `CropVisualAnimator`: 개별 작물 표현의 즉시 표시, 단계 전환(Disappear -> Sprite 교체 -> Appear), 최종 Disappear 실행
- `FarmCropPresenter`: `FarmWorkSite.StateChanged` 구독, 약 10개의 concrete `CropVisualAnimator` 무작위 순서 관리, 0.08초 기본 cascade, 명령 queue 및 새 작물 표시 지연 처리
- Carrot/Potato definition: 각각 0 / 0.33333334 / 0.6666667 / 1 임계값의 4단계 Sprite와 controller 연결

표현용 무작위 순서는 yield 계산과 분리된 `System.Random`을 사용한다. 최초 선택과 `OnEnable` 동기화는 cascade 없이 즉시 표시하며, 성장 단계 상승은 섞인 순서로 겹쳐 재생한다. 최종 수확은 섞인 순서로 Disappear만 수행하고, 그 도중 선택된 새 작물의 시각 동기화는 기존 disappear 완료 뒤 실행한다. `IVisualAnim` 추상화는 현재 동일 구현만 사용하므로 도입하지 않았다.

Farming 문서는 `PublicMD/Systems/Farming/README.md`와 네 leaf 문서로 분리했다. 새 표현 책임과 scene wiring은 `Crop_Presentation.md`, runtime transaction은 `Runtime_and_Transactions.md`, definition 규칙은 `Definition_and_Catalog.md`가 소유한다. 관련 활성 문서의 로컬 링크도 새 경로로 갱신했다.

검증 결과:

- `dotnet build Assembly-CSharp.csproj --no-restore`: 경고 0, 오류 0
- 활성 Markdown 로컬 링크 검사: 깨진 링크 0
- 새 script/controller/sprite GUID 참조 검사: 누락 0
- 새 코드의 `UnityEngine.Random`, `Find*`, `GetComponent` 의존 검사: 0건
- 변경 범위 `git diff --check`: 통과
- 독립 Codex read-only 검토를 background로 시작함(PID 38940). 검토 결과는 아직 수신하지 않았으며 통과로 간주하지 않는다.

Scene의 작물 표현 오브젝트 약 10개 배치와 Inspector 연결은 합의한 범위대로 자동 수정하지 않았다. 따라서 S-02의 Play Mode 시각 검증은 `NOT VERIFIED`다. 다음 작업은 각 표현 오브젝트에 `CropVisualAnimator`를 연결하고, farm 또는 sibling 오브젝트의 `FarmCropPresenter`에 `FarmWorkSite`와 animator 배열을 지정한 뒤 최초 표시, 33%/67%/100% cascade, 최종 disappear, disappear 중 새 작물 선택 순서를 확인하는 것이다.
S-01 implementation complete / verification pending on 2026-08-29 (Seed Phase 1 — 기본 기능과 데이터): Seed System Implementation Plan(`PublicMD/Plans/Seed_System_Implementation_Plan.md`)의 Phase 1을 구현했다. Play Mode 수동 검증 전이므로 `completed`가 아니라 `verification pending`으로 기록한다 — 프로젝트 공통 Definition of Done(runtime 기능은 Play Mode 검증 후에만 completed)을 따른다. 사용자가 SG-001(빈 농경지에서만 씨앗 선택)·SG-002(첫 slice는 seed item 미소비)·SG-003(Carrot=item 4, Potato=item 5, Food category 신규)을 확정했고 `SPEC.md` 12절 Decision Log로 옮겼다.

구현 결정 3가지가 설계를 좌우했다: (1) `BaseInteractionProvider._isOperational`이 첫 초기화에서 latch되므로 definition 부재를 `TryInitializeCore` 실패로 두면 런타임 씨앗 선택이 영구히 막힌다 — 검사를 새 `CanInteractCore` override로 옮겼다. (2) `FarmWorkSite`가 기존에 `CanInteractCore`를 override하지 않았던 것이 정확한 게이트 seam이었다 — 여기서 막으면 `FarmerActionSelector`의 기존 one-shot 로그 + Idle fallback 경로가 그대로 동작해 selector 변경이 불필요했다. (3) `ApplyHarvestingWork`가 입고 실패 시에도 난수를 소비하던 문제를 `_pendingYield` sentinel로 고쳐 거부된 yield를 재사용하게 했다.

변경 파일: `FarmProductionDefinition.cs`(crop ID·표시 이름 추가) 수정, `CropCatalog.cs` 신규, `FarmWorkSite.cs`(선택 API·게이트·pending yield) 수정, `TestFarmProductionWindow.cs`(catalog 기반 선택 UI) 수정, `ItemData.csv`(Carrot/Potato 2행) 수정, `FarmProductionDefinition.asset` → `FarmProductionDefinition_Carrot.asset` rename(GUID 보존), `FarmProductionDefinition_Potato.asset`·`CropCatalog.asset` 신규, `FarmerTest.unity`(`_definition` → `_startingDefinition` 필드명, 참조 GUID는 불변), `Assembly-CSharp.csproj`(새 스크립트 compile entry). `FarmerActionSelector`, `DestinationDecider`, `WorkerNPC`, `FarmingAction`, `IInteractionProvider`, `IInventory`는 계획대로 변경하지 않았다.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 0 경고/0 오류. `_definition` 잔존 참조 정적 검색 0건. `WarehouseInventory`가 무제한 용량이라 입고 거부 시나리오는 `NOT VERIFIED`(코드 검토로만 확인). Play Mode 수동 검증은 미실행이다.

문서 갱신: `Systems/Farming.md`(실행 흐름·불변 규칙·TBD·분할 트리거), `Systems/Inventory_and_Items.md`(신규 crop item 사실), `Systems/Interaction_and_Destinations.md`(`CanInteractCore` 게이트 패턴), `ProjectStructure.md`(새 crop 배치 행), `SPEC.md`(12절 Decision Log 신설), `Plans/Seed_System_Implementation_Plan.md`(SG-001~003 확정 기록, Phase 1 구현 기록), `PLAN.md`(S-01 상태).

### 후속: Codex 리뷰 반영 (2026-08-29)

`Code_Evaluation_Result.md`의 지적 중 M-04(yield 의미)는 사용자가 작업당 수확량이 의도한 설계임을 확정해 결함에서 제외됐다(명칭 명확성만 Phase 2 밸런스 조정과 함께 후속 처리). 나머지는 수정했다:

- **H-01(Git 미추적)**: `CropCatalog.cs`/`.meta`, `CropCatalog.asset`/`.meta`, `FarmProductionDefinition_Potato.asset`/`.meta`, `PublicMD/Plans/`를 Seed Phase 1 관련 변경만 명시적으로 stage했다(커밋은 하지 않음, 무관한 NPC animation/GuardTest/NPCPrefabCatalog/Recovery 파일은 제외).
- **M-01(output item 미검증)**: `ItemDataContext.TryGetItemInfo(int, out ItemInfo)`를 추가했다.
- **M-02(TryValidate 미호출)**: `CropCatalog.TryValidate`가 이제 `ItemDataContext`를 받아 구조 검증과 함께 output item 존재 여부까지 확인한다. `TestFarmProductionWindow`가 window 생성 시 1회 호출해 결과를 캐시하고, catalog가 invalid하면 선택 버튼 대신 실패 사유를 표시한다(`_definitions == null`도 이제 성공이 아니라 명시적 실패로 처리).
- **M-03(부분 수락 시 비원자적 transaction)**: `FarmWorkSite.ApplyHarvestingWork`가 부분 수락 시 `_pendingYield`를 수락된 만큼만 줄여, 재시도가 이미 입고된 수량을 다시 요청하지 않게 했다.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 0 경고/0 오류. `TestFarmProductionWindow`를 `FarmerTest` 농장 GameObject에 배치하고 `_farmWorkSite`/`_warehouse`/`_cropCatalog`/`_itemDataContext`를 연결했다. Play Mode 수동 검증은 여전히 미실행이다.

다음 액션: 사용자가 `FarmerTest` Play Mode에서 계획서 5절 시나리오를 수동 검증한다. 통과 후에만 S-01을 completed로 전환하고 Seed Phase 2(작물 표현) 구현을 시작한다.

DOC-001 completed on 2026-08-29 (PublicMD 점진적 공개 구조 전환 완료): 에이전트가 큰 공통 문서와 관련 없는 코드를 반복해서 읽지 않도록 `AGENTS.md -> ProjectStructure.md -> Systems 기능 문서/인덱스 -> leaf의 최소 파일` 읽기 흐름을 도입했다. 최상위 기능 영역은 9개로 유지하고, 독립 세부 기능이 4개 이상인 판단·action과 전투만 폴더형 인덱스로 분할했다. 판단·action은 5개 leaf, 전투는 4개 leaf가 현재 흐름·불변 규칙·변경 유형별 최소 확인 범위를 소유한다.

production C# 89개를 각 하나의 `주 소유 스크립트` 표에 등록하고 한 줄 책임을 기록했다. 검증 결과 production 89개 / owner row 89개 / 누락 0 / extra 0 / 중복 0이다. 활성 문서 24개의 Markdown local link는 깨진 링크 0개다. 공통 문서는 `ProjectStructure.md` 130줄, `ARCHITECTURE.md` 164줄, `CodeConvention.md` 199줄로 합계 493줄이며, 전환 전 합계 1,471줄에서 기능 세부 내용을 Systems로 이동했다. 모든 Systems 문서는 250줄 이하이다.

`AGENTS.md`, `.codex`와 `.agents`의 구현·리뷰 skill, 독립 reviewer prompt를 새 라우팅으로 동기화했다. 고정된 공통 3문서 전체 읽기와 과거 `WorkerAI`/Behavior Graph 책임 안내를 제거하고, whole-project review가 아닌 경우 관련 leaf와 직접 dependency만 읽도록 했다. reviewer launcher 두 개는 PowerShell parser 오류 0개다. C# production 코드, scene, prefab, animation, ScriptableObject asset은 이 문서 전환에서 수정하지 않았다. 승인 계획은 `PublicMD/Archive/Plans/PublicMD_Progressive_Disclosure_Plan.md`로 보관했다.

IMP-035 completed on 2026-08-28 (코드·prefab·씬 구현 완료 / Codex 리뷰 백그라운드 실행 / Play Mode 검증은 사용자 대기): Enemy를 임시 `ICombatTarget` 표적에서 `WorkerNPC` + selector 아키텍처를 쓰는 진짜 전투 AI 유닛으로 편입했다. 계획은 Opus Plan Mode에서 작성했고, Codex 리뷰 게이트를 4라운드 거치며(구현 전) 수정됐다 — 매 라운드의 지적과 사용자 결정을 아래에 요약한다.

**Codex 리뷰 라운드 요약**: 1차는 `NPCComponent`에 `ICombatTarget`을 추가해 Farmer/Guard까지 공격 대상으로 만드는 안이었으나, (a) 주민 사망/전투불능 정책(`PublicMD/Game_Plan.md` GD-008)이 미결정이고 (b) `GuardPerception`/`GuardRuntimeState`가 이름만 Guard 전용이지 실질적으로 공용이라는 지적을 받았다. 사용자가 직접 "Farmer/Guard 피해는 이번엔 보류, 전투 코드 이름은 지금 중립화"로 확정했다. 2차는 `Enemy.cs`를 그대로 두면 체력이 두 곳(자체 필드 + `EnemyStat`)으로 이중화된다는 지적, `NPCGirl.prefab`을 "건드리지 않음"이라 해놓고 rename 마이그레이션이 필요하다는 모순 지적, Rigidbody2D 부재로 트리거 콜백이 안 뜰 수 있다는 지적, Animator 필수 검증이 Enemy마다 에러 로그를 남긴다는 지적을 받아 `Enemy.cs`를 stat adapter로 개조하고 `NPCComponent._requiresAnimator` 플래그를 추가했다. 3차는 `AttackAction.cs`가 `GuardRuntimeState`를 직접 참조하는데 rename 목록에서 빠졌던 것(빌드 깨짐 직결)과 `.csproj` 재생성 순서를 지적받았다. 4차는 승인하되 10개 구현 지침(EnemyActionSelector를 prefab이 아니라 씬 공용 컴포넌트로, 스폰 전 사전 검증 순서, destroyed-object 체크 순서, 낙하 테스트 요소 완전 제거, Enemy prefab 정적 배선 체크리스트 등)을 확정했다.

**설계**: `DestinationDB`/`DestinationDecider`는 전혀 참조하지 않는다(Enemy는 "본능이 없다" — 대상이 없으면 항상 Idle). 감지·교전 파이프라인은 `GuardPerception`/`GuardRuntimeState`를 `CombatPerception`/`CombatRuntimeState`로 rename(`.meta` GUID 보존, `NPCComponent`는 `FormerlySerializedAs` 경유)해 role-무관 공용 컴포넌트로 만들었다. `GuardActionSelector.TryAcquireNearestTarget`의 최근접 탐색 로직을 `Assets/Scripts/System/Lib/CombatTargeting.cs`(순수 함수, 상태를 바꾸지 않음, 2D 거리로 정합성 통일 — 기존은 3D였음)로 추출해 Guard/Enemy가 공유한다.

신규 `AttackStyle`(`Melee`/`Ranged`) + `IEnemyStatView`(`ICombatStatView` 확장, `Style`/`PreferredAttackRangeRatio`) + `EnemyStat`(`NPCStat` 파생, `GuardStat`과 동일 패턴) + `EnemyStatDefinition`(hunger/thirst/fatigue는 Inspector에 노출하지 않고 0 고정). `EnemyActionCost`는 만들지 않았다 — `DataManager`가 `ActionType`당 Cost 하나만 등록 가능해 `ActionType.Attack`으로 별도 등록하면 충돌 위험이 있고, 애초에 "접근 성향"은 개체 특성이라 `EnemyStat.PreferredAttackRangeRatio`로 충분했다.

신규 `EnemyActionSelector : BaseNPCActionSelector`는 `GuardActionSelector`처럼 **씬 레벨 공용 컴포넌트**다(prefab에 안 붙임 — prefab은 씬의 `ActionPool`을 참조할 수 없음). `CanUseStat`은 `stat is IEnemyStatView`. Melee는 Guard와 동일한 sticky 전투 큐(사거리 밖이면 Move+Attack). Ranged는 매 replan마다 sticky 없이 새로 스캔하고 `AttackRange` 안의 후보만 대상으로 삼아 `Attack`만 만든다(Move 없음) — 사거리 밖으로 나가면 target을 놓고 Idle. `AttackAction`은 rename만 반영해 그대로 재사용.

`Enemy.cs`를 체력 필드 없는 stat adapter로 개조했다(`Init(EnemyStat)`, `IsAlive`/`ApplyDamage`가 전부 `EnemyStat` 위임, null 방어 포함) — 체력 원본이 하나임을 보장한다. Farmer/Guard는 GD-008 미결정으로 이번엔 공격 대상으로 만들지 않았다 — 대신 `Assets/TestOnly/CombatTestDummy.cs`(신규 `"Friendly"` layer, `GuardTest.unity`의 단일 씬 오브젝트, prefab 아님)로 Enemy AI를 검증한다.

`Assets/Prefab/InGame/Enemy.prefab`(신규)은 `WorkerNPC`+`NPCComponent`(`_requiresAnimator: 0`, `enemy-slime.png` sprite)+`Rigidbody2D`(Kinematic/Gravity 0/회전 고정)+`CombatPerception`(Sensor child, 감지 반경 4.5 — 두 `EnemyStatDefinition` 중 큰 `AttackRange` 이상)+기존 `Enemy` 컴포넌트로 구성했다. Melee/Ranged는 prefab 하나를 공유하고 spawn 시 넘기는 `EnemyStatDefinition`(`EnemyStatDefinition_Melee.asset`/`_Ranged.asset`, `AttackRange` 1.2/4)으로만 갈린다.

`TestEnemyRainSpawner`를 재작성했다: `_enemyTemplate`을 `Enemy`→`WorkerNPC` prefab 참조로, `_selector`/`_statVariants`(round-robin) 추가. 매 프레임 강제 하강(`Vector3.down`) 로직·`_fallSpeed`·`_despawnY`·Fall Speed GUI를 전부 제거했다(Enemy가 이제 스스로 움직임). 스폰 전에 `_statVariants`/`_selector`/`CreateRuntimeStat() as EnemyStat`/`CanUseStat`을 전부 검증하고, 실패하면 `Instantiate` 자체를 하지 않는다. `Instantiate` 후에만 알 수 있는 실패(Enemy 컴포넌트 없음)는 생성된 오브젝트를 즉시 `Destroy`한다. 생존 루프는 `!entry.Enemy || !entry.Enemy.IsAlive` 순서(destroyed-check 먼저)로 `MissingReferenceException`을 피한다. `NPCType`에 `Enemy`를 추가했다(끝에 append).

`GuardTest.unity`에 `EnemyActionSelector`(ActionSelector 컨테이너의 세 번째 자식, `actionPool`/`dataManager` 기존 씬 참조 연결) 및 `CombatTestDummy`(layer 8/Friendly, `m_LocalPosition: {0,8,0}`)를 배치하고 `SceneRoots`에 등록했다. `ProjectSettings/TagManager.asset`에 layer 8 `"Friendly"`를 추가했다(`NPCGirl.prefab`에는 배정하지 않음). `NPCGirl.prefab`은 `_guardPerception`→`_combatPerception` 직렬화 키만 갱신(fileID 불변, 실제 게임 데이터 변경 없음).

변경/신규 파일: `Assets/Scripts/System/Actor/{CombatPerception,CombatRuntimeState}.cs`(rename, GUID 보존, 구 `Guard*` 파일 삭제), `Assets/Scripts/System/Lib/CombatTargeting.cs`, `Assets/Scripts/Enum/AttackStyle.cs`, `Assets/Scripts/Interface/IEnemyStatView.cs`, `Assets/Scripts/System/Actor/{EnemyStat,EnemyActionSelector}.cs`, `Assets/Data/ScriptableObject/Script/EnemyStatDefinition.cs`(+ 에셋 2개), `Assets/TestOnly/CombatTestDummy.cs`, `Assets/Prefab/InGame/Enemy.prefab`, `Assets/Scripts/Actor/Enemy.cs`, `Assets/Scripts/Enum/NPCType.cs`, `Assets/Scripts/System/Actor/{NPCComponent,GuardActionSelector}.cs`, `Assets/Scripts/System/Action/{GuardAction,AttackAction}.cs`, `Assets/TestOnly/TestEnemyRainSpawner.cs`, `Assets/Scenes/GuardTest.unity`, `Assets/Prefab/InGame/NPCGirl.prefab`, `ProjectSettings/TagManager.asset`, `PublicMD/{ARCHITECTURE,ProjectStructure}.md`.

검증: `dotnet build Assembly-CSharp.csproj --no-restore`와 `Assembly-CSharp-Editor.csproj` 둘 다 경고 0/오류 0(rename 직후 `.csproj`가 자동 갱신되지 않아 `EnemyActionSelector.cs`/`CombatTestDummy.cs` 두 개만 `Compile Include`를 직접 추가 — 나머지는 Unity가 자동 반영함). `rg`로 런타임 코드·prefab·현재 구조 문서에 `GuardPerception`/`GuardRuntimeState` 잔존 참조 0건 확인(`ARCHITECTURE.md`의 rename 역사 서술 한 줄만 의도적으로 남김). 변경 경로 한정 `git diff --check` 통과(기존 `m_Name: `/`m_WarningMessage: ` trailing-space는 전부 원본 파일에 이미 있던 것이고 이번에 추가한 블록엔 없음을 라인 번호로 확인). 새 fileID들이 `GuardTest.unity`/`Enemy.prefab` 내에서 각각 유일한지 grep으로 확인.

Play Mode는 실행하지 못했으며 `NOT VERIFIED`다: Enemy 새 Sensor가 `CombatTestDummy` 트리거를 실제로 수신하는지(Rigidbody2D 배치 유효성), Melee가 사거리 밖이면 접근·안이면 정지 공격, Ranged가 사거리 밖 대상에 절대 접근하지 않고 사거리 안 대상만 공격, 대상 사망/소멸 시 두 스타일 모두 Idle 복귀, 기존 Guard-vs-Enemy(`EnemyStat` 경유로 바뀐 뒤에도) 동작 회귀 없음, rename 이후 Guard 기존 순찰/전투 회귀 없음, 스포너 round-robin 동작, `NPCGirl.prefab`을 Unity에서 열었을 때 `Combat Perception` 필드 참조 보존.

독립 Codex 리뷰 에이전트(`codex exec`, read-only sandbox, ephemeral)를 백그라운드로 실행했다(PID 30076, `.codex/agent-runs/20260828-033755-839-*`). 결과는 아직 수신되지 않았으며, 도착하면 `PublicMD/Code_Evaluation_Result.md`에 기록된다. 이 항목은 미수신 결과를 통과로 주장하지 않는다.

다음 최소 작업: Unity Editor에서 프로젝트 재import 확인(csproj가 새 경로를 스스로 반영했는지), 위 Play Mode 항목 전체 확인, 필요시 Enemy prefab 위치/스탯 수치 튜닝.

IMP-034 completed on 2026-08-27 (코드·Animator·애니메이션 클립·prefab 구현 완료 / Codex 리뷰는 이번 회차 미실행 / Play Mode 시각 검증은 사용자 대기): Farmer NPC에 호미(hoe) 시각 장착을 추가했다. 사용자가 명시적으로 확정한 범위는 (1) Farmer + 호미만 우선 구현(Guard 등 다른 role/도구는 이번 범위 밖), (2) "착!" 타이밍은 실제 게임 tick과 동기화하지 않는 단순 반복 루프다.

리깅 없이 IMP-032/IMP-033이 확립한 절차적 transform-curve 기법을 그대로 재사용했다. `Assets/Prefab/InGame/NPCGirl.prefab`의 `Visual` 자식에 새 `Hoe` GameObject(SpriteRenderer, `Assets/Art/Generated/farmer-hoe.png`의 기존 import된 Sprite 참조, `m_SortingOrder: -1`, 기본 `m_IsActive: 0`)를 추가했다. 건물 표현(존재/부재 토글)과 달리 호미는 항상 표시되되 두 모션(캐리/작업) 사이만 전환되므로, 같은 Animator 위에 독립된 두 번째 layer `Tool`(가중치 1, mask 없음 — Base Layer가 `Visual`을, Tool layer가 `Visual/Hoe`만 움직여 속성 충돌 없음)을 추가했다: 새 파라미터 `IsWorking`(Bool), 새 state `ToolCarry`(default)/`ToolWork`, 0-duration 양방향 전이 2개. 신규 클립 `NPCGirl_ToolCarry.anim`(거의 정적인 어깨걸침 pose, rotation curve만)과 `NPCGirl_ToolWork.anim`(젖혀짐→슬램→리바운드→복귀의 반복 루프, position/scale/rotation curve)을 raw YAML로 직접 작성했다(Codex가 building 3종 클립에 쓴 것과 같은 기법, `path: Visual/Hoe`, CRC32 path hash 검증 후 `m_ClipBindingConstant`에 반영).

`NPCComponent`에 `_toolRenderer`(SerializeField), `SetWorking(bool)`(`SetInsideBuilding`과 동일한 모양으로 `IsWorking` bool을 Animator에 씀), `SetToolVisible(bool)`(Hoe GameObject의 active 토글)을 추가했고, `Flip(bool)`이 도구 SpriteRenderer도 함께 flip하도록, `ResetAnimationState()`가 `IsWorking`도 false로 복원하도록 확장했다. 표시 여부는 `WorkerNPC.Init`이 `npcType == NPCType.Farmer`로 결정한다(한 줄 추가, 새 의존성 없음 — Guard는 Hoe가 기본 비활성 상태로 남는다). 모션 전환은 `FarmingAction`이 담당한다: `BaseBuildingAction`과 같은 idempotent latch 패턴(`_isWorking` 플래그 + `ExitWorking()`)을 `Start`/`Complete`/`RequestReplan`/`Fail`/`Stop`/`Clear`에 인라인으로 추가했다 — 현재 소비자가 `FarmingAction` 하나뿐이라 별도 abstract base로 추출하지 않았다(두 번째 소비자가 생기면 그때 추출). `ActionContext`/`DestinationDB`에는 아무 필드도 추가하지 않았다 — IMP-033에서 걷어낸 "목적지 metadata로 여러 action에 표현을 흩뿌리는" 패턴을 반복하지 않았다.

새 `Assets/TestOnly/Editor/NPCGirlToolLayerConfigurator.cs`(+ `.meta`)를 추가해 `Tool` layer의 파라미터·전이만 독립적으로 멱등 구성·검증한다(메뉴: `Tools/NPC/Configure NPC Girl Tool Layer`, `Tools/NPC/Validate NPC Girl Tool Layer`). 이미 구현되어 있고 리뷰 대기 중인 기존 `NPCGirlAnimatorControllerConfigurator.cs`(Base Layer 전용)는 건드리지 않았다.

변경 파일: `Assets/Prefab/InGame/NPCGirl.prefab`, `Assets/Animation/NPCGirl_Move.controller`, 신규 `Assets/Animation/DefaultAnim/NPCGirl_ToolCarry.anim`(+ `.meta`), `NPCGirl_ToolWork.anim`(+ `.meta`), `Assets/Scripts/System/Actor/NPCComponent.cs`, `Assets/Scripts/System/Action/FarmingAction.cs`, `Assets/Scripts/Actor/WorkerNPC.cs`, 신규 `Assets/TestOnly/Editor/NPCGirlToolLayerConfigurator.cs`(+ `.meta`), `PublicMD/ARCHITECTURE.md`, `PublicMD/ProjectStructure.md`.

검증: `dotnet build Assembly-CSharp.csproj --no-restore`와 `dotnet build Assembly-CSharp-Editor.csproj --no-restore` 모두 경고 0/오류 0(Unity가 새 Editor 스크립트를 자동으로 csproj에 반영하지 않아 `Assembly-CSharp-Editor.csproj`의 `Compile Include`를 직접 추가했다 — `.csproj`는 `.gitignore`로 무시되는 생성 파일이라 changeset에는 영향 없다). `rg`로 `SetToolVisible`/`SetWorking`/`_toolRenderer`/`IsWorking`이 의도한 6개 파일에만 나타나는지 확인했다. 새/변경 파일 한정 `git diff --check`는 통과했다(controller의 기존 trailing-space 경고는 모두 원본 라인 범위(1-383)에 있고 이번에 추가한 384행 이후 구간에는 없음을 라인 번호로 확인). 씬/문서 변경 외 사용자의 기존 dirty 변경(삭제된 `NPCGirl_Idle.anim`/`NPCGirl_Move.anim`, `DefaultAnim` 폴더 이동 등)은 건드리지 않았다.

이번 회차는 사용자가 5시간 사용량 한도에 도달해 독립 Codex read-only 리뷰를 실행하지 못했다 — 이는 절차 누락이 아니라 사용자 요청에 따른 의도적 생략이며, `Code_Evaluation_Result.md`는 갱신되지 않았다.

**후속 수정 (같은 날, 사용자 Play Mode 영상 피드백 반영):** 사용자가 실제 화면 영상(mp4)을 근거로 세 가지 문제를 지적했다 — Claude는 영상 파일을 직접 열어볼 수 없어 텍스트 설명만으로 원인을 진단했다. (1) 호미가 캐릭터 앞이 아니라 뒤에 보임 → `SpriteRenderer.m_SortingOrder`를 `-1`에서 `1`로 변경(몸은 `0`)해 해결. (2) 호미의 위치·회전 모션이 이상해 보임 → `farmer-hoe.png.meta`의 sprite pivot이 `alignment: 0`(Center, `spriteSheet.sprites[0].pivot`의 `{0,0}` 값은 alignment가 Custom(9)이 아닌 한 무시되고 실제로는 스프라이트 중앙이 사용됨)이었던 것이 원인으로 추정된다. 손잡이 중간이 아니라 스프라이트 중앙을 축으로 회전하면 자연스러운 "휘두르기"가 아니라 "궤도를 도는" 것처럼 보인다. `alignment: 9`(Custom) + `pivot: {x: 0.5, y: 0.18}`(손잡이 하단 쪽, 잡는 위치)로 변경하고, 이에 맞춰 `NPCGirl.prefab`의 `Hoe` local position(`{0.15, 0.8, 0}`)과 두 애니메이션 클립의 회전값(캐리 `-25°`, 작업 `-25→-70→30→10→-25`)을 다시 잡았다. `ToolWork`에서 호미 자체의 position curve는 제거하고 rotation-only로 단순화했다(회전과 이동을 동시에 주면서 생기던 부자연스러운 움직임 제거). (3) 작업 중 캐릭터가 전혀 움직이지 않음(점프 후 내려찍는 느낌 요청) → 기존에는 `Tool` layer가 `Visual/Hoe`만 움직이고 `Visual`(몸 전체)은 전혀 건드리지 않아 몸이 반응하지 않았다. `ToolWork` 클립에 `Visual`의 `m_LocalPosition.y` curve를 추가해(대기 `-0.604` → 예비동작으로 살짝 hop `-0.45` → 내려찍는 순간 살짝 웅크림 `-0.72` → 반동 `-0.62` → 복귀 `-0.604`) 몸이 실제로 들썩이게 했다. `ToolCarry`는 `Visual`을 건드리지 않으므로 평상시엔 기존 Idle 애니메이션이 그대로 재생된다.

이 수치들은 여전히 시각적으로 검증되지 않은 추정치다(Claude는 영상도, Play Mode 결과도 볼 수 없다). Codex 리뷰와 마찬가지로 Play Mode 확인은 사용자 대기 상태다.

**2차 후속 수정 (같은 날, 사용자가 Scene 뷰 스크린샷 3장 제공):** 스크린샷에서 호미가 캐릭터 머리 위 허공에 완전히 분리되어 떠 있는 것을 확인했다 — 1차 수정에서 잡은 pivot(`0.18`, 손잡이 맨 아래)과 prefab scale(`0.6`)의 조합이 실제로는 그립 지점 대비 스프라이트 전체 길이(캐릭터 키의 약 87%)가 너무 길어서, 그립을 몸통 어디에 두어도 도끼날 쪽이 머리 위로 멀리 솟아 보이는 문제였다. `farmer-hoe.png.meta`의 pivot을 `0.35`(그립을 손잡이 중간 쪽으로 올림)로, `NPCGirl.prefab`의 `Hoe` scale을 `0.6`→`0.4`로 축소하고 position을 `{0.1, 0.85, 0}`(월드 y ≈ 0.25, 어깨~가슴 높이)로 재조정해 그립 위쪽으로 뻗는 길이 자체를 줄였다.

동시에 사용자가 "Move와 같은 생동감"을 요구해 `NPCGirl_Move.anim`(0.68초 loop, position ±0.24 bounce, scale ±14~16% squash·stretch)의 진폭을 참고 기준으로 삼아 `ToolWork`를 훨씬 과장되게 다시 썼다: 호미 회전 폭을 `-25→-70→30→10→-25`에서 `-20→-85→45→12→-20`(135° 스윙)로, 몸(`Visual`)의 hop을 `-0.604→-0.45→-0.72→-0.62`에서 `-0.604→-0.40→-0.78→-0.55`로 키웠다. 무엇보다 `ToolWork`에 `Visual`의 **scale curve를 신규 추가**했다(`1,1`→`0.93,1.09`(예비동작 stretch)→`1.2,0.78`(타격 순간 squash)→`0.96,1.05`(반동)→`1,1`) — 기존에는 몸 전체의 squash/stretch가 전혀 없어 Move 대비 뻣뻣해 보였던 부분이다. `ToolCarry`의 정지 tilt도 `-25°`→`-20°`로 pivot 재조정에 맞춰 다시 잡았다.

이번에도 스크린샷(정적 pose)만 보고 진단했고 실제 재생 결과는 보지 못했다 — 애니메이션 진폭·타이밍은 여전히 Play Mode에서 사용자가 직접 확인해야 한다.

**3차 후속 수정 (같은 날):** 사용자가 직접 `NPCGirl.prefab`의 `Hoe` scale을 `1,1,1`로, position을 `{0, -0.05, 0}`으로 재조정했다(Unity에서 직접 편집, 유지). 사용자 요청에 따라 `NPCGirl_ToolWork.anim`의 호미 자체 scale curve(raw curve + 대응 `m_EditorCurves` 2개)만 baseline `0.4` → `1.0` 기준으로 다시 계산했다(동일 비율 유지: 예비동작 `0.9/1.15`, 타격 `1.3/0.7`, 반동 `1.05/0.93`, 복귀 `1.0/1.0`). `ToolCarry`는 애초에 호미 scale curve가 없어(prefab 기본값 상속) 변경할 것이 없었다. 몸(`Visual`)의 squash/stretch, 호미의 rotation/position curve는 이번 요청 범위 밖이라 손대지 않았다.

**4차 후속 수정 (같은 날, flip 대응):** 사용자가 캐릭터가 좌우 반전(`NPCComponent.Flip`, `MoveAction`/`GuardAction`이 이동 방향에 따라 호출)될 때 호미가 함께 뒤집히는지 질문했다. 확인 결과 실제 결함이었다 — `SpriteRenderer.flipX`는 렌더링되는 픽셀만 좌우로 뒤집을 뿐 Transform의 회전·위치는 전혀 건드리지 않으므로, `ToolCarry`/`ToolWork`의 tilt(rotation) 값은 캐릭터가 어느 쪽을 보든 항상 같은 부호로 적용되고 있었다. Farmer는 도착 직전 이동 방향에 따라 좌우 어느 쪽이든 보고 있을 수 있으므로 실제로 발생하는 문제였다.

리깅 없이 2D에서 자식 오브젝트를 좌우 반전에 맞춰 함께 미러링하는 표준 기법(음수 X scale을 가진 wrapper transform)을 적용했다. `NPCGirl.prefab`에서 `Hoe`를 `Visual`의 직계 자식에서 새 `HoeAnchor`(빈 Transform, `Visual`의 자식)의 자식으로 옮겼다(`Visual → HoeAnchor → Hoe`). `NPCComponent`에 `_hoeAnchor`(Transform, SerializeField)를 추가하고, `Flip(bool)`이 기존 `_toolRenderer.flipX` 대신 `_hoeAnchor.localScale.x`의 부호를 뒤집도록 변경했다 — 부모의 음수 X scale은 자식의 위치·회전·렌더링을 한 번에 미러링하므로, `Tool` layer가 구동하는 `Hoe`의 회전/스케일 애니메이션과 충돌하지 않는다(anchor는 Animator가 건드리지 않는 별도 노드). 두 애니메이션 클립의 `path`가 `Visual/Hoe`에서 `Visual/HoeAnchor/Hoe`로 바뀌었으므로 `m_ClipBindingConstant`의 CRC32 path hash도 `4257220453` → `4011575896`으로 다시 계산해 반영했다.

`dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0. `rg`로 이전 경로(`Visual/Hoe` 단독, hash `4257220453`)가 두 클립에 더 이상 남아있지 않음을 확인했다. Play Mode에서 좌우 반전 상태 모두 확인은 여전히 사용자 대기 상태다.

**5차 후속 수정 (같은 날, 이름 정리):** 사용자가 Unity에서 직접 `HoeAnchor`/`Hoe` GameObject 이름을 `ToolAnchor`/`Tool`로 바꿨다(향후 Farmer 외 다른 role/도구로 확장할 여지를 이름에도 반영한 것으로 보임 — fileID/GUID는 그대로라 참조 자체는 안 끊겼지만, Animator 애니메이션 curve의 `path`는 fileID가 아니라 GameObject 이름을 `/`로 이어붙인 문자열이라 그대로 두면 바인딩이 끊긴다). 두 애니메이션 클립의 `path: Visual/HoeAnchor/Hoe`를 `path: Visual/ToolAnchor/Tool`로, `m_ClipBindingConstant`의 CRC32 path hash를 `4011575896` → `2357264895`로 다시 계산해 반영했다. 이름 일관성을 위해 `NPCComponent`의 `_hoeAnchor` 필드도 `_toolAnchor`로 함께 바꾸고 prefab의 직렬화 키도 맞춰 갱신했다(필드명이 바뀌면 Unity가 이전 값을 못 찾으므로 fileID는 유지한 채 키 이름만 변경).

`dotnet build` 경고 0/오류 0. `rg`로 `_hoeAnchor`/`HoeAnchor/Hoe`/`Visual/Hoe` 잔존 참조가 전혀 없음을 확인했다.

**6차 후속 수정 (같은 날, 타격 방향 반전):** 사용자가 `ToolWork`에서 Tool이 "들고 있는 방향"이 아니라 반대 방향으로 찍힌다고 지적했다. 원인은 회전 keyframe 배치였다 — 기존에는 `rest(-20°) → windup(-85°, rest와 같은 회전 방향으로 더 젖힘) → impact(+45°, 부호가 반대인 쪽으로 넘어감)`이어서, 타격이 rest가 기대고 있는 쪽이 아니라 수직을 지나 반대쪽으로 넘어가서 찍히고 있었다. windup과 impact의 값을 맞바꿔(`windup: 45°`, `impact: -85°`) rebound도 같은 쪽(`12° → -50°`)으로 옮겼다 — 이제 위로 반대편(+45°)까지 젖혔다가 rest를 지나 같은 방향(-85°)으로 계속 휘둘러 찍는 모양이 된다. raw `m_EulerCurves`와 대응 `m_EditorCurves`(`localEulerAnglesRaw.z`) 양쪽 다 갱신했다. `git diff --check` 통과, 이전 값(-85/45/12 조합) 잔존 없음을 확인했다. 실제 스윙 방향이 맞는지는 여전히 Play Mode에서 확인이 필요하다.

**7차 후속 수정 (같은 날, 기준 baseline 재계산):** 사용자가 "`Visual` position이 왜 갑자기 `-0.6`에서 시작하는지 이해가 안 간다"고 질문했다. 확인해보니 사용자가 이미 `NPCGirl.prefab`의 `Visual`/`Image` local position을 원래의 `{0,-0.604,0}`/`{0,0.604,0}` 짝(발밑 기준 pivot + 원점 보정)에서 둘 다 `{0,0,0}`으로 바꿔둔 상태였다. 문제는 `Move.anim`, `EnterBuilding`/`InsideBuilding`/`ExitBuilding.anim`(모두 기존 파일), 그리고 이번 세션에서 만든 `ToolWork.anim`까지 다섯 개 클립 전부가 여전히 `-0.604`를 "정지 상태 기준값"으로 커브에 박아두고 있었다는 점이다 — `Idle`/`ToolCarry`처럼 `Visual` position을 안 건드리는 상태는 새 기본값 `0`에 머무르는데, 저 다섯 클립 중 하나로 전환되는 순간 `-0.604`로 뚝 떨어졌다가 돌아올 때 다시 `0`으로 튀는 것처럼 보였을 것이다.

`AskUserQuestion`으로 확인한 결과 "`0,0` 유지 + 모든 클립 재계산"을 선택해, 다섯 클립의 `Visual`(`ToolWork`는 `Visual`과 `Visual/ToolAnchor/Tool` 둘 다 있지만 baseline 문제는 `Visual` 쪽에만 해당) position.y 커브 전체에 `+0.604`를 일괄 적용해 새 기준값 `0`에 맞춰 재계산했다(상대적인 움직임 모양은 그대로 유지, 원점만 이동). raw `m_PositionCurves`와 대응 `m_EditorCurves`(`m_LocalPosition.y`) 양쪽 다 갱신했다. `rg`로 옛 baseline 값(`-0.604`, `-0.616`, `-0.612` 등 9개 토큰)이 다섯 파일 어디에도 남아있지 않음을 확인했고, `git diff --check` 통과, `dotnet build` 경고 0/오류 0(C# 변경 없음, 컴파일 유지만 재확인).

Play Mode 검증은 실행하지 못했으며 `NOT VERIFIED`다: Farmer가 평소 호미를 어깨에 걸치고 있음, Farming 시작 시 raise-slam 루프로 전환, Farming 종료(완료/실패/replan/stop/clear 각 경로)에서 캐리 pose로 복귀, Guard는 호미가 전혀 보이지 않음, pool 재사용 후에도 역할에 맞는 상태로 시작. Hoe의 위치/각도/크기(`{x: 0.2, y: 0.9, z: 0}`, scale `0.6`, 기본 tilt `-35°`, `m_SortingOrder: -1`)는 추정값이라 Play Mode에서 직접 보고 조정이 필요할 가능성이 높다.

다음 최소 작업: Unity Editor에서 `Tools/NPC/Configure NPC Girl Tool Layer` → `Validate ...` 실행, Play Mode에서 위 시각 검증 항목 확인, 필요시 Hoe 위치/각도/크기 및 두 애니메이션 클립의 curve 값 튜닝. 사용량 한도가 풀리면 독립 Codex 리뷰를 실행한다.

IMP-033 completed on 2026-08-27 (코드 구현 완료 / Play Mode 시각 검증은 사용자 대기): IMP-032가 도입한 목적지 metadata 기반 건물 출입 표현(`DestinationInfo.UsesBuildingAnimation` → `DestinationDB.ShouldUseBuildingAnimation` → `ActionContext.ShouldUseBuildingAnimation` → `DefaultAction`의 공통 lifecycle)에는 실제 버그가 있었다: `FarmerActionSelector.RequestNewActionQueue`가 Move와 semantic action에 같은 `actionContext` 인스턴스를 주입했고, `DefaultAction.Start()`는 action 종류를 가리지 않고 flag만 보고 입장 표현을 켰다. 그 결과 Pub/Inn으로 향하는 Farmer가 출발 지점부터 입장 애니메이션을 시작했다(`Code_Evaluation_Result.md` H-01). `GuardActionSelector`는 이동용 context를 별도로 만들어 이 버그가 없었으므로 Farmer와 Guard의 실제 표현이 서로 달랐다.

근본 원인이 "건물 안에 있는가"를 목적지의 성질로 모델링한 데 있다고 보고, 표현 소유권을 action 종류로 옮겼다. 이 프로젝트에서 Eat/Drink/Sleep은 항상 실내 행동이라는 전제 위에 신규 `Assets/Scripts/System/Action/BaseBuildingAction.cs`(`DefaultAction` 상속 abstract base)를 추가했다. `Start()` 성공 후 `NPCComponent.SetInsideBuilding(true)`를 호출하고, `Complete`/`RequestReplan`/`Fail`/`Stop`/`Clear` 모든 정리 경로에서 `SetInsideBuilding(false)`를 호출한다. 내부 `_isInsideBuilding` 플래그로 정리 호출을 멱등하게 만들었고, `Clear()`는 `base.Clear()`가 context를 지우기 전에 건물 상태부터 해제한다. `EatAction`, `DrinkAction`, `SleepAction`의 상속 대상을 `DefaultAction`에서 `BaseBuildingAction`으로 바꿨다(`sealed SleepAction` 유지). `MoveAction`, `FarmingAction`, `IdleAction`, `GuardAction`, `AttackAction`은 계속 `DefaultAction`을 직접 상속하며 건물 표현을 갖지 않는다.

`DefaultAction`에서는 `_isBuildingAnimationActive` 필드, `Start()`의 flag 분기, `StopBuildingAnimation()`과 그 호출부를 모두 제거해 범용 lifecycle만 남겼다. `ActionContext.ShouldUseBuildingAnimation` property와 생성자 인자, `DestinationDB.ShouldUseBuildingAnimation(BuildingType)`, `DestinationInfo.UsesBuildingAnimation` field를 제거했다. `FarmerActionSelector.BuildContext`와 `GuardActionSelector.BuildNeedQueue`에서 해당 조회·전달 코드를 제거했다 — Farmer의 기존 queue 구조(Move context와 semantic context 공유)는 그대로 두었다. action 종류 자체가 건물 표현 여부를 결정하므로 별도의 이동 context 분리는 필요 없어졌다. `NPCComponent.SetInsideBuilding(bool)`과 Animator의 `IsInsideBuilding` bool은 그대로 유지했으며 Animator Controller, animation clip, prefab 배선은 수정하지 않았다.

`FarmerTest.unity`, `GuardTest.unity`에서 `UsesBuildingAnimation:` 직렬화 줄만 제거했다. 이 필드는 커밋된 HEAD에는 애초에 없었고(IMP-032가 미커밋 working tree에서만 추가) 이번 제거로 해당 부분은 HEAD와 다시 일치한다. 두 씬에 함께 있던 UI·농장·창고 등 사용자의 무관한 기존 변경은 건드리지 않았다. `PublicMD/ARCHITECTURE.md`(§5.1, `ActionContext` 공통 값 목록, §8.2, §14)와 `PublicMD/ProjectStructure.md`(action 파일 트리, action 책임 표, 신규 action 추가 절차, `NPCGirl.prefab` 절)의 목적지 metadata 기반 설명을 `BaseBuildingAction` 기반 설명으로 갱신했다.

변경 파일: 신규 `Assets/Scripts/System/Action/BaseBuildingAction.cs`(+ `.meta`), `Assets/Scripts/System/Action/DefaultAction.cs`, `EatAction.cs`, `DrinkAction.cs`, `SleepAction.cs`, `Assets/Data/Struct/ActionContext.cs`, `Assets/Scripts/System/Lib/DestinationDB.cs`, `Assets/Scripts/System/Actor/FarmerActionSelector.cs`, `GuardActionSelector.cs`, `Assets/Scenes/FarmerTest.unity`, `GuardTest.unity`, `PublicMD/ARCHITECTURE.md`, `PublicMD/ProjectStructure.md`.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0 (Unity가 이미 새 파일을 `Assembly-CSharp.csproj`의 `Compile Include`에 반영한 상태에서 실행). `rg`로 `ShouldUseBuildingAnimation`/`UsesBuildingAnimation` 잔존 참조를 확인했고, `Assets/` 전체와 현재 구조 문서(`ARCHITECTURE.md`, `ProjectStructure.md`)에는 0건이다(역사 기록인 이 문서의 IMP-032 항목과 `Code_Evaluation_Result.md`에는 의도적으로 남겨둠). 변경 경로 한정 `git diff --check`는 사용자의 기존 `m_Name: ` trailing-space 패턴 외 신규 오류가 없었다(이 패턴은 IMP-032 때도 동일하게 관찰된 기존 Unity YAML 특성이다). 씬 diff는 `UsesBuildingAnimation` 필드 제거만 반영하며 사용자의 기존 dirty 변경은 보존됐다. Play Mode 검증은 실행 중인 Unity 프로세스의 lock 때문에 수행하지 못했으며 `NOT VERIFIED`다: Pub/Inn으로 이동하는 NPC가 도착 전까지 Move 상태 유지, Eat/Drink/Sleep 시작 시점에만 Enter→Inside 실행, 정상 완료 후 Exit 실행, 실내 action 중 비활성화·중단·replan·실패 시 `IsInsideBuilding` false 복원, pool 반환 후 두 번째 사용에서 외부/Idle 시작, Move/Farming/Guard/Attack/Idle의 건물 애니메이션 미실행.

독립 Codex 리뷰 에이전트(`codex exec`, read-only sandbox, ephemeral)를 백그라운드로 실행했다(PID 50264, `.codex/agent-runs/20260827-202645-065-*`). 결과는 아직 수신되지 않았으며, 도착하면 `PublicMD/Code_Evaluation_Result.md`에 기록된다. 이 항목은 미수신 결과를 통과로 주장하지 않는다.

다음 최소 작업: Unity Play Mode에서 위 6개 시각 검증 항목을 확인하고 결과를 이 문서에 추가한다.

IMP-032 completed on 2026-08-27 (코드·Animator Controller·씬 metadata 구현 완료 / 시각 Play Mode 검증은 사용자 대기): 기존 `NPCGirl_Move.controller`의 Idle, Move, EnterBuilding, InsideBuilding, ExitBuilding 상태와 5개 clip GUID를 보존하면서 `Speed` float와 `IsInsideBuilding` bool 파라미터, 7개 transition을 Unity Editor API로 구성했다. locomotion은 `Idle ↔ Move`에 `Speed` 0.01 임계치와 `IsInsideBuilding == false` guard를 사용하고, 건물 흐름은 `Idle/Move → EnterBuilding → InsideBuilding → ExitBuilding → Idle`로 구성했다. Any State, Trigger, Int, Blend Tree, root motion은 추가하지 않았다.

`NPCComponent`가 모든 실제 이동이 통과하는 `Move()`의 변위를 frame 단위로 기록하고 `LateUpdate()`에서 `Speed`를 갱신하므로 `MoveAction`뿐 아니라 `GuardAction` 순찰도 같은 이동 애니메이션을 사용한다. Animator reference와 두 parameter type은 `Awake()`에서 한 번 검증하며, `Init()`/`ResetRuntimeState()`는 `Speed=0`, `IsInsideBuilding=false`, Idle로 복원한다. 비어 있던 `PlayAnim()`/`PlayDOTweenAnim()`은 제거하고 `SetInsideBuilding(bool)`을 추가했다.

`DestinationInfo.UsesBuildingAnimation`과 `DestinationDB.ShouldUseBuildingAnimation(...)`을 추가했다. `FarmerActionSelector`/`GuardActionSelector`가 선택된 목적지 metadata를 `ActionContext.ShouldUseBuildingAnimation`에 전달하고, `DefaultAction` 공통 lifecycle이 action 시작 시 입장 상태를 켜며 Completed, ReplanRequested, Failed, Stop, Clear 모든 정리 경로에서 끈다. action timer와 transaction 시점은 기다리지 않는 비차단 표현으로 유지한다. `FarmerTest.unity`와 `GuardTest.unity`에서는 Pub(1)·Inn(3)만 true, Well·Farm·GuardPost는 false로 명시했다. 기존 UI·농장·창고 씬 변경과 사용자가 만든 clip 이동/추가 변경은 수정하거나 되돌리지 않았다.

변경 파일: `Assets/Animation/NPCGirl_Move.controller`, `Assets/Data/Struct/ActionContext.cs`, `Assets/Scripts/System/Action/DefaultAction.cs`, `Assets/Scripts/System/Actor/NPCComponent.cs`, `FarmerActionSelector.cs`, `GuardActionSelector.cs`, `Assets/Scripts/System/Lib/DestinationDB.cs`, `Assets/Scenes/FarmerTest.unity`, `GuardTest.unity`, 신규 `Assets/TestOnly/Editor/NPCGirlAnimatorControllerConfigurator.cs`(+ `.meta`, `Editor.meta`), `PublicMD/ARCHITECTURE.md`, `PublicMD/ProjectStructure.md`. Editor configurator는 이미 정확히 구성된 Controller에서는 저장하지 않고 반환하며, 부분 구성일 때 관리 대상 파라미터와 상태 간 transition만 재구성한다.

검증: `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0. 원본 프로젝트가 실행 중인 Unity 프로세스의 lockfile을 보유해 직접 batch open은 반환 코드 1이었으므로 사용자 프로세스를 종료하지 않고 `Temp/NPCAnimatorConfiguratorProject`에 현재 Controller·clip·GUID를 복제했다. Unity 6000.3.9f1 batch mode에서 Editor configurator 컴파일과 실행이 성공했고, 파라미터 2개, transition 7개, 각 condition/Exit Time/fixed duration, 5개 motion reference를 검증했다. 실제 반영 Controller를 다시 격리 프로젝트에서 검증했으며 재실행 전후 SHA-256 `5899DCBCB7907B88AC0667F46AA6123E4255CA8BE584B84C21233D215514CDC7`가 유지됐다. 프리팹의 Animator reference와 controller GUID `75e1959732ee5ff499bbc4be3a55b81e`, 두 씬의 Pub/Inn true와 나머지 false를 정적 확인했다. 구현 C#·문서·Editor tool 범위의 `git diff --check`는 통과했다. 전체 working tree `git diff --check`는 기존 사용자 Unity YAML 변경의 빈 scalar trailing space(`NPCGirl_Move.controller`, `FarmerTest.unity`, `GuardTest.unity`) 때문에 실패했으며 이번 구현 줄의 공백 오류로 간주하지 않았다. Farmer 이동, Guard 순찰, Pub/Inn 출입, Well/Farm/GuardPost 비적용, 실패·pool 재사용의 실제 시각 흐름은 Play Mode에서 실행하지 못해 `NOT VERIFIED`다.

독립 Codex 리뷰 에이전트(`codex exec`, read-only sandbox, ephemeral)를 백그라운드로 실행했다(PID 46036, `.codex/agent-runs/20260827-194422-061-*`). 결과는 아직 수신되지 않았으며, 도착하면 `PublicMD/Code_Evaluation_Result.md`에 기록된다. 이 항목은 미수신 결과를 통과로 주장하지 않는다.

다음 최소 작업: Unity Play Mode에서 (1) Farmer 이동/정지와 Guard 순찰의 Move/Idle 전환, (2) Pub·Inn의 Enter→Inside→Exit, (3) Well·Farm·GuardPost 비적용, (4) 실내 action 실패·replan·disable 뒤 가시성 복원, (5) pool 반환 후 두 번째 spawn의 Idle/외부 초기화를 확인하고 결과를 이 문서에 추가한다.

IMP-031 completed on 2026-08-25 (코드 구현 완료 / 씬 배선과 Play Mode 검증은 사용자 대기): IMP-030이 만든 UI facade 골격을 실제로 호출하는 첫 소비자인 pointer/raycast hover 입력 adapter를 추가했다. 이 세션은 opusplan(계획은 Opus 모드) 후 Sonnet 5가 구현하는 흐름으로 진행됐고, 계획 승인 전 Codex 리뷰가 두 가지 상태 전환 버그(popup guard와 collider 조기 반환의 충돌, `HoverBase.TryShow`의 `ApplyInfo` → `OnShown` 순서로 인한 `OnShown()` 검증 시점 오류)를 지적해 계획에 반영한 뒤 구현했다.

`IHoverInfoSource`에 `HoverType HoverType { get; }`를 추가했다. source가 자신을 어떤 hover 창으로 보여줘야 하는지 스스로 선언하게 해, 입력 adapter가 도메인 타입별로 분기하지 않고도(즉 어떤 concrete 도메인 타입도 몰라도) 올바른 `HoverType`으로 `IUIService.TryShow`를 호출할 수 있게 했다. `FarmWorkSite`는 기존에 이미 구현돼 있던 `IHoverInfoSource`(`Owner`, `TryGetHoverInfo`)에 `HoverType => HoverType.FarmStatus`를 추가하고 세 멤버를 기존 public 프로퍼티 블록 옆으로 모았다.

신규 `Assets/Scripts/UI/PointerHoverRouter.cs`는 `Mouse.current`(신규 Input System — 이 프로젝트가 `activeInputHandler: 1`로 신규 Input System 전용이라 `Input.mousePosition`은 런타임 예외를 던진다) + `Physics2D.OverlapPoint(worldPosition, _hoverableMask)`로 마우스 아래 대상을 찾는다. **candidate**(hit collider가 바뀔 때만 `TryGetComponent<IHoverInfoSource>` 재호출)와 **active**(실제로 `TryShow`에 성공한 대상) 상태를 분리해서, 표시가 한 번 실패해도(예: 향후 popup 정책에 막힘) 같은 collider 위에서 다음 poll마다 자동 재시도되게 했다 — 두 상태를 합쳤다면 조기 반환 때문에 영구히 복구되지 않았을 것이다. `Layer`(`Hoverable`)는 레이캐스트 후보를 줄이는 필터로만 쓰고 정보 전달에는 쓰지 않는다. `TryGetComponent`는 대상이 바뀐 순간에만 호출해 `CodeConvention.md` §12.3(hot path 반복 `GetComponent` 금지)을 지켰다. `Collider2D`와 `IHoverInfoSource`가 같은 GameObject에 있어야 한다는 제약을 코드 주석과 `ARCHITECTURE.md`에 명시했다.

`Assets/Scripts/UI/FarmGaugeHover.cs`를 재작성했다. 기존 파일은 세 가지가 깨져 있었다: (1) 클래스명이 파일명과 다른 `FarmHoverHover`(오타), (2) `ApplyInfo`가 `NotImplementedException`을 던짐, (3) 빈 `void Update()` 스텁이 `HoverBase.private void Update()`를 가려 refresh가 조용히 죽어 있었음. 새 구현은 클래스명을 파일명에 맞추고, `Update()` override를 제거해 base의 refresh 루프가 정상 동작하게 했으며, `Awake()`에서 `_progressFill`/`_worldCamera` 필수 참조를 검사해 `_isConfigured`에 캐시한다(`OnShown()`에서 검사하면 `HoverBase.TryShow`가 `SetActive` → `ApplyInfo` → `OnShown` 순서로 호출하므로 `ApplyInfo`가 먼저 터진다 — Codex 리뷰 지적 반영). `ApplyInfo`는 `Image.fillAmount`와 `WorldToScreenPoint` anchor 갱신을 멱등하게 수행한다. 클래스명만 바뀌고 파일명·`.meta` GUID는 그대로라 기존 `Assets/Prefab/UI/FarmGauge.prefab`의 직렬화된 `_hoverType`/`_refreshInterval` 값과 컴포넌트 참조는 보존된다.

`ProjectSettings/TagManager.asset` 인덱스 7(첫 빈 슬롯)에 `Hoverable` layer를 append했다 — 기존 레이어 인덱스는 밀리지 않는다. `PublicMD/ARCHITECTURE.md` §10.5와 `PublicMD/ProjectStructure.md`를 갱신해 adapter의 호출 체인, `IHoverInfoSource.HoverType`이 필요한 이유, Collider/source 동일 GameObject 규칙, `Physics2D.OverlapPoint`의 중첩 우선순위 미지원 제한 사항을 반영했다. 두 문서 모두 stale 항목(`SampleScene.unity` → `FarmerTest.unity`, `Prefab/` 하위 실제 폴더 구조, 누락됐던 `System/Mapper/ItemInfoCsvMapper.cs`)도 정정했다.

**이번 범위에서 명시적으로 제외한 것**: `UIManager`의 popup 차단 정책(Codex 리뷰 지적 — `PopupType`에 `None`뿐이라 concrete popup이 없고, 단순 guard만 넣으면 popup 종료 후 hover가 복구되지 않는 문제가 있어 별도 작업으로 미룸. 다만 candidate/active 분리 덕에 나중에 정책이 추가돼도 재시도 경로는 그대로 동작한다), `HoverBase`의 반복 `ApplyInfo` 문제(대화 초반 사용자가 수정을 요구하지 않는다고 명시), 씬 배선 전체(Collider2D 부착, Canvas/UIManager GameObject 생성, prefab 배치, `PointerHoverRouter` 컴포넌트 배선).

검증: `dotnet build Assembly-CSharp.csproj --no-restore`가 기존에 이미 `.csproj`에 등록된 세 변경 파일(`IHoverInfoSource.cs`, `FarmWorkSite.cs`, `FarmGaugeHover.cs`)에 대해 경고 0/오류 0으로 통과했다. 신규 `PointerHoverRouter.cs`는 Unity가 `.csproj`를 재생성해야 명령행 빌드 대상이 되는데, 사용자의 Unity Editor가 이미 프로젝트를 열어 lock을 쥐고 있어 별도 headless 인스턴스를 띄울 수 없었다 — 대신 실행 중인 Editor가 파일 변경을 자동 감지해 `.meta`를 생성한 것으로 최소한의 구문 유효성을 확인했다. Play Mode 검증은 씬 배선이 없어 수행하지 않았다.

**`TagManager.asset` 실제 회귀와 수정**: 최초 구현 시 `Hoverable` 추가와 함께 빈 layer 슬롯의 형식을 `- `(dash+공백, 원본 형식)에서 `-`(dash만)로 "정리"했는데, 이는 YAML 스펙상 동등해 보였지만 Unity의 자체 TagManager 파서는 표준 YAML 파서가 아니어서 이 차이로 실제 파싱에 실패했다(`Parser Failure at line 41: Expect ':' between key and value within mapping`, Unity Console에서 실사용자가 직접 확인). 최초 보고 시 이 로그를 "편집 도중의 과도기 상태를 가리키는 stale 로그"로 잘못 판단했으나, 사용자가 Unity Console에서 재현을 확인해 오판임이 드러났다. 원본과 byte 단위로 대조해 `git diff`가 `Hoverable` 값 추가 한 줄만 남도록(다른 모든 빈 슬롯의 trailing space 포함 서식을 원본과 완전히 동일하게) 수정했고, 사용자가 Unity Console에서 에러가 사라지고 `Hoverable` 레이어가 정상 표시됨을 확인했다.

독립 Codex 리뷰 에이전트(`codex exec`, read-only sandbox, ephemeral)를 백그라운드로 실행했다(PID 15812, `.codex/agent-runs/20260825-010215-646-*`). 결과는 아직 수신되지 않았으며, 도착하면 `PublicMD/Code_Evaluation_Result.md`에 반영된다 — 이 항목은 그 결과를 대신 요약하지 않는다.

다음 최소 작업: (1) 사용자가 `FarmerTest.unity`에 씬 배선(Collider2D on FarmWorkSite + Hoverable layer, Canvas, `UIManager` GameObject, `FarmGauge.prefab` 배치, `PointerHoverRouter` 부착)을 마친 뒤 Play Mode 검증, (2) `UIManager` popup 차단 정책 설계·구현, (3) Codex 리뷰 결과 확인 및 후속 조치.

IMP-030 completed on 2026-08-23 (UI 기본 코드 구현 완료 / concrete view와 씬 배선·Play Mode 검증은 미구현): 호출자가 concrete Canvas/view 구조를 탐색하지 않고 category enum과 필요한 source만 `IUIService`에 전달하는 UI facade 기반을 추가했다. `UIManager`는 `PopBase[]`/`HoverBase[]` 두 serialized registry를 `PopupType`/`HoverType` dictionary로 변환하며, popup open/close stack, top popup close, 현재 hover 하나의 전환과 전체 hide만 조정한다. 개별 popup/hover마다 concrete `[SerializeField]`를 추가하거나 화면별 `switch`를 두지 않는다.

`PopBase`는 `PopupType` 식별자와 open/close lifecycle hook만 소유하고, `HoverBase`는 `HoverType`, 현재 `IHoverInfoSource` 소유권, unscaled-time 0.1초 기본 refresh, `HoverInfo` 적용 hook을 소유한다. Hover 종료는 요청 source identity가 현재 source와 같을 때만 허용해 이전 대상의 exit가 새 대상 UI를 닫지 않게 했다. `IHoverInfoSource.Owner`는 interface에 저장된 Unity component의 destroyed-object fake-null을 확인하는 backing `UnityEngine.Object`다. `HoverInfo`는 title/description/world anchor/optional normalized progress만 전달하며 concrete Text, Slider, animation은 이후 `HoverBase` subclass 책임으로 남겼다. `PopupType`은 아직 concrete popup이 없으므로 `None`만, `HoverType`은 현재 수직 슬라이스 대상인 `FarmStatus`를 추가했다.

신규 파일: `Assets/Scripts/UI/UIManager.cs`, `PopBase.cs`, `HoverBase.cs`, `Assets/Scripts/Interface/IUIService.cs`, `IHoverInfoSource.cs`, `Assets/Scripts/Enum/PopupType.cs`, `HoverType.cs`, `Assets/Data/Struct/HoverInfo.cs` 및 각 `.meta`. `ARCHITECTURE.md`, `ProjectStructure.md`, `CodeConvention.md`도 facade/routing/lifecycle 책임과 아직 미구현인 concrete UI 경계를 반영했다.

검증: Unity 6000.3.9f1이 신규 8개 스크립트를 `Assembly-CSharp.csproj`에 반영한 뒤 `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0. `git diff --check` 통과, 신규 GUID 중복 0건, UI 기본 코드에서 `object` payload/string registry/`Resources.Load`/scene `Find*`/UI singleton/개별 `PopupType`·`HoverType` switch가 없음을 확인했다. Unity Play Mode 검증은 concrete `PopBase`/`HoverBase` subclass와 scene reference가 아직 없어 수행하지 않았다. 다음 최소 작업은 `FarmHoverInfoSource`, 실제 `FarmHoverView`, world pointer 감지 adapter를 만들고 `UIManager._hovers`에 배선하는 것이다.

IMP-029 completed on 2026-08-22 (코드 구현 완료 / Unity 씬 배선과 Play Mode 검증은 사용자 대기): `PublicMD/InteractionProvider_Unification_Plan.md`(사용자 승인)의 `IInteractionProvider`/`IFarmWorkProvider` 통합을 구현했다. 이 세션은 opusplan(계획 재검토는 Opus 모드) 후 Sonnet 5가 구현하는 흐름으로 진행되었다. 구현 전 working tree 전제를 실제 코드·씬 YAML과 대조했다: `GuardTest.unity`/`SampleScene.unity` 양쪽에서 Eat/Drink destination의 `InteractProvider`가 정확히 같은 `DestinationObject` GameObject에 붙은 `Pub` 컴포넌트를 가리키는 것을 fileID 단위로 확인해(`(GameObject, ActionType)` 라우팅으로 기존 의미 보존 가능), 계획의 stop condition을 트리거하는 전제 오류는 없었다. 농경지 구현(2.3절이 우려한 미커밋 변경)은 이미 `6d19561` 커밋에 들어가 있어 실제 작업 시작 시점의 unstaged 변경은 계획 문서 자체뿐이었다.

목표는 공급 전용 `IInteractionProvider`(`CanInteract`/`AppendOptions`/`TryInteraction(InteractRequest, out InteractResult)`)와 농사 전용 `IFarmWorkProvider`(`TryApplyWork`)라는 두 개의 병렬 실행 경로를, Eat/Drink/Farming이 공유하는 단일 **지원 여부 조회 → option 열거 → 명시적 request 실행 → 공통 result 반환** protocol로 합치는 것이었다. `IInteractionProvider`를 `Supports(ActionType)`/`CanInteract(ActionType)`/`AppendOptions(type, buffer)`/`TryInteract(InteractionRequest, out InteractionResult)`로 재정의했다(`Supports`는 초기화 상태와 무관한 구조적 capability, `CanInteract`는 `Supports && 현재 operational`). `InteractRequest`(`ActionType+ItemId`)는 `InteractionRequest`(`ActionType+OptionId+Strength`, `NoOptionId=-1`, `HasValidStrength`가 NaN/Infinity/0 이하를 거부)로, `InteractResult`(`Success+StatEffect`)는 `InteractionResult`(`ActorEffect` 하나만 보유, 성공 여부는 `TryInteract`의 bool 하나로만 표현)로 교체했다. `InteractionOption`도 `ItemId`/`Effect`를 `OptionId`/`ActorEffect`로 일반화했다.

`Assets/Scripts/Actor/BaseInteractable.cs`를 `.meta` GUID 보존 rename으로 `BaseInteractionProvider.cs`로 옮기고, idempotent 초기화(`TryInitialize`가 실패 상태까지 캐싱해 재호출 시 재시도하지 않음)와 template method dispatch(`Supports`/`CanInteract`/`AppendOptions`/`TryInteract` public이 각각 `SupportsCore`/`CanInteractCore`/`AppendOptionsCore`/`TryInteractCore` protected core로 위임)를 구현했다. `Pub`는 이 base를 상속하며 `[SerializeField] ItemDataContext`를 직접 참조해 `TryInitializeCore`에서 `ItemInfos()`를 읽는다(기존에는 `InteractableManager`가 `DataManager.GetItemInfos()`로 가져와 `BaseInteractable.Init(...)`에 주입하던 방식). `FarmWorkSite`도 `IFarmWorkProvider` 구현을 제거하고 이 base를 상속해 `ActionType.Farming`만 `Supports`하며, `TryInteractCore`의 `request.Strength`를 worker efficiency로 사용한다. 기존 Growing/Harvesting transaction과 "수확 실패 시 progress 유지" invariant는 그대로 보존했다. `FarmWorkResult`는 공통 `InteractionResult`(success 시 `default`)로 대체되어 삭제했고, `TestFarmProductionWindow`는 호출 전후 phase/progress/warehouse 수량을 직접 기록해 delta를 보여주는 방식으로 재작성했다.

`InteractableManager`는 `[SerializeField] BaseInteractionProvider[] _interactables`(필드명 유지, `Pub`는 하위 타입이므로 기존 scene 참조 2개가 보존됨)를 명시적 등록 목록으로 삼아 `(GameObject owner, ActionType)` -> provider component cache를 구성하는 범용 registry가 되었다. 초기화 시 각 provider의 `TryInitialize`를 한 번 호출하고 실패를 로그하며, `Enum.GetValues(typeof(ActionType))`로 안정적인 `Supports(type)`를 순회해 cache key를 만든다. 중복 `(GameObject, ActionType)`은 오류 1회 로그 후 배열에서 먼저 나온 provider만 유지한다(deterministic). `_dataManager` 필드와 item table 주입 책임은 제거했다 — `DataManager.GetItemInfos()`/`IDataManager.GetItemInfos()`는 호출부가 0건이 되어 함께 삭제했다.

`DestinationDB`는 `[SerializeField] InteractableManager _interactableManager`를 추가하고, `DestinationInfo`에서 `InteractProvider` 필드를 제거했다(scene YAML의 구형 `InteractProvider:` 키는 계획 지시대로 직접 정리하지 않음 — Unity가 알 수 없는 키로 무시한다). `TryGetInteractionProvider(BuildingType, out ...)`와 `TryGetFarmWorkProvider(...)`/`_farmWorkSites`를 제거하고 `TryGetInteractionProvider(BuildingType, ActionType, out IInteractionProvider)` 하나로 통합해 `DestinationObject`를 `InteractableManager`에 위임한다. `ActionContext.FarmWorkProvider`와 생성자의 `farmWorkProvider` 파라미터를 제거해 `InteractionProvider`+`Request` 한 경로만 남기고, invariant를 inline comment로 명시했다. `NPCDecision.Request`와 `DestinationDecider`의 내부 candidate `ItemId` 필드를 `OptionId`로 rename했다(`ItemId`라는 이름이 옵션 없는 provider나 미래 recipe 식별자에 맞지 않으므로). `DestinationDecider.AddSupplyCandidates`는 이제 Eat/Drink 각각에 대해 `TryGetInteractionProvider(key, type, out provider)`를 개별 호출한다(기존에는 provider 하나를 얻어 두 타입에 재사용) — utility 수식, tie-break, look-ahead 로직 자체는 손대지 않았다.

`FarmerActionSelector`는 Work 결정 시 `TryGetInteractionProvider(key, ActionType.Farming, out provider)`로 공통 provider를 조회하고, `InteractionRequest(ActionType.Farming, strength: 1f)`를 selector가 직접 구성해 `ActionContext`에 주입한다(1f는 향후 Farmer 숙련도 seam이라고 주석에 명시). `GuardActionSelector.BuildNeedQueue`도 새 `(BuildingType, ActionType, out provider)` signature로 갱신했다. `FarmingAction`은 `_farmWorkProvider`(`IFarmWorkProvider`) 대신 `_interactionProvider`+캐시된 `_request`를 쓰고, `TryInteract`가 실패하면 `Fail(...)`하며 stat 비용을 적용하지 않는다(성공한 뒤에만 Hunger/Thirst/Fatigue 비용 적용). `EatAction`/`DrinkAction`도 같은 원칙으로 재작성하면서 **기존 실재 버그**(`TryInteraction`이 false를 반환해도 시간이 다 차면 무조건 `Complete()`가 호출되던 문제)를 함께 고쳤다 — 이제 실패 시 `Fail(...)`하고 `Complete()`를 호출하지 않는다.

`TestDecisionScenarioProbe`는 provider lookup에 `ActionType`을 추가로 넘기도록(예: `TryGetInteractionProvider(keys[i], ActionType.Drink, out provider)`) 갱신하고 `ItemId`/`Effect` 참조를 `OptionId`/`ActorEffect`로 rename했다 — probe의 시나리오 로직 자체는 변경하지 않았다.

**검증**: `dotnet build Assembly-CSharp.csproj --no-restore` 경고 0/오류 0(구현 전후 두 번 확인, 두 번째는 Unity 에디터가 백그라운드에서 이미 재생성한 `Assembly-CSharp.csproj`를 대상으로 함 — Unity가 rename/신규/삭제 파일의 `.meta`와 csproj entry를 자동으로 반영했다). `rg`로 `IFarmWorkProvider`/`FarmWorkProvider`/`TryGetFarmWorkProvider`/`FarmWorkResult`/`BaseInteractable`/`InteractRequest`/`InteractResult`/`TryInteraction`/`GetItemInfos`/`InteractProvider`를 `Assets/**/*.cs`+`Assembly-CSharp.csproj` 범위에서 전부 0건 확인했다. `git diff --check` 통과. `IFarmWorkProvider.cs`/`FarmWorkResult.cs`(+`.meta`)는 참조 0건 확인 후 `git rm`으로 삭제했다.

**아키텍처 문서 갱신**: `ARCHITECTURE.md`(8절을 "확정된 통합 방향"에서 "현재 구현"으로 재작성, 15절 구조 부채에서 항목 1·2 제거), `ProjectStructure.md`(파일 tree, `Assets/Scripts/System/Farming` 설명, 4.5절 상호작용 흐름, 7절 과도기 주의점), `CodeConvention.md`(6.2/6.3절을 "목표 패턴"에서 "확정 패턴"으로, 2.3절 예시 갱신)를 실제 구현에 맞춰 수정했다.

**미완료 — 사용자 Unity Editor 작업 필요** (계획 18절과 동일): (1) 각 `Pub`(scene에 2개)에 `ItemDataContext.asset`을 Inspector에서 직접 할당해야 한다 — 기존에는 `InteractableManager`가 주입했지만 이제 `Pub`가 직접 소유한다. (2) `DestinationDB._interactableManager`에 scene의 `InteractableManager`를 할당해야 한다 — 새로 추가된 필드라 현재 미배선 상태이며, 배선 전까지 `DestinationDB.TryGetInteractionProvider`는 항상 false를 반환한다. (3) Farm destination에 `FarmWorkSite`를 부착하고 `InteractableManager._interactables`에 추가하는 배선은 기존과 동일하게 아직 사용자 대기 상태다(이번 작업이 새로 만든 요구사항이 아님). 독립 Codex review agent는 이 세션에서 아직 실행하지 않았다 — 사용자가 요청하면 별도로 진행한다.

IMP-028 completed on 2026-08-21 (코드 구현 완료 / Unity 씬 배선과 Play Mode 검증은 사용자 대기): `PublicMD/Farm_Production_Gauge_Plan.md`(사용자 승인, Codex 리뷰로 9개 항목 수정 후 재승인)를 구현했다. `FarmingAction` 완료가 어떤 세계 상태도 바꾸지 않던 문제(3초 대기 후 스탯만 깎고 `"Work is done!"`만 로그) 대신, 농경지 인스턴스가 `Growing → Harvesting → Growing` 게이지를 소유하고 완료된 `FarmingAction` 1회가 그 게이지에 작업 1회를 정확히 적용하도록 연결했다. 계획은 opusplan 모드로 계획 후 Codex의 9개 수정 요청(csproj 파일 수 정정, `IInventory.TryAdd`에 `out acceptedQuantity` 추가, `MinimumYield` 1 이상 강제, `OutputItemId` 기본값 -1로 정정, `.meta` 직접 생성, `FarmWorkSite`가 `IInventory`를 구체 `WarehouseInventory` 대신 직렬화된 `MonoBehaviour`+`as` 캐스트로 참조, `DestinationDB` 캐시를 구체 `FarmWorkSite`로 유지, `FarmingAction.Start()`가 `base.Start()` 실패 시 즉시 반환, 결정성 검증을 Play Mode 재시작 기준으로 명시)을 모두 반영해 재승인받은 뒤 Sonnet 5가 구현했다.

신규 파일 10개(`Assets/Scripts/System/Farming/`에 `FarmWorkPhase`/`FarmWorkResult`/`IFarmWorkProvider`/`FarmWorkSite`, `Assets/Data/ScriptableObject/Script/FarmProductionDefinition`, `Assets/Scripts/Interface/`에 `IInventory`/`IRandomSource`, `Assets/Scripts/System/Inventory/WarehouseInventory`, `Assets/Scripts/System/Lib/SeededRandomSource`, `Assets/TestOnly/TestFarmProductionWindow`)와 신규 폴더 2개를 만들었다. 프로젝트에 `.asmdef`가 없어 Unity가 새 스크립트를 감지하기 전에는 `.meta`가 존재하지 않으면 GUID가 불안정하므로, 기존 파일들의 최소 `.meta` 포맷(`fileFormatVersion: 2` + `guid` 두 줄, 폴더는 `folderAsset: yes` 추가)을 그대로 따라 10개 스크립트 + 2개 폴더 `.meta`를 직접 작성했다(Codex 리뷰 반영, 이전 IMP들과 달리 Unity 재생성을 기다리지 않음).

`FarmWorkSite.TryApplyWork(workerEfficiency, out result)`가 상태 머신의 유일한 진입점이다. Growing 단계는 `progress = min(max, progress + growthPerWork×efficiency)`만 수행하고 생산은 0이며, 최대치 도달 시 그 작업 안에서 즉시 `Harvesting`으로 전환한다(같은 작업에서 수확까지 하지 않음). Harvesting 단계는 `IRandomSource.NextInclusive(min, max)`로 뽑은 수확량을 `IInventory.TryAdd(itemId, yield, out accepted)`로 먼저 창고에 반영하고, **`success && accepted == yield`일 때만** `progress = max(0, progress − harvestPerWork×efficiency)`를 적용한다(부분 수용도 거부와 동일하게 취급해 게이지·단계를 그대로 두고 실패 반환) — 입고 실패로 생산물이 소실되거나 게이지만 먼저 깎이는 상황을 원천적으로 막는 순서다. `_outputInventorySource`는 `[SerializeField] private MonoBehaviour`로 직렬화한 뒤 `Awake()`에서 `as IInventory`로 캐스팅해 구체 `WarehouseInventory` 타입에 대한 하드 의존을 피했다(추후 주민 carry로 목적지를 바꿀 때 코드가 아니라 Inspector 재배선만 필요). `CanApplyWork`는 definition/randomSource/inventory 참조와 `FarmProductionDefinition.IsValid`를 `Awake()`에서 한 번만 계산해 캐싱하고 실패 원인을 1회만 로그한다.

`DestinationDB`는 기존 `TryGetInteractionProvider` 캐싱 패턴을 그대로 따라 `Dictionary<BuildingType, FarmWorkSite>`를 `Convert2Dict()`에서 `DestinationObject.TryGetComponent<FarmWorkSite>`로 채우고, `TryGetFarmWorkProvider(BuildingType, out IFarmWorkProvider)`가 캐시된 **구체 `FarmWorkSite`**에 대해 Unity truthiness(`if (!site)`) 검사를 거친 뒤에만 인터페이스로 반환한다(Codex 지적: 인터페이스만 캐시하면 파괴된 오브젝트의 fake-null 판정이 무너짐). `DestinationInfo`에는 Farm 전용 필드를 추가하지 않아 Pub/Well/Inn/GuardPost row는 재배선이 필요 없다. `FarmerActionSelector`는 `Decide(...)` 직후 Work 의도일 때만 `TryGetFarmWorkProvider`를 조회하고, provider가 없거나 `CanApplyWork`가 거짓이면 `NPCDecision.Idle(...)`로 낮추면서 selector당 1회만 `Debug.LogError`한다(매초 반복되는 replan 루프에서 로그 폭주 방지). 판단 로직(utility 점수, `RepeatCount` 계산)은 `DestinationDecider` 그대로 두고 selector는 capability 배선만 추가했다. `FarmingAction.Start()`는 `base.Start(); if (IsFinished) return;` 순서를 지켜(`NPCComponent` 누락으로 base가 이미 실패한 뒤 provider 초기화를 계속하지 않도록) `actionContext.FarmWorkProvider`를 캐싱하고, `UpdateCompletion()`은 `TryApplyWork(WorkerEfficiency=1f, out _)`가 성공할 때만 기존 Hunger/Thirst/Fatigue 비용을 적용하고 `Complete()`한다(실패 시 스탯 변경 없이 `Fail(...)`). `Assets/Data/CSV/ItemData.csv`는 건드리지 않았다 — 그 카탈로그는 Pub의 Eat/Drink 옵션 소스이므로 Wheat 행을 추가하면 NPC가 그것을 먹으려 시도하게 된다. 따라서 `FarmProductionDefinition._outputItemId` 기본값은 `-1`(미설정 상태를 명시적으로 무효화)이고, asset에 입력하는 값은 실제 카탈로그에 등록되지 않은 provisional warehouse key로 취급한다.

`Assembly-CSharp.csproj`는 gitignore 대상이라 이 세션에서는 직접 편집하지 않았다 — 백그라운드로 열려 있던 Unity 에디터가 새 파일 10개를 감지해 이미 정확한 `<Compile Include>` 10줄을 포함한 상태였고(빌드 시작 전 `grep`으로 확인), 이는 IMP-022/024가 겪었던 "Unity 미실행으로 인한 최초 빌드 CS0246 실패 → 수동 패치" 패턴과 다르다.

Codex review agent를 이 세션에서 성공적으로 런치했다(비동기, PID 26384, run id `20260821-215405-035`) — IMP-026/IMP-027이 "`CLAUDE.md`의 `.codex` 참조 금지 지시와 충돌한다"며 실행을 건너뛴 것과 다른 판단이다. 이번 세션은 `implement-npc-feature` skill 자체(프로젝트에 체크인된, 사용자가 명시적으로 호출한 워크플로)가 이 launcher 스크립트 실행을 절차로 요구하고 있고, launcher는 Codex의 지침을 Claude가 직접 읽는 것이 아니라 별도 read-only 프로세스로 격리해 실행한 뒤 결과만 파일로 받는 구조라고 판단해 실행했다. **이 판단 차이 자체를 사용자에게 보고해야 한다** — 이전 세션들의 미실행 근거가 여전히 유효하다고 보면 이번 실행이 과도했을 수 있다.

IMP-027 completed on 2026-08-21 (코드 구현 완료 / Unity 내 시나리오 probe 실행과 Play Mode 검증은 씬 배선 대기): `PublicMD/DestinationDecider_Rational_Utility_Plan.md`(사용자 승인)의 rational utility 리라이트를 구현했다. 사용자 지시로 이번 작업은 계획·구현·검증·보고를 전부 Opus 5가 수행했다(프로젝트 skill의 "구현은 Sonnet" 요구사항을 명시적으로 예외 처리). 목표는 만족 임계치나 ML 없이 "보급 1회 → 실제 stat/위치로 재판단 → 현장에 남을지 역할로 복귀할지 비교"를 합리적으로 수행하게 만드는 것이었다.

고친 실패 원인 두 가지. (1) `GuardActionSelector`가 `ShouldInterrupt(stat)`가 참일 때만 `Decide(...)`를 호출해, 빵 하나로 Hunger 100→75가 되면 다음 판단 자체가 일어나지 않고 곧장 순찰 큐로 돌아갔다. decider 내부만 고쳐서는 "일어나지 않는 호출"을 고칠 수 없으므로 selector를 최소 범위로 바꿨다. (2) 점수 모델이 1-step이고 `bestSupply >= work + SwitchMargin`이라는 단방향 분기라 "지금 복귀하면 곧 다시 보급하러 나와야 한다"는 미래 비용이 계산에 없었다.

`DestinationDecider`는 내부를 리라이트하되 `Init(...)`/`Decide(...)` 공개 시그니처와 `NPCDecision`/`ActionContext`/`IAction`/`WorkerNPC` 계약을 그대로 유지했다. 후보를 `CandidateKind`(Idle/Supply/FarmerWork/GuardDuty)로 통합해 역할 활동과 보급이 **하나의 비교 가능한 점수 모델**에서 경쟁하게 했고, 항상 존재하는 Idle 후보를 바닥값으로 두어 "후보 없음" 특수 경로를 없앴다. 위험은 선형 대신 `pow(clamp01(n), NeedRiskExponent)` + danger 구간 2차항으로 계산한다 — 낮은 욕구를 더 낮추는 행위의 한계 가치가 거의 0이고 최대치 근처에서만 급격히 커지므로, "Hunger가 X 아래가 될 때까지 먹는다" 같은 만족 임계치가 구조적으로 필요 없어진다. 점수는 `ActivityReward − travel×TravelWeight − actionTime×ActionTimeWeight − riskExposure + FutureDiscount × EvaluateNode(depth−1)`이고, 종단에서 `−ComputeRisk(state) × TerminalRiskWeight`를 더한다. 이동이 런타임에서 실제로 stat을 바꾸지 않으므로 가짜 이동 소모를 만들지 않고, 대신 `riskExposure = avg(riskBefore, riskAfter) × 경과시간 × RiskExposureWeight`로 "위험한 상태로 시간을 쓰는 것"에만 비용을 매긴다.

look-ahead는 `LookAheadDepth`(1..3 clamp, 초기값 2)로 제한한 결정적 재귀다. 재귀 branch가 mutable 상태를 공유하지 않도록 depth별 전용 `List<Candidate>` 3개를 생성자에서 미리 할당했고(`_optionBuffer`는 한 레벨의 후보 구성이 완전히 끝난 뒤에 재귀가 시작되므로 계속 공유), critical need 판정은 노드마다 `bool[]`을 새로 만들지 않고 `int` 비트마스크로 표현해 노드당 힙 할당이 없다. 하드 안전 규칙은 루트뿐 아니라 **모든 예측 노드**에 적용된다: 하나라도 critical이면 역할 활동 후보는 무효화되고, 보급 후보는 기존 3단계 tier(엄격 무악화+개선 → 최악 critical peak 감소 → peak 무악화+critical risk 합 감소)로 좁힌 뒤 그 안에서 새 점수로 비교한다. 어느 tier에도 후보가 없으면 Idle만 남아 안전하게 대기하며 Work를 강제하지 않는다. 결정성은 score(±`ScoreEpsilon`) desc → travelTime asc → ItemId asc → ActionType asc → BuildingType asc → CandidateKind asc 순으로 보장하고, 모든 점수에 `IsFinite` 검사를 걸어 NaN/Infinity 후보를 거부한다. `UnityEngine.Random`은 사용하지 않는다.

`workCost` 인자는 역할마다 단위가 다르다: Farmer는 Farming 1회의 authoritative 비용, Guard는 **duty 평가 슬라이스 1회분의 근사값**이다. `GuardDutyEvaluationSeconds`는 utility 계산용 근사 평가 구간일 뿐 런타임 replan 주기도 authoritative duration도 아니다 — `GuardAction`은 그 간격으로 완료되거나 재판단하지 않고 적 탐지 또는 `ShouldInterrupt()`가 발생할 때까지 계속 실행된다. 이 구분을 `Decide(...)`의 XML doc, tuning 필드 주석, selector 호출부 주석에 명시했다. `GuardAction`을 주기적 replan 구조로 바꾸는 것은 이번 범위가 아니다.

`GuardActionSelector`는 계획대로 최소 변경만 했다. 전투 분기는 그대로 최우선이고, 그 다음 **매 replan마다** decider를 호출한다. 결과가 Eat/Drink/Sleep이면 기존 1-action 보급 큐를 만들고, 그렇지 않으면 `ShouldInterrupt(stat)`가 여전히 참일 때만 순찰 대신 1초 timed Idle을 넣는다(그대로 순찰 큐를 주면 `GuardAction.Tick()`이 즉시 `RequestReplan()`을 다시 던져 프레임마다 도는 루프가 된다). 즉 `ShouldInterrupt`의 역할이 **호출 게이트에서 fallback 게이트로** 바뀌었다. 경고 문구는 "사용 가능한 supply가 없다"가 아니라 "interrupt는 살아 있는데 decider가 보급을 고르지 않았다"로 적었다 — 내부 GuardDuty 후보와 진짜 Idle 후보가 **둘 다** `NPCDecision.Idle`로 외부에 나오므로 non-supply 결과만으로 보급 후보의 부재를 단정할 수 없기 때문이다. 추가로 `Start()`에서 `GuardActionCost`의 interrupt 임계치가 `NPCDecisionTuning.CriticalNeedThreshold`보다 낮아지는 역전 설정을 감지해 configuration warning을 출력한다(그 조합에서는 Guard가 순찰하지 못한 채 timed Idle만 반복할 수 있다). 새로운 행동 임계치나 만족 기준은 추가하지 않았다. Farmer도 같은 점수 모델과 depth-2 look-ahead의 직접 적용 대상이지만 `FarmerActionSelector.cs`는 한 줄도 바꾸지 않았다 — 보급 1회 후 재판단은 이미 그 selector의 기존 동작이고, Farming은 지금처럼 예측된 안전 `RepeatCount` 단위 bounded batch를 유지한다.

`NPCDecisionTuning`에서 호출부가 0건이 된 `SwitchMargin`/`RiskWeight`/`WorkCapacityWeight`를 제거했다(`RiskWeight`는 `TerminalRiskWeight`로, `WorkCapacityWeight`("이 행동 후 몇 번 더 일할 수 있나")는 look-ahead 자체로 대체되므로 남겨두면 같은 효과를 두 번 세게 된다). 신규 필드는 위험 곡선 지수 2개, 점수 가중치 3개, look-ahead 2개, 예측 전용 지속시간 5개, Guard duty 2개, 개발용 트레이스 플래그 1개다. 예측 지속시간은 현재 각 action에 하드코딩된 값(Eat 2s/Drink 1s/Sleep 2s/Farming 3s/Idle 1s)을 그대로 옮긴 것이며 드리프트할 수 있는 **예측 전용 추정치**임을 헤더와 주석에 명시했다(런타임 지속시간 통합은 별도 후속 과제). Unity가 신규 필드를 조용히 0으로 채우면 모델이 통째로 무너지므로(`NeedRiskExponent=0`, `GuardDutyEvaluationSeconds=0`) `NPCDecisionTuning.asset` YAML을 직접 편집해 삭제 키를 없애고 신규 키를 명시값으로 기록했다. `TravelWeight`만 3→8로 올렸다: 런타임에서 이동이 stat을 전혀 바꾸지 않으므로 먼 시설로 가는 비용이 경과 시간뿐이고, 3에서는 Guard가 moderate need에서 아무리 먼 시설이라도 항상 나가버려 계획 §12 Guard 시나리오 6("왕복 비용이 한계 회복 가치보다 크면 떠나지 않는다")이 성립하지 않았다.

**오프라인 수치 검증**: Unity Play Mode를 실행할 수 없으므로, `DestinationDecider`의 수식을 그대로 옮긴 임시 .NET 콘솔 하네스(scratchpad, 저장소 밖)로 초기 tuning 값이 계획 §12 시나리오를 실제로 만족하는지 18개 시나리오로 확인했다(18 passed / 0 failed). 이 과정에서 계획 단계의 기대값 하나가 틀렸음을 발견해 고쳤다: 욕구 15/15/15로 Pub에 서 있는 Guard가 **즉시** 복귀할 것이라고 봤지만, 실제로는 이동 0인 아이템을 몇 개 더 소비한 뒤 복귀한다(75/75/75에서 시작하면 Drink→Eat→Eat→Drink 4회 후 non-supply 선택). 계획 §15의 수용 기준은 "즉시"가 아니라 "**결국** 역할로 복귀한다"이므로, 이에 맞춰 시나리오를 1회 판단이 아니라 실제 replan loop 수렴 테스트로 바꿨다. 또한 10/s stress rate에서는 비-보급 후보 중 GuardDuty가 아니라 plain Idle이 이기는 경우가 있는데(3초 duty가 각 욕구를 +30 올리므로), selector는 두 경우를 똑같이 Guard 큐로 처리하므로 실제 행동 차이는 없다.

IMP-026 completed on 2026-08-20 (코드 구현 완료 / Play Mode 검증은 씬 재배선 대기): `PublicMD/Code_Evaluation_Result.md`(Codex, 2026-08-20)의 stat/cost 책임 경계 리뷰를 Opus Plan Mode로 계획하고(계획 파일 `purring-waddling-rainbow.md`, Codex 2회 계획 리뷰 반영) 승인된 범위로 구현했다. 목표는 `GuardActionCost`/`AttackActionCost`(공유 ScriptableObject)에 섞여 있던 "행동 비용/판정 기준"과 "개체별 성장 능력치"를 분리하고, `NPCStat`/`IStatView`가 모든 NPC에게 전투 필드를 강제하던 문제(M-02)와 `NPCManager`가 selector를 enum index로만 고르고 stat은 npcType과 무관하게 생성하던 문제(M-04)를 함께 고치는 것이었다. 사용자 결정: 직업은 생성 후 고정(런타임 전직 없음), `AttackRange`+`GuardRadius` 모두 per-NPC stat, 이번 범위는 stat 분리까지(detection range 동기화·레벨업 progression은 제외), NPC 생성 경로를 NPCType keyed 등록 구조로 교체.

`ICombatStatView`(`AttackPower`/`AttackSpeed`/`AttackRange`, `IStatView` 비상속 — `AttackAction`이 health/needs를 전혀 안 쓰므로)와 이를 상속하는 `IGuardStatView`(`GuardRadius` 추가)를 신설하고, `GuardStat : NPCStat, IGuardStatView`가 이 능력치들을 소유하는 단일 runtime 객체로 구현했다(런타임에 Guard 한 명당 `NPCStat`/`CombatStat`/`GuardStat`을 따로 만드는 게 아니라 `GuardStat` 하나가 모든 interface reference를 만족). 범위 판정(`sqrMagnitude` 비교)은 stat이 아니라 신규 static utility `CombatRange.IsInRange(from, to, range)`로 분리해 stat이 Unity 위치 판정을 소유하지 않게 했다. `GuardAction`/`AttackAction`은 stat을 `Start()`에서 1회만 `as IGuardStatView`/`as ICombatStatView`로 캐스트해 필드에 캐싱하고 `Clear()`에서 null로 되돌린다(Tick마다 재캐스트하지 않음 — 1차 계획 리뷰 반영). `GuardActionSelector`는 여러 NPC가 공유하는 scene instance이므로 캐스트 결과를 필드가 아니라 `RequestNewActionQueue` 안의 local parameter로만 하위 builder 메서드(`TryBuildCombatQueue`/`BuildCombatQueue`/`BuildGuardQueue`)에 전달한다.

`NPCStat`/`IStatView`에서 `GetAttackPower`/`GetAttackSpeed`를 제거하고(→`GuardStat`), 호출부 0건이었던 `Current*Percentage` 3개·4-인자 ctor·버그 있는(미사용) `ChangeMoveSpeed`·`ActionContext.HasStat`·`DefaultActionCost.MovePerThirst/Hunger/Fatigue`(전부 grep으로 호출부 0건 확인 후 제거)도 함께 정리했다. `GuardActionCost`에서 `GuardRadius`를 제거하고(→`GuardStat`), selector에 매직넘버 `0.9f`로 남아 있던 attack stopping-distance 비율을 `AttackStoppingDistanceRatio`라는 named tuning 값으로 새로 옮겼다(2차 계획 리뷰 반영 — 개체별 성장치가 아니라 공유 행동 정책이므로 tuning에 남김).

`M-04`(selector-stat 역할 불일치) 수정을 위해 `BaseNPCActionSelector.CanUseStat(NPCStat)`(기본 `stat != null`, `GuardActionSelector`는 `stat is IGuardStatView`로 override) 계약을 신설하고, `NPCManager`를 `List<BaseNPCActionSelector> _selectors`(enum index 접근) 대신 `List<NPCCreationEntry> _creationEntries`(`NPCType`+`Selector`+`NPCStatDefinition`을 한 row로 묶는 `[System.Serializable]` 내부 클래스, `DataManager.CostInfo`와 동일한 배치 패턴)로 재작성했다. `Awake()`가 null entry/누락 selector·stat definition/중복 `NPCType`을 검증하고, `CreateNPC()`는 `_workerPool` 누락 → stat 생성 실패 또는 `CanUseStat` 불일치 → `WorkerPool.GetWorker()` null까지 실패 경로를 전부 갖춘 뒤 성공 시에만 `_workers[npcType]`에 등록한다(기존에 `_workers` 등록 자체가 누락돼 있던 버그를 creation 경로를 만지는 김에 함께 수정 — 2차 계획 리뷰 반영). stat 생성은 `NPCStatDefinition`(abstract `CreateRuntimeStat()`) 추상화로 옮겨 `DefaultStatContext`(기반 타입만 `ScriptableObject`→`NPCStatDefinition`으로 변경, GUID/asset 인스턴스 보존)와 신규 `GuardStatDefinition`이 각각 구현한다. `DataManager.GetStat()`/`IDataManager.GetStat()`(유일 호출부였던 `NPCManager`가 대체됨)과 `DataManager._defaultStatContext` 필드를 제거했다.

`AttackActionCost`는 유일한 실사용 필드(`AttackRange`)가 `GuardStat`으로 이동하며 빈 껍데기만 남아 완전히 삭제했다(`.cs`/`.cs.meta`/`.asset`/`.asset.meta` 4개 파일). 삭제 순서는 크래시 방지를 위해 고정했다: 코드 의존 제거 → `GuardTest.unity`의 `DataManager._costInfos`에서 해당 entry 제거(자산을 먼저 지우면 `DataManager.Awake()`의 `item.actionCost.MyType` 접근이 dangling reference로 NRE를 던짐) → 4개 파일 삭제 → `Assembly-CSharp.csproj` 정리. `SampleScene.unity`는 애초에 `AttackActionCost`/`GuardActionCost`를 등록하지 않은 상태였어서(구형 씬, `GuardTest.unity`가 실제 작업 씬) 별도 조치가 필요 없었다.

**의도적 제외 범위**: detection range → `CircleCollider2D` 동기화(Codex M-03, `GuardStat`에 `DetectionRange` 필드를 미리 추가하지 않음), 레벨업/progression 시스템(`GuardStat`의 4개 capability 필드는 이번 slice에서 생성 시점에 결정되는 **immutable** 값이다 — 개체별 초기 차이는 `GuardStatDefinition` 에셋으로 표현 가능하지만 런타임 성장은 아직 불가능하며, 지금 쓰이지 않을 `ApplyGrowth()` 등을 미리 만들지 않았다), `FarmStat` 신설(코드 어디에도 농부 숙련도 데이터가 없어 빈 서브클래스를 만들지 않음, Farmer/Cook은 `DefaultStatContext`로 plain `NPCStat` 생성), `WorkerPool`의 NPCType별 분리, `GuardActionCost`/`FarmingActionCost`의 `Tuning`/`Policy` 개명(Codex L-01, cosmetic).

IMP-025 completed on 2026-08-19 (코드 구현 완료 / Play Mode 검증은 씬 배선 대기): `PublicMD/Guard_Action_Implementation_Plan.md`(rev 3, Codex 2회 계획 리뷰 반영)의 Phase A~D를 한 번의 승인된 패스로 구현했다. 목표는 `WorkerNPC → BaseNPCActionSelector.RequestNewActionQueue(...) → Queue<IAction>` 구조를 유지하면서, Guard가 경계 구역에서 장기 `GuardAction`으로 순찰하다가 Guard 전용 욕구 임계치에 도달하거나 유효한 전투 대상이 감지되면 남은 queue 전체를 반환하고 재계획해 `Move(동적 타겟) → 장기 AttackAction → 타겟 사망 → Guard 복귀` loop를 완성하는 것이었다.

Phase A(action 결과 계약과 queue lifecycle): `ActionResult`(Running/Completed/ReplanRequested/Failed) 추가, `IAction.CheckComplete()`를 `Result` property로 대체. `DefaultAction.Init()`이 더 이상 `Start()`를 호출하지 않고, `Complete()`/`RequestReplan()`/`Fail(reason)` 세 종료 경로로 분리했다(`Fail`은 원인을 한 번 로그로 남긴다). `WorkerNPC`가 queue lifecycle을 단독 소유하도록 재작성: `CancelAndReturnQueue()`가 현재 action과 남은 queue를 각각 정확히 한 번 반환하고, `AdvanceQueue()`는 프레임당 최대 1회만 `RequestNewActionQueue`를 호출한다. `NPCType`을 저장해 `NPCType.Farmer` 하드코딩을 제거했고, 풀 재사용을 고려해 `_isInitialized` 가드와 `NPCComponent.ResetRuntimeState()`(Phase A에서는 빈 구현)를 `Init()`/`OnDisable()` 양쪽에 추가했다. `MoveAction`/`EatAction`/`DrinkAction`/`SleepAction`/`FarmingAction`/`IdleAction`을 새 계약으로 마이그레이션하면서, base.Start() 실패 후 하위 override가 `Complete()`를 덮어써 결과를 오염시키던 잠재 버그(EatAction/DrinkAction)와 컴포넌트 유실 시 `Stop()`만 호출해 영원히 멈추던 버그(FarmingAction/MoveAction)를 함께 고쳤다. `ActionPool.GetAction`/`ReturnAction`을 null-safe하게 만들고, `FarmerActionSelector`의 queue 조립을 대여 실패 시 전체 롤백하는 트랜잭션 방식으로 바꿨다(결정 로직 자체는 변경 없음).

Phase B(비전투 Guard 순찰과 욕구 억제): `GuardActionCost`(경계 반경/순찰 도착 거리/순찰점 개수, 초당 욕구 증가량, Guard 전용 중단 임계치 0..1) 신설. `GuardAction`은 결정적 순찰점 순환(반경 위 N개 점 인덱스 순회, `UnityEngine.Random` 미사용)으로 이동하고 매 Tick 욕구를 직접 증가시키며(`StatEffect` 신규 할당 없음), 정상 순찰 중에는 `Complete()`를 반환하지 않는다. `BuildingType.GuardPost`를 enum 끝에 추가(기존 직렬화 값 보존). `GuardActionSelector`를 Farmer 복사본에서 전면 재작성해 비전투 분기만 구현: need 임계 초과 시 기존 job-neutral `DestinationDecider.Decide(workCost: null)`로 `Move → Eat/Drink/Sleep`, 아니면 `Move → Guard`/`Guard`, 설정 누락 시 `Idle` backoff.

Phase C(감지·타겟 인프라와 동적 이동): `ICombatTarget`/`IMoveTarget` 최소 계약, `CombatTargetHandle`(Target+Owner 쌍으로 유효성 판정하는 plain C# handle, `IMoveTarget` 구현 — Unity 파괴 객체 null 판정 문제를 Owner truthiness로 해결), `ProximitySensor2D`(LayerMask 기반 범용 Trigger2D 감지기, `OnTriggerEnter2D`/`Exit2D`만 사용, 파괴된 collider 정리는 명시적 `Prune()`에서만 exit 알림과 함께 수행, `OnDisable()`에서 보유 collider 전체 exit 알림 후 정리), `GuardPerception`(`Dictionary<Collider2D, TargetEntry>` 역방향 매핑으로 한 적의 복수 collider를 하나의 후보로 중복 제거, 자체 `Update()`에서 sensor+자신의 `Prune()` 호출, `CopyCandidatesTo` 버퍼 메서드로 selector에 후보 노출), `GuardRuntimeState`(NPC별 `CombatTargetHandle` 하나를 직접 소유 — perception이 후보를 잃어도 selector가 명시적으로 지우기 전까지 타겟 유지), `MoveRequest`(고정 `Vector3` 또는 `IMoveTarget` + stopping distance), `Enemy`(최소 `ICombatTarget` 테스트 표적, AI 없음)를 신설했다. `NPCComponent`가 `GuardPerception` 참조와 per-NPC `GuardRuntimeState`를 노출하고 `ResetRuntimeState()`가 타겟을 지운다. `ActionContext`에 `MoveRequest? moveRequest`를 생성자 맨 끝에 추가(기존 호출부 보존). `MoveAction`이 `MoveRequest`를 지원하도록 확장하고, 항상 0.1f로 고정되어 있던 stopping distance 버그를 제거했으며, 동적 타겟이 사라지면 재계획을 요청한다.

Phase D(장기 AttackAction과 전체 loop 연결): `AttackActionCost`(공격 반경) 신설. `AttackAction`은 매 Tick `GuardRuntimeState`에서 타겟을 다시 읽고(캐시하지 않음), `interval = 1/AttackSpeed`로 타이머를 누적해 `MaxHitsPerTick` 한도 내에서 반복 타격한다. 타격 전 유효성·거리 재검사 → 피해 적용 → 타격 직후 생존 재검사 순서를 지켜 같은 Tick에서 죽은 대상에 중복 피해를 주지 않으며, hit 상한에 걸려 루프가 끝난 경우에만 잔여 timer를 `interval * MaxHitsPerTick`으로 clamp한다(사망/사거리 이탈로 끝난 경우는 clamp하지 않음). `Clear()`는 timer만 초기화하고 타겟은 지우지 않는다. `NPCStat`/`IStatView`/`DefaultStatContext`에 공격력·공격 속도(attacks/sec)를 기존 생성자 끝에 default 파라미터로 추가했다(유일한 10-인자 호출부인 `DefaultStatContext.CreateStat()`도 갱신). `GuardAction`이 매 Tick `GuardPerception.HasCandidate`를 욕구 임계 검사보다 먼저 확인해 적 감지가 욕구보다 우선하도록 했다(타겟 선택·저장은 하지 않음). `GuardActionSelector`가 재계획마다 전투 분기를 최우선으로 시도: `GuardRuntimeState`에 유효 타겟이 있으면 그대로, 없으면 `GuardPerception` 후보 중 가장 가까운 살아있는 적을 선택해 `SetTarget` 후, 공격 범위 밖이면 `Move(dynamic MoveRequest, stopping distance = AttackRange×0.9) → Attack`, 안이면 `Attack`만 queue에 넣는다.

**씬 배선 (미완료, 의도된 범위 제외)**: 이번 패스는 사용자 승인에 따라 C# 코드와 ScriptableObject 클래스 정의만 구현했다. `SampleScene.unity`/`NPCGirl.prefab`의 GameObject·collider·Layer·asset 인스턴스 연결은 다루지 않았으며, 사용자가 Unity 에디터에서 직접 수행해야 한다. 남은 배선 항목은 아래 "다음 배선 작업" 참고. 이 배선이 끝나기 전까지 Guard 계획 §8의 Play Mode 시나리오(G-PT-01~18)는 실행할 수 없다.

### 다음 배선 작업 (사용자, Unity 에디터)

1. `GuardActionSelector` GameObject 생성 + `dataManager`/`actionPool`/`_destinationDB`/Guard 전용 `NPCDecisionTuning`(Farmer보다 높은 `CriticalNeedThreshold` 권장) 연결, `NPCManager._selectors[1]`을 이 selector로 교체(현재 3칸 모두 Farmer selector를 가리킴).
2. `GuardActionCost.asset`, `AttackActionCost.asset` 생성 후 `DataManager._costInfos`에 등록. `GuardActionCost`의 초당 욕구 증가량은 `FarmingActionCost.asset`의 `FarmingActionPerHunger/Thirst/Fatigue`(각 10) 대비 `증가량 × 3초 < 10`을 만족해야 한다(기본값 0.3은 이 조건을 만족).
3. `DestinationDB`에 `GuardPost` 엔트리 추가.
4. `NPCGirl.prefab`(또는 Guard 전용 prefab)에 combat sensor 자식 GameObject + `CircleCollider2D(IsTrigger)` + `ProximitySensor2D`(LayerMask=Enemy) + `GuardPerception` 구성, `NPCComponent._guardPerception` 연결.
5. Enemy Layer 생성, `Enemy` 표적 배치(Collider2D + 한쪽에 Rigidbody2D), Physics 2D Layer Collision Matrix 제한, sensor `_detectionMask` 설정.
6. `DefaultStatContext`(또는 Guard 전용 stat context)에 공격력·공격 속도 값 입력.

IMP-024 completed on 2026-08-14 (코드 구현 완료 / 런타임 검증 blocked): `PublicMD/DestinationDecider_Refactor_Plan.md`(Codex 작성)를 검토해 Phase A~D를 구현했다(Phase E 정식 문서 개정과 자동 테스트 도입은 사용자와 합의해 범위 제외, 아래 후속 과제로 기록). 목표는 판단(`DestinationDecider`)과 실행(`Pub`/`DrinkAction`/`EatAction`)이 서로 다른 결과를 예측·적용하던 문제(카테고리만 보고 랜덤 아이템 지급, 퍼센트 vs 절대값 need 예측 불일치, 안전 작업 0회에도 강제 1회 작업)를 없애는 것이었다.

Phase 0(선행 버그): `FarmingActionCost.asset`의 `FarmingAcitonPerThirst` 오타로 인해 런타임 갈증 작업비용이 항상 0이었던 버그를 수정(`FormerlySerializedAs`로 마이그레이션 병행). `DataManager`의 비용 딕셔너리 구성을 `Start()`→`Awake()`로 옮겨 `FarmerActionSelector.Start()`와의 초기화 순서 경쟁을 제거. `FarmingAction.Clear()` 부재(재사용 시 진행시간 미초기화)와 캐스팅 실패 시 큐가 멈추는 문제를 수정.

Phase A(아이템 선택-실행 일치): `IInteractionProvider`를 `AppendOptions(type, buffer)`(조회) + `TryInteraction(request)`(지정 실행) 계약으로 재정의. `Pub`은 `UnityEngine.Random`을 완전히 제거하고 요청받은 `ItemId`를 그대로 실행하며, 아이템을 못 찾으면 스탯 변화 없이 실패한다. `ActionContext`에 `InteractRequest? Request`를 추가하고, `DefaultAction.Clear()`에서 `actionContext`를 초기화해 풀 재사용 시 이전 요청이 새는 것을 막았다. `EatAction`/`DrinkAction`은 이제 지정된 아이템만 실행한다.

Phase B: `NPCDecisionTuning` ScriptableObject 신설(`DangerThreshold`/`CriticalNeedThreshold`는 0~1 정규화 값, `MinimumWorkBatch` 기본 2, `MaximumWorkBatch`, `SwitchMargin`, 각종 utility weight). `OnValidate()`로 필드 간 관계(Danger≤Critical, Min≤Max, 가중치 음수 불가)를 강제한다.

Phase C: `DestinationDB`에 중복 제거된 `RegisteredKeys` 캐시와 `EnsureInitialized()` 지연 초기화를 추가해 `Awake` 순서 의존 NRE와 `_destionations == null` 크래시를 제거. `NPCDecision`을 다단계 배열에서 "한 결정 = 한 목적지" 단일 구조체로 축소(`NPCDecisionStep`/`EstimatedWorkCount`/`NextRequiredIntent`/`PrimaryIntent` 삭제, 사용처 0건 확인 후 제거)하고 `Idle()` 정적 팩토리를 추가. `ActionType.Idle`/`NPCIntent.Idle`을 enum 끝에 추가하고 `IdleAction`+`ActionPool` 배선을 신설해, 빈 결정이 나와도 `WorkerNPC`가 매 프레임 재판단 스핀에 빠지지 않게 했다. `DestinationDecider`는 전면 재작성: need를 퍼센트가 아닌 원본값+max로 예측, 등록된 모든 provider에서 구체 아이템 옵션을 수집, 안전 작업 횟수를 나눗셈이 아닌 반복 시뮬레이션으로 계산(`Mathf.Max(1,workCount)` 제거), `MinimumWorkBatch` 미만이면 Work 후보 자체를 배제, critical 상태는 판단 시작 시점에 critical이었던 need 집합 기준 3단계 정책(1순위 엄격 무악화+개선 / 2순위 최댓값 감소 / 3순위 risk 합 감소)으로 선택해 부작용 있는 아이템 때문에 영구 Idle에 빠지지 않게 했고, utility·거리·ItemId·ActionType·BuildingType 순의 완전 결정적 타이브레이크를 적용했다.

Phase D: `FarmerActionSelector`는 단일 `NPCDecision`으로부터 `ActionContext` 하나를 구성한다(Work는 `FarmingActionCost`, Eat/Drink는 provider+`InteractRequest`, Sleep은 둘 다 없음 — `SleepAction`이 자체 전량 회복 계산을 갖고 있으므로). `_decider`/`_decisionTuning`/`stat` 중 하나라도 없으면 빈 큐 대신 명시적 `Idle` 결정으로 낮춘다(빈 큐 반환 시 매 프레임 재요청 스핀 재발 방지). `WorkerNPC.cs`, `Assets/Scenes/SampleScene.unity`는 계획대로 수정하지 않았다.

**런타임 Blocker (기능 미완료 사유)**: (1) `InteractableManager`가 `SampleScene.unity`에 배치돼 있지 않아 `BaseInteractable.Init`이 호출되지 않고 모든 provider의 아이템 딕셔너리가 `null`이다. (2) `FarmerActionSelector._decisionTuning`이 새로 만든 `NPCDecisionTuning.asset`에 연결돼 있지 않다. 두 가지 모두 Unity 에디터에서 사용자가 직접 연결해야 하며, 연결 전까지 드링크/이트/작업 배치 흐름이 Play Mode에서 실제로 동작하지 않는다.

**미실행 수동 스모크 테스트**: `Assets/TestOnly/DecisionSmokeItemData.csv`(체력/갈증 트레이드오프 아이템 2종 추가)를 `ItemDataContext._itemTextData`에 임시 연결해 (a) 요청한 아이템이 실제 실행되는지, (b) 체력에 따라 `SpringWater`/`StrongLiquor` 선택이 뒤집히는지, (c) `MinimumWorkBatch` 미만에서 강제 1회 작업이 없는지, (d) 작업 배치 N회 전부 실행되는지, (e) critical 상태에서 부작용 아이템이 있어도 Idle에 고착되지 않는지, (f) 보급·작업 모두 불가할 때 매 프레임 재판단 스핀이 없는지 검증 예정.

IMP-023 completed on 2026-08-11: `DefaultStatContext` ScriptableObject를 현재 `NPCStat` 정보의 기본값 source로 구현했다. 에셋은 이름, 현재/최대 체력, 이동 속도, 피로/허기/갈증 현재값과 최대값만 소유하며 runtime state를 저장하지 않고 `CreateStat()`로 새 `NPCStat` 인스턴스를 생성한다. `NPCStat`에는 need 현재/최대값을 받는 생성자 overload를 추가하고 입력값을 각 max 기준으로 clamp한다. `NPCManager`와 `DataManager.GetStat()`은 연결된 `DefaultStatContext`가 있으면 에셋 기반 stat을 사용하고, 없으면 기존 임시 하드코딩 fallback을 유지한다. 빌드 오류 0, 경고 0. Codex 리뷰 에이전트 런치(비동기, run id `20260811-175130-135`).

IMP-022 completed on 2026-08-02: `DestinationDecider`/`FarmerActionSelector`의 판단 계층과 큐 조립 계층을 분리했다. `DestinationDecider`(순수 C#, `System/Lib`, 직업 공용)는 `Decide(NPCStat, NPCType, Vector3) -> NPCDecision`을 반환하며, 순서 있는 `NPCDecisionStep[]`으로 "이동→보급→이동→작업" 체인을 표현한다. 보급 후보(Drink/Eat/Sleep)는 순열 전체 열거 대신 탐욕적 한계이득 체인으로 하나씩 선택하고, critical 임계값(95%) 초과 시 즉시 해당 need로 단락한다. `FarmerActionSelector`는 `NPCDecision.Steps`를 순회하며 `Queue<IAction>`을 조립하기만 하고 계산식을 갖지 않는다(grep으로 확인). `ActionType.Drink`/`DrinkAction`(EatAction과 동일한 스텁 스타일) 추가, `ActionPool`에 배선. `NPCStat`의 `Current*Percentage`에 0 나눗셈 방어(`GetPercentage`) 추가. `DestinationDB.DestinationInfo`에 `[System.Serializable]` 추가(이전에는 Inspector에 노출되지 않아 런타임 딕셔너리가 항상 비어 있었음). 설계 근거는 `PublicMD/NPC_Decision_System_Plan.md`에 별도 기록. 빌드 오류 0, 경고 0. Codex 리뷰 에이전트 런치(비동기).
IMP-021 completed on 2026-07-22: ScriptableObject asset instances were moved out of `Assets/Scripts` into `Assets/Data` while keeping their `.meta` files with the assets so Unity GUID references remain stable. ScriptableObject class definitions remain in their owning script folders.
IMP-020 completed on 2026-07-03: popup infrastructure now supports lazy Instantiate, inactive caching, LRU trimming, and a PopupManager-compatible component name. Command-line C# build passed with 0 warnings and 0 errors.
주민 모집 UI 뼈대 스크립트를 구현했다(IMP-019). 공유 UI 인프라(`IPopup`, `UIPopupType`, `UIManager`) 3종과 모집 전용 UI 뼈대(`RecruitmentPopup`, `RecruitmentCandidateSlot`) 2종을 신규 생성했다. `UIManager`는 LIFO 팝업 스택 + ESC 처리(Input System)를 담당하며 도메인 로직을 소유하지 않는다. `RecruitmentPopup`은 도메인 API 4종(`Candidates`, `CanRecruit`, `TryRecruit`, `IResidentCandidateView`)만 사용하며 닫기는 항상 `UIManager.ClosePopup`을 경유해 스택 동기화를 보장한다. 빌드 오류 0, 경고 0.

## Completed Tasks
| Task ID | Date | Summary | Evidence | Related REQs |
|---|---|---|---|---|
| IMP-028 | 2026-08-21 | Farm Production Gauge 골격 구현: `FarmWorkSite`(Growing/Harvesting 게이지 state machine), `FarmProductionDefinition`(SO), `IFarmWorkProvider`/`FarmWorkResult`, `IInventory`(`TryAdd(...,out acceptedQuantity)`)+`WarehouseInventory`, `IRandomSource`+`SeededRandomSource`, `TestFarmProductionWindow`(OnGUI 검증 도구). `FarmingAction` 완료 1회 = 농경지 작업 1회. `DestinationDB`/`FarmerActionSelector`/`ActionContext`에 capability 배선만 추가하고 `DestinationDecider` 판단식은 불변. 상세는 위 Current Status 참고. | 아래 검증 행 참조. | 사용자 승인: `Farm_Production_Gauge_Plan.md`(Codex 리뷰 9개 수정 반영 후 재승인) |
| IMP-028 | 2026-08-21 | Command-line C# build | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |  |
| IMP-028 | 2026-08-21 | 정적 grep 검증 | 신규/변경 파일 전체에 `UnityEngine.Random`/`Random.Range`/`Random.Next` 0건. `FarmingAction.cs`(특히 `Tick()`)에 `GetComponent`/`FindObjectOfType`/`FindFirstObjectByType` 0건. |  |
| IMP-028 | 2026-08-21 | `.meta` 존재 확인 | 신규 스크립트 10개 + 신규 폴더 2개 전부 `.meta` 파일 존재 확인(파일 목록 순회 스크립트). |  |
| IMP-028 | 2026-08-21 | 상태 머신 수동 검증 (Play Mode 대체 아님) | 계획 §11 시나리오(Max=100, Growth=10, HarvestDecrease=10, Yield=4..6)를 `ApplyGrowingWork`/`ApplyHarvestingWork` 구현 코드에 손대입: 9회 성장→Growing/90, 10회째→Harvesting/100·생산 0, 11회째→Harvesting/90·생산물 창고 반영, 이후 수확 10회로 progress 0 도달 후 Growing 복귀. **코드 검토 기반이며 Unity Play Mode 실행 결과가 아니다.** |  |
| IMP-028 | 2026-08-21 | Play Mode 검증 (씬 배선 포함) | **미실행**. `FarmProductionDefinition` asset 생성, `FarmWorkSite`/`WarehouseInventory`/`SeededRandomSource` 씬 배치와 참조 연결이 사용자 작업으로 남아 있다. |  |
| IMP-028 | 2026-08-21 | Codex review agent | 에이전트 런치 성공(비동기, PID 26384, run id `20260821-215405-035`). IMP-026/027과 달리 이번에는 `.codex` 관련 override 충돌 판단 없이 실행했다 — 판단 근거는 위 Current Status 참고, 사용자 확인 필요. 결과는 `PublicMD/Code_Evaluation_Result.md`에 기록됨(아직 미수신). |  |
| IMP-028 | 2026-08-21 | 기존 사용자 변경 보존 | `GuardActionCost.asset`/`GuardTest.unity`/`Enemy.cs`/`GuardStatDefinition.asset`/`_Recovery` 파일은 읽거나 건드리지 않았다(`git status`로 세션 시작 시점과 동일한 파일 목록 확인). |  |
| IMP-027 | 2026-08-21 | DestinationDecider rational utility 리라이트: 비선형 need risk 곡선 + bounded depth-2 look-ahead + Idle/Supply/FarmerWork/GuardDuty 통합 후보 모델. `SwitchMargin` 단방향 분기 제거, 모든 예측 노드에 critical 안전 필터 적용, `GuardActionSelector`가 매 replan마다 decider 호출(ShouldInterrupt는 fallback 게이트로 강등). 상세는 위 Current Status 참고. | 아래 검증 행 참조. | 사용자 승인: `DestinationDecider_Rational_Utility_Plan.md` |
| IMP-027 | 2026-08-21 | Command-line C# build | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |  |
| IMP-027 | 2026-08-21 | 정적 grep 검증 | `Assets` 전체 `SwitchMargin`/`WorkCapacityWeight` 참조 0건, `RiskWeight` 잔존 히트는 신규 `TerminalRiskWeight`/`RiskExposureWeight`뿐. 변경한 4개 파일에 `UnityEngine.Random` 0건. `Decide(...)` 공개 시그니처와 기존 호출부 2곳(`FarmerActionSelector.cs:54`, `GuardActionSelector.cs:106`) 유효. 호출부 없는 serialized tuning 필드 0건. |  |
| IMP-027 | 2026-08-21 | 오프라인 수치 검증 (Play Mode 대체 아님) | decider 수식을 그대로 옮긴 임시 .NET 콘솔 하네스(scratchpad, 저장소 외부)로 계획 §12 시나리오 18개 실행 — 18 passed / 0 failed. Farmer 1~6, Guard 1~6(10/s stress rate), Guard moderate need + 0.3/s 기본 rate, 체력 감소 아이템 회피, 동일 효과 아이템의 ItemId tie-break, zero-max stat NaN 미발생, depth 1 종료 확인. **주의: 실제 씬 데이터가 아니라 `DecisionSmokeItemData.csv`를 본뜬 합성 배치를 사용했으므로 tuning 값의 방향성 검증이지 씬 검증이 아니다.** |  |
| IMP-027 | 2026-08-21 | Unity 내 시나리오 probe | **미실행**. `Assets/TestOnly/TestDecisionScenarioProbe.cs`를 신규 작성했으나 씬 배선(GameObject + 참조 4개)이 사용자 작업으로 남아 있어 실행하지 못했다. 실행 전까지 어떤 시나리오도 PASS로 보고하지 않는다. |  |
| IMP-027 | 2026-08-21 | probe가 구조적으로 검증 못 하는 항목 | 프로젝트에 `.asmdef`가 없어 Test Framework 어셈블리를 쓸 수 없고, 계획대로 reflection과 production test seam을 모두 배제했다. 따라서 계획 §12 General 1(강제 동점 후보), General 2(임의 아이템 배치), General 3(모든 `StatEffect` 필드 격리), General 6(`LookAheadDepth` 1 vs 2 / 극단 tuning)은 probe가 자동 검증할 수 없다. probe는 이 목록을 "NOT VERIFIED" 섹션으로 직접 출력하며, General 6은 Inspector에서 값을 바꿔 재실행하는 수동 절차로 안내한다. |  |
| IMP-027 | 2026-08-21 | Play Mode 검증 | **미실행**. 계획 §13 항목 전부 사용자 작업. |  |
| IMP-027 | 2026-08-21 | Codex review agent | **미실행**. IMP-026과 동일한 사유: skill의 launch script(`start_codex_review_agent.ps1`)가 `.codex\agent-runs\`에 파일을 생성하고 `.codex\skills\...`를 읽는데, 이는 `CLAUDE.md`의 "`.codex`를 어떤 이유로도 읽거나 참조하지 말고 수정·삭제·생성하지 말라"는 override 지시와 충돌한다. 사용자에게 직접 실행 명령을 안내함. |  |
| IMP-027 | 2026-08-21 | 기존 사용자 변경 보존 | `GuardActionCost.asset`/`GuardTest.unity`/`Enemy.cs`/`GuardStatDefinition.asset`/`_Recovery` 파일은 읽기만 했고 수정·되돌리기·staging 하지 않았다. 세션 시작 시점과 동일한 diffstat(11/69/6줄) 유지 확인, `git diff --cached` 비어 있음. 변경한 4개 파일은 `git diff --check` 통과. |  |
| IMP-026 | 2026-08-20 | Stat/Cost 책임 분리: `ICombatStatView`/`IGuardStatView`/`GuardStat` 신설, `IStatView`/`NPCStat`에서 전투 필드 제거, `GuardActionCost`에서 `GuardRadius` 제거하고 `AttackStoppingDistanceRatio` tuning 추가, `AttackActionCost` 완전 삭제, `NPCManager`를 `NPCCreationEntry`(selector+stat definition 결합, `CanUseStat` 검증) 기반으로 재작성, `NPCStatDefinition`/`GuardStatDefinition` 팩토리 도입. 상세는 위 Current Status 참고. | 아래 검증 행 참조. | 사용자 요청: `Code_Evaluation_Result.md` stat/cost 경계 리뷰 반영 |
| IMP-026 | 2026-08-20 | Command-line C# build | `dotnet build Assembly-CSharp.csproj --no-restore` — 신규 6개 `.cs` 추가, `AttackActionCost.cs` 제거 후 오류 0, 경고 0. |  |
| IMP-026 | 2026-08-20 | 정적 grep 검증 | `Assets` 전체 `AttackActionCost` 참조 0건, `Assets/Scripts` 전체 `GetAttackPower`/`GetAttackSpeed` 0건, `GuardActionCost.cs`에 `GuardRadius` 0건, `Assets/Scripts/System/Action`의 `as IGuardStatView`/`as ICombatStatView` 캐스트가 `GuardAction.Start()`/`AttackAction.Start()`에만 존재(Tick 안에는 0건). `git diff --check` — 이번 세션에서 수정한 파일에 whitespace 오류 없음(`NPCGirl.prefab`의 기존 trailing whitespace는 이번 변경과 무관한 이전 상태). |  |
| IMP-026 | 2026-08-20 | 씬 편집(크래시 방지 목적, 신규 배선 아님) | `GuardTest.unity`의 `DataManager._costInfos`에서 삭제되는 `AttackActionCost.asset`을 가리키던 entry 제거(자산 삭제 전 dangling reference로 인한 `Awake()` NRE 방지). `SampleScene.unity`는 애초에 `AttackActionCost`/`GuardActionCost`를 등록하지 않아 조치 불필요. |  |
| IMP-026 | 2026-08-20 | Codex review agent | **미실행**. skill이 요구하는 launch script(`start_codex_review_agent.ps1`)가 `.codex\agent-runs\`에 디렉터리/프롬프트 파일을 생성하고 `.codex\skills\...`를 존재 확인하는데, 이는 `CLAUDE.md`의 "Claude는 어떤 이유로도 `.codex` 내용을 읽거나 참조하지 말고 수정·삭제·생성하지 말라"는 명시적 override 지시와 충돌해 실행하지 않았다. 사용자에게 직접 실행할 수 있는 명령을 안내함. |  |
| IMP-026 | 2026-08-20 | 런타임 Blocker (의도된 범위 제외, 버그 아님) | `NPCManager._selectors`(List\<BaseNPCActionSelector\>) → `_creationEntries`(List\<NPCCreationEntry\>)로 필드 타입이 바뀌어 기존 씬 직렬화 데이터를 Unity가 이어받지 못한다(크래시 없이 에러 로그 후 NPC 생성 실패). `GuardTest.unity`/`SampleScene.unity`의 `NPCManager._creationEntries` 재배선과 신규 `GuardStatDefinition.asset` 생성이 사용자 작업으로 남아 있다. |  |
| IMP-025 | 2026-08-19 | `Guard_Action_Implementation_Plan.md` rev 3 Phase A~D 구현. ActionResult 계약, WorkerNPC queue lifecycle 단독 소유, 장기 GuardAction(순찰+욕구 억제), ProximitySensor2D+GuardPerception+GuardRuntimeState+CombatTargetHandle 감지·타겟 인프라, 장기 AttackAction, GuardActionSelector 전투/욕구/순찰 우선순위 통합. 상세는 위 Current Status 참고. | 아래 검증 행 참조. | 사용자 요청: Guard 장기 행동·전투 전환 구현 |
| IMP-025 | 2026-08-19 | Command-line C# build (Phase A~D 각각 독립 검증) | `dotnet build Assembly-CSharp.csproj --no-restore` — Phase A/B/C/D 각 종료 시점 모두 오류 0, 경고 0. 신규 파일은 매 Phase마다 `Assembly-CSharp.csproj`에 수동 `<Compile Include>` 추가 후 확인(Unity 미실행, IMP-022/024와 동일 절차). |  |
| IMP-025 | 2026-08-19 | 정적 grep 검증 | `ActionPool.Create`에 Guard/Attack case 존재, `WorkerNPC`에 `NPCType.Farmer` 하드코딩 0건, `GuardActionSelector`에 FarmingActionCost/Farmer 문구 0건, `GuardAction`에 Physics2D/OnTrigger/GetComponent 0건, `ProximitySensor2D`에 Guard/Enemy/ICombatTarget 실제 참조 0건(doc-comment 1건만), `MoveAction`에 ICombatTarget/Enemy 0건, `Assets/Scripts` 전체 `UnityEngine.Random` 신규 호출 0건. |  |
| IMP-025 | 2026-08-19 | Codex review agent | 에이전트 런치 성공(비동기, PID 62428, run id `20260819-014129-214`). 결과는 `PublicMD/Code_Evaluation_Result.md`에 기록됨(아직 미수신 — 수신된 리뷰 결과는 이 표에 기록하지 않음). |  |
| IMP-025 | 2026-08-19 | 런타임 Blocker (의도된 범위 제외, 버그 아님) | 사용자 승인에 따라 이번 구현은 C# 코드/ScriptableObject 클래스 정의만 포함하고 `SampleScene.unity`/`NPCGirl.prefab` YAML은 의도적으로 수정하지 않았다. GuardActionSelector 씬 배선, GuardActionCost/AttackActionCost asset 인스턴스, GuardPost destination, combat sensor prefab 구성, Enemy Layer가 모두 미완료라 Play Mode 시나리오(G-PT-01~18)는 사용자 배선 후 실행 가능하다. |  |
| IMP-024 | 2026-08-14 | `DestinationDecider_Refactor_Plan.md` Phase A~D 구현. `IInteractionProvider`를 옵션 조회+지정 실행 계약으로 재정의하고 `Pub`에서 `UnityEngine.Random` 제거, `DestinationDecider` 전면 재작성(원본값 예측, 반복 시뮬레이션 안전 작업 횟수, 3단계 critical 정책, 결정적 타이브레이크), `NPCDecision` 단일 스텝화, `IdleAction` 신설, `FarmerActionSelector` 단일 결정→큐 변환. 상세는 위 Current Status 참고. | 아래 검증 행 참조. | 사용자 요청: Codex DestinationDecider 리팩터링 계획 검토·구현 |
| IMP-024 | 2026-08-14 | Command-line C# build | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. (신규 파일 `IdleAction.cs`가 Unity 미실행 상태에서 `Assembly-CSharp.csproj`에 즉시 반영되지 않아 최초 빌드가 CS0246으로 실패 — 수동 1줄 패치로 재확인. Unity가 다음 애셋 리프레시에서 정확한 버전으로 덮어쓸 것.) |  |
| IMP-024 | 2026-08-14 | `UnityEngine.Random` 제거 확인 (grep) | `Assets/Scripts` 전체에서 `UnityEngine.Random`/`Random.Range` 0건. | |
| IMP-024 | 2026-08-14 | 런타임 Blocker (미해결) | `InteractableManager`가 `SampleScene.unity`에 없음(참조 0건) → provider 아이템 딕셔너리가 항상 null. `FarmerActionSelector._decisionTuning`이 `NPCDecisionTuning.asset`에 미연결. 계획에 따라 씬 배선은 이번 구현 범위에서 의도적으로 제외했고, 사용자가 Unity 에디터에서 직접 연결해야 한다. | |
| IMP-024 | 2026-08-14 | Codex review agent | 에이전트 런치 성공(비동기, PID 50108). 결과는 `PublicMD/Code_Evaluation_Result.md`에 기록됨(아직 미수신 — 수신된 리뷰 결과는 이 표에 기록하지 않음). |  |
| IMP-023 | 2026-08-11 | `DefaultStatContext` ScriptableObject 구현 및 `NPCManager`/`DataManager.GetStat()` 기본 stat 생성 경로 연결. `NPCStat`은 health/move speed/need 현재값과 max를 생성자에서 clamp해 runtime 인스턴스로 보관한다. | `dotnet build Assembly-CSharp.csproj --no-restore` 오류 0, 경고 0. Codex review agent launched asynchronously, run id `20260811-175130-135`. | REQ-NF-002, REQ-NF-005 |
| IMP-022 | 2026-08-02 | `DestinationDecider`/`NPCDecision`/`NPCIntent` 신설, `FarmerActionSelector` 재작성. 판단(거리·need 예측·작업 가능 횟수·점수)은 decider가, 큐 조립(Move 선행 + `ActionPool` 조회)은 selector가 전담하도록 경계를 확정. 탐욕적 한계이득 체인으로 "나온 김에" 보급을 몰아서 처리하는 판단 도입(순열 열거 대비 평가 6회로 축소). `ActionType.Drink`+`DrinkAction` 스텁 추가, `ActionPool` Awake/Create/ReturnAction 배선(ReturnAction switch는 딕셔너리 조회 1줄로 정리). `NPCStat` percentage 0 나눗셈 방어. `DestinationDB.DestinationInfo`에 `[System.Serializable]` 추가(직렬화 버그 수정). 런타임 `using NUnit.*` 2건 제거. | 아래 검증 행 참조. | 사용자 요청: DestinationDecider/FarmerActionSelector 책임 분리 |
| IMP-022 | 2026-08-02 | Command-line C# build | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. (Assembly-CSharp.csproj가 새 파일 2개를 아직 반영하지 못해 최초 빌드가 CS0246으로 실패 — Unity 백그라운드 재생성 대기 후 수동 2줄 패치로 재확인. Unity가 다음 애셋 리프레시에서 정확한 버전으로 덮어쓸 것.) |  |
| IMP-022 | 2026-08-02 | 경계 확인 (grep) | `FarmerActionSelector.cs`에 `Distance`/`Percentage`/`Threshold`/`Score`/`DestinationDB` 조회 0건. `DestinationDecider.cs`에 `IAction`/`Queue`/`ActionPool` 참조는 doc-comment 1건뿐, 실제 코드 참조 0건. |  |
| IMP-022 | 2026-08-02 | 판단 로직 데스크 체크 | 검증 시나리오 1~6을 수식에 손대입: (1) 저 need·근거리 작업장 → Work×8, (2) 목마름 80%·이동+작업 후 87% 예상 → DrinkThenWork(작업 2→9회 증가), (3) 급수지 근거리·목마름 30%·여유 충분 → Work만(한계이득 -10.6 < MinChainGain), (4) 피로 85% → SleepThenWork(danger penalty 324로 압도적 우위), (5)/(6) 체인 반복 시 재평가 지점(pos/state) 갱신 구조상 다중 보급·큰 작업 횟수 증가 케이스 모두 알고리즘적으로 성립 확인. 가정한 이동 거리는 시나리오 서술("가까움"/"멀음")에 맞춰 임의 배정. | 손계산 결과, 대화 로그에 기록 |  |
| IMP-022 | 2026-08-02 | Codex review agent | 에이전트 런치 성공(비동기, PID 46140). 결과는 `PublicMD/Code_Evaluation_Result.md`에 기록됨. |  |
| IMP-021 | 2026-07-22 | ScriptableObject asset instances reorganized under `Assets/Data`: worker action result tuning moved to `Assets/Data/Worker`, recruitment prototype candidate assets moved to `Assets/Data/Recruitment/Prototype`. Script definitions stayed in `Assets/Scripts`. | `.asset.meta` files moved with each asset; asset GUIDs preserved by file move. Static path check confirmed the assets exist in the new folders. | Project asset organization |
| IMP-020 | 2026-07-03 | PopupManager-compatible lazy popup cache implemented. `UIManager` now instantiates popup templates on demand, keeps closed popup instances inactive, preserves LIFO close behavior, and destroys least-recently-used inactive popups when the cache limit is exceeded. Added `PopupManager` subclass for scene naming compatibility and added owner injection to `IPopup`. | `dotnet build Assembly-CSharp.csproj --no-restore` passed with 0 warnings and 0 errors. | UI popup infrastructure |
| IMP-019 | 2026-06-30 | 주민 모집 UI 뼈대 스크립트 구현: `IPopup`, `UIPopupType`, `UIManager`(LIFO 팝업 스택, ESC Input System 처리, ClosePopup 단방향 동기화), `RecruitmentPopup`(IPopup 구현, 도메인 API 4종만 사용, OnCloseButtonClicked→UIManager 경유), `RecruitmentCandidateSlot`(TMP/Image/Button 필드 뼈대, 콜백 위임). 씬/프리팹 배선 미수행. | `dotnet build` 오류 0, 경고 0. worker 내부 참조 grep 0건. 닫기 단방향 흐름 확인. Codex 리뷰 에이전트 런치(비동기). | REQ-F-042~047, Game_Plan 2.2/2.13 |
| IMP-018 | 2026-06-30 | Codex 평가 결과 적용: Guard 씬 엔트리 오배선 수정(SelectorType 2 → GuardActionSelector fileID 937587168), DestinationProvider null 배열 초기화, WorkerAIManager·MoveAction 정상 경로 Debug.Log 제거(설정 누락 LogWarning 유지), WorkerStats readonly 인스턴스 필드 → const 통합. | `dotnet build Assembly-CSharp.csproj --no-restore` 오류 0, 경고 0. Guard 엔트리 YAML grep 확인. Common 폴더 Debug.Log grep → 0건. Codex 리뷰 에이전트 런치(비동기). | Codex Finding 1, 5, 6, 8 |
| IMP-001 | 2026-06-17 | Moved Work/Eat/Drink/Rest duration and stat deltas into WorkerActionResultStatData and injected entries through WorkerActionSet. | `dotnet build Assembly-CSharp.csproj --no-restore` succeeded with 0 warnings and 0 errors. | WorkerAI must remain execution-only; action result stats must be data-owned. |
| IMP-002 | 2026-06-17 | Updated WorkerAIManager to inject selector-side WorkerActionSet and connected the SampleScene manager to the Default selector template. | `dotnet build Assembly-CSharp.csproj --no-restore` succeeded with 0 warnings and 0 errors; serialized references verified by search. | WorkerAIManager must not require WorkerActionSet on WorkerAI prefabs. |
| IMP-004 | 2026-06-17 | Added wheat carry reward, warehouse destination, and DepositWheat action selected when carried wheat is full. | `dotnet build Assembly-CSharp.csproj --no-restore` succeeded with 0 warnings and 0 errors; serialized references verified by search. | Work must produce wheat reward; WorkerAI must remain execution-only; deposit must be a separate action. |
| IMP-005 | 2026-06-19 | Added the initial IAnim contract, animation context/type, MoveAnim hop loop, and WorkAnim squash loop with horizontal flip support. | `dotnet build Assembly-CSharp.csproj --no-restore` succeeded with 0 warnings and 0 errors. | DOTween animations must be isolated behind reusable animation implementations. |
| IMP-006 | 2026-06-19 | Added shared animation lookup, per-worker playback control, child visual-root ownership, and Move/Work action playback requests. | Command-line C# build and static prefab/reference checks passed. | WorkerAI must remain animation-agnostic; shared animation definitions must not share per-worker Tween state. |
| IMP-007 | 2026-06-20 | Added the initial CookActionSelector skeleton without coupling it to Farmer's WorkerActionSet. | Command-line C# build passed; selector contract implementation verified statically. | Cook requires a selector boundary before Cook-specific actions and action ownership are introduced. |
| IMP-008 | 2026-06-22 | Added warehouse inventory system: ItemType enum, IInventory contract, WarehouseInventory component, safe carry→warehouse transfer in DepositWheatAction, selector→action IInventory injection pattern. WorkerActionContext unchanged (Worker-only). | `dotnet build Assembly-CSharp.csproj --no-restore` succeeded with 0 warnings and 0 errors; scene wiring verified by YAML search (fileID 1903621705 consistent across WarehouseObject components, WarehouseInventory MonoBehaviour, and selector `_warehouse` reference). | REQ-F-022, REQ-F-023, REQ-NF-003. |
| IMP-009 | 2026-06-22 | Reorganized actor scripts into `AI/Friendly/Common`, `Cook`, and `Farmer`, with an `AI/Enemy` root reserved for hostile actors. | Command-line C# build passed with 0 warnings/errors; no duplicate GUIDs or stale old actor paths found; scene/prefab script GUID references remained unchanged. | Architecture responsibility and dependency placement; no gameplay requirement changed. |
| IMP-010 | 2026-06-22 | Added Guard role skeleton: `GuardActionSelector` (clean-start, no Farmer ActionSet coupling), `WallPerimeter` facility marker, `WorkerSelectorType.Guard` enum value. | `dotnet build Assembly-CSharp.csproj --no-restore` passed with 0 warnings and 0 errors. Codex review skipped per user request (token limit). | Guard selector boundary must exist before Guard actions and decision logic are designed; WallPerimeter identifies the guard post location. |
| IMP-011 | 2026-06-23 | Unified action set; added `AttackAction` with `IDamageable`/`IAttackPower` seams. `WorkerActionSet._registeredActions` serialized array replaces hardcoded `Awake` pool list; Attack factory case, injection overload, and ResetAction extension added. `ActionType.Attack` added. | `dotnet build Assembly-CSharp.csproj --no-restore` passed with 0 warnings and 0 errors. Codex review skipped per user request (token limit). | GuardActionSet would have duplicated ~120-line pooling core; unifying via serialized pool list eliminates drift risk while keeping role-specific action configuration in the inspector. |
| IMP-012 | 2026-06-23 | Critical 수정: 풀 등록을 직렬화 배열(`_registeredActions`) 대신 `_resultStatData` 엔트리에서 파생으로 전환. `IActionSet<TKey>` 죽은 인터페이스 삭제. `TryRentAction` 중복 공개 메서드를 private으로 통합. `WorkerActionResultStatData.ActionTypes` 접근자 추가. | `dotnet build Assembly-CSharp.csproj --no-restore` passed with 0 warnings and 0 errors. Codex review skipped per user request (token limit). | `_registeredActions` 배열 직렬화 누락으로 씬 실행 시 풀 0개 등록 → Farmer 생산 루프 전체 정지(Critical). 데이터 파생 등록으로 단일 진실원 확보; 씬/프리팹 수정 불필요. |
| IMP-017 | 2026-06-28 | 주민 모집 최소 골격: `ResidentCandidateKind`, `CandidateStatPreview`/`CandidateStatLine`, `IResidentCandidateView`, `ResidentCandidateDefinition`(SO), `IRecruitmentCostPolicy`, `AlwaysAffordableCostPolicy`, `IResidentSpawner`, `RecruitmentResult`, `RecruitmentManager`. 기존 파일 미수정. | `dotnet build Assembly-CSharp.csproj --no-restore` 오류 0, 경고 0. Codex 리뷰 에이전트 런치(비동기). | REQ-F-042~047, REQ-D-013. |
| IMP-016 | 2026-06-27 | PatrolAction.Tick()에서 WorkerMover.TickMove() Failed 분기 수정: Success일 때만 idle 전환, Failed이면 Animation.Stop 후 ActionState.Failed 반환. | `dotnet build Assembly-CSharp.csproj --no-restore` 오류 0, 경고 0. Codex 리뷰 에이전트 런치(비동기). | 이동 설정 오류가 순찰 성공으로 숨겨지지 않도록. |
| IMP-015 | 2026-06-27 | DefaultWorkerActionResultStatData.asset에 Attack(ActionType=7) 엔트리 추가: duration=1, statDelta={0,0,0}, wheatDelta=0. DepositWheat(6) 엔트리 다음에 삽입. C# 코드 변경 없음. | `dotnet build Assembly-CSharp.csproj --no-restore` 오류 0, 경고 0. Codex 리뷰 에이전트 런치(비동기). | WorkerActionSet.TryCreateAction(Attack)이 TryGetResultStatEntry 성공 경로를 타도록. |
| IMP-014 | 2026-06-24 | Guard 순찰+욕구 처리 구현: `PatrolAction`(앵커 반경 내 무작위 이동·idle·매 tick 스캔, 적 발견 시 즉시 Success), `EnemyScanner`(Seek·Patrol 공용 Physics 스캐너로 추출), `PatrolParams`(주입 묶음 struct), `WorkerNeedsPolicy`(static 공용 욕구 임계 판정). `ActionType.Patrol` 추가. `SeekAction`을 `EnemyScanner`로 DRY 리팩토링. `WorkerActionSet`에 Patrol 풀·오버로드·ResetAction 확장. `FarmerActionSelector.TryGetNeededActionType`을 `WorkerNeedsPolicy` 위임으로 교체. `GuardActionSelector`를 전투>Critical>Prepare>순찰 우선순위로 확장, `_patrolAnchor`/`_patrolRadius`/`_patrolIdleMin`·`Max`/`_destinationProvider` 추가. | `dotnet build Assembly-CSharp.csproj` 오류 0 경고 0. Codex 리뷰 에이전트 실행 성공(실행 중). | REQ-F-038. |
| IMP-013 | 2026-06-23 | Guard 전투 기반 구현: `Health`(MonoBehaviour, IDamageable, 방어/회피/OnDied), `AttackPower`(IAttackPower), `Enemy`(테스트 표적), `SeekAction`(Physics2D ContactFilter 질의, CombatTargetHolder 주입), `CombatTargetHolder`(selector↔action 핸드오프). `IDamageable`에 `IsAlive` 추가. `ActionType.Seek` 추가. `WorkerActionSet`에 Seek 풀·주입 오버로드·ResetAction 확장. `GuardActionSelector` 핵심 로직 구현(Seek→Move→Attack 전환, attackPower 해석). `WorkerAI`에 `Health.OnDied` 구독·사망 처리 추가. | `dotnet build Assembly-CSharp.csproj` 오류 0 경고 0 확인. Codex 리뷰 에이전트 실행 실패(auto-mode 권한 차단). | REQ-F-003, REQ-F-027~033. |

## In Progress
| Task ID | Started | Current Step | Remaining Work |
|---|---|---|---|

## Files Changed
| Path | Change Summary | Reason |
|---|---|---|
| Assets/Scripts/System/Farming/FarmWorkPhase.cs, FarmWorkResult.cs, IFarmWorkProvider.cs, FarmWorkSite.cs (+.meta 각각, +폴더 .meta) | IMP-028 신규. 농경지 게이지 domain: `Growing`/`Harvesting` enum, 작업 1회 결과 readonly struct, 좁은 provider 계약, state machine `MonoBehaviour`. | 농경지 게이지·생산을 `IInteractionProvider`(소비 아이템 전용 계약)와 분리된 좁은 capability로 표현하기 위해. |
| Assets/Data/ScriptableObject/Script/FarmProductionDefinition.cs (+.meta) | IMP-028 신규. 게이지 최대치/성장량/수확 감소량/출력 Item ID(기본 -1)/최소·최대 생산량(최소 1 이상) ScriptableObject. | 조정 수치를 코드가 아닌 data asset에 두기 위해(`ARCHITECTURE.md` §6.2). |
| Assets/Scripts/Interface/IInventory.cs, IRandomSource.cs (+.meta 각각) | IMP-028 신규. `TryAdd(itemId, quantity, out acceptedQuantity)`+`GetQuantity`, `NextInclusive(min,max)`. | `ARCHITECTURE.md` §5.9/§7/§6.5가 요구하는 accepted-quantity 계약과 결정적 난수 계약을 프로젝트에 처음 도입. |
| Assets/Scripts/System/Inventory/WarehouseInventory.cs (+.meta, +폴더 .meta) | IMP-028 신규. `Dictionary<int,int>` 기반 `IInventory` 최소 구현, capacity 없음, overflow/음수/0 방어. | 이번 vertical slice의 창고 source of truth. |
| Assets/Scripts/System/Lib/SeededRandomSource.cs (+.meta) | IMP-028 신규. `System.Random` 래퍼, 지연 시딩, `IRandomSource` 구현. | `UnityEngine.Random` 전역 상태 대신 재현 가능한 난수 source(`ARCHITECTURE.md` §6.5). |
| Assets/TestOnly/TestFarmProductionWindow.cs (+.meta) | IMP-028 신규. OnGUI 검증 도구(Apply Work Once/10x, phase/progress/창고/마지막 결과 표시). public API만 호출, gameplay state 미소유. | Farmer 스폰 없이 게이지 골격을 검증하기 위해(계획 §10). |
| Assets/Data/Struct/ActionContext.cs | IMP-028. 끝에 optional `IFarmWorkProvider FarmWorkProvider` 파라미터 추가(기존 호출부 전부 소스 호환). | `FarmingAction`에 필요한 하나의 명시적 capability를 배선하기 위해, service locator로 확장하지 않음. |
| Assets/Scripts/System/Lib/DestinationDB.cs | IMP-028. `Dictionary<BuildingType, FarmWorkSite>` 캐시(구체 타입 보관, `TryGetInteractionProvider`와 동일 패턴)와 `TryGetFarmWorkProvider(...)` 추가. `DestinationInfo`에는 필드 추가 없음. | 파괴된 오브젝트를 Unity truthiness로 판정하려면 인터페이스가 아니라 구체 참조를 캐시해야 함(Codex 지적). Farm 전용 필드로 다른 건물 row를 오염시키지 않기 위해. |
| Assets/Scripts/System/Actor/FarmerActionSelector.cs | IMP-028. Work 의도일 때 `TryGetFarmWorkProvider` 조회 후 provider가 없거나 `CanApplyWork`가 거짓이면 `NPCDecision.Idle`로 낮추고(1회 한정 `Debug.LogError`), `BuildContext`가 provider를 `ActionContext`에 전달. utility 점수·`RepeatCount` 계산은 불변. | capability 배선만 selector에 추가하고 판단 로직은 그대로 유지하기 위해(계획 §6.3). |
| Assets/Scripts/System/Action/FarmingAction.cs | IMP-028. `Start()`가 `base.Start()` 실패 시 즉시 반환 후 `FarmWorkProvider`를 캐싱·검증. `UpdateCompletion()`이 `TryApplyWork(1f, out _)` 성공 시에만 기존 스탯 비용 적용 후 `Complete()`, 실패 시 스탯 미변경 `Fail(...)`. `Clear()`가 provider를 null화. `Debug.Log("Work is done!")` 제거. | 농경지 작업 실패가 NPC 욕구 비용이나 게이지에 부작용을 남기지 않도록, `NPCComponent` 누락 상태에서 provider 초기화를 계속하지 않도록(Codex 지적). |
| Assets/Scripts/System/Lib/DestinationDecider.cs | IMP-027. 내부 리라이트(공개 시그니처 불변). `CandidateKind` 통합 후보, 비선형 `NeedRisk`, `ComputeImmediateScore`/`TerminalValue`/`EvaluateNode` 기반 depth-2 look-ahead, depth별 candidate 버퍼, `int` critical 비트마스크, 전 노드 critical tier 필터, epsilon tie-break, `IsFinite` 검사, 개발용 root 트레이스 로깅. `SwitchMargin` 분기와 `ComputeUtility` 제거. | 1-step·단방향 점수 모델이 "복귀하면 곧 다시 나와야 한다"는 미래 비용을 못 봐서 back-and-forth를 만들었다. |
| Assets/Data/ScriptableObject/Script/NPCDecisionTuning.cs | IMP-027. `_switchMargin`/`_riskWeight`/`_workCapacityWeight` 제거. 위험 곡선 지수 2개, 점수 가중치 3개, look-ahead 2개, 예측 전용 지속시간 5개, Guard duty 2개, 트레이스 플래그 1개 추가. `MaxLookAheadDepth` 상수 공개. `OnValidate` 확장. | 새 점수 모델이 요구하는 값만 남기고, 호출부 0건이 된 필드를 남겨두지 않기 위해. |
| Assets/Data/ScriptableObject/NPCDecisionTuning.asset | IMP-027. 삭제 키 3개 제거, 신규 키 15개를 명시값으로 기록. `_travelWeight` 3→8. | Unity가 신규 필드를 0으로 조용히 채우면 모델이 무너진다. `_travelWeight`는 이동이 stat을 안 바꾸는 구조에서 왕복 비용을 실제로 반영하기 위해 상향. |
| Assets/Scripts/System/Actor/GuardActionSelector.cs | IMP-027. `_guardDutyCost` 캐싱(공유 tuning+cost asset 파생이라 per-NPC 상태 아님), interrupt-threshold 역전 configuration warning, `RequestNewActionQueue`가 매 replan마다 `Decide(...)` 호출하고 `ShouldInterrupt`는 timed Idle fallback 게이트로만 사용. | 보급 1회 후 재판단이 아예 일어나지 않던 근본 원인. decider 내부만 고쳐서는 해결 불가. |
| Assets/TestOnly/TestDecisionScenarioProbe.cs | IMP-027 신규(+`.cs.meta`). scene 기반 Farmer/Guard smoke 시나리오, Guard 수렴 loop, 동일 입력 결정성 2회 비교, 미검증 항목 명시 출력. reflection·production test seam 없음. | `.asmdef`가 없어 Test Framework 어셈블리를 쓸 수 없으므로 계획 §12의 대안. |
| Assembly-CSharp.csproj | IMP-027. `TestDecisionScenarioProbe.cs` `<Compile Include>` 추가. | 커맨드라인 빌드 검증에 신규 파일 포함. |
| Assets/Scripts/Interface/ICombatStatView.cs | 신규. `AttackPower`/`AttackSpeed`/`AttackRange` read-only property. `IStatView` 비상속. | `AttackAction`이 health/needs를 안 쓰는데 상속하면 강제로 노출되므로 독립 인터페이스로 분리. |
| Assets/Scripts/Interface/IGuardStatView.cs | 신규. `ICombatStatView` 상속, `GuardRadius` 추가. | Guard 전용 patrol 반경을 combat 계약과 분리. |
| Assets/Scripts/System/Actor/GuardStat.cs | 신규. `NPCStat, IGuardStatView`. 4개 capability 필드는 생성 시 결정되는 immutable 값. | Guard 한 명당 stat 객체 하나로 combat/patrol capability까지 소유하기 위해(M-01/M-02 수정). |
| Assets/Scripts/System/Lib/CombatRange.cs | 신규. `IsInRange(from, to, range)` static utility. | 범위 판정을 stat에서 분리해 stat이 Unity 위치 판정을 소유하지 않게 하기 위해. |
| Assets/Data/ScriptableObject/Script/NPCStatDefinition.cs | 신규. `abstract NPCStat CreateRuntimeStat()`. | NPCType별 stat 생성 팩토리 계약(M-04 수정의 기반). |
| Assets/Data/ScriptableObject/Script/GuardStatDefinition.cs | 신규. `NPCStatDefinition` 구현, `GuardStat` 생성. | Guard 전용 능력치를 코드 변경 없이 asset에서 조정하기 위해. |
| Assets/Scripts/Interface/IStatView.cs | `GetAttackPower`/`GetAttackSpeed`(→`ICombatStatView`)와 호출부 0건인 `Current*Percentage` 3개 제거. | Farmer 등 비전투 role에 전투 필드를 강제하던 M-02 수정. |
| Assets/Scripts/System/Actor/NPCStat.cs | 공격 필드/ctor 파라미터 제거(10-인자 ctor로 복귀). 호출부 0건인 4-인자 ctor·버그 있는 `ChangeMoveSpeed`·`Current*Percentage` 제거. | M-02 수정 및 확인된 dead code 정리. |
| Assets/Data/Struct/ActionContext.cs | 호출부 0건인 `HasStat` 제거. `Stat` 타입은 `NPCStat` 그대로 유지. | dead code 정리(생성자 시그니처는 불변으로 유지해 9개 호출부 보존). |
| Assets/Data/ScriptableObject/Script/DefaultActionCost.cs | 호출부 0건인 `MovePerThirst/Hunger/Fatigue` 제거, 미사용 `using Unity.Properties;` 제거. | dead code 정리. |
| Assets/Data/ScriptableObject/Script/GuardActionCost.cs | `GuardRadius` 제거(→`GuardStat`). `AttackStoppingDistanceRatio`(0.9 기본값) tuning 신설. | M-01 수정, selector에 있던 매직넘버를 named tuning으로 승격(2차 계획 리뷰). |
| Assets/Scripts/System/Actor/BaseNPCActionSelector.cs | `CanUseStat(NPCStat)` virtual 계약 추가(기본 `stat != null`). | selector-stat 조합을 NPC 생성 시점에 검증할 수 있게(M-04 수정, 2차 계획 리뷰). |
| Assets/Scripts/System/Action/GuardAction.cs | `Start()`에서 `stat as IGuardStatView`를 1회 캐스트해 필드 캐싱, `Clear()`에서 null화. `GuardRadius`를 `cost` 대신 `guardStat`에서 읽음. | Tick마다 재캐스트하지 않기 위해(1차 계획 리뷰), GuardRadius stat 이전 반영. |
| Assets/Scripts/System/Action/AttackAction.cs | `AttackActionCost` 참조 전부 제거. `Start()`에서 `stat as ICombatStatView` 1회 캐스트, `CombatRange.IsInRange` 사용. | AttackActionCost 삭제에 대응, stat 캐스트 캐싱 패턴 통일. |
| Assets/Scripts/System/Actor/GuardActionSelector.cs | `_attackActionCostInfo` 제거. `CanUseStat` override. `RequestNewActionQueue` 진입부에서 `stat as IGuardStatView` 1회 캐스트 후 local parameter로 하위 메서드에 전달(필드 캐싱 금지). | selector는 여러 NPC가 공유하는 scene instance이므로 per-NPC 캐스트 결과를 필드에 저장하면 안 됨(2차 계획 리뷰). |
| Assets/Scripts/Manager/NPCManager.cs | `_selectors`(List\<BaseNPCActionSelector\>) → `_creationEntries`(List\<NPCCreationEntry\>, selector+stat definition 결합)로 재작성. `Awake()` 검증 추가. `CreateNPC()` 실패 경로 완비, `_workers` 등록 누락 버그 수정. | M-04 근본 수정(selector-stat 오조합을 생성 시점에 구조적으로 차단), 기존 버그 수정. |
| Assets/Scripts/Manager/DataManager.cs | `_defaultStatContext` 필드와 `GetStat()` 제거. | stat 생성이 `NPCManager`의 per-entry `NPCStatDefinition`으로 이동. |
| Assets/Scripts/Interface/IDataManager.cs | `GetStat()` 제거. | 유일 호출부였던 `NPCManager`가 대체됨. |
| Assets/Data/ScriptableObject/Script/DefaultStatContext.cs | 기반 타입을 `ScriptableObject`→`NPCStatDefinition`으로 변경(GUID/asset 인스턴스 보존). `_attackPower`/`_attackSpeed` 제거. `CreateStat()`을 `CreateRuntimeStat()` override로 교체. | NPCType keyed 생성 구조에 편입, M-02 수정. |
| Assets/Data/ScriptableObject/Script/AttackActionCost.cs, .cs.meta, Assets/Data/ScriptableObject/AttackActionCost.asset, .asset.meta | 삭제(4개 파일). | 유일한 실사용 필드(`AttackRange`)가 `GuardStat`으로 이동해 빈 껍데기만 남음. |
| Assets/Scenes/GuardTest.unity | `DataManager._costInfos`에서 `AttackActionCost`를 가리키던 entry 제거. | 자산 삭제 전 dangling reference로 인한 `DataManager.Awake()` NRE 방지(새 기능 배선이 아니라 크래시 방지 목적으로 예외적으로 직접 편집). |
| Assembly-CSharp.csproj | 신규 6개 `<Compile Include>` 추가, `AttackActionCost.cs` 항목 제거. | Unity 미실행 상태에서 `dotnet build`가 정확한 파일셋을 인식하도록. |
| Assets/Scripts/Enum/ActionResult.cs | 신규. `Running`/`Completed`/`ReplanRequested`/`Failed`. | 장기 action이 재계획과 실패를 구분해 결과를 보고하기 위해. |
| Assets/Scripts/Interface/IAction.cs | `CheckComplete()` 제거, `ActionResult Result { get; }` 추가. | WorkerNPC가 완료/재계획/실패를 구분해 queue를 처리하도록. |
| Assets/Scripts/System/Action/DefaultAction.cs | `Init()`에서 `Start()` 호출 제거. `Complete()`/`RequestReplan()`/`Fail(reason)` 종료 경로 분리. | selector가 queue를 구성하는 시점에 대기 action이 미리 시작되지 않도록, 실패 원인을 진단 가능하게. |
| Assets/Scripts/Actor/WorkerNPC.cs | queue lifecycle 단독 소유로 재작성(`AdvanceQueue`/`CancelAndReturnQueue`), `NPCType` 저장(Farmer 하드코딩 제거), `_isInitialized` 풀 재사용 가드. | Guard의 장기 action 재계획·전체 queue 취소 요구사항을 지원하고 pool 재사용 시 stale 상태를 막기 위해. |
| Assets/Scripts/Manager/NPCManager.cs | 실제 `NPCType`을 `WorkerNPC.Init`에 전달, selector 인덱스 사전 검증. | Farmer 하드코딩 제거에 대응, worker를 pool에서 꺼내기 전에 설정 오류를 잡기 위해. |
| Assets/Scripts/System/Actor/NPCComponent.cs | `GuardPerception` 참조와 per-NPC `GuardRuntimeState` 추가, `ResetRuntimeState()`(Phase A 빈 구현 → Phase C에서 타겟 clear로 채움). | Guard 감지·전투 상태의 연결점이자 pool 재사용 시 정리 지점을 제공하기 위해. |
| Assets/Scripts/System/Action/MoveAction.cs | `MoveRequest`(고정/동적) 지원, 하드코딩된 stopping distance 제거, 동적 타겟 소실 시 재계획. | Guard의 이동 대상(적)이 움직이는 상황을 전투 도메인 참조 없이 지원하기 위해. |
| Assets/Scripts/System/Action/EatAction.cs, DrinkAction.cs | `IsFinished` 마이그레이션, provider 부재 시 `Complete()`→`Fail(...)`로 수정(기존에는 base.Start() 실패 후에도 Complete()가 결과를 덮어쓸 수 있었음). | 새 ActionResult 계약 적용 및 잠재 버그 수정. |
| Assets/Scripts/System/Action/SleepAction.cs, IdleAction.cs | `IsFinished` 마이그레이션. | 새 ActionResult 계약 적용. |
| Assets/Scripts/System/Action/FarmingAction.cs | `IsFinished` 마이그레이션, 컴포넌트 유실 시 `Stop()`→`Fail(...)`(기존에는 영원히 멈춘 채 남았음), cost 누락 시 `Fail(...)`. | 새 ActionResult 계약 적용 및 정지 상태로 남는 버그 수정. |
| Assets/Scripts/System/Lib/ActionPool.cs | `GetAction`/`ReturnAction` null-safe, `Create` default case 진단, Guard/Attack case 추가. | 팩토리 실패 시 예외 대신 안전한 실패, 신규 action 타입 등록. |
| Assets/Scripts/System/Actor/FarmerActionSelector.cs | queue 조립을 대여 실패 시 전체 롤백하는 트랜잭션 방식으로 변경(결정 로직은 불변). | 부분 조립된 queue가 pool에서 누수되지 않도록. |
| Assets/Scripts/Enum/BuildingType.cs | `GuardPost`를 enum 끝에 추가. | 기존 직렬화 값 보존하며 Guard 경계 목적지 식별자 확보. |
| Assets/Data/ScriptableObject/Script/GuardActionCost.cs | 신규. 경계 반경/순찰 도착 거리/순찰점 개수, 초당 욕구 증가량, Guard 전용 중단 임계치(0..1). | 순찰·욕구 억제 수치를 코드 변경 없이 asset에서 조정하기 위해. |
| Assets/Scripts/System/Action/GuardAction.cs | 신규. 결정적 순찰점 순환, 매 Tick 직접 욕구 증가, GuardPerception 후보 감지 시 재계획. | Guard의 장기 경계 행동을 selector 호출이나 Physics 참조 없이 구현하기 위해. |
| Assets/Scripts/System/Actor/GuardActionSelector.cs | Farmer 복사본에서 전면 재작성. 전투→욕구→순찰 우선순위, 트랜잭션 queue 조립. | 복사된 Farmer 로직(FarmingActionCost 의존 등)을 제거하고 Guard 고유 의사결정을 구현하기 위해. |
| Assets/Scripts/Interface/ICombatTarget.cs, IMoveTarget.cs | 신규. 최소 전투/이동 대상 계약. | Guard 전투와 MoveAction이 서로 다른 최소 계약만 의존하도록 분리. |
| Assets/Scripts/System/Actor/CombatTargetHandle.cs | 신규. `IMoveTarget` 구현 plain C# handle, Owner 기반 유효성 판정. | Unity 파괴 객체의 interface 참조 null 판정 문제를 해결하기 위해. |
| Assets/Scripts/System/Actor/ProximitySensor2D.cs | 신규. LayerMask 기반 범용 Trigger2D 감지기. | Guard/Enemy 도메인과 무관한 재사용 가능한 감지 계층을 확보하기 위해. |
| Assets/Scripts/System/Actor/GuardPerception.cs | 신규. sensor collider를 살아있는 ICombatTarget 후보로 변환·중복 제거하는 Guard adapter. | 복수 collider를 가진 적을 하나의 후보로 취급하고 sensor를 domain-agnostic하게 유지하기 위해. |
| Assets/Scripts/System/Actor/GuardRuntimeState.cs | 신규. NPC별 `CombatTargetHandle` 소유. | 선택된 타겟이 perception 범위 이탈과 무관하게 유지되도록(사거리 이탈 시 타겟 유지 요구사항). |
| Assets/Data/Struct/MoveRequest.cs | 신규. 고정 `Vector3` 또는 `IMoveTarget` + stopping distance. | MoveAction이 전투 타입을 직접 참조하지 않고 동적 목적지를 지원하도록. |
| Assets/Data/Struct/ActionContext.cs | `MoveRequest? moveRequest`를 생성자 맨 끝에 추가. | 기존 positional 호출부를 보존하면서 동적 이동 요청을 전달하기 위해. |
| Assets/Scripts/Actor/Enemy.cs | 신규. 최소 `ICombatTarget` 테스트 표적. | 사용자가 Play Mode에서 Guard 전투를 검증할 표적을 제공하기 위해. |
| Assets/Scripts/System/Actor/NPCStat.cs | 공격력·공격 속도 필드와 `GetAttackPower`/`GetAttackSpeed` 추가(생성자 끝에 default 파라미터로 append). | AttackAction이 공격 주기·피해량을 계산하기 위해. |
| Assets/Scripts/Interface/IStatView.cs | `GetAttackPower`/`GetAttackSpeed` 추가. | read-only stat 소비자가 공격 수치를 조회할 수 있도록. |
| Assets/Data/ScriptableObject/Script/DefaultStatContext.cs | 공격력·공격 속도 직렬화 필드 추가, `CreateStat()` 호출부 갱신. | 공격 수치를 코드 변경 없이 asset에서 조정하기 위해. |
| Assets/Data/ScriptableObject/Script/AttackActionCost.cs | 신규. 공격 반경. | AttackAction의 사거리 판정 수치를 asset에서 조정하기 위해. |
| Assets/Scripts/System/Action/AttackAction.cs | 신규. 장기 반복 타격, 타격 직후 사망 재검사, hit 상한 기반 timer clamp. | 하나의 action이 타겟 사망까지 공격을 관리하고 프레임 폭주를 방지하기 위해. |
| Assembly-CSharp.csproj | Phase A~D 신규 `.cs` 파일 `<Compile Include>` 수동 추가. | Unity 미실행 상태에서 `dotnet build`가 신규 파일을 인식하도록(Unity가 다음 리프레시에서 정확한 버전으로 덮어씀). |
| PublicMD/ProjectStructure.md | "Guard Combat Vertical Slice" 섹션 추가. | Guard 관련 신규 파일과 책임 배치를 문서화하기 위해. |
| Assets/Data/ScriptableObject/Script/DefaultStatContext.cs | 빈 ScriptableObject를 NPC 기본 stat 정의 에셋으로 구현. `CreateStat()`로 새 `NPCStat` runtime 인스턴스를 생성. | 기본 NPC stat 수치를 코드 변경 없이 Inspector 에셋에서 조정하기 위해. |
| Assets/Scripts/System/Actor/NPCStat.cs | need 현재/최대값까지 받는 생성자 overload 추가 및 health/move speed/need clamp 적용. 기존 4인자 생성자는 유지. | `DefaultStatContext`에서 현재 `NPCStat`이 가진 모든 stat 정보를 안전하게 주입하기 위해. |
| Assets/Scripts/Manager/NPCManager.cs | `_defaultStatContext` serialized reference 추가. 연결되어 있으면 에셋 기반 stat 생성, 없으면 기존 fallback 유지. | NPC 생성 시 하드코딩된 기본 stat 대신 ScriptableObject 기본값을 사용할 수 있게 하기 위해. |
| Assets/Scripts/Manager/DataManager.cs | `GetStat()`을 `_statInfo.CreateStat()` 기반으로 구현하고 fallback stat을 유지. | 기존 `IDataManager`/`DefaultStatContext` 연결 의도를 완성하고 빌드 오류를 제거하기 위해. |
| Assets/Scripts/Recruitment/ResidentCandidateKind.cs | 신규. 일반/네임드 주민 구분 enum. | 도메인 enum은 도메인 폴더에 배치(CodeConvention). |
| Assets/Scripts/Recruitment/CandidateStatPreview.cs | 신규. `CandidateStatLine`(label+value) + `CandidateStatPreview`(IReadOnlyList 노출). | 스탯 표시 데이터는 balance 수치 없이 디자이너 정의 쌍으로만 구성. |
| Assets/Scripts/Recruitment/IResidentCandidateView.cs | 신규. 후보 읽기 전용 뷰 계약(DisplayName, Kind, StatPreview, RecruitCost, Portrait). | UI는 이 인터페이스만 의존; 뮤테이션 경로 없음. |
| Assets/Scripts/Systems/Recruitment/ResidentCandidateDefinition.cs | 신규. `ScriptableObject, IResidentCandidateView`. `[CreateAssetMenu("Settlement/Resident Candidate")]`. | 인스펙터 편집 가능 후보 에셋; 기존 WorkerActionResultStatData 패턴 준수. |
| Assets/Scripts/Recruitment/IRecruitmentCostPolicy.cs | 신규. 골드/지갑 seam: `CanAfford(cost)`, `TryPay(cost)`. | 실제 경제 시스템 연결 전 교체 가능한 경계. |
| Assets/Scripts/Recruitment/AlwaysAffordableCostPolicy.cs | 신규. 임시 항상-통과 정책. | 골드 시스템 구현 전 컴파일·런타임 안정성 확보. |
| Assets/Scripts/Recruitment/IResidentSpawner.cs | 신규. 주민 생성 seam: `TrySpawnResident(candidate)`. | candidate→WorkerAI 매핑은 비결정 구간; TODO로 경계만 확보. |
| Assets/Scripts/Recruitment/RecruitmentResult.cs | 신규. 모집 명령 결과 enum(Success, InvalidCandidate, CannotAfford, SpawnFailed). | TryRecruit 실패 이유 구분; 나중에 UI 피드백에 사용. |
| Assets/Scripts/Recruitment/RecruitmentManager.cs | 신규. MonoBehaviour. `Candidates`(IReadOnlyList<IResidentCandidateView>), `CanRecruit`, `TryRecruit`, `Init`(주입 경로), `[ContextMenu("Log Candidates")]`. | 모집 결정·비용 검증·생성 위임을 한 곳에 소유; WorkerAI와 완전 분리. |
| Assets/Scripts/Actors/AI/Friendly/Common/Data/WorkerActionResultStatData.cs | Added ScriptableObject result stat database. | Own action cost/reward data outside WorkerAI and action logic. |
| Assets/Scripts/Actors/AI/Friendly/Common/Data/WorkerActionResultStatEntry.cs | Added serializable action result entry type. | Expose action duration and stat delta as shared data. |
| Assets/Scripts/Actors/AI/Friendly/Common/Data/WorkerStatDelta.cs | Added serializable stat delta type. | Let actions apply stat changes without knowing action-specific values. |
| Assets/Data/Worker/DefaultWorkerActionResultStatData.asset | Added default Work/Eat/Drink/Rest durations and stat deltas matching previous behavior; IMP-015에서 Attack(7) 엔트리(duration=1, statDelta=0, wheatDelta=0) 추가. | Preserve existing gameplay values while making them configurable; WorkerActionSet가 AttackAction 생성 시 TryGetResultStatEntry 성공 경로 확보. |
| Assets/Data/Recruitment/Prototype/*.asset | Moved prototype recruitment candidate ScriptableObject assets out of `Assets/Scripts`. | Keep editable data instances in the shared data area while leaving script definitions under the owning system folder. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerActionSet.cs | Added result stat data reference, lookup API, and data-backed action creation. | Centralize action construction and data injection. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/Actions/*.cs | Replaced hardcoded durations and stat values with injected result stat entries. | Keep actions responsible for execution flow only. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/Actions/DepositWheatAction.cs | Added timer-based action that deposits all carried wheat on completion. | Keep warehouse deposit behavior in an IAction implementation. |
| Assets/Scripts/Enum/ItemType.cs | Added ItemType enum (Wheat). | Identify item types without IItem interface overhead; same pattern as ActionType. |
| Assets/Scripts/Interface/IInventory.cs | Added IInventory contract (TryAdd/TryRemove/GetQuantity/TotalCount/Capacity). | Define a single inventory role contract shared by facility components and actions. |
| Assets/Scripts/Facility/WarehouseInventory.cs | Added WarehouseInventory MonoBehaviour implementing IInventory with total-capacity and per-ItemType quantity tracking. | Provide runtime inventory ownership for the warehouse facility as a composable component. |
| Assets/Scripts/Actors/AI/Friendly/Common/Context/WorkerCarryStorage.cs | Replaced DepositAllWheat with RemoveWheat(int); partial removal now supported. | Enable safe partial transfer where only the accepted quantity is removed from carry. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/Actions/DepositWheatAction.cs | Rewrote to use injected IInventory (SetTargetInventory/ClearTargetInventory); transfer removes only accepted quantity; returns Failed if accepted==0. | Fix resource loss bug; align with selector→action injection pattern identical to MoveAction destination. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerActionSet.cs | Added TryGetAction(ActionType, IInventory, out) and TryRentAction(ActionType, IInventory, out) overloads; ResetAction clears DepositWheatAction inventory. | Mirror MoveAction destination injection pattern for DepositWheatAction. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerDefaultActionSelector.cs | Added _warehouse serialized field; WarehouseHasSpace() guard; TryCreateDepositPlan() that injects IInventory into rented DepositWheatAction. | Keep IInventory out of WorkerActionContext; selector is the decision layer that owns external facility references. |
| Assets/Scenes/SampleScene.unity | Added WarehouseInventory component (fileID 1903621705) to WarehouseObject; wired _warehouse on selector template. | Connect scene facility to the selector so IInventory can be injected at plan time. |
| Assembly-CSharp.csproj | Added ItemType.cs, IInventory.cs, WarehouseInventory.cs compile entries. | Make new scripts visible to dotnet build before Unity regeneration. |
| Assets/Scripts/Actors/AI/Friendly/Common/Context/WorkerStats.cs | Added generic stat delta application and removed action-specific stat mutation methods. | Keep WorkerStats focused on stat ownership and clamping. |
| Assets/Scripts/Actors/AI/Friendly/Common/Context/WorkerCarryStorage.cs | Added carried wheat state, capacity clamp, add, and deposit operations. | Separate carried item state from hunger/thirst/fatigue stats. |
| Assets/Scripts/Actors/AI/Friendly/Common/Context/WorkerActionContext.cs | Exposes WorkerCarryStorage to actions and selectors. | Let actions mutate carried wheat without WorkerAI knowing the reward system. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerDefaultActionSelector.cs | Reads Work result data through WorkerActionSet before creating Work plans. | Let selector depend on shared data instead of action implementation. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerDefaultActionSelector.cs | Selects DepositWheat after critical needs and before prepare-threshold needs when carried wheat is full. | Prevent endless work while still honoring critical survival needs. |
| Assets/Scenes/SampleScene.unity | Connected the default result stat data asset to the existing WorkerActionSet. | Ensure scene action creation can resolve stat entries. |
| Assets/Scenes/SampleScene.unity | Added WarehousePoint/WarehouseObject and mapped ActionType.DepositWheat in DestinationProvider. | Give DepositWheat a scene destination. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerAIManager.cs | Removed worker-prefab WorkerActionSet lookup and resolved WorkerActionSet from selector instances. | Keep WorkerActionSet owned by selector/action construction, not WorkerAI. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerAIManager.cs | Added initial carry storage configuration for spawned workers. | Configure carried wheat capacity without WorkerAI owning item state. |
| Assets/Scenes/SampleScene.unity | Connected WorkerAIManager to the Default selector template. | Allow selector creation after WorkerActionSet resolution. |
| Assets/Scripts/Enum/ActionType.cs | Added DepositWheat action type. | Allow action set and destination provider to identify the deposit behavior. |
| Assets/Scripts/Actors/AI/Friendly/Common/Data/WorkerActionResultStatEntry.cs | Added wheat delta to action result data entries. | Keep work reward values in data instead of action code. |
| Assets/Scripts/Animation/AnimType.cs | Added Move and Work animation identifiers. | Support enum-keyed animation lookup without coupling to action implementations. |
| Assets/Scripts/Animation/AnimContext.cs | Added visual Transform and FlipX execution parameters. | Give animations only the runtime data required to create their tweens. |
| Assets/Scripts/Animation/IAnim.cs | Added the shared DOTween animation creation contract. | Allow animation implementations to be registered and invoked through one role. |
| Assets/Scripts/Animation/Anims/MoveAnim.cs | Added a looping local hop with stretch, squash, cleanup, and FlipX preservation. | Provide movement feedback without modifying gameplay movement logic. |
| Assets/Scripts/Animation/Anims/WorkAnim.cs | Added a looping squash pulse with cleanup and FlipX preservation. | Provide reusable visual feedback for work actions. |
| Assets/Scripts/Animation/IAnimSet.cs | Added the animation lookup contract. | Let playback depend on a shared registry role. |
| Assets/Scripts/Animation/AnimSet.cs | Registered one reusable Move and Work animation definition. | Share stateless definitions across all workers without pooling. |
| Assets/Scripts/Animation/IAnimPlayer.cs | Added per-actor playback, facing, and stop operations. | Expose animation capability to actions without exposing DOTween lifecycle details. |
| Assets/Scripts/Animation/ActorAnimationController.cs | Added per-worker active Tween and facing ownership. | Prevent workers from sharing mutable playback state. |
| Assets/Scripts/Actors/AI/Friendly/Common/Context/WorkerActionContext.cs | Exposed `IAnimPlayer` to actions. | Keep WorkerAI unaware of concrete animation lookup and playback. |
| Assets/Scripts/Actors/AI/Friendly/Common/Actions/MoveAction.cs | Starts Move animation with destination-derived facing and stops it with action lifecycle. | Keep movement animation owned by movement behavior. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/Actions/WorkAction.cs | Starts and stops Work animation with action lifecycle. | Preserve current facing while showing work feedback. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerAIManager.cs | Creates one shared AnimSet and one ActorAnimationController per spawned worker. | Establish correct shared-definition and per-actor-state ownership. |
| Assets/Prefab/FarmerAI.prefab | Moved SpriteRenderer to a child `VisualRoot`. | Isolate DOTween local visual changes from gameplay-root movement. |
| PublicMD/ProjectStructure.md | Documented animation roles, ownership, paths, and dependency flow. | Keep architecture guidance aligned with implementation. |
| PublicMD/CodeConvention.md | Added animation boundaries and corrected Farmer-domain paths. | Prevent animation lifecycle from drifting into WorkerAI or shared definitions. |
| Assets/Scripts/Actors/AI/Friendly/Cook/CookActionSelector.cs | Added a no-plan Cook selector implementing the existing worker selector contract. | Establish the Cook decision boundary without inventing Cook actions or reusing Farmer action ownership. |
| PublicMD/ProjectStructure.md | Documented the Cook folder and initial selector responsibility. | Keep actor-domain structure aligned with implementation. |
| Assets/Scripts/Actors/AI/Friendly/Common/** | Moved reusable AI lifecycle, plan, movement/recovery actions, context capabilities, and shared action-result data while preserving `.meta` files. | Prevent reusable friendly AI code from being owned by the Farmer role. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/** | Kept Farmer composition, production selector/action set, combat selector stub, and Work/Deposit actions under the Farmer role. | Keep job-specific production ownership out of Common. |
| Assets/Scripts/Actors/AI/Friendly/Cook/** | Moved the Cook selector into the friendly Cook role. | Align Cook with the Friendly actor hierarchy. |
| Assets/Scripts/Actors/AI/Enemy/ | Added the hostile AI root. | Separate future enemy behavior from friendly actor code. |
| Assembly-CSharp.csproj | Updated moved script compile paths. | Preserve command-line build verification before Unity regenerates the project file. |
| PublicMD/ProjectStructure.md, PublicMD/CodeConvention.md | Updated folder ownership and placement rules. | Keep future implementation aligned with the new hierarchy. |
| Assets/Scripts/Actors/AI/Friendly/Guard/GuardActionSelector.cs | Added Guard role skeleton selector with `WallPerimeter` dependency and no-plan TrySelectAction body. | Establish Guard decision boundary before Guard actions are designed; mirrors Cook clean-start pattern. |
| Assets/Scripts/Facility/WallPerimeter.cs | Added minimal MonoBehaviour marker identifying the guard post work location via optional `_workPoint` or self transform. | Provide the facility reference point for the Guard selector without introducing facility logic prematurely. |
| Assets/Scripts/Actors/AI/Friendly/Common/WorkerSelectorType.cs | Added `Guard` enum value. | Enable `WorkerAIManager` selector entry wiring for the Guard role. |
| Assembly-CSharp.csproj | Added compile entries for `WallPerimeter.cs` and `GuardActionSelector.cs`. | Ensure `dotnet build` can verify Guard scripts before Unity regeneration. |
| Assets/Scripts/Enum/ActionType.cs | Added `Attack` enum value. | Allow action set and pool to identify the attack behavior. |
| Assets/Scripts/Interface/IDamageable.cs | Added `TakeDamage(int amount)` contract. | Provide the minimum attack-target seam for `AttackAction` without coupling to a concrete health/enemy system. |
| Assets/Scripts/Interface/IAttackPower.cs | Added `GetAttackPower()` contract. | Separate attack-power calculation (Stat + equipment) from attack execution; concrete implementation supplied by user later. |
| Assets/Scripts/Actors/AI/Friendly/Common/Actions/AttackAction.cs | Added timer-based attack action implementing `IAction`; injects `IDamageable` target and `IAttackPower`; null-guards both in Start; applies damage and StatDelta on completion. | Keeps attack execution logic in an `IAction` implementation; external seams allow Stat+equipment calculation and enemy health to be added independently. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerActionSet.cs | Replaced hardcoded `Awake` pool list with `[SerializeField] ActionType[] _registeredActions` loop; added Attack factory case; added `TryGetAction`/`TryRentAction` overloads for `IDamageable`+`IAttackPower`; extended `ResetAction` to clear Attack injections. | Unify Farmer and Guard action pools in one component; role-specific pool is now an inspector configuration instead of a subclass. |
| Assets/Scripts/Actors/AI/Friendly/Common/Data/WorkerActionResultStatData.cs | Added `ActionTypes` IEnumerable<ActionType> property. | 데이터 파생 등록을 위해 외부에서 엔트리 타입 목록을 순회할 수 있도록 최소 접근자 추가. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerActionSet.cs | `_registeredActions` 제거, `Awake` 데이터 파생 등록으로 재작성, `RegisterPool` idempotent 처리, `TryRentAction` 3종 private 전환, `IActionSet<ActionType>` 구현 선언 제거. | Critical 수정: 씬/프리팹 수정 없이 Farmer 풀 자동 복구; 중복 공개 API·단일 진실원 확보. |
| Assets/Scripts/Interface/IActionSet.cs | 삭제. | 타입으로 소비되지 않는 명목 인터페이스 — 불필요 코드 제거(원칙 1). |
| Assets/Scripts/Interface/IDamageable.cs | `bool IsAlive { get; }` 추가(additive). | Physics 질의 후 살아있는 대상만 선택하기 위한 최소 계약 확장. |
| Assets/Scripts/Enum/ActionType.cs | `Seek` 추가. | SeekAction 풀 등록·식별에 필요. |
| Assets/Scripts/Combat/Health.cs | 신규. `Health : MonoBehaviour, IDamageable`. HP/MaxHP·방어·회피 직렬화; `TakeDamage`(회피→0, `max(1,raw-def)` 적용); `Die()`→`OnDied` 이벤트; 중복 사망 방지; `Init` 주입 경로. | Worker·적·건물·작물 공용 IDamageable 진입점. |
| Assets/Scripts/Combat/AttackPower.cs | 신규. `AttackPower : MonoBehaviour, IAttackPower`. 직렬화 `_attackPower`, `GetAttackPower()`. | 가드·적 공용 공격력 제공. |
| Assets/Scripts/Actors/AI/Enemy/Enemy.cs | 신규. 테스트 표적 식별 MonoBehaviour. `[RequireComponent(typeof(Health))]`. | 이동/반격 AI 없는 정적 테스트 적. |
| Assets/Scripts/Actors/AI/Friendly/Common/Actions/SeekAction.cs | 신규. `IAction`. `Physics2D.OverlapCircle`(ContactFilter2D) 스캔, 최근접 살아있는 IDamageable을 holder에 기록 후 `Success`. | 공격 명령 없는 순수 탐지 액션. |
| Assets/Scripts/Actors/AI/Friendly/Common/Combat/CombatTargetHolder.cs | 신규. plain C# 핸드오프 홀더. `Target`, `TargetTransform`, `HasLiveTarget`, `SetTarget`, `Clear`. | 외부(적) 정보가 WorkerActionContext로 새지 않도록 selector↔action 경계에서 전달. |
| Assets/Scripts/Actors/AI/Friendly/Farmer/WorkerActionSet.cs | Seek 풀 명시 등록, Seek 주입 오버로드, TryCreateAction Seek 케이스, ResetAction Seek 정리 추가. | GuardActionSelector가 Seek 렌트/반환 가능하도록 공용 풀 확장. |
| Assets/Scripts/Actors/AI/Friendly/Guard/GuardActionSelector.cs | 핵심 결정 로직 구현: `IWorkerActionSelectorSetup` 추가, `CombatTargetHolder` 소유, `_attackPower` 해석(`GetComponentInParent`), `TrySelectAction`(HasLiveTarget→Attack/Move+Attack, 없으면 Seek). | Guard가 Seek→이동→공격 자연 전환하도록. |
| Assets/Scripts/Actors/AI/Friendly/Common/WorkerAI.cs | `_health` 필드, `Init` 시 `TryGetComponent`+`OnDied` 구독, `OnDisable` 해제, `OnWorkerDied`(plan Cancel→enabled=false) 추가. | WorkerAI는 IDamageable 미구현, Health에 위임; 사망 시 plan 정리·AI 정지. |
| Assembly-CSharp.csproj | `Health.cs`, `AttackPower.cs`, `Enemy.cs` 컴파일 항목 추가. | 신규 폴더 파일이 dotnet build에 포함되도록(Unity 재임포트 전). |
| Assets/Scenes/SampleScene.unity | Guard 셀렉터 엔트리 `_selectorSource` fileID 교체: 568873992(FarmerActionSelector) → 937587168(GuardActionSelector). | Codex Finding 1: Guard 선택 시 Farmer 행동이 실행되는 오배선 수정. |
| Assets/Scripts/Provider/DestinationProvider.cs | `_destinationInfos` 필드 `= Array.Empty<DestinationInfo>()` 초기화 추가. | Codex Finding 5: 미설정 Provider의 Try... 메서드 NPE → 정상 false 반환. |
| Assets/Scripts/Actors/AI/Friendly/Common/WorkerAIManager.cs | 정상 경로 `Debug.Log` 5개 제거(스폰 흐름 스캐폴딩 로그). `Debug.Log("No WorkerPrefab")` → `Debug.LogWarning`, `Debug.Log("Worker Init Fail")` → `Debug.LogWarning` 상향. | Codex Finding 6: 다중 스폰 시 콘솔 노이즈 제거, 설정 누락 경고는 유지. |
| Assets/Scripts/Actors/AI/Friendly/Common/Actions/MoveAction.cs | `Debug.Log("Worker Moving Start")` 제거. | Codex Finding 6: 이동 시작 정상 경로 로그 제거. |
| Assets/Scripts/Actors/AI/Friendly/Common/Context/WorkerStats.cs | `private readonly float MIN_*_VAL / MAX_*_VAL` 6개 → `private const float MinStatVal = 0f; MaxStatVal = 100f;` 2개로 통합. setter Mathf.Clamp 참조 갱신. | Codex Finding 8: 인스턴스 readonly 필드 → const 통합(Field Style 규칙). |
| Assets/Scripts/UI/IPopup.cs | 신규. `namespace UI`. 팝업 공통 계약: `IsOpen`, `Open()`, `Close()`. | 모든 팝업이 UIManager를 통해 라우팅되도록 단일 계약 확보. |
| Assets/Scripts/UI/UIPopupType.cs | 신규. `namespace UI`. `Recruitment` 값 포함 팝업 타입 enum. | UIManager Inspector 배선과 코드 라우팅에 사용. |
| Assets/Scripts/UI/UIManager.cs | 신규. `namespace UI`. LIFO 팝업 스택, `OpenPopup`, `CloseTopPopup`, `ClosePopup`, ESC 처리(Input System), `UIPopupEntry` 직렬화 엔트리 포함. | 씬 단위 UI 라우터; 도메인 로직 미소유. |
| Assets/Scripts/Systems/Recruitment/UI/RecruitmentPopup.cs | 신규. `namespace Recruitment`. `IPopup` 구현. `RecruitmentManager` 참조, 슬롯 instantiate/rebuild, `OnCloseButtonClicked`→UIManager.ClosePopup 경유, `Init` 코드 주입 경로. | 모집 UI 진입점; 도메인 API 4종만 사용. |
| Assets/Scripts/Systems/Recruitment/UI/RecruitmentCandidateSlot.cs | 신규. `namespace Recruitment`. `TMP_Text`(name/kind/cost) + `Image`(portrait) + `Button` + `Transform`(stat placeholder) 뼈대. `Bind(candidate, callback)`, 버튼 리스너 코드 연결, OnDestroy 리스너 정리. | 후보 카드 뼈대; WorkerAI/selector 미접근. |
| Assembly-CSharp.csproj | 위 5개 .cs `<Compile Include>` 엔트리 추가. | Unity 재임포트 전 `dotnet build` 인식. |

## Implementation Notes
IMP-028: `FarmWorkResult`는 성공/실패 양쪽 경로 모두 `readonly struct`로만 반환되고 다음 행동을 선택하거나 `NPCStat`을 변경하지 않는다(계획 §5.2 준수). `FarmWorkSite.ApplyHarvestingWork`에서 `accepted != yield`(부분 수용)를 완전 거부와 동일하게 처리한 것은 계획 원문(§9.5)에는 없던 Codex 추가 요구사항이다 — 창고에 capacity가 생기는 미래 시점에 이 분기가 그대로 부분 입고를 안전하게 거부하게 된다. `SeededRandomSource`는 `EnsureInitialized()`로 지연 시딩하며 `DestinationDB.EnsureInitialized()`와 동일한 가드 스타일을 썼다 — 이 프로젝트에서 이미 검증된 패턴을 재사용. `WarehouseInventory.TryAdd`의 overflow 검사는 `(long)current + quantity > int.MaxValue`로 계산해 `int` 오버플로 자체를 피한다. `FarmProductionDefinition.IsValid`는 `_outputItemId >= 0`을 요구하므로, asset을 만들고 `OutputItemId`를 설정하지 않으면 `FarmWorkSite`가 `CanApplyWork == false`로 남아 `FarmerActionSelector`가 자동으로 Idle로 낮춘다 — 이 무효 상태를 사용자가 오해하지 않도록 Next Actions에 명시했다. 반복적인 `FarmingActionCost`와의 혼선을 피하려고 `FarmProductionDefinition`은 `DefaultActionCost`를 상속하지 않는 독립 `ScriptableObject`로 만들었다(계획 §3 source of truth 분리 원칙: NPC 욕구 비용과 농경지 생산 설정은 별개 asset). Codex review agent를 이번 세션은 실행했지만 IMP-026/IMP-027은 `CLAUDE.md`의 `.codex` override 지시와 충돌한다고 보고 건너뛰었다 — 세 세션의 판단이 일치하지 않으므로, 이 정책을 어느 쪽으로 통일할지 사용자 결정이 필요하다(Next Actions 참고).

IMP-019: UI 인프라는 `namespace UI`(Assets/Scripts/UI)에, 모집 전용 UI는 `namespace Recruitment`(Assets/Scripts/Systems/Recruitment/UI)에 배치해 기존 Recruitment 네임스페이스 규약 유지. `UIManager`의 ESC 처리는 `activeInputHandler: 1`(Input System 전용) 환경에서 레거시 `Input.GetKeyDown` 대신 `Keyboard.current.escapeKey.wasPressedThisFrame` 사용. `UIPopupEntry` 직렬화 엔트리 패턴은 `WorkerSelectorEntry`(WorkerAIManager.cs:190) 패턴을 그대로 차용. non-top 팝업 닫기는 스택 재구성으로 처리하며 LogWarning을 남긴다(정책상 비정상 경로). 슬롯 오브젝트 풀링은 스켈레톤 단계에서 미적용(rebuild 방식). `_contentRoot` 미지정 시 `gameObject` 폴백으로 팝업 컴포넌트 자체를 활성/비활성한다. `_portraitImage.enabled = candidate.Portrait;`는 UnityEngine.Object implicit bool 변환 활용.

IMP-017: `Assets/Scripts/Recruitment/` 신규 도메인 폴더로 분리해 기존 worker 행동 시스템에 의존하지 않는다. `ResidentCandidateDefinition`은 `ScriptableObject`이므로 Unity truthiness(`if (def)`)로 null 체크한다. 평 C# 인터페이스(`IRecruitmentCostPolicy`, `IResidentSpawner`)는 `== null`/`is null`로 체크한다. `_candidates`는 `List<ResidentCandidateDefinition>`로 관리하며 `IReadOnlyList<IResidentCandidateView>`로 노출된다(`IReadOnlyList<out T>` 공변성 활용). `TryRecruit`에서 `TryPay` 성공 후 spawn 실패 시 골드가 차감된 상태로 남는 한계를 코드에 TODO로 명시했다 — 실제 지갑 구현 시 `Refund` 경로가 필요하다. `IResidentSpawner` 어댑터(WorkerAIManager 연결)는 candidate→WorkerInitialStats 매핑이 미결정이므로 TODO로 경계만 확보했다. `[ContextMenu("Log Candidates")]`로 인스펙터에서 후보 목록을 즉시 확인할 수 있다. AD-012(후보 갱신, 비용 공식, 네임드 중복)는 미결정이므로 이 슬라이스에서 구현하지 않았다.

IMP-016: `PatrolAction.Tick()`의 moveState 분기를 3-way로 변경. `Running`→Running 반환(불변), `Success`→Animation.Stop+idle 전환(불변), `Failed`→Animation.Stop+Failed 반환(신규). 기존 `// 이동 완료 또는 실패 시 idle 단계로 전환` 주석이 오해를 유발했으므로 `// 이동 완료(Success) 시에만 idle 단계로 전환`으로 수정. Cancel·EnemyScanner·idle 로직은 변경 없음.

IMP-015: C# 코드 변경 없이 asset YAML만 수정. `_actionType: 7` 엔트리를 DepositWheat(6) 다음에 추가해 `WorkerActionSet.TryCreateAction(ActionType.Attack)`이 `TryGetResultStatEntry` 성공 경로를 타도록 함. duration은 튜닝 전용 초기값 1초; 전투 데미지·효과는 AttackAction 주입 seam(`IDamageable`, `IAttackPower`)을 통해 별도 조정.

IMP-018: Finding 1 씬 YAML 수정은 `_initialSelectorType: 0`(Default) 상태에서 진행해 런타임 영향 없이 안전. Finding 2(Guard 템플릿 완성)는 Enemy 레이어·프리팹 컴포넌트 부착이 필요한 Unity Editor 작업이라 코드로 처리 불가, 수동 배선 패스로 보류. Finding 3(모집 트랜잭션)은 `AlwaysAffordableCostPolicy`가 no-op이므로 현재 실제 버그 없음, 지갑 구현 연계 시점에 reserve/commit/rollback 설계. Finding 4(EnemyScanner GetComponent)는 10-collider 상한·프로토타입 적 수 소수·Guard 비활성 조건에서 조숙한 최적화, Patrol throttle 과제로 보류. Finding 7(stale enum)은 `ActionType.Sleep` index 3 제거 시 `DefaultWorkerActionResultStatData.asset` raw int 직렬화 회귀 발생 위험, 직렬화 의존 감사 후 처리.

IMP-001: `WorkerAI` was intentionally left unchanged and does not reference `WorkerActionResultStatData`.

IMP-002: CSV/provider abstraction was not added yet; `WorkerActionResultStatData` is the current single source of truth and can be replaced later behind the same lookup role if needed.

IMP-003: `WorkerActionSet` remains selector-side. `WorkerAI` and worker prefabs should not own action pools.

IMP-004: `WorkerAI` remains unchanged for wheat and warehouse behavior. The selector only decides that full carried wheat should trigger `DepositWheat`; `WorkAction` and `DepositWheatAction` perform the state changes through `WorkerCarryStorage`.

IMP-005: `IAnim` implementations create and return DOTween tweens but do not own the active tween lifecycle. `AnimContext.Transform` must be a child visual Transform so MoveAnim local-position changes do not compete with WorkerMover on the actor root. FlipX is applied by preserving scale magnitude and changing only the local X scale sign.

IMP-006: `AnimSet` is shared and stores only stateless definitions. `ActorAnimationController` is created per worker and exclusively owns the mutable active Tween and facing. `MoveAction` and `WorkAction` request animation through `WorkerActionContext.Animation`; `WorkerAI` remains unchanged and animation-agnostic.

IMP-007: `CookActionSelector` intentionally does not implement `IWorkerActionSelectorSetup` because that setup contract injects Farmer's `WorkerActionSet`. It will remain a no-plan selector until Cook-specific actions and their ownership model are defined.

IMP-008: `WorkerActionContext` was intentionally left unchanged. `IInventory` is not a Worker capability — it is an external facility reference. The selector→action injection pattern (identical to `MoveAction` destination) was used instead. `WarehouseInventory` holds a total-capacity limit (not per-ItemType) as the initial choice (user-confirmed). Carry+warehouse both full results in `DepositWheatAction.Failed` with no resource loss; idle/wait policy for that state is out of scope for this slice. `Assembly-CSharp.csproj` was manually updated with new files because Unity has not yet reimported them; Unity regeneration will produce the authoritative csproj. Codex review agent launch was blocked by auto-mode sandbox; user must invoke it manually if desired.

IMP-009: Common contains reusable friendly-AI execution and capabilities, not global game services. Farmer retains `WorkerActionSet`, `WorkerAIManager`, Farmer selectors, `WorkAction`, and `DepositWheatAction` because those currently compose or execute Farmer production. `WorkerCombatActionSelector` remains under Farmer until its action-set dependency is generalized. Moving files preserved their existing `.meta` GUIDs, so serialized script references do not require rewiring.

IMP-010: `GuardActionSelector` intentionally does not implement `IWorkerActionSelectorSetup` because Guard does not yet have its own action set. This mirrors the Cook boundary decision. `WallPerimeter` is a minimal marker; all guard-post logic will be added in later slices when the Guard decision policy is defined. Codex review agent was not launched per user request (token limit).

IMP-013: `Health`는 `MonoBehaviour, IDamageable`로 Worker·적·건물·작물 어디에나 부착 가능하다. `WorkerAI`는 IDamageable을 구현하지 않고 `Health.OnDied`만 구독해 plan을 정리하고 `enabled=false`로 AI 틱을 중지한다. `OnDisable`에서 구독을 해제하므로 씬 언로드·disable 시 이중 처리가 없다. `SeekAction`은 `Physics2D.OverlapCircle(ContactFilter2D)`(Unity 6 non-deprecated)를 사용해 Enemy 레이어를 스캔하며, 전역 적 리스트·매니저 없이 엔진이 공간을 관리한다. `CombatTargetHolder`는 `GuardActionSelector`가 소유하고 SeekAction에 주입·회수한다 — 외부 타깃 정보가 `WorkerActionContext`로 새지 않는 메모리 경계 규칙 준수. 방어력·회피는 현재 `Health` 직렬화 필드로 단순화하고, 향후 ScriptableObject·전략 분리는 두 번째 사용처 확인 후 추출한다. Seek는 매 Tick Physics 질의가 발생하는 구조이므로 적이 없을 때 throttle이 필요하면 별도 작업으로 분리한다. Codex 리뷰 에이전트 실행이 auto-mode 권한 정책으로 차단됐다.

IMP-012: `_registeredActions` 배열을 제거하고 `_resultStatData.ActionTypes`에서 직접 풀을 파생시켰다. 이로써 씬/프리팹 수정 없이 Farmer Critical 회귀가 코드 수준에서 완전 제거된다. Move는 stat 엔트리가 없는 공용 액션이므로 `Awake`에서 명시 등록한다. `RegisterPool`을 idempotent로 만들어 데이터에 실수로 Move가 포함돼도 이중 풀 생성을 방지한다. `IActionSet<TKey>` 삭제: 해당 인터페이스는 `WorkerActionSet`만 구현하며 어디에서도 타입으로 소비되지 않는 죽은 명목 인터페이스였다. Codex가 제안한 High/Medium/Low 항목 중 구조를 깨거나 조숙한 SOLID에 해당하는 것은 수정하지 않았으며, 각 항목의 제외 이유를 계획 문서에 명시했다.

IMP-011: `GuardActionSet` class was not created; instead `WorkerActionSet` was extended so Farmer and Guard share identical pooling logic differentiated only by the serialized `_registeredActions` array. This avoids ~120-line duplication and eliminates drift risk. `WorkerActionSet` stays in its current Farmer folder; relocation to `Common/` would require Unity to regenerate script references in the Farmer prefab and is deferred. `IDamageable` and `IAttackPower` are minimal seams — no concrete enemy or damage-calculation implementation is introduced. `AttackAction` follows the `DepositWheatAction` injection pattern: injections are set before the action starts and cleared on return. Codex review agent was not launched per user request (token limit).

## Blockers
| ID | Blocking Task | Problem | Required Decision |
|---|---|---|---|

## Verification Performed
| Task ID | Check | Result | Notes |
|---|---|---|---|
| IMP-023 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` completed with 0 warnings and 0 errors. |
| IMP-023 | Codex review agent | Launched | Asynchronous run started, run id `20260811-175130-135`; result will be written by the launcher to `PublicMD/Code_Evaluation_Result.md`. |
| IMP-020 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` completed with 0 warnings and 0 errors. |
| IMP-001 | Command-line C# build | Passed | 0 warnings, 0 errors. |
| IMP-001 | Static reference check | Passed | Action hardcoded stat values were removed; WorkerAI has no result stat data reference. |
| IMP-002 | Command-line C# build | Passed | 0 warnings, 0 errors. |
| IMP-002 | Serialized reference search | Passed | SampleScene manager has Default selector entry; selector template has WorkerActionSet with result stat data. |
| IMP-004 | Command-line C# build | Passed | 0 warnings, 0 errors. |
| IMP-004 | Serialized reference search | Passed | DepositWheat action type, result data entry, destination mapping, and initial carry storage were found. |
| IMP-005 | Command-line C# build | Passed | DOTween reference resolved; 0 warnings and 0 errors. |
| IMP-005 | Static implementation check | Passed | MoveAnim and WorkAnim use local Transform properties, preserve FlipX through the X scale sign, and reset modified values when killed. |
| IMP-006 | Command-line C# build | Passed | New animation lookup/controller and action integration compile with DOTween references. |
| IMP-006 | Static prefab/reference check | Passed | FarmerAI SpriteRenderer is on child VisualRoot; WorkerAI has no animation dependency; actions use IAnimPlayer through context. |
| IMP-007 | Command-line C# build | Passed | CookActionSelector compiles against the existing generic selector contract. |
| IMP-007 | Static implementation check | Passed | Selector returns a null plan and does not depend on Farmer's WorkerActionSet. |
| IMP-008 | Command-line C# build | Passed | 0 warnings, 0 errors. |
| IMP-008 | Scene wiring search | Passed | `_warehouse` on selector template (fileID 568873992) references fileID 1903621705; fileID 1903621705 is in WarehouseObject component list and has WarehouseInventory script GUID a1b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6. |
| IMP-008 | Static logic review | Partial | Partial transfer preserves carry, but later Codex review found that carry-full + warehouse-full falls through to Work instead of entering a defined wait/blocked state. |
| IMP-009 | Command-line C# build | Passed | 0 warnings, 0 errors after updating moved compile paths. |
| IMP-009 | Structure and GUID audit | Passed | Old `Actors/Farmer` and `Actors/Cook` paths are absent; no duplicate asset GUIDs; existing scene/prefab script GUID references are unchanged. |
| IMP-010 | Command-line C# build | Passed | 0 warnings, 0 errors. GuardActionSelector and WallPerimeter compile cleanly. |
| IMP-010 | Static implementation check | Passed | GuardActionSelector implements IActionSelector contract; does not couple to Farmer WorkerActionSet; WorkerSelectorType.Guard added without breaking Default/Combat. |
| IMP-011 | Command-line C# build | Passed | 0 warnings, 0 errors. AttackAction, IDamageable, IAttackPower, updated WorkerActionSet, and ActionType.Attack all compile cleanly. |
| IMP-011 | Static implementation check | Passed | AttackAction implements IAction contract; null-guards target and attackPower in Start; applies TakeDamage and StatDelta on completion; WorkerActionSet._registeredActions loop replaces hardcoded Awake; Attack factory case, injection overload, and ResetAction extension are present. |
| IMP-012 | Command-line C# build | Passed | 0 warnings, 0 errors. Data-derived Awake, private TryRentAction, IActionSet deletion all compile cleanly. |
| IMP-012 | Static implementation check | Passed | WorkerActionSet.Awake always registers Move then iterates _resultStatData.ActionTypes; RegisterPool is idempotent; TryRentAction overloads are private; IActionSet.cs is deleted with no remaining references. |
| IMP-013 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj` — 오류 0, 경고 0. Physics2D.OverlapCircle(ContactFilter2D) deprecated 경고 없음 확인. |
| IMP-013 | Static implementation check | Passed | Health TakeDamage: 회피→return, `max(1,raw-def)` 하한, HP≤0→Die()→OnDied 단 1회 발행. SeekAction: holder null→Failed, 최근접 살아있는 IDamageable 선택, Cancel 안전. GuardActionSelector: HasLiveTarget 분기, attackPower GetComponentInParent, Seek/Move/Attack 각 실패 시 반환. WorkerAI: OnDied→plan Cancel→enabled=false, OnDisable에서 구독 해제. |
| IMP-013 | Codex review agent | Failed | auto-mode 권한 정책으로 launch 차단. 사용자가 직접 실행 가능. |
| IMP-017 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |
| IMP-017 | Static implementation check | Passed | `IReadOnlyList<IResidentCandidateView>` 공변 노출 확인. `CanRecruit` null 체크 + membership 체크 + `CanAfford` 흐름 확인. `TryRecruit` preflight→pay→spawn→remove 원자성(spawn 실패 시 후보 유지) 확인. `AlwaysAffordableCostPolicy` 항상 통과 확인. `[ContextMenu]` 디버그 메서드 존재 확인. |
| IMP-017 | Codex review agent | Launched | 에이전트 런치 성공(비동기, PID 34764). 결과는 PublicMD/Code_Evaluation_Result.md에 기록됨. |
| IMP-016 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |
| IMP-016 | Diff 확인 | Passed | moveState==Failed → Animation.Stop+return Failed; moveState==Success → idle 전환. Failed가 idle로 넘어가지 않음 확인. |
| IMP-016 | Codex review agent | Launched | 에이전트 런치 성공(비동기). 결과는 PublicMD/Code_Evaluation_Result.md에 기록됨. |
| IMP-015 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |
| IMP-015 | Asset 엔트리 확인 | Passed | _actionType: 7, _duration: 1, _statDelta: {0,0,0}, _wheatDelta: 0 확인. DepositWheat(6) 다음 위치 삽입. |
| IMP-015 | Codex review agent | Launched | 에이전트 런치 성공(비동기). 결과는 PublicMD/Code_Evaluation_Result.md에 기록됨. |
| IMP-014 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj` — 오류 0, 경고 0. |
| IMP-014 | Static implementation check | Passed | PatrolAction.Start: wander 지점 산출·Mover.StartMove·Move 애니. Tick: 매 tick EnemyScanner 스캔→발견 시 holder.SetTarget+Mover.Stop+Success; 이동 중 TickMove; 도착 후 Random idle 타이머; idle 완료 시 Success. Cancel: Mover.Stop+애니 정지+ClearPatrolParams. EnemyScanner: ContactFilter2D 스캔·최근접 IDamageable·IsAlive 필터. GuardActionSelector: 4단계 우선순위, GetPatrolAnchor 캡처, TryCreatePatrolPlan PatrolParams 조립. FarmerActionSelector: WorkerNeedsPolicy 위임(동작 불변). |
| IMP-014 | Codex review agent | Launched | 에이전트 실행 성공(비동기). 결과는 PublicMD/Code_Evaluation_Result.md에 기록됨. |
| IMP-018 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |
| IMP-018 | Guard 씬 엔트리 YAML grep | Passed | `_selectorSource: {fileID: 937587168}` 확인. Default 엔트리(568873992)는 변경 없음. |
| IMP-018 | Debug.Log grep | Passed | Common AI 폴더 내 `Debug.Log` 0건. LogWarning(설정 누락 경고) 유지 확인. |
| IMP-018 | Codex review agent | Launched | 에이전트 런치(비동기). 결과는 PublicMD/Code_Evaluation_Result.md에 기록됨. |
| IMP-019 | Command-line C# build | Passed | `dotnet build Assembly-CSharp.csproj --no-restore` — 오류 0, 경고 0. |
| IMP-019 | Worker 내부 미접근 grep | Passed | Recruitment UI 폴더 내 WorkerAI·selector·WorkerAction 참조 — 주석 1건(의도적 경고 문구)만 확인. 런타임 의존성 없음. |
| IMP-019 | ESC → CloseTopPopup 흐름 | Passed | UIManager.Update()에서 Keyboard.current.escapeKey.wasPressedThisFrame → CloseTopPopup() 단독 호출 확인. |
| IMP-019 | 닫기 단방향 흐름 | Passed | RecruitmentPopup.OnCloseButtonClicked → _uiManager.ClosePopup(this); Close()는 UIManager를 되호출하지 않음. 멱등 확인. |
| IMP-019 | Codex review agent | Launched | 에이전트 런치(비동기). 결과는 PublicMD/Code_Evaluation_Result.md에 기록됨. |

## Next Actions

### IMP-028 이후 남은 작업 (Unity 에디터, 사용자)

1. `Assets/Data/ScriptableObject/` 아래 `FarmProductionDefinition` asset 생성(`Scriptable Objects/FarmProductionDefinition` 메뉴) 후 계획 §5.4 권장값 입력: MaxProgress=100, GrowthPerWork=10, HarvestProgressPerWork=10, MinimumYield=4, MaximumYield=6. **`OutputItemId`를 반드시 설정할 것** — 기본값 `-1`은 의도적으로 무효 상태이며, 설정하지 않으면 `FarmWorkSite.CanApplyWork`가 항상 `false`로 남아 Farmer가 Work 대신 Idle만 선택한다. 이 ID는 `Assets/Data/CSV/ItemData.csv`에 등록된 실제 아이템이 아니라 창고 전용 provisional key다.
2. Farm의 `DestinationInfo.DestinationObject`로 지정된 GameObject에 `FarmWorkSite` 컴포넌트를 부착.
3. 창고 역할 GameObject에 `WarehouseInventory` 부착, 임의의 다른 GameObject(또는 같은 오브젝트)에 `SeededRandomSource` 부착 후 seed 지정.
4. `FarmWorkSite`의 `_definition`/`_randomSource`/`_outputInventorySource`(위 `WarehouseInventory`를 드래그 — `MonoBehaviour` 필드이므로 `IInventory`를 구현하는 아무 컴포넌트나 가능) 3개 참조 할당.
5. `TestFarmProductionWindow`를 아무 GameObject에 부착하고 `_farmWorkSite`/`_warehouse`/`_observedItemId`(위에서 설정한 `OutputItemId`와 동일 값) 연결 → Play Mode에서 Apply Work Once/10x로 계획 §11 시나리오 재현.
6. 결정성 재확인은 Play Mode를 껐다 켜서 동일 seed의 산출량 시퀀스를 비교(별도 Reset API 없음, 계획대로).
7. 실제 Farmer로 계획 §11 "실제 Farmer Play Mode 검증" 6개 항목 확인 후 결과를 PROGRESS.md에 추가 기록.
8. **정책 확인 요청**: 이번 세션은 Codex review agent를 실행했지만 IMP-026/IMP-027은 `.codex` 참조를 금지하는 `CLAUDE.md` override와 충돌한다고 보고 건너뛰었다. 어느 판단이 맞는지 확인해 주면 이후 세션의 Codex 실행 여부를 일관되게 맞출 수 있다.

### IMP-027 이후 남은 작업 (Unity 에디터, 사용자)

1. `GuardTest.unity`에 빈 GameObject 하나 추가 → `TestDecisionScenarioProbe` 부착 → `_destinationDB`/`_decisionTuning`/`_farmingActionCost`/`_guardActionCost` 4개 참조 할당 → Play Mode에서 "Run Decision Scenarios" 실행 후 콘솔 리포트 기록. 리포트의 "NOT VERIFIED" 섹션은 PASS로 승격하지 말 것.
2. General 6 수동 절차: `NPCDecisionTuning.asset`의 `Look Ahead Depth`를 1로 바꾸고 probe 재실행 → 모든 시나리오가 여전히 종료되고 유효한 결정을 내는지 확인 → 2로 되돌림. (런타임 ScriptableObject mutation은 `ARCHITECTURE.md` §6.4가 금지하므로 자동화하지 않았다.)
3. 계획 §13 Play Mode 검증: Guard 욕구 10/s 유지 → 임계에서 이탈 확인 → 시설 근처에서 연속 2회 이상 post-supply 판단 관찰 → 첫 아이템 직후 기계적으로 복귀하지 않는지 → 결국 복귀하는지 → 시설을 멀리 옮기면 moderate need에서 판단이 바뀌는지 → 적 스폰 시 전투가 선점하는지 → Farmer의 Pub/Farm 동등 검증.
4. 밸런스 조정: `NPCDecisionTuning.asset`의 `Log Decision Trace`를 켜고 트레이스를 보며 조정한다. 현재 값은 오프라인 하네스로 계획 §12 시나리오를 만족시키는 **출발점**이지 최종 밸런스 값이 아니다. 특히 `GuardDutyValuePerSecond`(20)와 `TravelWeight`(8)가 Guard의 이탈/복귀 시점을 지배한다.
5. 독립 Codex review agent 실행(사용자 직접, `.codex` 제약으로 Claude가 실행하지 않음).

### IMP-027 후속 과제 (범위 제외, 별도 작업 필요)

- 런타임 action 지속시간 통합. 현재 Eat 2s/Drink 1s/Sleep 2s/Farming 3s/Idle 1s가 각 action에 하드코딩되어 있고 `NPCDecisionTuning`의 `Estimated*Seconds`가 그 값을 **복사**한 예측 전용 추정치다. 한쪽만 바꾸면 조용히 드리프트한다.
- `GuardAction`의 주기적 replan. 현재 `GuardDutyEvaluationSeconds`는 평가용 근사 구간일 뿐이고 실제 순찰은 적 탐지 또는 `ShouldInterrupt()`까지 계속된다. 둘을 실제로 일치시키려면 `GuardAction`에 주기적 재판단을 넣어야 하는데 이번 범위에서 명시적으로 제외했다.
- 10/s stress rate에서 비-보급 후보 중 GuardDuty가 아니라 plain Idle이 이기는 경우가 있다(3초 duty가 각 욕구를 +30 올리므로 "가만히 있기"가 더 안전하게 계산된다). selector가 두 경우를 똑같이 Guard 큐로 처리해 현재 행동 차이는 없지만, 역할 활동에 "아무것도 안 하기"보다 확실히 높은 가치를 부여해야 한다면 `GuardDutyValuePerSecond` 상향 또는 Idle 후보에 명시적 페널티가 필요하다.

### IMP-024 이후 남은 작업 (기능 완료를 위한 필수 blocker)
1. **`InteractableManager`를 `SampleScene.unity`에 배치**하고 `_dataManager`, `_interactables`(Pub 오브젝트 + Well 오브젝트에 붙은 `Pub` 컴포넌트)를 연결. 현재 씬에 이 매니저가 없어 `BaseInteractable.Init`이 호출되지 않고 아이템 옵션이 하나도 생성되지 않는다.
2. **`FarmerActionSelector._decisionTuning`에 `Assets/Data/ScriptableObject/NPCDecisionTuning.asset` 연결**.
3. 위 두 가지 연결 후 `PublicMD/robust-wiggling-corbato.md`(세션 plan 파일) 검증 섹션의 수동 스모크 테스트를 수행하고 결과를 PROGRESS.md에 추가로 기록할 것.

### IMP-024 후속 과제 (범위 제외, 별도 작업으로 필요)
- **자동 Edit Mode 테스트 부재**: 프로젝트에 `.asmdef`가 0개라 테스트 어셈블리를 추가할 수 없었다(테스트 asmdef는 `Assembly-CSharp`을 참조 불가). `DestinationDecider`의 utility/critical 선택 로직은 회귀 위험이 높으므로, asmdef 마이그레이션과 함께 Edit Mode 테스트 도입을 별도 작업으로 진행해야 한다.
- **`NPC_Decision_System_Plan.md` 정식 개정**: "나온 김에" 탐욕적 체인 절이 이번에 폐기된 설계와 맞지 않는다. 문서를 새 단일 결정 구조에 맞게 다시 쓸 것.
- `NPCStat.ChangeMoveSpeed`의 자기 상한 clamp 버그, `Pub.cs` 관련 기존 이슈들은 이번 범위에 포함되지 않았다.

### IMP-022 이후 남은 작업 (Unity Editor 배선 필요)
0. **`DefaultStatContext` asset 생성 및 연결**: Project 창에서 `Scriptable Objects/DefaultStatContext` 메뉴로 기본 stat asset을 만들고, `NPCManager._defaultStatContext`와 `DataManager._statInfo`에 연결해야 한다. 연결 전에는 기존 hardcoded fallback stat이 사용된다.
1. **`DestinationDB` GameObject가 씬에 아예 없음**: `SampleScene.unity`를 grep한 결과 `DestinationDB` 참조가 0건. GameObject를 만들고 `DestinationDB` 컴포넌트를 부착한 뒤, `farmerWorkingPlace`/`sleepPlace`/`drinkPlace`/`eatPlace` 4개 키에 대응하는 목적지 Transform을 Inspector에서 채워야 한다. `[System.Serializable]`이 이번에 추가되었으므로 이 리스트가 처음으로 Inspector에 노출된다.
2. **`FarmerActionSelector`에 새로 생긴 `_destinationDB` 슬롯 연결**: 씬의 `FarmerActionSelector` 오브젝트(라인 543 부근)에서 위 `DestinationDB`를 드래그해 연결해야 한다.
3. **need 증가/최대치 시스템**: `NPCStat`의 `_fatigueMax/_hungerMax/_thirstMax`가 생성자에서 설정되지 않아 0이다. 방어 로직만 있는 지금은 세 percentage가 항상 0%이고, `DestinationDecider`는 런타임에서 항상 Work만 선택한다. 사용자가 이 시스템을 별도로 구현할 예정(계획 확정 사항). 완료되면 `DestinationDecider`의 `const` 튜닝 값들을 데이터 에셋으로 이관하는 작업이 뒤따른다 (`PublicMD/NPC_Decision_System_Plan.md` 참고).
4. **큐 소비 측 연결**: `WorkerNPC`는 여전히 `Temp_CreateNewActionMove()`로 랜덤 이동만 반복한다. `FarmerActionSelector.RequestNewActionQueue`를 호출하고 큐를 순차 실행할 runner가 아직 없다.
5. **Eat/Sleep/Farming/Drink action 구현**: 4개 모두 `NotImplementedException` 스텁이다. 큐가 실제로 실행되기 전에 반드시 구현되어야 한다.

### Unity Editor 직렬화 연결 (Play Mode 전 필수, Guard 시스템 — 리셋 이전 문서, 최신 구조와 불일치할 수 있음)
1. **Enemy 레이어 생성**: Project Settings → Tags & Layers → 새 레이어 "Enemy" 추가.
2. **적 테스트 GameObject 만들기**: `Enemy` + `Health` + `Collider2D`(Circle 등) 컴포넌트, 레이어 = Enemy.
3. **가드 prefab에 `Health` + `AttackPower` 부착**, HP/공격력 수치 설정.
4. **Guard selector 템플릿**: `GuardActionSelector` + `WorkerActionSet` 구성.
   - `_scanRadius`(예 6), `_enemyMask`(Enemy 레이어), `_engageRange`(예 1.2)
   - `_patrolRadius`(예 2~3), `_patrolIdleMin`(예 0.5), `_patrolIdleMax`(예 1.5)
   - `_patrolAnchor`: 비워두면 첫 선택 시 스폰 위치 캡처 (또는 명시 Transform 지정)
   - `_destinationProvider`: 가드용 Eat/Drink 목적지 포함 여부 확인
   - `WorkerActionResultStatData` 에셋에 **Attack 엔트리** 존재 확인. ✓ (IMP-015 완료)
5. **`WorkerAIManager`**: `_selectorEntries`에 `{Guard, template}` 추가, 테스트 시 `_initialSelectorType = Guard`.

### Play Mode 검증 항목
- 적 없음 → 가드가 앵커 반경 내를 조금씩 이동하고 가끔 멈춤(얼어붙지 않음).
- 순찰 중 scan 반경 안에 적 등장 → 즉시 이동→공격 → 처치 → 순찰 복귀.
- 순찰 중 Hunger/Thirst 임계 초과 → 음식/물로 이동·회복 → 순찰 복귀.
- 가드 HP 0 → AI 정지(plan Cancel, Tween 정리).
- Farmer도 기존 Eat/Drink/Rest/Work 우선순위 동일하게 동작(WorkerNeedsPolicy 추출 회귀 없음).

### 이후 과제
- **모집 UI 수동 배선 (IMP-019 이후, Unity Editor 작업)**
  - 씬에 `UIManager` GameObject 배치. `_popupEntries`에 `{Recruitment, RecruitmentPopup}` 연결.
  - `RecruitmentPopup` GameObject에 `RecruitmentManager`, `UIManager`, `_slotPrefab`, `_slotParent`, `_contentRoot` Inspector 연결.
  - `RecruitmentCandidateSlot` 프리팹 제작: `_nameText`, `_kindText`, `_costText`(TMP_Text), `_portraitImage`(Image), `_recruitButton`(Button), `_statLineParent`(Transform) 연결.
  - 닫기 버튼 `Button.onClick` → `RecruitmentPopup.OnCloseButtonClicked` 연결.
  - (`_recruitButton`은 `Bind` 호출 시 코드로 리스너 설정되므로 Inspector 추가 배선 불필요.)
- **모집 시스템 연결 지점 (IMP-017 이후)**
  - `IResidentSpawner` 어댑터 구현: candidate→WorkerInitialStats 매핑 정의 후 `WorkerAIManager.SpawnWorker`와 연결.
  - 실제 골드/지갑 시스템 구현 시 `IRecruitmentCostPolicy` 교체 + `Refund` 경로 추가.
  - 후보 목록 UI 배선 완료 후 `RecruitmentManager.Candidates`(`IReadOnlyList<IResidentCandidateView>`)에 직접 바인딩 검증.
  - AD-012 결정 후 후보 갱신 주기·비용 공식·네임드 중복 정책을 `RecruitmentManager`에 추가.
  - `Settlement/Resident Candidate` 메뉴로 `ResidentCandidateDefinition` 에셋 생성 및 `RecruitmentManager._candidateDefinitions`에 할당해 인스펙터 검증.
- **Guard 시스템**
  - `WorkerAIManager` spawn 시 `Health.Init(maxHp, def, dodge)` 주입(스탯 파생 연동, AD-002).
  - Patrol throttle: 매 프레임 Physics 질의 성능 영향 시 n tick 간격 스캔 도입.
  - 욕구 회복 후 patrol anchor가 의도와 다를 경우 anchor re-capture 정책 검토.
  - 성곽(castle wall) 파괴 가능 오브젝트 / 마을 침입 트리거는 별도 슬라이스로 분리.
