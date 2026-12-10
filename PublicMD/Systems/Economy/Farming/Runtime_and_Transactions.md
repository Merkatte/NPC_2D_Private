# Farming Runtime and Transactions

> **씬 삭제 상태 — 2026-12-11:** 본문의 `FarmerTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

## 기능 목적

농경지 배치별 current crop, phase, progress, 분산 작업 위치와 수확물 인도 transaction을 소유한다.

## 책임 경계

- `FarmWorkSite`는 crop 선택, Growing/Harvesting 전환, pending yield와 수확물 인도를 소유한다. 농장이 작기별 파종용 수확물과 판매분으로 돌아온 미인도 수확물을 보관한다. 종묘장이 다음 작물과 미사용 예약 씨앗 수량을 보관한다.
- `FarmWorkSite`는 Farming과 Harvest를 phase로 게이트된 두 capability로 노출한다.
- `FarmWorkSite`는 작업 영역을 격자로 나누고 Farming/Harvest batch마다 한 작업 위치를 제공한다.
- `FarmWorkPhase`는 Growing과 Harvesting 상태를 식별한다.
- runtime 상태가 성공적으로 바뀐 뒤 `StateChanged`를 발행하지만 구체 presentation을 참조하지 않는다.

## 현재 실행 흐름

```text
FarmSeedSource.TryPlantSeed(seedItemId)
  -> catalog membership + Seed category + 대상/창고 수명 검증
  -> FarmWorkSite.TryPlantCrop(definition, warehouse) (internal)
  -> 초기화 성공 + 유효 definition + current crop 없음 확인
  -> ResourceManager.TrySpend({seedItemId: SeedsPerPlant}) 전량 차감 성공
  -> current definition + Growing + progress 0 + pending yield 초기화
  -> StateChanged (재고와 농장 상태 확정 이후)

CanInteract(Farming)  -> crop 있음 + Growing phase
CanInteract(Harvest)  -> crop 있음 + Harvesting phase

TryInteract(Farming, strength)
  -> progress 증가, max에서 Harvesting으로 전환
  -> StateChanged

TryInteract(Harvest, strength, cargo)
  -> pending yield가 없으면 1회만 roll
  -> 반복 중이면 작기 전체에서 다음 파종분만 남김
  -> cargo.TryAdd(outputItemId, 남은 판매분)
  -> 운반·파종분 확보 모두 0이면 false
  -> 부분 수락: 수락량만 pending에서 차감하고 progress 유지, true
  -> 판매분 전량 인도: progress 감소, 0이면 다음 파종을 확정하거나 빈 밭으로 전환
  -> 성공한 상태 변경만 StateChanged

TryGetActionPosition(Farming | Harvest, registered farm destination)
  -> 4 x 2 cell 순서를 shuffle
  -> 한 cycle에서 중복 없이 셀 선택
  -> 셀 내부 jitter를 더해 world position 반환
  -> 배선·영역 오류 시 한 번 경고하고 registered destination 반환
```

농사 중 판매분은 `InteractionRequest.Cargo`(요청자가 들고 온 `ICarriedInventory`)로 인도한다. 창고까지의 운반과 입고는 [Inventory and Items](../Inventory_and_Items/README.md)가 소유한다. cargo가 없는 Harvest 요청은 한 번만 오류 로그를 남기고 거부한다.

pending yield는 한 번 굴린 뒤 판매분과 종묘장 파종분 처리가 끝날 때까지 유지되며 재굴림하지 않는다. 부분 수락은 실제 작업 성과이므로 성공으로 보고하되 progress는 소모하지 않는다. 최종 수확 뒤 visual 완료를 기다리지 않고 수동 밭은 선택 대기 상태가 된다. 관리 밭의 반복·부족·해제 규칙은 [종묘장](Seed_Nursery.md)을 따른다.

Farming과 Harvest가 phase로 배타적이므로 selector는 `FarmWorkPhase`를 직접 읽지 않고 평소의 `CanInteract` 조회만으로 "지금 수확 가능한 밭인지"를 판단한다.

## 주 소유 스크립트

| 경로 | 한 줄 책임 |
|---|---|
| `Assets/Scripts/System/Farming/FarmWorkSite.cs` | 농장 runtime crop·progress·phase, Farming/Harvest capability, 분산 작업 위치, 수확물 인도와 상태 알림 |
| `Assets/Scripts/System/Farming/FarmWorkPhase.cs` | Growing과 Harvesting phase 식별 |
| `Assets/Scripts/Actor/FarmSeedSource.cs` | 밭 클릭 가능 여부, 보유 씨앗 조회, catalog 검증과 심기 요청 진입점 |
| `Assets/Scripts/Enum/SeedPlantResult.cs` | 심기 성공·대상 사용 불가·이미 심어진 밭·잘못된 씨앗·재고 부족·설정 오류 구분 |

## 변경 유형별 최소 확인 범위

| 변경 | 먼저 읽을 파일·문서 |
|---|---|
| 씨앗 선택·소비·심기 | `FarmSeedSource.cs`, `FarmWorkSite.cs`, `SeedPlantResult.cs`, [Definition](Definition_and_Catalog.md), [Inventory](../Inventory_and_Items/README.md), [UI](../../UI/README.md) |
| progress·phase·crop 종료 | `FarmWorkSite.cs`, [Definition and Catalog](Definition_and_Catalog.md) |
| 수확물 인도·pending yield | `FarmWorkSite.cs`, [Inventory and Items](../Inventory_and_Items/README.md) |
| Farming/Harvest 게이트 | `FarmWorkSite.cs`, [Farming Action](Farming_Action.md), [Selector and Queue](../../NPC/Decision_and_Actions/Selector_and_Queue.md) |
| 상태 이벤트·visual 동기화 | `FarmWorkSite.cs`, [Crop Presentation](Crop_Presentation.md) |
| 농장 게이지 | `FarmWorkSite.cs`, [UI](../../UI/README.md) |
| 작업 위치 분산 | `FarmWorkSite.cs`, [Interaction and Destinations](../../World/Interaction_and_Destinations.md), [Selector and Queue](../../NPC/Decision_and_Actions/Selector_and_Queue.md) |

## 불변 규칙

- phase, progress, current crop은 scene의 `FarmWorkSite`만 저장한다.
- 심기는 current crop이 없는 밭만 허용한다. progress 0이어도 이미 심은 작물은 교체·취소할 수 없다.
- `TryPlantSeed`는 검증 후 정의의 SeedsPerPlant만큼 차감 성공 시에만 작물을 적용한다. 차감과 상태 확정 사이에 외부 callback이나 추가 실패 분기를 두지 않는다.
- public 무료 선택 API는 제거했다. `_startingDefinition`은 배치 시 초기 작물 설정에만 사용하며 수동 심기는 FarmSeedSource, 반복 지정은 SeedNurseryFacility를 거친다.
- 수동 씨앗창의 후보 조회·선택·확정 전 취소는 재고와 농장을 변경하지 않는다. 재활성화는 이미 심은 작물이나 창고 재고를 초기화하지 않는다.
- current crop이 없거나 invalid하면 Farming과 Harvest interaction을 모두 정상적으로 거부한다.
- 파종분을 제외한 판매분이 전부 운반되기 전에는 progress를 소모하지 않는다.
- 거부된 yield는 재롤하지 않으며 production 난수는 주입된 `IRandomSource`만 사용한다.
- 농장이 수확 시 판매분을 요청 cargo로 넘긴다. 밭을 제거해 운반할 수 없게 되면 남긴 파종분 중 미운반 판매분만 창고에 환급한다.
- 위치는 batch를 구성할 때 한 번만 선택하며 같은 batch의 Move와 작업 action이 공유한다.
- 기본 4 x 2 작업 셀은 한 순환 안에서 중복 없이 배정되지만 위치 예약·반납은 하지 않는다. 8명을 초과하거나 이전 batch가 끝나기 전에 순환하면 작업 위치가 겹칠 수 있다.
- 작업 위치용 난수는 yield 난수와 분리하며 utility 후보 평가 중에는 소비하지 않는다.
- presentation subscriber 부재는 gameplay 동작에 영향을 주지 않는다.

## Unity 배선과 검증 도구

- `FarmWorkSite`에는 yield용 `SeededRandomSource`, 작업 영역 `BoxCollider2D`와 위치용 `SeededRandomSource`를 연결한다. 수확물 목적지 inventory는 더 이상 농장에 배선하지 않는다(`_outputInventorySource` 제거).
- `FarmerTest.unity`는 2026-09-18 구조 Gate에서 발견된 공유 난수원 배선을 교정했다. Soil scene instance에 위치용 `SeededRandomSource`를 추가하고 `_workPositionRandomSource`만 override하여 yield와 분리했다. 두 seed 값은 기존 값 1을 유지한다. 원본 `Soil.prefab`은 여전히 같은 난수원 참조를 공유하므로 다른 scene이나 신규 인스턴스에 이 수정이 자동 적용되지는 않는다.
- 위치 dependency가 누락되거나 영역이 유효하지 않아도 생산 provider 초기화는 실패시키지 않고 기존 농장 중심을 사용한다.
- `FarmerTest`의 `TestFarmProductionWindow`는 FarmWorkSite·Warehouse·CropCatalog·ItemDataContext가 배선되어 있으며, 자체 probe cargo로 Harvest를, `WarehouseDepositPoint`로 Deposit을 각각 실행한다.
- Seed Phase 1 Carrot/Potato 선택·진행·입고 Play Mode 시나리오는 2026-09-01 사용자 확인으로 통과했다. Harvest/cargo 경로의 Play Mode 검증은 2026-09-04 기준 `NOT VERIFIED`다.

### 2026-09-22 심기 연결

FarmerTest의 `/InGameObjects/Map/Soil` 인스턴스에 FarmSeedSource를 추가하고 FarmWorkSite·ResourceManager·CropCatalog·ItemDataContext를 명시적으로 연결했다. 기존 collider·레이어·Hierarchy를 유지하며 시작 작물만 null로 override한다. 건설 이관에서는 Soil prefab에도 빈 밭과 명시적 dependency 주입을 위한 CompletedBuildingFacility 연결을 추가한다. 두 TestFarmProductionWindow의 선택 버튼도 이 source를 사용해 실제 씨앗을 소비한다.

`Tools/NPC/Farming/Run Seed Checks`는 임시 객체로 production transaction을 검사하고 정리하며 플레이어 밭·재고를 변경하지 않는다. host 대체 환경에서 이 검사 39개와 UI/router 검사 12개를 통과했다. native Unity 실행·화면 결과는 PROGRESS를 따른다.

## 알려진 제약과 TBD

- 공유 창고는 용량 제한이 있다. 부분 입고 잔량을 cargo에 보존하고 가득 찬 창고밖에 없으면 Farmer는 Idle 후 재판단한다.
- 수동 밭과 종묘장의 첫 파종·부족 후 재개에는 창고 씨앗이 필요하다. 같은 작물의 반복 재배는 해당 작기의 수확물에서 파종분을 확보하므로 창고 씨앗이 0개여도 계속할 수 있다.
- 밭마다 작물이 다르거나 재파종으로 품목이 바뀔 수 있다. 부분 적재한 농부는 다음 수확 품목이 다르면 먼저 입고한다. 이동 중에 품목이 바뀐 경우 수확 요청을 거부하고 다시 판단한다.

## 관련 문서

- [Farming index](README.md)
- [Definition and Catalog](Definition_and_Catalog.md)
- [Crop Presentation](Crop_Presentation.md)
- [Inventory and Items](../Inventory_and_Items/README.md)

## 문서 갱신 조건

crop 선택, phase/progress, capability 게이트, 수확물 인도, 최종 cycle 종료와 `StateChanged` 의미가 바뀌면 갱신한다.

## 건설·공유 자원 연결

FarmSeedSource가 전달하는 공유 ResourceManager의 DeferNotifications 범위 안에서 씨앗 지출과 SetCrop을 완료한다. 수량 알림에서 다시 심기를 요청해도 이미 작물 상태가 확정돼 있다. SeedSelectionPopup은 자원 알림에 맞춰 재고를 표시하고 바인딩/닫기 수명을 정리한다.

새 완공 Farm은 빈 밭으로 생성하며 Factory가 plot 외곽 작업 영역·공유 자원·catalog를 주입한 뒤 초기화한다. 작업 위치 난수와 수확량 난수는 별도 source다. 시설 후보 비교는 등록 anchor를 사용하고 작업점 난수는 선택 후 소비한다. 클릭 collider와 FarmSeedSource는 같은 오브젝트에 연결하며 부지의 공사 클릭 source는 완료 후 비활성이다.

## 대화·시간 정지 연결 — 2026-11-18

FarmWorkSite의 씨앗 심기 명령은 중앙 게임 시간 정지 중 거부한다. 대화 UI를 우회한 즉시 상태 변경도 진행되지 않는다.

## 성장용 기여량

Farming 성공 결과는 최대 진행도 이내의 실제 증가분(FarmProgress), Harvest 성공 결과는 새로 운반한 생산량과 그 작업에서 처음 확보한 파종분의 합(HarvestItems)을 반환한다. 이전에 인정한 파종분이 해제되어 봇짐으로 돌아가도 기여를 다시 지급하지 않는다. 작업·수확은 중앙 시간 정지와 유효하지 않은 strength를 거부한다. provider는 개인 숙련도를 변경하지 않는다.
