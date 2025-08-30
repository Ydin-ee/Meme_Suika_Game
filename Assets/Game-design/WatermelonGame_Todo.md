# Watermelon Game - To-Do List

## 초기 개발 목표: 기본 게임 루프 구현

- [x] **1. 프로젝트 설정**
  - [ ] 필요한 Unity 패키지 설치 확인 (2D, Physics, UI, Input System, VContainer)
  - [x] 기본 폴더 구조 생성 (Scripts, Art, Prefabs, Scenes, Data)

- [x] **2. 열매 데이터 정의**
  - [x] FruitType Enum 생성 (체리, 딸기, ..., 수박)
  - [x] FruitData ScriptableObject 생성 및 데이터 설정 (크기, 질량, 스프라이트, 다음 열매 타입, 점수)
  - [x] FruitDatabase 또는 FruitManager 싱글톤/서비스 생성

- [x] **3. 열매 오브젝트 및 생성**
  - [x] Fruit MonoBehaviour 스크립트 생성 (Rigidbody2D, CircleCollider2D, SpriteRenderer, FruitData 참조)
  - [x] FruitSpawner 시스템 구현 (게임 상단 중앙에 현재 열매 생성)
  - [x] 드래그 앤 드롭 로직 구현 (Input System 사용)

- [x] **4. 물리 기반 낙하 및 정지**
  - [x] 열매에 Rigidbody2D 및 CircleCollider2D 적용
  - [x] 게임 필드에 바닥 및 벽 충돌체 설정
  - [x] 열매가 정지했는지 판단하는 로직 구현 (속도 기반 또는 충돌 이벤트)

- [x] **5. 열매 합성 시스템**
  - [x] 열매 충돌/접촉 감지 (OnCollisionEnter2D 또는 OnTriggerEnter2D)
  - [x] 같은 종류의 열매가 닿았을 때 합성 로직 구현
  - [x] 합성된 새 열매 생성 및 기존 열매 파괴
  - [x] 연속 합성(콤보) 처리 로직

- [x] **6. 게임 상태 및 루프 관리**
  - [x] GameManager 또는 GameFlowManager 생성
  - [x] 게임 상태 정의 (시작, 플레이 중, 일시정지, 게임 오버)
  - [x] 게임 오버 조건 구현 (열매가 라인 넘김, 필드 가득 참)
  - [x] 다음 열매 결정 로직

- [x] **7. UI 시스템**
  - [x] 메인 메뉴 씬 및 UI 구성
  - [x] 게임 플레이 UI (점수, 다음 열매 표시)
  - [x] 게임 오버 UI
  - [x] 일시정지 메뉴

- [x] **8. 점수 시스템**
  - [x] 열매 합성 시 점수 계산 및 누적
  - [x] 콤보 보너스 점수 로직
  - [x] 최고 점수 저장 (PlayerPrefs)

- [x] **9. 기본 아트 및 사운드**
  - [x] 임시 열매 스프라이트 생성 또는 가져오기
  - [x] 간단한 배경 아트
  - [x] 기본 효과음 (떨어짐, 합성, 게임 오버) 추가
  - [x] 간단한 BGM 추가

## 추가 개발 항목

- [ ] **과일 접촉 반응도 높이기**
  - [ ] 물리 충돌 처리 개선
  - [ ] 충돌 시각적 효과 추가

- [ ] **사운드 추가하기**
  - [ ] 배경 음악 추가
  - [ ] 다양한 효과음 추가 (클릭, 드래그, 충돌 등)

- [ ] **배경 추가하기**
  - [ ] 메인 게임 배경 이미지 추가
  - [ ] UI 배경 이미지 추가

- [ ] **캔버스 추가하기**
  - [ ] UI 캔버스 설정
  - [ ] 점수 표시, 버튼 등 UI 요소 추가

## 완료된 항목

- [x] **EventBus 시스템**
  - [x] EventBase.cs
  - [x] EventBus.cs
  - [x] EventBusExample.cs