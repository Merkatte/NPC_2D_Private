# Construction Presentation

> **씬 삭제 상태 — 2026-12-11:** 본문의 `BuildingTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

## 책임과 주 소유 스크립트

`Assets/Scripts/Actor/ConstructionVisual.cs`는 부지의 자재·골조·가림막 표시와 DOTween 수명을 소유한다. 같은 오브젝트의 BuildingPlot이 제공하는 State/Progress를 읽고 StateChanged를 구독한다. 비용·작업·예약·완공 판정은 변경하지 않는다.

## 변경 유형별 최소 확인 범위

- 단계·애니메이션: ConstructionVisual과 [Plots](Plots.md)의 상태/알림 계약.
- 이미지·배선: BuildingTest의 6개 BuildingPlot, Construction/Stages 이미지 importer, TestOnly/Editor/BuildingConstructionSetup의 ApplyConstructionVisuals.
- DefenseTest 빈 부지 표지판: 해당 씬의 11개 EmptyPlot과 `Construction/construction-sign.png` importer를 확인한다.
- 실제 시설 생성: [Facilities](Facilities.md). 팝업 표시: [UI](UI.md).

## 표시 규칙

- 기본 진행률 0/25/50/75%에서 자재·하부 골조·상부 골조·가림막을 누적 표시한다. 임계값은 Vector4 표현 설정이다.
- 새 레이어는 기본 0.4초 동안 등장한다. 자재는 위에서 내려오고, 골조와 가림막은 아래에서 올라오며 세로 크기와 불투명도를 복원한다. 동일 단계 알림은 재생을 반복하지 않으며 건너뛴 단계는 함께 표시한다.
- Completed에서 기본 0.2초 축소·페이드로 공사 표시를 제거한다. Factory 실패로 UnderConstruction에 남으면 진행률 100%여도 유지한다. 완료 도메인 처리를 애니메이션 종료까지 지연하지 않는다.
- 취소 시 빈 부지 표시를 즉시 복원하고 공사 레이어를 제거한다. 즉시 재착공하면 이전 tween을 취소하고 초기 자세에서 시작한다.
- 활성화 시 현재 상태를 즉시 반영한다. 비활성화 시 구독과 tween을 정리하고 정지 자세를 복원한다. 시간 배율을 따른다.

## 배선과 제약

같은 부지 루트에 BuildingPlot과 ConstructionVisual을 연결한다. EmptyPlot은 항상 직접 자식이다. 선택적 `_layersRoot`가 없으면 기존처럼 Materials/LowerFrame/UpperFrame/Cover도 부지의 직접 자식이며, 연결하면 네 레이어는 그 Transform의 직접 자식이어야 한다. `_layersRoot`는 자기 Transform 또는 부지의 직접 자식만 허용하고 EmptyPlot 자체는 허용하지 않는다. 네 SpriteRenderer는 서로 달라야 하고 sprite가 있어야 한다. 표시 자식에는 collider를 두지 않는다. 부지·시설 루트와 작업점은 애니메이션 대상이 아니다.

DefenseTest 깊이 조립은 identity Transform `ConstructionLayers`를 부지 바로 아래 만들고 네 레이어만 현재 자세를 보존해 옮긴 뒤 `_layersRoot`를 연결한다. 이 컨테이너의 SortingGroup/GroundDepthSort는 plot root를 ground anchor로 사용한다. EmptyPlot·완공 시설·시설 잔해는 공사 그룹 밖에 남기며, 단계 표시와 tween은 기존 네 레이어만 계속 제어한다. 조립 명령은 [공통 깊이 표현](../../NPC/Presentation/Adapter.md)의 `DepthOrderSetup`이 소유한다. 미배선 씬은 기존 직접 자식 구성을 유지한다.

BuildingTest는 기존 Materials/EmptyPlot을 재사용하며 Scaffolding을 LowerFrame으로 전환한다. 새 세 레이어는 1536×1024, PPU150, bottom-center pivot, sorting order 5/6/7, 공통 localY 1.0866667이다. 자재 importer·위치는 기존값을 유지한다. 새 레이어의 발바닥 기준을 기존 그림과 맞춘 오프셋이다.

DefenseTest의 EmptyPlot 11개는 밭 대신 망치 문양 나무 표지판 `Assets/Art/Generated/Buildings/Construction/construction-sign.png`를 사용한다. 이미지 원본은 1254×1254 RGBA, Single Sprite, PPU300, center pivot이며 자식의 local position `(0,3,0)`과 sorting order1을 유지하고 scale을 `(0.6,0.6,1)`로 설정한다. 보이는 표지판 폭은 약1.72 world units다. 빈 부지6개는 활성, `_initialFacility`가 연결된 기존 시설5개의 표지판은 편집 상태에서도 비활성으로 저장한다. 런타임 표시 전환은 기존 ConstructionVisual이 소유하며 실제 농장 Soil 이미지는 교체하지 않는다. 이 배선은 DefenseTest 씬에 적용한 설정이며 전체 DefenseSetup 재생성 도구는 수정하지 않았다.

DefenseTest의 신축 가능 빈 부지6개는 건물 밑변 정렬과 함께 공사 레이어를 보정했다. LowerFrame/UpperFrame/Cover의 local position은 `(0.028,-1.318,0)`, 골조 scale은 `(1.05,1.8,1)`, Cover scale은 `(1.4,1.8,1)`이다. 자재와 EmptyPlot 및 기존 시설5개 부지는 유지한다. 가림막 PNG 전체 사각형 대신 실제 천 내부 범위(이미지 x270~1260, y260~800)를 기준으로 계산했으며, 보정 후 천 내부 x±4.62/y1.37~7.85가 신축 건물의 최대 표시 범위 x±4.48/y1.5~7.72를 포함한다. 천 내부 alpha는 최소251/255로 완전 불투명255를 보장하는 새 아트는 아니다. 외곽까지 포함한 표시 폭은 약9.98로 가로 부지 간격11 이내다.

이6개 ConstructionLayers의 GroundDepthSort `_groundYOffset`은 `-0.01`이며 같은 입구 깊이의 시설보다 앞에 그린다. 정지 자세의 가림 범위를 보정한 것으로 기존 등장·퇴장 중 투명도/크기 변화와 단계 임계값은 유지한다. 수동 `Tools/NPC/Defense/Apply Depth Order`는 현재 offset을0으로 다시 설정하므로 이 씬 보정 후 재실행 시 해당값을 보존/재적용해야 한다. 이 변경에서는 전체 재생성 메뉴를 실행하거나 생성 도구를 수정하지 않았다.

전용 적용 메뉴는 세 이미지 import와 BuildingTest 부지 6개만 변경하며 저장되지 않은 씬·Play·컴파일·PrefabStage에서는 거부한다. 원래 씬 구성을 복원한다. 전체 Setup은 더 넓은 초기 조립 작업이므로 표현만 갱신할 때 사용하지 않는다.

검증 결과는 PROGRESS를 따른다. 자동 Play/게임 화면 검증은 제외하며 실제 단계 전환·레이어 겹침·취소/재착공은 사람 확인 항목이다.
