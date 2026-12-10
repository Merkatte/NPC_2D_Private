# Merchant Caravan

> **씬 삭제 상태 — 2026-12-11:** 본문의 `FarmerTest` · `GuardTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

## 기능 목적과 책임 경계

주기적으로 등장·체류·퇴장하는 상단(캐러밴)의 **방문 연출**과, 클릭으로 여는 거래 UI가 실제로 골드를 주고받는 transaction을 설명한다. 골드 로드맵(골드 → **상단** → 후보군)의 2단계다.

상단의 건물·상인·새 3마리는 게임플레이 NPC가 아니라 하나의 방문 연출 세트다. `WorkerNPC`/`IAction`/selector/action queue/`NPCType`을 거치지 않고, 범용 AI 상태 머신이나 외부 event bus도 두지 않는다.

이 문서가 소유하지 않는 것: `ResourceManager`(잔액 자체는 [Player Gold](Inventory_and_Items/Shared_Resources.md) 소유), 클릭 감지 입력 adapter(`PointerClickRouter`/`IClickPopupSource`는 [UI](../UI/README.md) 소유), item 가격 데이터 저장(`ItemInfo`/`ItemDataContext`는 [Inventory and Items](Inventory_and_Items/README.md) 소유 — 이 문서는 그 소비자일 뿐이다).

핵심 분리: `MerchantVisual`(클릭 표면)과 `MerchantTradeSite`(거래 도메인)는 서로를 전혀 모른다. 유일한 연결점은 `PopupType.Merchant`로 여는 `MerchantPopup`이다. `MerchantCaravan`(방문 연출 director)도 `ResourceManager`나 거래 로직을 모른다 — "언제 거래 가능해지는지"만 `MerchantVisual.SetTradeAvailable(bool)`로 알릴 뿐, "무엇을 살 수 있는지"는 전혀 모른다.

## 현재 실행 흐름

```text
MerchantArrivalScheduler (방문 간 간격 타이머, 상단 체류 중엔 카운트 안 함)
  -> MerchantCaravan.BeginVisit()
     -> SetActive(true)가 먼저 (비활성 상태로 시작하는 캐러밴의 Awake를 동기 실행시키기 위해)
     -> 이미 방문 중(IsVisiting)이면 no-op
     -> VisitRoutine() 시작 (단일 Coroutine)

VisitRoutine():
  ResetPresentation()                    전 방문의 위치·회전·Animator 상태를 완전히 제거
    -> 건물 + 운반 중인 새 3마리 동시 하강 (새는 건물 상단의 운반 대형 유지)
    -> 새 3마리 + 상인 지상 착륙 (상인 Z축 -360° 회전, 공유 진행도로 한 Coroutine이 4개 Transform 갱신)
    -> MerchantVisual.SetTradeAvailable(true)         <- 여기서부터 거래 가능, 체류 타이머 시작
    -> 새 3마리 각자 랜덤 지상 연출 시작 (서기/걷기/모이 먹기, TransportBird 소유)
    -> WaitForSeconds(dwellDuration)
    -> MerchantVisual.SetTradeAvailable(false)         <- 즉시 거래 불가 + 열린 팝업 자동 닫힘
    -> 새 3마리 랜덤 연출 중단
    -> 새 3마리 각자 지상 앵커로 집합 (논리적 역순 연출, 녹화 애니메이션의 역재생 아님)
    -> 새 3마리 + 상인 동시 이륙 (새는 상단 운반 대형으로 복귀)
    -> 건물 + 운반 중인 새 3마리 동시 상승
    -> SetActive(false)

클릭(체류 중에만 성립):
PointerClickRouter -> MerchantVisual.TryGetClickPopup()
  -> MerchantCaravan이 SetTradeAvailable로 설정한 bool을 그대로 반환 (Animator 상태 조회 아님)
  -> IUIService.TryShow(PopupType.Merchant) -> MerchantPopup 오픈

거래(판매 탭, 상품 행 수량 입력 + 일괄 확정):
MerchantPopup.OnOpened() -> MerchantTradeSite.GetAvailableOffers()
  -> CropCatalog.Definitions 순회, ResourceManager.GetQuantity > 0 그리고 SellPrice > 0인 것만
  -> IDataManager.TryGetItemInfo로 표시명·가격 join
  -> MerchantProductRowView로 상품·보유량·견적 표시

수량 선택:
MerchantProductRowView -> 절대 수량 InputField 또는 +/-1 입력
  -> MerchantPopup의 Dictionary<itemId, quantity>에 선택 저장
  -> MerchantSaleLineView와 합계는 TryGetSaleQuote 조회 결과 표시
  -> 판매 클릭은 편집 중 수량부터 확정

판매 확정(일괄):
MerchantPopup.ConfirmSell() -> MerchantTradeSite.TryTrade(pendingSales: Dictionary<int,int>)
  -> TryComputeTotal: CropCatalog 기준 판매 가능 품목인지 자체 재검증
     + IDataManager.TryGetItemInfo로 각 줄 가격 재조회(Popup이 넘긴 값 불신)
     + long 승격 계산으로 곱셈·합계 오버플로 방지, SellPrice<=0인 줄은 개별 거절
  -> 골드 상한을 사전 검증하고 ResourceManager.TryExchange(pendingSales, goldCredit) 호출
  -> 물품 차감과 골드 지급을 함께 검증한 뒤 한 번 변경, 실패 시 모두 무변경
  -> TradeResult(Success/OutOfStock/InvalidRequest) 반환
     -> OutOfStock이면 Popup이 카트를 최신 재고 이내로 자동 정리, InvalidRequest면 카트를 그대로 둔다
        (재고와 무관한 실패까지 재고 기준으로 정리하지 않기 위함)

MerchantTradeSite.TryGetSaleQuote(pendingSales)는 위와 같은 검증 로직(TryComputeTotal)을 공유하는 순수 조회로,
Popup이 카트 변경마다 예상 판매 금액을 되묻는 데 쓴다(mutate 없음, 빈 카트는 0으로 성공).
```

`MerchantVisual`은 Animator를 소유하지 않는다. "언제 거래 가능한지"는 `MerchantCaravan`(방문 Coroutine)이 명시적으로 `SetTradeAvailable(bool)`을 호출해 알리고, `MerchantVisual`은 그 bool을 그대로 저장·반환하는 얇은 클릭 표면일 뿐이다.

건물·상인·새의 이동은 별도 tween 라이브러리 없이 `Coroutine` + `Vector3.LerpUnclamped`/`Vector3.MoveTowards` + `AnimationCurve`로 구현한다. 건물이 공중에서 하강·상승하는 동안 새 3마리는 건물 상단의 운반 대형을 유지하며 건물과 같은 lift offset으로 이동한다. 건물이 지면에 도착한 뒤에만 새와 상인이 지상으로 착륙하고, 출발 때는 새와 상인이 상단 운반 위치로 복귀한 뒤 건물과 함께 상승한다. 이 이동은 `MerchantCaravan`의 한 Coroutine이 공유 진행도(t)로 여러 Transform을 같은 프레임에 갱신하는 방식이다(새 1마리당 별도 Coroutine을 만들지 않는다). 반면 체류 중 새 각자의 랜덤 배회는 `TransportBird` 개별 컴포넌트가 독립적으로 소유한다(서로 다른 타이밍으로 돌아야 하므로).

## 주 소유 스크립트

| 경로 | 한 줄 책임 |
|---|---|
| `Assets/Scripts/Actor/MerchantCaravan.cs` | 방문 연출 director. 단일 방문 Coroutine(도착→체류→출발)과 착륙 pose 기준점 소유 |
| `Assets/Scripts/Actor/MerchantArrivalScheduler.cs` | 방문 간 간격 타이머(gap 기반, 겹침 불가) |
| `Assets/Scripts/System/Actor/MerchantVisual.cs` | 클릭 표면. `SetTradeAvailable(bool)`로 받은 상태만 저장·반환, 퇴장 시 팝업 자동 닫힘 |
| `Assets/Scripts/Actor/TransportBird.cs` | 새 한 마리의 Animator 표현 명령(Play*)과 체류 중 랜덤 지상 연출(Start/StopGroundPresentation) |
| `Assets/Scripts/Actor/MerchantTradeSite.cs` | 상단 거래만 담당하는 도메인 provider. `ResourceManager`를 아는 유일한 컴포넌트. batch 판매 가격 검증(`TryComputeTotal`)과 판매 가능 품목 재검증(`IsSellableItem`)을 소유 |
| `Assets/Data/Struct/MerchantOffer.cs` | Popup에 전달하는 판매 가능 품목 표시 값 |
| `Assets/Scripts/Enum/TradeResult.cs` | 거래 결과(Success/OutOfStock/InvalidRequest) |
| `Assets/Scripts/UI/MerchantPopup.cs` | 구매/판매 탭을 가진 거래 UI. 판매 대기 카트(로컬 `Dictionary<itemId,quantity>`)와 세션 상태의 유일한 소유자 |
| `Assets/Scripts/UI/MerchantProductRowView.cs` | 상품 표시·입력 중 문자열 보존·수량/증감 의도 전달 |
| `Assets/Scripts/UI/MerchantSaleLineView.cs` | 판매 명세 행·견적·재고 부족 표시 |
| `Assets/Scripts/UI/ItemSlotView.cs` | 슬롯 한 칸의 아이콘·수량과 선택적 이름 표시 전담. 창고 칸/판매 칸/씨앗 카드가 공유하며 item ID와 이름 데이터를 보관 |
| `Assets/Scripts/UI/ItemSlotDragHandle.cs` | 창고 슬롯의 드래그 소스 — 카트를 모르고 고스트만 다룬다 |
| `Assets/Scripts/UI/CartSlotRemoveHandle.cs` | 판매칸 슬롯의 클릭 제거 |
| `Assets/Scripts/UI/SellCartDropZone.cs` | 판매칸 패널의 드롭 타깃 — 드롭 소스가 진짜 창고 슬롯인지까지 확인 후 Popup에 의도 전달 |
| `Assets/Scripts/UI/DragGhostView.cs` | 드래그 중 커서를 따라다니는 단일 재사용 고스트 |
| `Assets/Scripts/UI/QuantityPromptPanel.cs` | "몇 개를 옮길까요?" 수량 입력 서브패널(Slider+InputField 동기화). `MerchantPopup`의 자식이라 별도 `PopupType` 등록 없음 |

`MerchantVisitPhase.cs`(전용 phase enum)는 2026-09-10에 제거했다 — 외부에 노출할 필요가 없고 방문 Coroutine의 순차 흐름만으로 충분했다.

상단과 운반새의 프리팹은 `Assets/Prefab/NPC/MerchantCaravan.prefab`과 `Assets/Prefab/NPC/TransportBird.prefab`에 둔다. 2026-12-11 폴더 분리에서 기존 GUID와 내부 구성을 유지해 이동했다.

## 변경 유형별 최소 확인 범위

| 변경 | 먼저 읽을 파일·문서 |
|---|---|
| 방문 주기 | `MerchantArrivalScheduler.cs` |
| 연출 순서·타이밍·높이 | `MerchantCaravan.cs`(`VisitRoutine`, tuning field) |
| 새 지상 연출 | `TransportBird.cs` |
| 거래 로직·가격·batch 검증 | `MerchantTradeSite.cs`(`TryComputeTotal`/`IsSellableItem`), [Inventory and Items](Inventory_and_Items/README.md)의 `IDataManager`/`ResourceManager.TryExchange` |
| 거래 가능 판정 시점 | `MerchantCaravan.cs`의 `SetTradeAvailable` 호출 지점, `MerchantVisual.cs` |
| 판매 UI(상품·명세·수량입력) | MerchantPopup.cs, MerchantProductRowView.cs, MerchantSaleLineView.cs, WarmPixelMerchantPopup.prefab, [UI](../UI/README.md) |
| 클릭 감지 | [UI](../UI/README.md)의 `PointerClickRouter`/`IClickPopupSource` |
| 새 gold 소비·획득 지점 추가 | [Player Gold](Inventory_and_Items/Shared_Resources.md) |

## 불변 규칙

- 선택적 `MerchantCaravan._groundDepthSorts` 배열은 [공통 GroundDepthSort](../NPC/Presentation/Adapter.md)에 연결하며 비어 있거나 null인 항목은 건너뛴다. 상단은 Shop·상인 Visual·새 3마리의 5개 독립 그룹이다. Shop은 caravan root, 상인 Visual은 root 아래 별도 MerchantGroundAnchor, 새는 각자의 안정적인 이동 root를 ground anchor로 사용한다. 상인 anchor는 MerchantLanding clip의 Visual 위치 마지막 값 `(0,-1.35,0)`을 저작된 착륙 자세의 부모 변환으로 world에 투영한 뒤 caravan root-local 좌표로 고정한다. 애니메이션되는 상인 Visual을 anchor로 삼지 않는다. 공중 offset은 Shop 0, 상인 3, 새 배열 순서대로 1/2/4이며 지면에서는 각 anchor의 깊이를 쓴다.
- 방문 시작은 깊이 상태를 초기화한 뒤 건물 하강과 승무원 착륙 동안 `SetAirborne(true)`를 유지한다. 승무원 전체 착륙 완료 후에만 `false`로 바꾸며, 체류와 지상 집합 중에는 지면 정렬을 사용한다. 집합 이후 탑승 시작부터 건물 상승 완료까지 다시 `true`다. `OnDisable`도 `false`로 정리하므로 중간 비활성화 후 새 방문에 공중 상태가 남지 않는다. 참조 미배선 시 기존 연출·거래 동작을 유지하며 자동 component 탐색·추가는 하지 않는다.
- 착륙 anchor 조립은 import된 AnimationClip의 실제 위치 곡선을 읽는다. 곡선이 없는 축은 상인 Visual의 저작된 local position을 유지한다. 현재 X/Y는 각각 8개 key의 곡선이며 Z는 상수 0으로 곡선이 생략되어 있다. 없는 곡선이나 Transform을 새로 만드는 보정은 하지 않는다.

- `MerchantCaravan`은 `ResourceManager`나 거래 로직을 모른다. `MerchantVisual`도 마찬가지다. `MerchantTradeSite`만 `ResourceManager`를 안다.
- `MerchantTradeSite`는 상단 거래만 담당한다. 나중에 모집·업그레이드가 생겨도 각자 자기 전용의 작은 provider를 새로 만들고 이 컴포넌트를 거치지 않는다 — "모든 거래의 총괄자" 역할을 만들지 않는다.
- 체류(dwell) 타이머를 건드리는 외부 메서드는 없다. 상호작용으로 리셋되거나 연장되지 않는다.
- 거래 가능 여부는 `MerchantCaravan`이 착륙 완료/출발 시작 시점에 `MerchantVisual.SetTradeAvailable(bool)`로 명시 설정한다. Animator 상태를 실시간 조회하지 않는다(이전 방식) — `MerchantVisual`은 더 이상 Animator를 소유하지 않는다.
- `Popup`은 가격을 계산·지급에 쓰지 않는다. `TryTrade`/`TryGetSaleQuote`에 itemId·수량 의도(카트)만 전달하고, 실제 가격 계산·검증은 `MerchantTradeSite`가 그 순간 다시 한다 — `GetAvailableOffers()`가 주는 `MerchantOffer.UnitPrice`는 창고 슬롯에 단가를 찍는 표시 전용 스냅샷일 뿐, 이걸로 합계를 직접 계산하거나 트랜잭션에 쓰지 않는다.
- `MerchantTradeSite`는 판매 가능 품목(`CropCatalog.Definitions` 기준)을 스스로 재검증한다. UI가 보낸 itemId를 신뢰하지 않는다.
- 판매 차감과 골드 지급은 ResourceManager.TryExchange의 원자적 거래다. 골드 상한 초과는 무변경 실패이며 포화 지급하지 않는다.
- `TryGetSaleQuote`와 `TryTrade`는 같은 가격·검증 로직(`TryComputeTotal`)을 공유한다 — 견적과 실제 거래 결과가 서로 다른 규칙으로 갈리지 않는다.
- `MerchantPopup`-`MerchantTradeSite`는 1:1 전용 배선이라 interface로 감싸지 않는다(concrete 참조) — 대체 구현이나 테스트 필요가 없다. 판매 대기 카트를 런타임에 생성한 슬롯 컴포넌트(`ItemSlotDragHandle`/`CartSlotRemoveHandle`)에 연결할 때도 직렬화가 아니라 `Initialize(...)` 런타임 주입을 쓴다 — 프리팹 자산은 자신을 생성한 팝업 인스턴스를 미리 참조할 수 없기 때문이다.
- 상단은 `NPCType`/`NPCManager`/`WorkerPool`을 거치지 않는다. Worker NPC 역할이 아니다.
- 상단은 pooling하지 않는다. 항상 하나뿐이라 씬에 상주하는 단일 GameObject를 `SetActive`로 껐다 켠다.
- 위치는 씬에 배치하는 빈 Transform이 아니라 **프리팹 local position**으로 표현한다. 프리팹에 저작된 건물/상인/새의 local position이 곧 착륙(landed) pose이고, 프리팹 인스턴스의 월드 위치가 최종 착륙 기준점이다. 새의 carry position은 각 지상 pose에 `_birdLiftHeight`를 더한 위치이며, 건물이 공중에 있는 동안에는 여기에 현재 building lift offset을 함께 더한다. 필요한 높이와 duration은 `MerchantCaravan`의 private serialized 값으로 둔다.
- 새·상인의 현재 연출 상태(어떤 phase인지, 어떤 모션인지)를 외부에 공개하는 property는 두지 않는다. `TransportBird`의 공개 API는 명령형(`PlayFlying()` 등)뿐이고 조회형이 없다.
- 체류 중 새의 랜덤 배회는 gameplay 결과에 영향이 없는 순수 표현이라 `IRandomSource` 주입 없이 `UnityEngine.Random`을 직접 쓴다(`CodeConvention.md` §12.1의 production gameplay 난수 규칙 예외 — 코드 주석에 이유를 남겨둔다).

## 현재 DefenseTest UI 연결

WarmPixelMerchantPopup instance는 기존 MerchantTradeSite를 scene override로 연결하고 PopupType.Merchant로 등록한다. MerchantPopup이 유일한 선택 상태를 소유하며 하위 행은 표시와 입력 의도만 담당한다. 수량은 절대값이고 +/-는 1이다. 확정 시 0..현재 재고로 제한하며 빈/잘못된/음수는 0, 0은 선택 제거다. 판매 클릭은 활성 편집 입력을 먼저 확정한다.

ResourcesChanged는 목록·견적을 갱신하되 기존 선택을 즉시 줄이지 않는다. 부족 선택은 표시하고 실제 TryTrade가 OutOfStock을 반환했을 때만 재고로 조정한다. 성공은 선택을 비우고 InvalidRequest는 유지한다. 가격 곱셈과 실제 지불 규칙은 UI에 복제하지 않는다. 기본 판매 탭, 구매 준비중 안내, 빈 목록·0 G·결과 문구를 지원한다. 탭 왕복은 선택을 유지하고 닫기·disable·재바인딩·상인 퇴장은 세션을 정리한다.

상품 목록은 기존 ScrollRect, 판매 명세는 별도 SaleLinesScroll을 사용하며 비활성 행 template을 복제한다. 신규 UI는 옛 drag/QuantityPromptPanel을 사용하지 않는다. 관련 공개 호출 계약과 옛 prefab 파일은 보존하며 다른 씬의 옛 배치 호환은 이번 범위가 아니다. PopupCanvasFit은 공통 UI 문서가 소유한다.

## 이전 Unity 배선과 검증 도구 기록

아래 옛 슬롯·drag·서류철 배선은 보존된 에셋의 역사적 기록이다. 현재 DefenseTest의 UI 동작은 위 절을 따른다.

**2026-09-10 기준**, `FarmerTest.unity`에는 연출 검증용으로 배치해 둔 `MerchantCaravan`/`MerchantArrivalScheduler` 인스턴스가 있다. `MerchantTradeSite`/`PointerClickRouter`/`MerchantPopup`은 아직 어느 씬에도 없다 — 거래 UI 프리팹 3종(`MerchantPopup.prefab`/`MerchantItemSlot.prefab`/`MerchantCartSlot.prefab`)은 완성됐지만 씬에 배치되지 않았다. 씬 배선은 사용자가 에디터에서 직접 수행한다(미커밋 변경이 많은 `FarmerTest.unity`를 이 저장소 작업에서 스크립트로 건드리지 않기 위함).

씬 배선 체크리스트:

1. `MerchantCaravan.prefab` 인스턴스가 이미 있으면 재사용, 없으면 배치(비활성 상태로 시작). **인스턴스의 월드 위치가 최종 착륙 기준점이다.**
2. `MerchantVisual._uiServiceSource` ← 씬의 `UIManager`
3. `MerchantArrivalScheduler`(항상 활성인 GameObject)의 `_caravan` ← 캐러밴 인스턴스가 연결돼 있는지 확인
4. `MerchantTradeSite` 배치, `_warehouse`/`_cropCatalog`/`_goldManager`/`_dataManagerSource` 연결
5. `PointerClickRouter` 배치, `_worldCamera`/`_uiServiceSource`/`_clickableMask` 연결
6. `ProjectSettings/TagManager.asset`의 **Layer 9가 현재 무명**이다. `MerchantCaravan.prefab` 루트는 `m_Layer: 9`로 저작되어 있으므로, 이 레이어에 이름(예: `Clickable`)을 부여하고 `PointerClickRouter._clickableMask`와 짝을 맞춰야 클릭이 동작한다.
7. Canvas(Overlay) 아래에 `MerchantPopup.prefab` 인스턴스 배치(비활성 상태로 시작). `_tradeSite` ← 씬의 `MerchantTradeSite`. 당근(4)·감자(5)·밀(11) 아이콘은 프리팹 `_itemIcons`에 기본 등록돼 있으며, 새 판매 품목은 해당 배열에 추가한다. `UIManager._popups`에 등록해야 팝업이 실제로 열린다(`PopupType.Merchant`는 기존 값 그대로).
8. `EventSystem`/`InputSystemUIInputModule`/Canvas의 `GraphicRaycaster`는 `FarmerTest.unity`에 이미 있음 — 확인만.

`GuardTest.unity`는 아직 배선하지 않았다.

`MerchantPopup.prefab`의 구매·판매 전환은 서류철 탭 형태다. `FolderPage`와 선택/비선택 탭 스프라이트는 `Assets/Art/Generated/UI/ui-merchant-folder-*-9slice.png`를 사용하며 모두 Sliced Image로 배선돼 있다. 스프라이트는 상단 게시판과 어울리는 종이 질감으로 맞췄다. 두 탭은 서류 면의 왼쪽에 작은 크기로 배치했고, 게시판 배경과 서류 면의 Sliced Image 테두리 표시 두께를 낮췄다. `MerchantPopup.SetMode(bool)`는 내용 패널 활성화와 탭 스프라이트를 함께 바꾼다. 팝업을 열면 판매 탭이 기본 선택되고, 구매 탭의 내용은 기존 "준비중입니다." 안내를 유지한다. 창고·판매칸은 서류 면의 윗선을 가리지 않도록 안쪽에 배치했다.

상단 `TitleText` 뒤에는 `ui-merchant-title-plaque.png` 장식판을 별도 Image로 둔다. 창고 `WarehousePanel`과 판매 `CartPanel`의 배경에는 각각 `ui-merchant-warehouse-grid-panel.png`, `ui-merchant-sale-grid-panel.png`를 Sliced Image로 사용한다. 세 이미지는 `Assets/Art/Generated/UI`에 있으며 제목 글자·아이템 칸을 이미지에 넣지 않아 기존 텍스트와 동적 슬롯이 그 위에 표시된다.

우상단 `Exit`의 X 이미지는 `ui-merchant-close-button.png`를 사용하는 uGUI Image다. `Exit`은 팝업 오른쪽 위를 기준으로 100×100 UI 크기로 배치한다. 씬 프리팹 인스턴스의 기존 fileID/type 연결을 보존하기 위해 원래 SpriteRenderer 컴포넌트는 비활성으로 유지하고, Image는 별도의 fileID로 추가한다.

`MerchantPopup.prefab`은 1920×1080 화면의 Constant Pixel Size Canvas 기준으로 루트가 1200×960, 게시판 배경이 1200×1005.8115(중심 y=22.9058)다. 서류 면과 구매·판매 내용 영역은 1020×760, 창고·판매 패널은 각각 480×680·480×560으로 배치했다. 구매 내용 영역은 서류 면 상단에 맞춘다. 커진 서류 면 주위에 목재 여백이 남도록 게시판을 넓혔고, 루트 크기도 맞춰 수량 입력창의 차단 영역이 게시판을 덮는다. Sliced Image의 `Pixels Per Unit Multiplier`로 나무 프레임의 화면상 두께를 조정하며 루트 Transform Scale은 1을 유지한다.

창고·판매 슬롯 프리팹과 GridLayout 셀은 모두 118×118이며, 두 그리드는 45px 안쪽 여백과 16px 셀 간격을 사용해 480px 패널 안에 3열로 들어간다. 두 슬롯 프리팹의 배경은 `ui-merchant-item-cell-9slice.png`로 통일하고 중앙에 아이템 아이콘, 오른쪽 아래에 수량만 표시한다. 이름·단가 텍스트 오브젝트는 기존 프리팹 인스턴스 참조 보존을 위해 비활성으로 남겨 둔다. `ItemSlotView._nameText`는 선택적 연결이며 기존 창고·판매 슬롯에서는 연결하지 않는다. 이름을 표시하는 씨앗 카드에서만 연결하고 `Bind`/`Clear`가 같은 이름 데이터를 표시·초기화한다. 단가 표시는 슬롯에서 갱신하지 않으며 거래 금액 계산은 `MerchantTradeSite`와 팝업의 예상 판매 금액 표시가 계속 담당한다.

## WarmPixel 프리팹

2026-10-16 새 UI 조립용 프리팹 세 개를 추가했고 2026-10-20 DefenseTest의 실제 UI에 연결했다. 기존 MerchantPopup.prefab 파일과 domain 코드는 유지한다.

| 프리팹 | 구성 |
|---|---|
| `Assets/Prefab/UI/WarmPixelMerchantPopup.prefab` | 1280×640 창, 상단 구매/판매 버튼, 왼쪽 상품 목록, 고정된 오른쪽 판매 명세·합계·판매 버튼 |
| `Assets/Prefab/UI/WarmPixelMerchantItemRow.prefab` | 아이콘·품목명·보유량·단가·감소/증가 버튼·정수 InputField·행 구분선이 있는 재사용 상품 행 |
| `Assets/Prefab/UI/WarmPixelMerchantSaleLine.prefab` | 품목×수량과 품목별 금액을 표시하는 재사용 명세 행 |

전체 창의 `Body/ProductList/ScrollView/Viewport/Content` 아래 당근·감자 행은 상품 행 프리팹의 실제 nested instance이며, `Body/SaleSummary/Body` 아래 두 명세도 명세 행 프리팹의 nested instance다. 상품 목록은 세로 ScrollRect와 RectMask2D로 제한하고 Content의 VerticalLayoutGroup·ContentSizeFitter가 행 추가에 맞춰 높이를 늘린다. 가로 스크롤은 끈다. 두 샘플 행이 viewport에 모두 들어가는 상태에서는 overflow가 없으며 행이 추가되어야 스크롤 범위가 생긴다.

창의 배경은 루트의 `Background`, 제목·탭·닫기·헤더 구분선은 `Header`, 상품 목록과 판매 명세는 `Body`에 둔다. `SaleSummary`도 `Background`, `Header`, `Body`, `Footer`로 구분하고 선택 초기화·판매 버튼은 Footer에 둔다. 재사용 행·스크롤의 기존 배치·참조·nested 관계를 유지하며 [공통 UI 계층 원칙](../UI/Presentation.md#ui-프리팹-계층-원칙)을 따른다.

`Header/GoldIcon`은 기존 이름·40×40 배치를 유지하면서 `Assets/Art/Generated/UI/WarmPixel/merchant-header-icon.png`의 돈주머니·동전 도트 Sprite를 표시한다. 재료 행과 골드 HUD에서 사용하는 원래 골드 코인 Sprite는 변경하지 않는다. 규격은 [헤더 전용 도트 아이콘](../UI/Presentation.md#헤더-전용-도트-아이콘)을 따른다.

기존 당근·감자 예시 행은 비활성 template이며 활성 목록은 실제 상품/선택에서 생성한다. 수량 입력·합계·거래·선택 초기화·닫기·탭 전환은 controller에 연결한다. 기존 Legacy Text와 전용 헤더 아이콘은 유지한다. 자동 Play/화면 검증은 수행하지 않는다.

## 알려진 제약과 TBD

- 새 3마리(및 마차/끈)의 실제 최종 그림이 아직 붙지 않았을 수 있다(스프라이트 자체는 `Shop`/`Merchant`/`TransportBird`에 배선되어 있으나 lift height·duration·지상 착륙 좌표는 프레임 안에서 육안으로 재조정이 필요한 초기 추정값이다).
- 착지 순간 "쿵" 사운드/먼지 파티클을 위한 Animation Event 배선은 제거했다. 프로젝트에 audio/particle 시스템이 생기면 `MerchantCaravan.MoveBuildingAndCarryingBirds` 완료 시점에 새로 연결한다.
- 구매(Buy) 기능은 없다. `TradeResult`에 `InsufficientGold`가 없는 이유이기도 하다 — 지금은 판매(창고→골드)만 있어 골드 부족이라는 결과 자체가 발생할 수 없다. 구매가 생기면 그때 enum 끝에 추가한다. `MerchantPopup`의 구매 탭은 "준비중입니다." placeholder뿐이다.
- 열린 팝업 위에서 world 클릭이 그대로 통과하는 문제는 [UI](../UI/README.md)의 TBD를 따른다. uGUI `EventSystem` 드래그 경로와 `PointerClickRouter`의 world 경로는 별개 입력 계통이라 이번 작업이 새로 만든 문제는 아니다.
- 창고 재고 열거는 `CropCatalog.Definitions`를 순회하는 방식이라, farm 산출물이 아닌 item(예: Pub의 Water/Beer/Bread)은 애초에 판매 목록에 나타나지 않는다 — 창고에 쌓이지 않는 item이라 의도된 동작이다.
- Bird 3마리의 지상 착륙 local position, 각 lift height/duration은 Unity 에디터 육안 검증 후 확정해야 하는 TBD다.
- `MerchantPopup`/`MerchantItemSlot`/`MerchantCartSlot` 프리팹의 실제 레이아웃(칸 크기, 색상, `GridLayoutGroup` 셀 크기)은 디자인 영역이라 수치를 못 박지 않았다 — 에디터에서 사용자가 조정.
- 판매는 batch API만 제공한다. 공유 자원 이관 이후 수량 변경은 ResourceManager.TryExchange를 사용한다.
- 드래그 앤 드롭 팝업의 실제 Play Mode 검증(첫 오픈 슬롯 채움, 재오픈 시 카트 리셋, 드래그 중 상단 퇴장 시 고스트 정리 등)은 이 저장소 작업에서 수행하지 못했다 — Unity 에디터에서 사용자가 확인해야 하는 TBD. batch 거래 트랜잭션 자체는 `Assets/TestOnly/TestMerchantBatchTradeProbe.cs`로 자동 검증 가능하다(§Unity 배선과 검증 도구에 언급 없던 신규 도구, `TestDecisionScenarioProbe.cs`와 같은 IMGUI PASS/FAIL 패턴).

## 관련 문서

- [Player Gold](Inventory_and_Items/Shared_Resources.md) — 골드 잔액과 획득·지출 계약
- [Inventory and Items](Inventory_and_Items/README.md) — `ResourceManager.TryExchange`, `IDataManager.TryGetItemInfo`, item 가격 데이터
- [UI](../UI/README.md) — `PointerClickRouter`, `IClickPopupSource`, `PopBase`/`MerchantPopup`, uGUI 드래그 앤 드롭
- [NPC Presentation](../NPC/Presentation/Adapter.md) — Animator 기반 표현의 선례(`CarryVisualPresenter`)
- [Spawning and Pooling](../NPC/Runtime/Spawning_and_Pooling.md) — 상단이 이 체계를 따르지 않는 이유(Worker 역할이 아님)

## 문서 갱신 조건

방문 연출 순서·타이밍, 클릭 가능 판정, 거래 계약(`TryTrade`/`TradeResult`), Unity 배선이 바뀌면 갱신한다.

## 공유 자원 이관

MerchantTradeSite._warehouse는 scene의 공유 ResourceManager다. 별도 골드 참조는 제거한다. MerchantPopup은 ResourcesChanged를 구독해 재고를 갱신하고 닫기/disable에서 해제한다. 자원 알림은 공급 목록과 견적을 갱신하되 판매 중인 카트를 수정하지 않는다. 성공 후 카트를 비우고, OutOfStock 결과일 때 최신 재고 이내로 카트를 조정한다. 현재 이관 검증은 PROGRESS를 따른다.

2026-10-01 팝업 점검: 닫기 X는 실제 게시판 우측·상단에서 각각25만큼 안쪽에 둔다. 수량창 Blocker는 확장된 게시판 전체를 덮는다. Slider의 FillRect는 Fill(200028), HandleRect는 Handle(200030)을 참조하며 Handle Slide Area는 slider 너비에 맞춰 stretch한다. 확인·취소 버튼은 수량창 하단에서78 높이에 배치해 테두리와 여백을 확보했다. 실제 입력·화면 검증은 별도다.

## 대화·시간 정지 연결 — 2026-11-18

중앙 시간 정지 중 MerchantArrivalScheduler의 만료/즉시 방문과 MerchantCaravan.BeginVisit를 실행하지 않는다. MerchantTradeSite의 거래 명령도 정지 중 거부한다. 튜토리얼은 방문 장소만 비추며 상단을 강제로 등장시키지 않는다.
