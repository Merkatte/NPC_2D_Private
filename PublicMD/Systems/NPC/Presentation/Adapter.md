# NPC Presentation

## 기능 목적

NPC의 이동, 좌우 방향, 건물 출입, 작업 도구와 Animator 표현을 gameplay 판단에서 분리해 설명한다.

Defense 전용 variant의 공격/Downed 자세와 자동 도주 말풍선은 [Defense Presentation](../../Combat/Defense/Presentation.md)이 소유한다. NPCComponent는 기존 방향·이동·도구 API를 제공하며 피해/도주/Downed 정책을 추가하지 않는다.

## 책임 경계

- `NPCComponent`는 actor-local Unity 참조와 표현 API를 소유하며, plain C# runtime state(`CombatRuntimeState`, `WorkerInventory`)를 인라인으로 들고 그 표시 요청을 실제 Unity 조작으로 옮긴다.
- 봇짐을 "언제 보일지"는 `WorkerInventory`가 판단하고, 실제로 켜고 끄는 것은 `NPCComponent.SetCarryVisible` 한 곳뿐이다. `SetCarryVisible`은 `CarryVisualPresenter.SetVisible`에 위임하며, presenter가 Animator 재생과 중복 호출 guard를 소유한다.
- selector와 action은 `NPCComponent`의 의미 기반 메서드만 호출하고 Animator parameter나 visual child를 직접 찾지 않는다. `HarvestAction`/`DepositAction`도 마찬가지로 화물 Animator를 직접 만지지 않는다.
- NPC의 방향은 animation이 잡는 visual rotation이 아니라 이동 root의 local scale로 반전한다.
- `GroundDepthSort`는 명시적으로 배선한 NPC·건물의 공통 지면 깊이 표현만 소유한다. gameplay·navigation·physics나 root Z를 변경하지 않으며, 상단의 비행 시점은 [Merchant Caravan](../../Economy/Merchant_Caravan.md)이 명령한다.
- presentation은 gameplay 완료 시간을 결정하지 않는다. `CarryVisualPresenter.SetVisible`은 bool 세팅과 `Animator.SetBool` 호출로 끝나 transaction을 블록하지 않는다.
- 봇짐의 반복 이동 모션(걷기 띠용거림 등)과 1회성 등장/퇴장 모션은 서로 다른 Animator가 서로 다른 Transform을 소유한다 — 메인 Animator(`NPCGirl` 루트)는 `Visual`과 `Visual/ToolAnchor/Tool`만, 화물 Animator(`CarryAnchor`)는 `CarryMotion` 하나만 바인딩해 겹치지 않는다.

## 현재 실행 흐름

```text
MoveAction/GuardAction -> NPCComponent.Move(direction)
  -> root position 이동
  -> LateUpdate에서 Speed parameter 갱신

이동 방향 -> NPCComponent.Flip(isLeft)
  -> _transform.localScale = FacingLeft/FacingRight

BaseBuildingAction -> SetInsideBuilding(bool)
BaseWorkingAction(Farming/Harvest) -> SetWorking(bool)
WorkerNPC.Init(role) -> ApplyRoleTool(role) -> sprite/고정 자세 적용 + SetToolVisible

WorkerInventory 적재/이관/Clear -> 생성자 콜백
  -> NPCComponent.SetCarryVisible(bool)
  -> CarryVisualPresenter.SetVisible(bool)
     -> 이전과 같은 상태면 무시 (재수확 시 Show 재생 안 함)
     -> false -> true: 화물 Animator의 HasCargo=true (Hidden -> Show -> Visible)
     -> true -> false: 화물 Animator의 HasCargo=false (Visible -> Hide -> Hidden)

NPCComponent.Awake / ResetRuntimeState -> CarryVisualPresenter.ResetImmediate()
  -> Hide/Show 애니메이션 재생 없이 즉시 Hidden으로 스냅 (pool 재사용 대비)
```

`Visual`의 자손인 `CarryAnchor -> CarryMotion -> Basket` 계층은 부모 `Visual`이 Idle/Move/ToolWork에서 움직이는 `localPosition.y`/`localScale`을 자동으로 상속한다. `CarryMotion`은 그 위에 자기 자신의 등장/퇴장 모션만 합성하므로 메인 클립에 화물 트랙을 추가할 필요가 없다.

도구 표시는 `WorkerNPC.Init`이 `NPCComponent.ApplyRoleTool`에 역할을 전달하면 `_roleTools`에서 sprite를 선택해 적용한다. 미등록 Farmer는 Awake 때 보관한 기본 도구를 사용하고 나머지는 숨긴다. ResetRuntimeState는 기본 sprite와 Awake에서 저장한 고정 자세·sprite 위치로 복원하고 도구를 숨긴다. 봇짐 표시는 cargo 상태를 따르는 별개 스위치다. 2026-09-26 Unity CLI로 `BuilderCitizenSetup.Setup`을 실행해 NPCGirl.prefab에 Farmer 호미와 Builder 망치 매핑을 저장했다.

`RoleTool`의 `_localPositionOffset`(Vector3), `_localAngleOffset`(Z도), `_gripOffset`(Vector2)은 Inspector에서 역할별로 조정한다. 위치·각도는 `Tool/RolePose`의 Awake 기본 local pose에 더하며, grip은 sprite pivot에서 손잡이까지의 sprite-local 단위 벡터다. `ToolVisual.localPosition`은 기본 위치에서 grip을 뺀다. 기본값 0은 기존 도구 모습을 유지한다. 역할 전환 전에 기본값을 복구하고 해당 row를 적용하므로 이전 역할의 offset이 남지 않는다. 새 참조가 없는 기존 prefab은 sprite 교체만 수행한다.

NPCGirl과 DefenseNPC의 도구 계층은 기존 `Visual/ToolAnchor/Tool` 아래에 `RolePose/SwordMotion/ToolVisual`을 덧붙인다(Defense는 `BodyPose/Visual`). Animator는 기존 Tool 경로만, NPCComponent는 `_roleToolPose`의 위치·회전과 `_toolVisual`의 위치만, DefenseCombatPresentation은 `_swordMotion`의 회전만 소유한다. renderer를 ToolVisual로 옮겨 `_toolRenderer`와 Defense `_weaponRenderer`를 연결하고, 활의 `_weapon`은 계속 ToolAnchor를 가리킨다. 몸·팔·손 sprite와 기존 clip 경로는 바꾸지 않는다. Farmer/Builder/Archer row는 보정 0이며 기존 망치 0.42초 모션도 그대로다.

`Tools/NPC/Apply Role Tool Poses`(`RoleToolAnimationSetup.ApplyToolPoses`)는 저장된 NPCGirl/DefenseNPC 두 prefab만 대상으로 한다. idle Editor·Prefab Mode 밖·대상 asset/component의 미저장 변경 부재를 확인하고, 두 isolated contents를 준비한 뒤 해당 prefab만 저장한다. 처음 계층을 추가할 때 기존 Guard row에 손 위치 `(0.22,-0.30)`를 ToolCarry 56도의 역회전으로 환산한 위치, 각도 `-156`, grip `(0.055,-0.482)`를 설정한다. NPCGirl에 새 Guard row를 추가하지 않는다. 이미 연결된 계층에 재실행하면 튜닝값을 보존한다. scene·clip·controller·importer는 이 명령의 저장 범위 밖이다. DefenseSetup 재생성도 같은 계층 계약을 사용하며 새 역할 row의 세 offset을 명시적으로 0 초기화한다.

`ApplyRoleTool`은 도구 renderer 유무와 관계없이 선택적 Animator bool `IsHammering`을 Builder일 때만 true로 지정한다. `IsWorking`은 기존 작업 시작/종료 스위치이며 Builder의 Build/Maintain은 같은 API를 유지한다. Tool layer는 `IsWorking && IsHammering`이면 HammerWork, `IsWorking && !IsHammering`이면 기존 ToolWork, 작업이 끝나면 ToolCarry를 선택한다. 작업 중 역할 변경에도 두 work state를 직접 전환한다. reset은 두 bool을 false로 지워 pool 재사용에 역할이 남지 않으며, 매개변수가 없는 기존 controller도 안전하게 지원한다.

HammerWork는 0.42초의 들어올림·빠른 내려찍기·작은 반동을 반복한다. 시간 `0/.08/.14/.19/.25/.34/.42`초의 Tool Z는 `-56/-30/-20/-100/-72/-88/-56`도다. 망치 머리는 sprite의 +Y에 있고, 손잡이의 slice pivot `(0.5085324, 0.35)`를 중심으로 회전한다. 음수 Z는 머리를 local 오른쪽으로 옮기며 NPCGirl/DefenseNPC root의 Y180°가 이를 world 왼쪽으로 바꾼다. Flip X scale -1이면 world 오른쪽이다. -100° 타격 자세에서 양쪽 모두 앞쪽 아래를 향한다. loop 시작·끝은 앞쪽 준비 각도 -56°로 같게 하여 반복마다 뒤쪽으로 돌아가지 않는다. Tool 위치0/scale1과 Visual의 작은 상하 움직임·squash는 유지하며, 공통 ToolCarry의 Z56°는 바꾸지 않는다. base clip 경로는 `Visual`, Defense override는 `BodyPose/Visual`이다. Farmer ToolWork/ToolCarry 원본은 유지한다. 검의 공격은 이 작업 layer가 아니라 [Defense Presentation](../../Combat/Defense/Presentation.md)의 action 시간 샘플을 사용한다.

조립 명령 `Tools/NPC/Apply Role Tool Animations`(`RoleToolAnimationSetup.Apply`)은 두 HammerWork clip, `NPCGirl_Move.controller`의 Tool layer와 IsHammering, `NPCGirlDefense.overrideController`의 새 mapping만 저장한다. Play/Prefab Mode 및 저장되지 않은 대상 asset/subasset 변경이 있으면 중단한다. 같은 명령을 재적용할 수 있고 scene/prefab·다른 layer·기존 override mapping은 보존한다. 과거 `NPCGirlToolLayerConfigurator.Configure/Validate`는 역할 분기 전 두 상태의 정확한 조건을 전제하므로 이 구성의 재설정·검증에 사용하지 않는다. 실행 결과와 사람 화면 확인 여부는 작업 기록을 따른다.

기존 망치 모션만 보정할 때는 `Tools/NPC/Update Hammer Work Clips`(`RoleToolAnimationSetup.UpdateHammerClips`)를 사용한다. 기존 두 clip의 존재와 저장 상태, idle Editor를 먼저 확인하고 두 clip만 저장하여 controller·transition·override mapping은 다시 작성하지 않는다. 방향 계산과 직렬화 검사는 실제 화면 확인을 대신하지 않는다.

## 주 소유 스크립트

| 경로 | 한 줄 책임 |
|---|---|
| `Assets/Scripts/System/Actor/NPCComponent.cs` | NPC 이동 root, 방향 scale, Animator parameter, 도구 표시, cargo와 combat runtime state 소유, 화물 표시 요청을 `CarryVisualPresenter`로 전달 |
| `Assets/Editor/SceneWork/RoleToolAnimationSetup.cs` | 두 망치 작업 clip·Tool layer·Defense override와 별도 메뉴의 두 prefab 도구 자세 계층을 각각 제한된 범위에 조립 |
| `Assets/Scripts/System/Actor/CarryVisualPresenter.cs` | 화물 전용 Animator 재생, 동일 상태 재요청 guard, pool 재사용을 위한 즉시 Hidden 복구 |
| `Assets/Scripts/System/Actor/GroundDepthSort.cs` | 안정적인 지면 anchor와 명시적 공중 상태로 객체 하나의 SortingGroup 순서를 갱신하는 공통 presenter |
| `Assets/Editor/SceneWork/DepthOrderSetup.cs` | 승인된 DefenseTest 씬·15개 프리팹에 지면 그룹·공중 예외·UI 순서를 조립하고 해당 파일만 저장하는 Editor 명령 |

## 선택적 지면 깊이 정렬

`GroundDepthSort`는 `_sortingGroup`에 연결한 단일 `SortingGroup`의 `sortingOrder`만 쓴다.
그룹 내부 body/tool/cargo 등 renderer의 기존 상대 순서와 sorting layer는 바꾸지 않는다.
컴포넌트를 추가하고 참조를 연결한 객체만 적용 대상이며, 누락된 필수 그룹은 한 번 오류를 남기고 컴포넌트를 비활성화한다.

`_groundAnchor`는 animation으로 흔들리거나 공중으로 올라가는 visual이 아닌 안정적인 지면 Transform이다.
생략하면 컴포넌트가 붙은 객체의 Transform을 사용하므로 객체의 안정적인 루트에 배치한다.
지면 Y는 `anchor.position.y + _groundYOffset`이고 월드 단위 offset의 기본값은 0이다.
지면 순서는 `clamp(10000 - round(groundY * 100), 1000, 19000)`이며, 정수 변환 전 clamp로 overflow를 피한다.
`LateUpdate`는 계산 결과를 캐시하고 바뀐 order만 쓴다. `SetAirborne(true)`는 `20000 + _airborneOrderOffset`을 즉시 적용하고
`SetAirborne(false)`는 현재 지면 깊이로 복귀한다. sorting layer는 조립에서 일치시킨다.
`_airborneOrderOffset`은 기본 0, 범위 0–99이며 공중 그룹끼리만 상대 순서를 정한다. 지면 계산에는 영향을 주지 않는다.

enable/disable은 공중 상태와 order cache를 지우고 현재 지면 순서로 초기화한다.
따라서 pool 재대여 후 이전 공중 상태나 이전 위치의 cached order가 남지 않는다.
공중 표현 owner는 활성화 이후 필요한 상태를 다시 명령한다. 비활성 중 받은 공중 요청도 다음 enable에서 초기화된다.
world-space NPC 상태 Canvas는 그룹 내부 sprite 순서와 별도로 override sorting을 유지하고,
상태 Canvas 25000·projectile 30000은 지상/공중 객체보다 앞에 둔다. Overlay UI는 화면 위에 유지한다.
이 presenter는 Canvas나 projectile을 찾거나 변경하지 않으며, 북쪽 instanced tree shader의 ZWrite 깊이는 범위 밖이다.

`DepthOrderSetup.Setup` (`Tools > NPC > Defense > Apply Depth Order`)은 idle Editor, Prefab Mode 밖,
저장된 활성 `DefenseTest`를 요구한다. 9개 성벽은 기존 ground anchor, 11개 부지는 공사 레이어 전용
identity `ConstructionLayers`와 plot anchor를 사용한다. EmptyPlot/완공 시설은 공사 그룹에 넣지 않는다.
배치된 Warehouse/Inn/Eat 및 House/Inn/Restaurant/Warehouse Defense variant는 기존 EntrancePoint를 쓴다.
TownHall은 `DefenseBuildingDurability._workAnchor`로 연결된 DefenseWorkAnchor(local Y -2)를 사용한다.
GuardPost 씬 배치와 GuardPostDefense는 모두 자기 root에 Y offset -1.672를 적용한다. 두 visual의 같은
1254px center-pivot sprite, 150 PPU, 0.4 scale에서 계산한 하단 기준(`-1254 / 150 / 2 * 0.4`)이다.
씬 GuardPost에는 EntrancePoint 자식이 없고 `_entrance`/`_workAnchor`는 떨어진 GuardPatrolArea를 가리키므로
깊이 anchor로 사용하지 않는다. prefab의 기존 EntrancePoint·gameplay 참조도 변경하지 않는다.
Soil 씬 배치와 SoilDefense는 ground를 제외하고 21개 Carrot 루트와 DefenseRubble을 각각 묶는다.
DefenseNPC/Enemy 및 GoblinArcher/Shaman/Salamander 루트만 NPC 그룹을 추가하며 새 적의 Y offset은
각각 -0.6/-0.6/-0.35, 기존 NPC/Enemy는 0이다. DefenseNPC의 기존 panic Canvas는 override sorting 25000,
Arrow/EnergyOrb/Fireball은 30000으로 설정한다. UI Canvas 직계 자식 순서는
HUDUI → HoveringUI → BackBG → PopupUI → DefenseUI이고 활성 상태·배치·참조는 보존한다.
상단의 5개 그룹은 [Merchant Caravan](../../Economy/Merchant_Caravan.md)을 따른다.
명령은 코드에 열거된 15개 prefab path와 `Assets/Scenes/DefenseTest.unity`만 저장한다. 공통 원본 prefab,
tree/material/camera/project settings는 저장·수정하지 않는다. helper 실행·배선 확인 결과는 root 작업 기록이 소유한다.

## 변경 유형별 최소 확인 범위

| 변경 | 먼저 읽을 파일·에셋 |
|---|---|
| 이동·Flip | `NPCComponent.cs`, `Assets/Prefab/NPC/NPCGirl.prefab` |
| 통통 튀는 이동 clip | `Assets/Animation/DefaultAnim/NPCGirl_Move.anim`, `Assets/Animation/NPCGirl_Move.controller` |
| 건물 출입 표현 | `NPCComponent.cs`, [Interaction and Destinations](../../World/Interaction_and_Destinations.md), enter/inside/exit clips |
| 호미 표시·작업 모션 | `NPCComponent.cs`, tool carry/work clips, NPC prefab |
| 봇짐 등장/퇴장 연출 | `CarryVisualPresenter.cs`, `Assets/Animation/Carry/*`, NPC prefab의 `CarryAnchor/CarryMotion/Basket` 계층 |
| 봇짐 표시 판단(비었는지)·용량 | `NPCComponent.cs`, [Inventory and Items](../../Economy/Inventory_and_Items/README.md)의 `WorkerInventory` |
| Animator 없는 role | `NPCComponent.cs`, 해당 role prefab, spawning 문서 |
| 객체 지면 깊이·공중 전환 | `GroundDepthSort.cs`, 대상 객체의 SortingGroup·안정적인 root/ground anchor, 상단은 `MerchantCaravan.cs` |

## 에셋과 검증 도구

- 사람형 NPC 이미지는 `Assets/Art/Generated/NPC/`에 모은다. NPCGirl의
  `player-dotween-transparent.png`/`player-dotween-transparent-v2.png`, 상인의 `merchant-npc-female.png`,
  길드 직원 후보 `guild-receptionist-silver.png`가 있다. 기존 이미지와 `.meta`를 함께 이동해 GUID·slice·PPU를 유지했다.
  길드 직원은 은발 단발·반쯤 감긴 눈·작은 ㅅ 입·유니폼·앞으로 모은 손의 단일 투명 PNG다.
  길드 직원 importer는 실제 `_0` slice(1147×1150, PPU100, 중심 pivot)가 존재한다. DefenseTest 튜토리얼의 표시 전용 배우 배선은 GameFlow/Tutorial이 소유한다. 과거 제안 설정과 검증은 `.harness-runs/guild-clerk-20260920/`에 기록한다.

- `Assets/Prefab/NPC/TempleSaint.prefab`: 신전 성녀의 표시 전용 프리팹. 사용자 선택 06 PNG를 변경 없이 `Assets/Art/Generated/NPC/temple-saint.png`로 복사했다. 감긴 눈의 작은 바깥 눈꼬리 포인트와 우측 사선 방향을 유지한다. `TempleSaint → Visual → Image` 구조이며 root의 SortingGroup과 기존 GroundDepthSort가 root 발 위치를 기준으로 깊이를 정한다.
  이미지는 Single/PPU100/Point/무압축/FullRect/Clamp/no mipmap/sRGB/alpha transparency 설정이다. pivot `(0.5, 27/1254)`로 이미지 아래쪽 투명 여백을 보정하고, Image scale `0.10364583`으로 길드 접수원과 같은 약1.194 world unit의 가시 높이를 맞췄다(alpha≥128 범위 기준). 새 Animator·주민 AI·전투·상호작용·대화·신전 기능은 연결하지 않았으며 씬에도 배치하지 않았다. 실제 게임 화면에서의 표시 확인은 별도다.

- `Assets/Animation/NPCGirl_Move.controller`: `Speed`, `IsInsideBuilding`, `IsWorking` parameter와 상태 전이를 소유한다. 메인 Animator(`NPCGirl` 루트)가 사용하며 `Visual`/`Visual/ToolAnchor/Tool`만 바인딩한다. `SpawnLanding`은 착지 시 직접 재생되는 1회성 상태이고 끝나면 Idle로 돌아간다.
- `Assets/Animation/DefaultAnim/*`: idle, move, building, tool animation clip.
- `Assets/Animation/Carry/NPCGirl_Carry.controller`: `HasCargo` parameter와 `Hidden -> Show -> Visible -> Hide -> Hidden` 상태 전이를 소유한다. `CarryAnchor`의 전용 Animator가 사용하며 `CarryMotion`만 바인딩한다.
- `Assets/Animation/Carry/NPCGirl_CarryHidden.anim` / `CarryShow.anim` / `CarryVisible.anim` / `CarryHide.anim`: 화물 등장(작게 뿅 나타나 떨어지며 착지 후 반동)·퇴장(위로 튀며 축소) 1회성 clip. 알파 페이드 대신 position/squash-stretch만 사용.
- `Assets/Animation/DefaultAnim/NPCGirl_SpawnLanding.anim`: `Visual`이 6유닛 위에서 내려오는 구간(0~0.7초), 엎어지듯 눌리는 착지(0.7~0.88초), 튀어 일어나 바로 서는 구간(0.88~1.34초)의 비반복 clip. 기본 시청 낙하 높이 6유닛은 clip만으로 표현한다.
- `Assets/Prefab/NPC/NPCGirl.prefab`: 메인 Animator, visual, tool renderer, sensor, 화물 Animator+`CarryVisualPresenter`가 배선된 공유 NPC prefab.
- `Assets/TestOnly/Editor/NPCGirlAnimatorControllerConfigurator.cs`: 메인 controller의 parameter와 전이를 멱등 구성·검증한다.
- `Assets/TestOnly/Editor/NPCGirlToolLayerConfigurator.cs`: tool layer와 clip 배선을 구성·검증한다.
- `Assets/TestOnly/Editor/NPCGirlCarryVisualConfigurator.cs`: 화물 controller의 parameter·상태·전이 배선을 검증한다(수정하지 않고 검증만).

## 불변 규칙

- animation이 visual rotation을 점유할 수 있으므로 좌우 반전은 root scale 경계를 유지한다.
- `_requiresAnimator`가 true인 role은 필수 parameter 누락을 오류로 보고한다.
- pool 재사용 시 Speed, inside, working, target, cargo 표현 상태를 초기화한다. 화물은 `CarryVisualPresenter.ResetImmediate()`가 Hide 연출 없이 즉시 Hidden으로 되돌린다.
- action은 animator state 이름이나 tool·carry child를 직접 참조하지 않는다.
- `_toolRenderer`와 `_carryPresenter`는 서로 다른 스위치가 소유하며 같은 상태를 두 곳에서 쓰지 않는다.
- 표시용 renderer·presenter 참조는 모두 null 허용이며, 배선되지 않은 role에서도 gameplay는 그대로 동작해야 한다.
- 메인 Animator와 화물 Animator는 같은 Transform 속성을 동시에 제어하지 않는다. `CarryAnchor`/`CarryMotion` 경로는 기존 Idle/Move/ToolWork 클립에 추가하지 않는다.
- `SpawnLanding` clip은 `Visual`의 위치·회전·scale만 제어한다. `NPCComponent.PlaySpawnLanding(fallDuration)`은 NPCGirl prefab에 clip이 배선된 경우에만 낙하 시작과 동시에 Animator 상태를 시작하고, 0.7초로 제작된 clip의 재생 속도를 실제 낙하 시간에 맞춘 뒤 전체 재생 시간을 반환한다. prefab 재사용 시 `ResetAnimationState()`가 Animator 속도 1과 Idle을 복구한다.

## 알려진 제약과 TBD

- Enemy는 현재 전용 Animator가 없어 `_requiresAnimator = false`다.
- Farmer·Guard·Builder가 같은 NPC prefab을 공유한다. Builder 도구 sprite와 scene 배선은 적용됐으며, 망치 손 위치와 반복 pool 재사용의 실제 플레이 확인은 미검증인 사람 확인 항목이다.
- 작물별 봇짐 스프라이트는 `itemId -> Sprite` 테이블이 없어 지원하지 않는다. 현재는 `worker-cargo-basket.png` 단일 스프라이트만 표시한다.
- Hide 애니메이션 재생 도중 같은 tick에 새 화물이 들어오는 동시성 edge case는 다루지 않는다 — `TryTransferAllTo` 직후 같은 tick에 `TryAdd`가 성립하는 경로가 현재 구조에 없다.

## 관련 문서

- [NPC Runtime](../Runtime/Lifecycle_and_Stats.md)
- [Movement](../Decision_and_Actions/Movement.md)
- [Farming](../../Economy/Farming/README.md)
- [Spawning and Pooling](../Runtime/Spawning_and_Pooling.md)

## 문서 갱신 조건

`NPCComponent` 표현 API, animator parameter, clip/controller, prefab visual·tool 배선, `GroundDepthSort`의 anchor·그룹·순서 계약이 바뀌면 갱신한다.
