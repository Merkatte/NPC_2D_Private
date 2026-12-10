# Codex 작업 하네스 아키텍처

> **씬 삭제 상태 — 2026-12-11:** 본문의 `FarmerTest` · `GuardTest` · `HarnessTest` 씬·템플릿 관련 설명은 **과거 기록**이다. 해당 씬·템플릿은 현재 삭제되었으며, 이를 대상으로 한 실행·배선·검증 절차는 현재 사용 절차가 아니다. 현재 유지하는 씬은 DefenseTest와 TempleTransitionTest뿐이다.
> 당시 계획·구성·검사 결과는 이력으로 보존한다. 관련 코드·프리팹·기능 자체가 삭제되었거나 동일한 배선이 DefenseTest로 이관되었다는 뜻은 아니다.

> 문서 상태: 목표 아키텍처 초안 0.1
>
> 기준일: 2026-09-17
>
> 이 문서는 Codex가 이 Unity 프로젝트에서 작업할 때 사용하는 오케스트레이션 경계, 결정적 검증 하네스, 실행 증거와 완료 판정 규칙을 소유한다. 현재 구현과 목표 구조가 다르면 각 절의 `현재`와 `목표` 표기를 구분한다.

## 1. 목적

이 하네스의 목적은 AI가 만든 결과 자체를 결정적으로 만드는 것이 아니다. 비결정적으로 만들어진 후보 결과물을 독립된 규칙으로 검사하여 수락 여부를 재현 가능한 `PASS` 또는 `FAIL`로 판정하는 것이다.

이 프로젝트의 루트 Codex는 오케스트레이터다. 하네스는 오케스트레이터나 작업 에이전트를 대신하지 않으며, 자연어 요구를 해석하거나 서브에이전트를 지휘하지 않는다.

### 2026-09-19 실제 작업 기본 경로

일반 작업은 [SceneWork](../Tools/NpcHarness/SceneWork.md)의 공통 최소 확인과 짧은
기록을 사용한다. 매 기능마다 전용 판정기나 acceptance profile을 새로 만들지 않는다.
아래의 엄격한 GateResult/WorkerAssignment v1 흐름은 기존 profile, legacy Job,
pinned review 또는 명시적 확장 검증을 선택한 실행에 적용한다. 이미 선택한 필수
검사 실패를 이 기본 경로로 바꾸어 우회할 수 없다.

FarmerTest·GuardTest 같은 실제 씬은 작은 속성·참조 변경에 한해 YAML 직접 편집을
허용하며, 복잡한 조립·prefab override 변경은 Unity Editor API를 우선한다.
일반 작업은 원본 프로젝트 직접 편집이 기본이다. 대규모 씬·공유 프리팹 일괄 변경이나
직렬화 migration처럼 영향과 복구 부담이 큰 작업만 이유를 알리고 격리 복사본을 사용한다.
격리 모드의 SceneWorkspace는 지정 파일과 원본 충돌을 확인한 뒤 반영한다.
MCP는 선택 사항이다. YAML 파일 편집에는 Editor 연결이 필요 없다.
열린 Editor의 API 실행에는 실제 진입점이 필요하며, 연결이 없다는 이유로 일반 작업을
자동으로 복사하지 않는다. 기존 GUID/fileID와 미커밋·미저장 작업을 보존한다.
YAML 변경 후 diff·저장 값·변경 참조를 확인하고 Unity import/load/runtime 미실행은
`NOT_VERIFIED`로 남긴다. 요청에서 해당 검증을 필수로 정했다면 완료를 막는다.
코드 컴파일·컨벤션·책임 경계·의존 방향 검사는 완화하지 않는다.
기존 `Assets/TestOnly` allowlist는 legacy Harness Job에만 해당한다.
구현 helper는 선택한 프로젝트의 승인된 Editor 전용 경로에 두고 runtime 코드로 넣지 않는다.
원본 Editor를 자동 종료하거나 미저장 상태를 버리지 않는다.

### 2026-09-26 열린 Editor 검증 연결

`verify`는 열린 원본 Editor에 공식 Unity CLI/Pipeline을 기본 연결로 사용한다. `UnityCliLocator`는 실행 파일 탐색, `UnityCliTransport`는 명시적 프로젝트 라우팅·고정 eval_file 호출·응답 검사를 소유한다. Editor의 `HarnessInteractiveGateBridge.RunRequest`는 프로젝트 일치와 요청 정책을 확인하고 기존 구조 validator를 실행한다. gameplay는 Pipeline이나 CLI 타입을 참조하지 않는다.

검증 항목·profile/version·GateResult schema·기대값은 그대로 유지한다. CLI process 성공과 eval 성공은 실행 증거이며 validator 결과가 별도로 있어야 한다. 호출마다 고유한 결과 경로를 사용하고 성공한 응답과 일치하는 결과만 요청한 출력으로 승격한다. 실패·timeout에 자동 fallback하지 않는다. 기존 파일 요청은 `--editor-transport file-bridge`로 선택할 수 있고, 닫힌 프로젝트의 batch 경로는 유지한다. CLI 호출은 창을 만들지 않는 기존 ProcessRunner를 사용한다.

이 변경은 검증 기준을 생성하거나 eval 결과를 AI가 해석해서 Pass를 부여하는 기능이 아니다. 기존 validator의 독립 회귀 확인과 연결부 검증·리뷰를 구분한다. 실제 증거는 `Status/PROGRESS.md`에 기록한다.

### 2026-09-26 자동 플레이·화면 검증 제외

사용자 결정에 따라 자동 Play Mode 실행과 게임 화면 검증(스크린샷 수집·판독)을 기본 절차와 필수 완료 조건에서 제외한다. 이를 위한 재시도와 전용 검증 코드 작성도 수행하지 않는다. 사용자가 해당 자동 검증을 별도로 명시 요청한 경우에만 범위를 정해 실행한다. 기존 계획·스킬의 일반적인 runtime/시각 QA 항목은 사람에게 인계하며 자동 실행 의무로 해석하지 않는다.

컴파일·정적 검사·씬 참조와 구조 검사·책임 및 의존 방향 검증은 유지한다. 사람의 플레이·화면 확인은 짧게 인계하고 미검증으로 기록하되 그 부재만으로 구현 완료를 막지 않는다. 기존 Play Mode 검사 코드·명령과 과거 증거는 유지하며, 아래 Play Mode Gate 설명은 명시 요청 시 사용할 수 있는 기능 설명이다. 공통 완료 계약은 [SceneWork](../Tools/NpcHarness/SceneWork.md)를 따른다.

```text
사용자 요청
  -> 프로젝트 Skill
    -> 루트 Codex (오케스트레이터)
      -> 역할별 별도 작업 에이전트 (독립 코드·그래픽은 병렬)
        -> 후보 결과물
          -> 결정적 하네스
            -> GateResult: PASS | FAIL
              -> C# 변경 또는 필수 위험 범위는 읽기 전용 Reviewer 결과 확인
                -> 루트 Codex의 최종 완료 판정
```

## 2. 범위

### 포함

- 루트 Codex가 작업 범위, 실행 방식과 완료 조건을 조정하는 흐름
- 작업 에이전트를 사용할지 선택하는 기준
- 후보 결과물과 검증 기준 사이의 신뢰 경계
- Git 변경 범위, C# 컴파일, Unity 구조와 Play Mode를 검사하는 결정적 게이트
- 실행 상태, 결과, 로그와 증거를 보존하는 계약
- 검증 실패 후 수정과 재검증 흐름
- 결정적 검증 이후의 독립 읽기 전용 리뷰

### 제외

- 하네스가 자연어 요청을 임의의 Unity 변경 Job으로 직접 번역하는 기능
- 모든 작업에 복수 에이전트를 강제하는 정책
- 리뷰어 에이전트의 의견만으로 성공을 판정하는 구조
- 하네스가 gameplay 규칙이나 사용자 요구사항을 대신 결정하는 기능
- 외부 프로그램이 Codex를 다시 실행해 전체 작업을 소유하는 구조
- 무인 장기 실행 서비스와 원격 배포 자동화

## 3. 용어와 책임

| 구성요소 | 책임 | 소유하지 않는 것 |
|---|---|---|
| 사용자 | 의도, 제품 요구, 중요한 선택과 권한 제공 | 기술 검증 구현 |
| 프로젝트 Skill | 루트 Codex가 따라야 할 작업 절차, 문서 routing, 위임·검증·완료 규칙 | 실제 검증 결과, gameplay 구현 |
| 루트 Codex | 요구 해석, 범위 확정, 작업 분해, 실행 방식 선택, 결과 취합, 재작업과 최종 판정 | 결정적 검증 결과의 위조·우회 |
| 작업 에이전트 | 할당된 범위의 조사 또는 구현과 증거 보고 | 전체 완료 판정, 게이트 기준 변경 |
| Unity 작업 어댑터 | 허용된 원자적 Unity 편집을 결정적으로 실행 | 자연어 해석, 장기 계획, 완료 판정 |
| 하네스 | 정책 검사, 검증 실행, 증거 수집, `PASS`/`FAIL` 반환 | 작업 분해, 에이전트 지휘, 설계 선택 |
| Reviewer | 결정적 검사로 찾기 어려운 구조·책임·누락을 독립적으로 검토 | 결정적 게이트 대체, 직접 수정, 최종 판정 |

## 4. 필수 설계 결정

### HA-001: 루트 Codex가 유일한 오케스트레이터다

프로젝트 Skill로 호출된 루트 Codex가 현재 대화의 사용자 의도와 권한을 보존한다. 외부 .NET 프로그램, Unity Editor 창이나 Batch 진입점은 오케스트레이터라는 이름을 사용하지 않는다. 이들은 결정적 실행기 또는 검증기다.

### HA-002: 역할별 위임과 컨텍스트 분리

사용자 승인 정책(2026-09-27)에 따라 코드·그래픽·Unity 배선은 각 전담 작업자에게 위임한다. 작은 변경이나 기존 설정 도구 실행도 해당 역할이 담당한다.

1. 루트는 범위·파일 소유권·연결 규약을 정하고 조정·검증·최종 취합을 맡는다. 공통 문서·스킬 정책·상태와 증거는 관리하되 코드·이미지·배선 구현을 대신하지 않는다. 사용자 명시 예외만 이 경계를 변경한다.
2. 작업자와 Reviewer는 `fork_turns="none"`으로 시작하고 필요한 명세·문서·승인·연결 규약만 받는다. 전체 대화나 다른 작업자의 추론을 전달하지 않는다. 다른 역할로 재사용하지 않는다.
3. 필요한 역할만 생성한다. 독립된 코드·그래픽은 병렬화하고 배선 담당은 조사·준비를 병행한다. 실제 적용은 참조 코드·이미지와 컴파일 준비 후 수행한다. 같은 Editor의 import·컴파일·저장은 순차 진행한다.
4. 코드 담당은 C# helper/eval까지 작성하고 배선 담당은 준비된 도구를 실행한다. 담당 밖 변경·수정은 루트가 해당 역할에 다시 할당하며 Reviewer는 수정하지 않는다.
5. C# 변경은 컴파일·컨벤션·책임 배치·의존 방향·실제 변경 범위 근거와 독립 리뷰 결과를 확인한다. 리뷰 시작이나 자기 보고만으로 완료하지 않는다.

일반 작업의 짧은 기록과 기존 검증 도구를 사용하며 역할 분리를 위해 전용 validator를 매번 만들지 않는다. 공유 worktree는 강제 파일 격리가 아니므로 실제 diff·기준 해시를 확인한다. 공통 실행 규칙은 [Worker Coordination](../.codex/skills/orchestrate-unity-work/references/worker-coordination.md), 완료 계약은 [SceneWork](../Tools/NpcHarness/SceneWork.md)를 따른다. 자동 플레이·화면 검증 제외는 유지한다.

### HA-003: 작업자의 완료 보고는 후보 제출이다

작업자 또는 루트 Codex가 `완료`라고 말해도 상태는 `Candidate`일 뿐이다. 필수 결정적 게이트가 모두 통과하기 전에는 `Accepted`가 될 수 없다.

### HA-004: 하네스는 작업 결과와 독립적이어야 한다

- 작업자는 현재 Run의 gate profile, validator, expected result를 수정하지 않는다.
- 하네스 코드 자체를 변경하는 작업은 변경 전 기준선이나 별도 격리 환경에서 self-test를 수행한다.
- 검증 실행은 tracked production asset을 수정하지 않는 것을 기본으로 한다.
- Unity import 등으로 변경이 발생하면 하네스가 변경 목록을 증거로 남기고 허용 여부를 판정한다.

### HA-005: Reviewer는 확률적 품질 검사다

Reviewer도 AI이므로 결정적 게이트가 아니다. Reviewer는 일반 공통 검사 또는 선택한 게이트가 통과한 후보를 읽기 전용으로 검토하며, 파일·근거·심각도를 포함한 finding을 반환한다. 미해결 blocking finding은 해당 역할 worker가 수정한다. 루트 Codex는 일반 경로의 영향받은 공통 검사와 후보 해시를 갱신하거나 선택한 게이트 전체를 다시 실행한 뒤 독립 재검토 결과를 받는다.

### HA-006: 실패는 증거와 함께 반환한다

`FAIL`은 단순 문자열이 아니라 실패한 check ID, 기대값, 실제값, 관련 경로와 로그 위치를 포함한다. 수정 작업자는 이 증거를 입력으로 받고 원래 요구사항을 임의로 축소하지 않는다.

## 5. 신뢰 경계

```text
확률적 영역
  사용자 자연어
  Skill에 따른 루트 Codex의 계획
  작업 에이전트의 조사·코드·에셋 변경
  Reviewer의 품질 판단

------------------- Gate Boundary -------------------

결정적 영역
  허용 경로와 변경 정책
  schema와 contract 검사
  컴파일과 정적 검사
  Unity Editor 구조 검사
  Play Mode assertion
  결과 직렬화와 exit code
```

결정적 영역은 같은 repository 상태, 같은 Unity 버전과 같은 gate profile에서 같은 판정을 내야 한다. 환경 차이가 판정에 영향을 주면 `FAIL`로 가장하지 않고 `Blocked` 또는 별도 infrastructure failure로 구분한다.

## 6. 오케스트레이션 흐름

### 6.1 상태

```text
Received
  -> Scoped
    -> Working
      -> Candidate
        -> Verifying
          -> GateFailed -> Remediating -> Candidate
          -> GatePassed
            -> Reviewing (필요한 경우)
              -> Remediating -> Candidate
              -> Accepted

어느 상태에서든 권한·환경·사용자 선택이 필요하면 Blocked
사용자가 중단하면 Cancelled
```

### 6.2 루트 Codex 절차

1. 관련 프로젝트 문서와 현재 작업 트리를 읽는다.
2. 사용자 요청에서 목표, 허용 범위, 금지 범위와 관찰 가능한 완료 조건을 정리한다.
3. 필요한 역할별 별도 작업자를 배정하고 독립 작업을 병렬화한다. 루트는 구현을 대신하지 않는다.
4. 작업자를 사용할 때는 겹치지 않는 책임과 파일 범위를 할당한다.
5. 결과 보고가 아니라 실제 작업 트리에서 후보 결과물을 확인한다.
6. 요청에 맞는 gate profile을 실행한다.
7. `FAIL`이면 증거를 포함해 수정하고 모든 영향받은 게이트를 다시 실행한다.
8. C# 변경, 구조적 위험 또는 사용자/Skill 요구가 있으면 별도 읽기 전용 Reviewer를 호출하고 실제 결과를 확인한다.
9. 모든 필수 게이트 통과와 미해결 blocking finding 부재를 확인한 뒤 완료를 보고한다.

### 6.3 병렬 작업 규칙

- 읽기 전용 조사와 서로 독립적인 분석은 병렬로 실행할 수 있다.
- 같은 파일이나 같은 Unity asset을 쓰는 작업은 순차 실행한다.
- 복수 쓰기 작업이 필요하면 파일 소유권을 분리하거나 격리된 worktree를 사용한다.
- 공유 작업 공간에서는 작업자별 변경 귀속을 보장할 수 없으므로 동시 쓰기를 기본으로 하지 않는다.
- 어떤 작업자도 자신이 만든 결과의 최종 수락 상태를 설정하지 않는다.

### 6.4 역할 Skill 기반 작업자

작업 에이전트는 영구 프로세스로 상주하지 않는다. 루트 Codex가 필요한 역할만 선택해 일회성 서브 에이전트를 생성하고, 역할 Skill과 현재 Run의 `WorkerAssignment`를 함께 전달한다.

| 역할 Skill | 안정적인 책임 | 주요 금지 경계 |
|---|---|---|
| `author-unity-code` | 프로젝트 문서 routing과 코드 규약을 따른 C# 후보 작성 | 그래픽 제작, 직접 scene/prefab YAML 수정, accepting gate 변경 |
| `create-project-sprites` | 승인된 동일 계열 기준 에셋에 맞춘 raster 후보와 import specification 작성 | 코드·scene 배선·직접 `.meta` YAML 수정, 최종 화풍 승인 |
| `assemble-unity-objects` | 지정 범위의 작은 scene·prefab YAML 수정 또는 Unity API/Editor 도구 기반 조립·import | 직접 importer `.meta` 수정, 범위 밖 변경, gameplay 코드·그래픽 제작, legacy Job allowlist 우회 |

역할 Skill은 반복되는 행동 규약을 소유하고, Assignment는 이번 작업의 목표·입력·쓰기 경로·허용 Tool·금지 동작·수용 조건을 소유한다. Skill은 보안 경계가 아니므로 Scope Gate, Tool policy, 실행 영수증과 actual diff가 준수 여부를 별도로 검사해야 한다.

모든 작업에 세 역할을 호출하지 않는다. 코드·그래픽은 계약과 쓰기 경로가 분리되면 병렬화한다. 배선 담당의 조사·준비는 병행 가능하지만 실제 조립은 코드·이미지 입력과 컴파일이 준비된 뒤 수행한다. 수정은 원래 역할로 돌려보내며, 빈 실행 슬롯이 없으면 기다린 뒤 독립 Reviewer를 새로 생성한다.

## 7. 실행 계약

계약은 자연어를 제거하기 위한 것이 아니라 경계 사이에 필요한 사실을 잃지 않기 위한 것이다. JSON은 구현 선택이며, 동일 필드를 보존하는 다른 직렬화 형식을 사용할 수 있다.

### 7.1 RunManifest

| 필드 | 의미 |
|---|---|
| `runId` | 한 실행의 안정적인 식별자 |
| `request` | 원본 사용자 요청 |
| `baseline` | 시작 commit과 시작 시 dirty 변경 목록 |
| `scope` | 허용 경로, 금지 경로와 권한 경계 |
| `acceptance` | 관찰 가능한 완료 조건 |
| `gateProfile` | 실행할 결정적 검사 집합 |
| `reviewPolicy` | Reviewer 필요 여부와 blocking 기준 |
| `retryPolicy` | 재시도 상한과 중단 기준 |

### 7.2 WorkerAssignment / WorkerReport

Assignment는 하나의 목표, 읽을 문서, 구체 작업 명세, 수정 가능·금지 경로, Tool·component 범위, 참조 입력, overwrite 권한, artifact 경로와 반환할 증거를 가진다. 루트는 위임 전에 WorkerAssignment SHA-256을 기록하며 worker는 assignment를 수정하지 않는다. Report는 `changedFiles`, `checksRun`, `evidence`, `unresolved`를 반환한다. Report의 성공 값은 GateResult를 대체하지 않는다.

### 7.3 GateResult

| 필드 | 의미 |
|---|---|
| `status` | `Pass`, `Fail`, `InfrastructureError` |
| `profile` | 실행한 gate profile과 version |
| `checks` | check별 상태, 기대값과 실제값 |
| `changedFiles` | 기준선 이후 tracked 변경 |
| `artifacts` | 로그, Unity 결과와 재현 자료 |
| `startedAt` / `finishedAt` | 실행 시간 |

프로세스 종료 코드는 JSON 결과와 일치해야 한다. 결과 파일이 없거나 schema가 맞지 않으면 성공으로 간주하지 않는다.

### 7.4 ReviewResult

ReviewResult는 `verdict`와 finding 목록을 가진다. 각 finding에는 최소한 `severity`, `file`, `evidence`, `recommendation`이 필요하다. Reviewer가 근거 없이 통과를 선언해도 결정적 게이트 결과는 바뀌지 않는다.

## 8. 결정적 게이트

gate profile은 작업에 필요한 검사만 조합한다. 자동 Play Mode·게임 화면 검증은 위 제외 정책에 따라 사용자의 별도 명시 요청이 있을 때만 선택한다.

| 게이트 | 책임 |
|---|---|
| Baseline Gate | 시작 commit, 기존 dirty 변경과 도구 버전을 기록 |
| Scope Gate | 허용 경로 밖 변경, 금지 파일과 예상하지 않은 삭제 검사 |
| Contract Gate | manifest, Job과 result schema 및 version 검사 |
| Compile Gate | 해당 C# assembly 또는 Unity script compilation 검사 |
| Static Asset Gate | YAML, GUID, serialized reference와 알려진 정적 불변식 검사 |
| Edit Mode Gate | Unity Editor API로 scene/prefab/component 구조 검사 |
| Play Mode Gate | runtime assertion, 오류 로그, timeout과 정확한 발생 횟수 검사 |
| Evidence Gate | 필수 결과·로그 누락과 exit code 불일치 검사 |

검증기는 가능한 한 읽기 전용이어야 한다. 테스트용 임시 asset이나 scene이 필요하면 격리 경로 또는 임시 작업 복사본을 사용하고 정상·실패 종료 모두에서 정리한다.

## 9. Unity 작업 어댑터

원자적 Unity Tool과 Job은 하네스 전체가 아니라 선택 가능한 실행 어댑터다.

```text
루트 Codex가 결정한 구체 작업
  -> 필요한 경우 제한된 Harness Job 작성
    -> schema와 policy 선검사
      -> Unity 원자 Tool 실행
        -> 후보 asset 생성
          -> 별도 gate profile로 검증
```

- Tool은 한 가지 Unity 변경만 수행한다.
- 허용 경로, component와 shader 목록은 실행 전에 검사한다.
- 같은 상태는 성공적인 no-op으로 처리할 수 있다.
- 기존 값 overwrite는 사용자 권한과 RunManifest 범위를 모두 만족해야 한다.
- C# 작성 후 domain reload가 필요하면 job hash를 포함한 checkpoint로 재개한다.
- Job 실행 성공은 결과물 검증 성공을 의미하지 않는다.

## 10. Reviewer 흐름

Reviewer는 다음 자료만 받아 독립적으로 검토한다.

- 원본 사용자 요청과 확정된 scope
- 관련 구조 문서
- 실제 diff 또는 후보 asset 목록
- GateResult와 핵심 로그

Reviewer는 구현자의 추론, 예상 답변이나 의심되는 결론을 미리 받지 않는다. 리뷰 중 파일을 수정하지 않으며, finding만 반환한다. 수정이 발생하면 이전 GateResult는 만료되고 관련 결정적 게이트를 다시 실행한다.

## 11. 실패, 재시도와 중단

- 재시도 횟수는 무한하지 않으며 RunManifest의 `retryPolicy`가 소유한다.
- 같은 원인의 실패가 반복되면 증거를 보존하고 `Blocked`로 전환한다.
- 사용자 선택, 새 권한 또는 범위 확대가 필요하면 오케스트레이터가 임의로 진행하지 않는다.
- timeout, Unity 설치 누락, 프로젝트 lock과 validator crash는 후보 결과물 실패와 구분한다.
- 부분 성공은 최종 성공으로 승격하지 않는다.
- 검증 도중 새 변경이 생기면 기준선을 갱신하지 않고 오염으로 보고한다.

## 12. 실행 증거와 보존

실행 증거는 Git에 커밋하지 않는 `.harness-runs/<runId>/` 아래에 저장한다.

```text
run.json
assignments/
worker-reports/
gate-results/
reviews/
logs/
```

최종 보고는 최소한 변경 파일, 실행한 gate profile, 각 결과, 남은 finding과 로그 경로를 포함한다. 비밀값과 전체 환경 변수는 기록하지 않는다.

## 13. 플랫폼 경계

- 목표 CLI는 macOS와 Windows에서 같은 contract와 exit code를 제공한다.
- `.cmd`는 Windows 편의 wrapper일 수 있지만 유일한 진입점이 될 수 없다.
- 빌드에 필요한 project manifest는 Git에 추적되어 새 checkout에서도 실행 가능해야 한다.
- Unity 실행 파일 검색은 명시적 override와 플랫폼별 기본 위치를 지원한다.
- Unity Editor가 열린 상태의 interactive 흐름과 닫힌 상태의 batch 흐름은 같은 GateResult 계약을 사용한다.

## 14. 현재 구현 판정

### 유지 가능한 기반

- `Assets/Editor/NpcHarness/Core`: Job 검증, Tool registry, policy, checkpoint와 domain reload 재개
- `Assets/Editor/NpcHarness/Tools`: 제한된 원자적 Unity 편집 Tool
- `Assets/Editor/NpcHarness/Batch`: Unity Batch 진입점과 결과 파일 작성
- `Assets/Editor/NpcHarness/Verification`: 구조·Play Mode 검사 패턴
- `HarnessBeacon`: 하네스 실행기와 검증기의 self-test fixture

### 구현된 전환

- `HarnessJob`은 전체 사용자 작업 계획이 아니라 선택적 Unity 작업 어댑터 계약으로 제한한다.
- `HarnessGateResult`를 Job 실행 결과와 분리하고 check별 증거를 포함했다.
- 구조와 Play Mode는 Batch와 interactive에서 같은 GateResult 판정을 사용한다.
- `Tools/NpcHarness`는 자연어를 받지 않고 `verify`, `verify-scope`, `run-adapter`, `self-test`만 실행한다.
- `.codex/skills/orchestrate-unity-work`가 역할별 별도 worker·병렬 준비·순차 Unity 적용, bounded remediation과 실제 Reviewer 결과 확인을 조정한다. `.agents`의 NPC 구현 entry는 `.codex`의 공통 기준을 참조한다.
- `.codex/skills/reviewing-unity-candidate`가 결정적 Pass 뒤 독립 read-only review를 수행한다.
- `HarnessTest.SquareCharacter.Structure`의 profile identity, scene path와 20개 기대값을 JSON manifest로 분리했다. Unity의 공통 선언형 scene evaluator가 제한된 check type registry를 해석하므로 같은 구조 검사는 새 profile 전용 C# 판정기를 요구하지 않는다. loader는 평가 전에 raw JSON의 필수 필드, 값 종류, 중복·미등록 필드를 엄격히 거부한다.
- `SkillPolicy`와 `WorkerAssignment` v1 계약 및 공통 `verify-scope` runner를 추가했다. `candidateRules`가 역할별 경로·확장자를 결합하고, `execution.kind`가 object assembly, direct C#, raster art 증거를 구분한다. 세 역할 정책은 각각 TestOnly Job/receipt, 선언된 C#·Systems 문서·신규 companion `.meta`, 단일 exact Generated PNG·CRC/critical chunk/scanline까지 decode 가능한 PNG stream·reference importer 설정을 검사한다. 루트가 기록한 pre-delegation assignment SHA-256에 baseline dirty snapshot을 결합하며 worker가 반환한 뒤 루트가 Scope Gate를 실행하므로 assignment나 baseline 예외의 사후 수정은 전체 Gate를 실패시킨다.

- `FarmerScene.Structure` v1은 첫 실제 gameplay 씬 구조 profile이다. `Assets/Scenes/FarmerTest.unity`의 role·provider·destination 배선, 필수 참조와 crop/item 정합성을 판정한다. `SavedSceneInspection`은 미저장 target/dependency와 Play Mode·compile/import 상태를 거부한다. 대상이 열려 있으면 clean loaded scene을 읽기 전용으로 검사하고, 닫혀 있으면 저장본 preview를 사용한다. URP 전역 조명 중복 등록을 막기 위해 활성 Global Light2D가 이미 로드된 상태에서는 새 preview를 거부한다. 검사기가 소유한 preview만 닫으며 사용자의 씬·조명은 변경하지 않는다. 열린 씬 상태와 의존 파일의 전후 SHA-256, `inspectionSource`를 기록한다. 열린 씬 검사는 보류된 외부 편집 reload를 대신하지 않으며 파일 해시 보존은 메모리와 디스크의 일치를 증명하지 않는다. `SceneWiringChecks`는 재사용 가능한 Editor 관찰을, `FarmerSceneValidator`는 현재 FarmerTest의 domain 배선 규칙을 소유한다. 검사기는 gameplay registry 초기화나 scene 저장을 호출하지 않는다. CLI, 열린 Editor bridge와 메뉴가 같은 판정을 사용한다.

### 제거·대체 완료

- `Tools/NpcHarness/HarnessOrchestrator`의 Codex 재호출과 2분류 WorkOrder
- `CreateHarnessBeacon`으로 고정된 자연어 분류와 Job 생성
- Windows `cmd.exe`, `codex.cmd`, `Unity.exe`만 전제하는 실행 흐름
- Git에서 제외되어 새 checkout에 없는 `.csproj`에 의존하는 launcher
- Job 실행 성공과 최종 결과 수락을 같은 의미로 취급하는 이름과 문구

외부 runner는 오케스트레이터가 아니다. 오케스트레이터는 루트 Codex이며, runner는 GateResult와 process evidence를 검증하는 결정적 실행기다.

### 가벼운 리뷰 증거 연결 (2026-09-19)

`Tools/NpcHarness/ReviewEvidence.md`가 pinned request v1과 compact review v2를
소유한다. 기존 독립 Reviewer 한 명이 변경 부분과 관련 문서만 검토하고, 범주별
짧은 근거·introduced/pre-existing 구분·책임/의존성/남은 위험 요약을 반환한다.
legacy ReviewResult v1을 새 증거 계약에 암묵적으로 재사용하지 않는다.

`review-snapshot`은 필수 검사 전 선택된 inputRoots와 문서의 파일 해시를 고정한다.
`accept-review`는 retained request/snapshot hash, 현재 파일 집합, GateResult
run/profile/version/check/timestamp/artifact, compact review의 gate hash·coverage·
verdict 정합성을 검사하고 `Harness.ReviewEvidence` v1을 출력한다. request/snapshot
pin과 실제 reviewer 신원은 루트가 관리하며 JSON 문자열로 인증하지 않는다.
현재 강제되는 것은 기록의 존재·형식·동일성이지 AI 판단의 진실성이 아니다.
전체 규약 분석기, 작업 범위의 자동 추론, sandbox/CI 접근 통제는 추가하지 않았다.

의도하지 않은 책임 이동·계층 추가·공통 계약 변경은 사용자 판단으로 올린다.
문서 현황 갱신과 규칙 변경 승인을 분리한다. 새 evidence gate는 등록된 필수 결과를
묶는 최소 intake이며 Scope Gate나 전체 production task acceptance를 대체하지 않는다.

### 남은 환경 검증과 확장

- 2026-09-18 Windows 격리 Unity 6000.3.9f1에서 Farmer 구조 Gate의 독립 self-test와 GateResult 생성을 검증했다. 최초 UPM 오류는 실행 환경의 `ALLUSERSPROFILE` 누락이 원인이었으며 테스트 프로세스에서만 정상 경로를 보충했다. 열린 Editor의 Farmer interactive bridge는 등록됐지만 이번 실행은 batch 증거다.
- 외부 runner는 .NET 10 SDK를 요구한다. 이번 PC의 기본 SDK는 9이므로 실행 증거 폴더에 공식 .NET 10.0.100 SDK를 별도로 두어 build/self-test를 검증했다. 시스템 PATH는 변경하지 않았다.
- 전용 production profile은 현재 `FarmerScene.Structure`의 저장본 배선 범위다. 농사 transaction·실제 Worker 행동·시각 결과나 다른 씬의 기능을 이 profile이 증명하지는 않는다. 일반 실제 씬 작업은 SceneWork 공통 확인으로 진행하며 검증하지 않은 기능은 명시한다. HarnessBeacon은 self-test profile이다.
- RunManifest와 review 기록의 완전한 machine-readable 저장은 후속 실제 작업 적용에서 검증한다.
- Scope Gate와 task-specific acceptance gate는 현재 각각 GateResult를 생성한다. 두 결과를 하나의 composite profile로 합성하는 단계는 첫 실제 object assembly vertical run 뒤에 진행한다.

## 15. 목표 배치

```text
.codex/skills/orchestrate-unity-work/
  SKILL.md                 루트 Codex 오케스트레이션 규칙
  references/              contract와 review 기준

.codex/skills/reviewing-unity-candidate/
  SKILL.md                 독립 read-only Reviewer
  references/              ReviewResult 계약

.codex/skills/author-unity-code/
  SKILL.md                 C# 후보 작업자 역할 규약

.codex/skills/create-project-sprites/
  SKILL.md                 raster 후보 작업자와 art-family routing
  references/              현재 프로젝트 art reference 선택 규칙

.codex/skills/assemble-unity-objects/
  SKILL.md                 Tool-only Unity object 조립 작업자
  references/              현재 adapter Tool·allowlist 계약

Tools/NpcHarness/
  tracked project file     cross-platform gate runner
  Schemas/                 RunManifest, GateResult 등

Assets/Editor/NpcHarness/
  Core/                    Unity 실행 contract와 policy
  Tools/                   선택적 원자 편집 어댑터
  Verification/            Edit/Play Mode 결정적 gate
  Batch/                   Unity process entry point

.harness-runs/             Git 제외 실행 증거
```

NPC/worker production 기능에는 기존 `implement-npc-feature`의 planning·approval 규칙을 우선하고, 일반 Unity 후보의 orchestration과 acceptance envelope로 새 Skill을 사용한다.

## 16. 구현 순서와 단계 종료 조건

1. **경계 고정**: 이 문서와 현재 prototype의 역할 차이가 문서 routing에 반영된다.
2. **결정적 GateResult**: Codex 없이 HarnessBeacon 정상·의도적 실패를 재현 가능하게 판정한다.
3. **Cross-platform runner**: 새 checkout의 macOS와 Windows에서 같은 명령 계약을 제공한다.
4. **단일 작업 흐름**: 루트 Codex가 역할별 worker의 후보를 조정하고 검증·독립 검토 결과에 따라 완료하거나 해당 역할에 수정을 배정한다.
5. **독립 리뷰**: 결정적 통과 후 읽기 전용 Reviewer와 blocking finding 흐름을 검증한다.
6. **역할별 멀티에이전트**: 필요한 역할을 분리해 위임하고 독립 작업을 병렬화하며 실제 파일 충돌·증거 누락을 검출한다.
7. **회귀 평가**: 정상 fixture와 오염 fixture 집합으로 하네스 자체의 거짓 통과를 검사한다.

각 단계는 이전 단계의 종료 조건을 통과한 뒤 진행한다. 세부 파일 변경과 검증 시나리오는 별도 구현 계획이 소유한다.

## 17. 불변 규칙

- 하네스는 에이전트를 지휘하지 않는다.
- 오케스트레이터는 결정적 게이트를 우회하지 않는다.
- 작업자의 완료 보고는 검증 증거가 아니다.
- Reviewer 의견은 결정적 GateResult를 덮어쓰지 않는다.
- 검증 기준은 검증 대상과 같은 Run에서 작업자가 변경하지 않는다.
- 후보가 바뀌면 관련 GateResult는 만료된다.
- 허용되지 않은 변경과 결과 파일 누락은 성공으로 간주하지 않는다.
- 새로운 에이전트 수, Tool 수 또는 검사 수 자체를 성숙도의 지표로 사용하지 않는다.

## 18. 알려진 제약과 TBD

- 기존 Harness Job은 TestOnly 전용으로 유지한다. 실제 씬 편집은 SceneWork의 Unity API 실행 경로를 사용한다.
- production 기능별 gate profile과 기본 retry budget은 작업 scope에서 정한다.
- Unity license·Package Manager·cold start 실패를 재현 가능하게 격리하는 방식은 미정이다.
- 작업자별 쓰기 격리에 worktree를 강제할지, 기본 순차 실행으로 충분한지는 실제 수직 흐름 후 결정한다.
- 하네스 자체 변경의 trusted baseline을 commit, 별도 checkout 또는 release artifact 중 무엇으로 둘지는 미정이다.

## 19. 관련 문서

- [Project Structure](ProjectStructure.md)
- [Project Architecture](ARCHITECTURE.md)
- [NPC Harness Implementation Plan](Plans/NPC_Harness_Implementation_Plan.md)
- [PublicMD 안내](README.md)
- [NPC Harness prototype README](../Tools/NpcHarness/README.md)
- [OpenAI model guidance — multi-agent orchestration and delegation](https://developers.openai.com/api/docs/guides/latest-model)

## 20. 갱신 조건

- 오케스트레이터 주체, Skill 경계 또는 위임 정책이 바뀌면 갱신한다.
- RunManifest, GateResult, ReviewResult의 의미가 바뀌면 갱신한다.
- 결정적 게이트의 신뢰 경계나 완료 판정 규칙이 바뀌면 갱신한다.
- 실제 구현이 목표 구조에 도달하면 `현재 구현 판정`을 코드 사실에 맞춰 갱신한다.
- 세부 구현 순서만 바뀌면 이 문서가 아니라 활성 구현 계획을 갱신한다.
