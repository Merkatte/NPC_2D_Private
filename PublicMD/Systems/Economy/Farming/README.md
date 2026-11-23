# Farming

농경지 runtime, crop definition, 작물 표현과 농사 action의 현재 구현을 연결하는 기능 인덱스다.

## 세부 기능 선택

| 작업 | 문서 |
|---|---|
| 씨앗 심기·소비·농장 progress·phase·수확물 인도 | [Runtime and Transactions](Runtime_and_Transactions.md) |
| 종묘장 밭 지정·씨앗 예약·반복 재배와 팝업 | [Seed Nursery](Seed_Nursery.md) |
| crop 생산 규칙·catalog·검증 | [Definition and Catalog](Definition_and_Catalog.md) |
| 성장 stage sprite·cascade animation·수확 소멸 | [Crop Presentation](Crop_Presentation.md) |
| Farming/Harvest action 실행과 NPC 비용·작업 모션 | [Farming and Harvest Actions](Farming_Action.md) |

수확물을 창고까지 운반·입고하는 흐름은 [Inventory and Items](../Inventory_and_Items/README.md)가 소유한다.

## 전체 흐름

```text
빈 밭 클릭 -> 씨앗 popup -> FarmSeedSource -> 작물별 파종량 소비 + FarmWorkSite runtime crop 설정
Farmer selector -> FarmWorkSite.TryGetActionPosition (batch당 1회)
  -> MoveAction + 같은 위치를 공유하는 FarmingAction batch (Growing)
  -> 또는 MoveAction + HarvestAction 1회 (Harvesting)
  -> FarmWorkSite.TryInteract
  -> Growing progress 증가 / Harvesting: 수확물을 요청 cargo로 인도
  -> StateChanged
     -> FarmCropPresenter -> CropVisualAnimator[]
  -> 봇짐이 차면 selector가 Warehouse Deposit queue로 전환
```

`FarmWorkSite`가 current crop과 생산 transaction을 소유한다. `FarmProductionDefinition`은 공유 생산·표현 정의이며, `FarmCropPresenter`는 read-only 상태 이벤트를 소비할 뿐 gameplay 상태를 변경하지 않는다.

## 기능 간 불변 방향

- selector와 NPC는 crop 종류·stage sprite·yield를 저장하지 않는다. NPC가 보유하는 것은 item id와 수량뿐이다.
- presentation은 inventory, progress, phase나 current definition을 변경하지 않는다.
- 농장은 판매분을 요청 cargo로 인도하고, 파괴로 수거가 불가능해진 파종용 보류분만 창고에 환급한다.
- 최종 수확 시 수동 밭은 비워지고, 준비된 종묘장 계획이 있으면 같은 transaction에서 새 작물이 자라기 시작한다.
- crop별 공유 값은 ScriptableObject, 농장 배치별 상태는 scene의 `FarmWorkSite`가 소유한다.
- 작업 위치 난수와 yield 난수는 서로 다른 `SeededRandomSource`를 사용한다.

## 관련 문서

- [Interaction and Destinations](../../World/Interaction_and_Destinations.md)
- [Inventory and Items](../Inventory_and_Items/README.md)
- [UI](../../UI/README.md)
- [Seed System Implementation Plan](../../../Plans/Seed_System_Implementation_Plan.md)

## 문서 갱신 조건

세부 기능 추가·삭제, leaf 간 의존 방향 또는 전체 farming flow가 바뀌면 갱신한다. 세부 구현 변경은 해당 leaf만 갱신한다.
