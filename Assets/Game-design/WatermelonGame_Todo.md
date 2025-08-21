# Watermelon Game - To-Do List

## 초기 개발 목표: 기본 게임 루프 구현

- [ ] **1. 프로젝트 설정**
  - [ ] 필요한 Unity 패키지 설치 확인 (2D, Physics, UI, Input System, VContainer)
  - [ ] 기본 폴더 구조 생성 (Scripts, Art, Prefabs, Scenes, Data)

- [ ] **2. 열매 데이터 정의**
  - [ ] FruitType Enum 생성 (체리, 딸기, ..., 수박)
  - [ ] FruitData ScriptableObject 생성 및 데이터 설정 (크기, 질량, 스프라이트, 다음 열매 타입, 점수)
  - [ ] FruitDatabase 또는 FruitManager 싱글톤/서비스 생성

- [ ] **3. 열매 오브젝트 및 생성**
  - [ ] Fruit MonoBehaviour 스크립트 생성 (Rigidbody2D, CircleCollider2D, SpriteRenderer, FruitData 참조)
  - [ ] FruitSpawner 시스템 구현 (게임 상단 중앙에 현재 열매 생성)
  - [ ] 드래그 앤 드롭 로직 구현 (Input System 사용)

- [ ] **4. 물리 기반 낙하 및 정지**
  - [ ] 열매에 Rigidbody2D 및 CircleCollider2D 적용
  - [ ] 게임 필드에 바닥 및 벽 충돌체 설정
  - [ ] 열매가 정지했는지 판단하는 로직 구현 (속도 기반 또는 충돌 이벤트)

- [ ] **5. 열매 합성 시스템**
  - [ ] 열매 충돌/접촉 감지 (OnCollisionEnter2D 또는 OnTriggerEnter2D)
  - [ ] 같은 종류의 열매가 닿았을 때 합성 로직 구현
  - [ ] 합성된 새 열매 생성 및 기존 열매 파괴
  - [ ] 연속 합성(콤보) 처리 로직

- [ ] **6. 게임 상태 및 루프 관리**
  - [ ] GameManager 또는 GameFlowManager 생성
  - [ ] 게임 상태 정의 (시작, 플레이 중, 일시정지, 게임 오버)
  - [ ] 게임 오버 조건 구현 (열매가 라인 넘김, 필드 가득 참)
  - [ ] 다음 열매 결정 로직

- [ ] **7. UI 시스템**
  - [ ] 메인 메뉴 씬 및 UI 구성
  - [ ] 게임 플레이 UI (점수, 다음 열매 표시)
  - [ ] 게임 오버 UI
  - [ ] 일시정지 메뉴

- [ ] **8. 점수 시스템**
  - [ ] 열매 합성 시 점수 계산 및 누적
  - [ ] 콤보 보너스 점수 로직
  - [ ] 최고 점수 저장 (PlayerPrefs)

- [ ] **9. 기본 아트 및 사운드**
  - [ ] 임시 열매 스프라이트 생성 또는 가져오기
  - [ ] 간단한 배경 아트
  - [ ] 기본 효과음 (떨어짐, 합성, 게임 오버) 추가
  - [ ] 간단한 BGM 추가

## 추가 기능 개발 (우선순위 낮음)

- [ ] **도전 과제 시스템**
- [ ] **스킨/테마 시스템**
- [ ] **리더보드**
- [ ] **무한 모드**