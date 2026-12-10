# Codex 작업 하네스 구현 계획

> **씬 삭제 상태 — 2026-12-11:** 본문의 `FarmerTest` · `GuardTest` · `HarnessTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

> 문서 상태: 구현 완료, 외부 Batch·Windows 실기 검증 대기 0.2
>
> 기준일: 2026-09-17
>
> 목표 아키텍처: [`HARNESS_ARCHITECTURE.md`](../HARNESS_ARCHITECTURE.md)

## 1. 목표

프로젝트 Skill로 호출된 루트 Codex가 작업을 조정하고, 에이전트와 독립된 결정적 하네스가 후보 결과물을 검사하며, 증거가 있는 `PASS`만 최종 완료 후보가 되게 한다.

이 계획은 gameplay 기능을 추가하지 않는다. 기존 `NPC Harness v1` prototype을 재사용 가능한 Unity 작업 어댑터와 결정적 gate로 분해한 뒤, Skill·Reviewer·선택적 작업 에이전트를 순서대로 연결한다.

## 2. 완료 조건

- 새 checkout의 macOS와 Windows에서 같은 gate 명령과 결과 schema를 사용한다.
- Codex가 없어도 정상 fixture와 고장 fixture를 결정적으로 판정한다.
- 작업자의 완료 보고만으로 성공하지 않고 GateResult 증거를 요구한다.
- 프로젝트 Skill이 직접 작업, 단일 작업자와 복수 작업자 중 최소 실행 방식을 선택한다.
- 변경 작업 후 결정적 gate를 통과해야 Reviewer 단계로 이동한다.
- Reviewer의 blocking finding을 수정하면 결정적 gate를 다시 실행한다.
- 실행별 manifest, gate result, review와 로그가 `.harness-runs/<runId>`에 남는다.

## 3. 단계

| ID | 단계 | 핵심 산출물 | 상태 |
|---|---|---|---|
| H-01 | 아키텍처 경계 | 오케스트레이터·하네스·Reviewer 책임과 신뢰 경계 | completed |
| H-02 | GateResult 기반 | 공통 result contract, schema, check별 증거와 판정 테스트 | completed |
| H-03 | HarnessBeacon 결정적 profile | 구조·Play Mode gate, 정상·고장 fixture | completed |
| H-04 | cross-platform runner | tracked project file, macOS/Windows launcher, 동일 exit code | implementation complete / batch and Windows runtime pending |
| H-05 | 단일 작업 오케스트레이터 Skill | 루트 Codex의 scope→candidate→gate→완료 흐름 | completed |
| H-06 | 수정 루프 | 실패 증거를 이용한 bounded remediation과 재검증 | completed |
| H-07 | 독립 Reviewer | read-only review contract와 blocking finding 처리 | completed |
| H-08 | 선택적 멀티에이전트 | 비중첩 assignment, 결과 취합과 충돌 방지 | completed |
| H-09 | 하네스 회귀 평가 | 정상·오염 fixture와 거짓 통과 방지 suite | completed |
| H-10 | 선언형 scene gate | 공통 check registry와 JSON manifest 기반 구조 검증 | completed |
| H-11 | 역할 Scope Gate | SkillPolicy·WorkerAssignment와 실제 diff 기반 `assemble-unity-objects` 경계 검증 | completed |
| H-12 | 실제 Farmer 씬 구조 Gate | 읽기 전용 저장본 검사, 배선 고장 fixture, CLI/Editor 연결 | implementation and independent self-tests complete; final run/review evidence in PROGRESS |
| H-13 | 가벼운 리뷰 증거 연결 | pinned request/snapshot, compact 문서 기반 리뷰, 누락·stale 차단 | implementation and 121 runner self-tests verified; final candidate evidence in PROGRESS |
| H-14 | 실제 씬 작업 경로 | 셸 기반 Unity API 작업 복사본, 지정 asset 반영, 공통 최소 확인 | implementation and isolated Unity scene/prefab smoke verified; final regression/review in PROGRESS |
| H-15 | Unity CLI transport | 열린 Editor의 공식 CLI 연결, 명시적 기존 방식 선택, 동일 검증 기준 | 구현·검증 상세는 PROGRESS |

## H-15 Unity CLI transport

2026-09-26 사용자 선택: “CLI 실행·연결부터 전환”. 전면 재설계와 Play/화면 검증 확대는 범위 밖이다.

- 열린 Editor의 `verify` 기본 경로를 공식 Unity CLI로 바꾼다. `--editor-transport unity-cli|file-bridge`와 `--unity-cli` override를 제공한다.
- 명시적 프로젝트 경로와 고정 C# 호출로 기존 Editor gate entry를 실행한다. 실제 프로젝트를 다시 확인하고 기존 profile만 허용한다.
- CLI 오류·내부 eval 오류·잘못된 프로젝트·누락/불일치 결과·timeout은 성공으로 처리하지 않는다. 실패를 구제하는 자동 fallback은 없다.
- 늦은 이전 호출 결과가 재시도를 통과시키지 못하도록 호출별 고유 결과 파일을 사용한다. 토큰을 코드나 증거에 복사하지 않는다.
- 기존 GateResult, validator, assertion, batch 경로와 gameplay는 유지한다. 별도 CLI/패키지 자동 설치, Editor 종료·저장·Play 진입은 하지 않는다.

수용 조건: 변경 전 121개 runner self-test 보존 및 재실행, 독립 연결부 오류/경계 테스트, .NET/Unity 컴파일, 공식 CLI를 거친 FarmerScene.Structure v1의 실제 읽기 전용 실행, 독립 후보 리뷰. 수정 예산 2회. 별도 Builder 작업과 사용자가 설치한 패키지 변경은 보존한다.

검증기 원래 target은 net10.0이다. 현재 환경의 .NET 9 SDK에서는 프로젝트 target을 변경하지 않고 `dotnet msbuild Tools/NpcHarness/NpcHarness.csproj -restore -p:TargetFramework=net9.0 -p:TargetFrameworks=net9.0`으로 호환 빌드해 `dotnet Tools/NpcHarness/bin/Debug/net9.0/NpcHarness.dll <command>`를 검증한다. 기본 `.cmd`/`.sh` 실행에는 기존대로 .NET 10 SDK가 필요하다. 이 호환 검증을 .NET 10 실기 검증으로 기록하지 않는다.

## 4. H-02 — GateResult 기반

### 범위

- Job 실행 결과와 분리된 `HarnessGateResult`
- `Pass`, `Fail`, `InfrastructureError` 구분
- check별 ID, expected, actual과 message
- artifact, changed file과 시작·종료 시간
- 중복 check ID 거부
- JSON Schema
- Unity 의존 없는 판정 builder 테스트

### 제외

- Git baseline 수집
- Play Mode 결과 통합
- 외부 runner에서 schema validation
- 프로젝트 Skill과 에이전트 호출

### 종료 조건

- 전체 `Assets/Editor/NpcHarness/**/*.cs` 독립 컴파일 성공
- 정상, check 실패, infrastructure failure, 중복 ID와 증거 보존 테스트 통과
- `gate-result.schema.json` JSON 파싱 성공
- Unity Test Runner에서 같은 테스트 통과

네 조건을 모두 통과했다. Unity Editor의 EditMode Test Runner에서도 6개 테스트가 통과했다.

## 5. H-03 — HarnessBeacon 결정적 profile

### 범위

- `HarnessBeacon.Structure` profile
- 기존 scene validator를 check별 GateResult로 변환
- Play Mode 성공 로그 정확히 1회
- Play Mode 중 Error, Assert와 Exception 0건
- timeout과 Unity 실행 실패를 candidate failure와 구분
- 정상 fixture와 다음 고장 fixture
  - HarnessTest component 누락
  - LineRenderer 또는 material 누락
  - Camera 설정 불일치
  - 성공 로그 0회 또는 2회
  - Play Mode 오류 로그

### 종료 조건

- 정상 fixture는 `Pass`
- 각 고장 fixture는 대응 check ID의 `Fail`
- Unity 미설치·process crash는 `InfrastructureError`
- result JSON과 process exit code가 일치
- 검증 후 tracked asset에 예상하지 않은 변경이 없음

구조 검증과 Batch 진입점은 GateResult를 반환한다. Play Mode 판정도 같은 계약으로 통합했고, 성공 로그 0회·2회, 오류 로그, timeout, 예기치 않은 종료와 구조 실패의 순수 판정 fixture를 추가했다. 실제 HarnessBeacon scene의 정상 fixture는 Unity PlayMode에서 9개 check `Pass`와 자동 종료를 확인했다. 구조·runtime·infrastructure 고장 fixture는 실제 asset을 손상시키지 않는 순수 observation으로 대응 check ID의 `Fail`을 검증했다.

## 6. H-04 — Cross-platform runner

- `Tools/NpcHarness`의 빌드 project file을 Git에 추적한다.
- 자연어 분류, Codex 재호출과 고정 Job 생성을 제거한다.
- runner는 명시적인 `verify`, `run-adapter`, `self-test` 명령만 제공한다.
- Unity 경로는 명시적 override와 macOS/Windows 기본 위치를 지원한다.
- `.cmd`와 shell wrapper는 같은 runner를 호출하는 편의 진입점으로만 둔다.

종료 조건은 새 checkout에서 외부 NuGet package download 없이 SDK-local restore/build가 가능하고 두 플랫폼 명령 계약이 동일한 것이다.

tracked `NpcHarness.csproj`, root `.cmd`/`.sh`, macOS·Windows Unity 탐색과 공통 exit contract를 구현했다. macOS에서 build와 self-test는 통과했으며 열린 Editor lock은 `InfrastructureError`로 차단됐다. 실제 Unity Batch end-to-end와 Windows 실기 실행은 환경 검증이 남아 있다.

## 7. H-05~H-08 — Skill과 에이전트 연결

### 단일 작업 Skill

Skill은 `PublicMD/ProjectStructure.md` routing, scope 작성, 후보 확인, gate 호출과 완료 판정만 지시한다. 결정적 로직을 Markdown으로 다시 구현하지 않는다.

### 수정 루프

GateResult의 실패 check만 근거로 수정 범위를 만들며, retry 상한을 RunManifest에 기록한다. 후보가 변경되면 이전 gate result는 만료된다.

### Reviewer

결정적 gate 통과 후 별도 읽기 전용 에이전트가 원본 요청, 관련 문서, diff와 GateResult만 검토한다. 구현자의 결론은 제공하지 않는다.

### 선택적 멀티에이전트

읽기 전용 조사는 병렬화할 수 있다. 쓰기 작업은 경로가 겹치지 않을 때만 병렬화하며, 그렇지 않으면 순차 실행 또는 격리된 worktree를 사용한다.

구현은 `.codex/skills/orchestrate-unity-work`와 `.codex/skills/reviewing-unity-candidate`에 있다. bounded retry ledger, WorkerAssignment/WorkerReport, native collaboration subagent 조정, 결정적 Pass 뒤 독립 Reviewer와 stale result 무효화를 포함한다. Reviewer Skill은 독립 forward-test에서 passing gate를 보존하면서 Major 결함 2개를 검출했다.

## 8. 검증 매트릭스

| 대상 | 정적 | Edit Mode | Play Mode | 독립 Review |
|---|---:|---:|---:|---:|
| GateResult contract | 필수 | 테스트 실행 | 해당 없음 | H-02 종료 전 선택 |
| HarnessBeacon structure | schema + compile | 필수 | 해당 없음 | H-03 종료 시 |
| HarnessBeacon runtime | compile | 선행 구조 gate | 필수 | H-03 종료 시 |
| cross-platform runner | build + schema | Unity 호출 smoke | runtime profile smoke | H-04 종료 시 |
| project Skill | quick_validate | dry scenario | 실제 단일 작업 | 독립 forward-test |

## 9. 위험과 대응

- Unity가 열린 상태에서 Batch 실행하면 프로젝트 lock 때문에 실패한다. runner는 이를 infrastructure failure로 보고 mutation을 시작하지 않는다.
- 검증 코드와 후보를 같은 Run에서 함께 변경하면 자기 채점이 된다. 하네스 변경은 별도 self-test 단계에서 검증한다.
- Unity-generated `.csproj`는 checkout 간 계약이 아니다. runner project는 `.gitignore` 예외와 함께 추적한다.
- Reviewer와 구현자가 같은 결론을 공유하면 독립성이 약해진다. Reviewer에는 원본 증거만 제공한다.

## 9.1 H-10 — 선언형 scene gate

사용자 요청마다 구조 Gate C#을 새로 만들지 않도록 `HarnessTest.SquareCharacter.Structure`의 20개 assertion을 `Tools/NpcHarness/Profiles/square-character-structure.json`으로 이동했다. Unity 공통 evaluator는 현재 `object-layout`, `exact-children`, `line-renderer-shape`, `line-renderer-material`만 허용한다. loader는 raw JSON의 필수 필드와 값 종류를 확인하고 중복·미등록 필드와 알 수 없는 check type을 evaluation 전 infrastructure error로 거부한다.

profile 전용 C#은 manifest 경로와 runner entry point만 등록한다. check ID, expected 값, 메시지, hierarchy path와 LineRenderer 구조는 manifest가 소유한다. 새 요구가 기존 primitive로 표현되면 JSON profile만 추가하고, 표현할 수 없을 때만 별도 Run에서 공통 primitive를 확장한다.

## 9.2 H-11 — 역할 Scope Gate

역할 Skill의 반복 경계를 `SkillPolicy` v1, run별 축소 범위를 `WorkerAssignment` v1로 직렬화했다. Policy의 `candidateRules`는 경로와 확장자를 한 쌍으로 제한하고, WorkerAssignment의 `execution.kind`는 `harness-job`, `direct-code`, `raster-art` 중 하나를 선택한다. 공통 필드는 objective, context, writable·forbidden path, Tool, artifact, baseline과 검증 요구를 표현하고 역할별 execution은 Job, C# source/document, PNG/reference/import 요구를 표현한다. 루트가 위임 전에 기록한 assignment SHA-256에 baseline dirty snapshot을 결합한다.

`assemble-unity-objects` 정책은 현재 adapter의 `Assets/TestOnly` scene/material과 등록 Tool만 허용한다. `author-unity-code`는 production C# 경로와 해당 Systems 문서, 신규 source companion `.meta`만 허용한다. `create-project-sprites`는 `Assets/Art/Generated`의 단일 exact PNG만 허용하고 importer `.meta` 직접 수정을 금지하며 PNG chunk 순서·CRC·필수 palette·critical chunk·scanline filter를 포함한 IDAT decode와 reference 기반 strict import spec을 검사한다. Scope Gate는 작업별 기능·Scene·시각 acceptance를 대신하지 않는다. worker는 candidate와 evidence를 반환하고, 루트 오케스트레이터가 pre-delegation assignment hash로 Scope Gate를 실행한 뒤 assignment에 지정된 acceptance profile을 별도로 실행한다.

## 9.3 H-12 — 첫 실제 씬 적용 범위 (2026-09-18)

`FarmerScene.Structure` v1의 범위는 `FarmerTest.unity`의 저장된 배선이다. NPC role/selector/pool, Farm/Warehouse destination와 provider registry, 입고 inventory identity, 농장 난수·영역, crop/item 참조를 검사한다. 비어 있는 시작 작물과 optional parent를 허용한다. preview scene으로 관찰하고 user scene·production asset을 저장하지 않으며, 검사 전후 의존 파일 해시와 열린 씬 구성을 비교한다. dirty target/dependency, Play Mode·compile/import 중 요청은 infrastructure failure다.

수락은 별도 작업자가 작성한 `Harness.FarmerStructure.SelfTest` v1과 실제 저장본의 `FarmerScene.Structure` 결과, 기존 fixture 회귀, 독립 read-only review로 확인한다. 원본 `HarnessTest.unity`의 기존 사용자 변경은 보존한다. 후속 단계는 transaction Play Mode, 실제 Farmer 행동, 제한된 참조 편집 도구, 동일 후보에 연결된 composite acceptance이며 H-12 통과를 해당 단계 완료로 간주하지 않는다.

첫 실제 실행에서 `farm.independent-random`이 기존 Soil prefab의 난수원 공유를 발견했다. 검사와 독립 기대값을 유지하고, Unity Editor API로 FarmerTest scene instance의 위치용 RNG를 분리했다. 이 단일 배선 교정은 최초 사용자 요청의 실제 씬 적용 범위에 포함하며 source prefab·다른 씬은 변경하지 않았다. 기존 seed 1을 유지했다. 첫 독립 suite는 이 원인으로 5/63 실패했고 교정 후 63/63을 통과했다. 전체 실행 증거와 마지막 리뷰는 `.harness-runs/farmer-structure-20260918`에 보존한다.

## 9.4 H-13 — 가벼운 문서 기반 리뷰 증거 (2026-09-19)

검토 에이전트 수를 늘리지 않고 기존 candidate reviewer에 관련 문서 기준의 짧은
coverage와 구조 변화 요약을 추가한다. C#은 컨벤션/소유 경계, 기능 간 책임 변화는
architecture를 검토하며 전체 저장소 감사는 기본값이 아니다. 규칙 전체 코드화와
포매터/분석기 신규 도입은 제외한다.

`review-snapshot`은 기능 검사 전 입력과 문서를 고정하고, `accept-review`는
필수 gate·리뷰·coverage·hash·시간 순서와 모순 판정을 확인한다. 신뢰하는 루트가
선정 범위와 신원을 관리하는 최소 증거 gate이며 전체 자동 task acceptance가 아니다.
독립 테스트 작성자가 정상·고장 93개를 추가했고 기존 28개와 121/121 통과했다.
실행 기록 누락·파일 변경/추가/삭제·다른 run·자기 리뷰·판정 모순·경로/JSON 오류와
이전 Pass 무효화를 포함한다. 최종 근거는 PROGRESS가 연결한 run artifact에 보존한다.

## 10. 명시적 보류

- legacy Harness Job의 production 원자 Tool 확장 (실제 편집은 SceneWork 경로 사용)
- 원격·무인 Codex 실행 서비스
- 모든 gameplay 기능을 포괄하는 단일 gate profile
- 작업 에이전트별 강제 worktree

실제 단일 작업 흐름에서 필요성이 확인되기 전에는 구현하지 않는다.

### H-14 — 실제 씬 작업 환경

사용자 요청에 따라 FarmerTest·GuardTest 등을 일반 Unity Editor API로 편집할 수
있게 한다. TestOnly Job allowlist를 무제한으로 넓히거나 기능마다 Tool/검사기를
추가하지 않는다. SceneWork 기본 경로와 기존 v1/명시적 확장 검증을 구분한다.
셸 helper는 격리 복사본 준비→Unity method 실행→지정 asset 반영만 담당한다.
원본/후보 hash 충돌, 범위 밖 변경, 실패/누락 결과에서는 반영을 거부한다.
열린 원본 Editor의 미저장 내용을 셸로 알 수 없으므로 원본이 열린 동안 반영하지 않는다.
실제 씬 복사본에서 오브젝트·컴포넌트·참조·프리팹 저장/재조회 smoke를 수행하고,
원본 씬 byte 보존과 기존 runner/Skill 회귀를 확인한다. 게임 행동 검증은 이번 범위가 아니다.

## 11. 문서 갱신

- 단계 상태와 검증 결과는 이 문서와 `Status/PROGRESS.md`에 함께 반영한다.
- 책임과 신뢰 경계가 바뀌면 `HARNESS_ARCHITECTURE.md`를 갱신한다.
- 현재 폴더 책임과 routing이 바뀌면 `ProjectStructure.md`를 갱신한다.
- 완료된 계획은 `Archive/Plans`로 이동한다.
