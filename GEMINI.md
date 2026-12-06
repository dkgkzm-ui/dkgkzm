# study23 — 2D 픽셀아트 타워 디펜스 포트폴리오

이 파일은 `study23` Unity 프로젝트의 구조와 컨벤션을 영구 기억하기 위한 워크스페이스 컨텍스트 문서입니다.

## 1. 프로젝트 기본 정보
- **엔진 / 렌더 파이프라인**: Unity 6, URP 2D
- **UI**: UI Toolkit (`Assets/UI/TDUI.uxml`, `Assets/UI/TDUSS.uss`, `PanelRenderer`)
- **아트 스타일**: 귀여운 2등신 픽셀아트 (Point filter, Compression None 권장)
- **카메라**: Orthographic Size `5.5` (Grid Cell Size `1 x 1`)

## 2. 스테이지 및 맵 타일 규격
| 스테이지 | 씬 파일 | 테마 | 원본 이미지 해상도 | 슬라이스 / PPU | 몬스터 (프리팹 / 시트) | `animPrefix` |
|---|---|---|---|---|---|---|
| Stage 1 | `Assets/Scenes/Stage1.unity` | 초원 | `2752 × 1536` (`Assets/Tiles/타워디펜스 타일.png`) | `128 × 128` / PPU `128` (21×12) | 새싹 슬라임 (`Enemy.prefab`) | `slime` |
| Stage 2 | `Assets/Scenes/Stage2.unity` | 화산 | `1376 × 768` (`Assets/Tile2/stage2.png`) | `64 × 64` / PPU `64` (21×12) | 아기 불여우 (`Enemy 2.prefab`, `fox.png`) | `fox` |
| Stage 3 | `Assets/Scenes/Stage3.unity` | 용궁 | `1376 × 768` (`Stage3.png` / `Stage3_DragonPalaceMap.png`) | `64 × 64` / PPU `64` (21×12) | 용거북 (`Enemy 3.prefab`, `turtle.png`, HP `30`, Speed `2`) | `Turtle` |

- **몬스터 스프라이트 시트 규격 (`fox.png`, `turtle.png`)**: `1024 × 1280` px 투명 PNG, **4열 × 5행** (`256 × 256` px/셀)
  - 1행: `down` / 2행: `up` / 3행: `left` / 4행: `right` / 5행: `die` (각 4프레임)

## 3. 타워 & 투사체 (3단계 업그레이드 변신 구조)
타워 업그레이드 시 `TowerManager`가 기존 타워를 파괴하고 다음 레벨 프리팹으로 교체(`Instantiate`)하며, `TowerUpgrade.Upgrade()`로 능력치를 적용한다.

| 레벨 | 프리팹 | 캐릭터 컨셉 | 투사체 프리팹 | `TowerAttack.animPrefix` | 스탯 (DMG / Range / Delay) |
|---|---|---|---|---|---|
| Lv 1 | `Assets/Prefabs/Tower 1.prefab` | 여주인공 마법사 | `Fire ball.prefab` | `attack` | `3` / `3.0f` / `1.0f` |
| Lv 2 | `Assets/Prefabs/Tower 2.prefab` | 남주인공 기타리스트 | `Note.prefab` | `note` | `4` / `3.5f` / `0.8f` |
| Lv 3 (MAX) | `Assets/Prefabs/Tower 3.prefab` | 서브주인공 폭탄병 | `Bomb.prefab` | `bomb` | `5` / `4.0f` / `0.6f` |

## 4. 핵심 스크립트 (`Assets/Scripts/`)
- `TowerManager.cs`: `buildable` Tilemap 클릭으로 타워 배치, `Dictionary<Vector3Int, GameObject>`로 좌표별 타워 관리, UI Toolkit 패널(`panel`, `infoText`, `UpgradeBtn`, `SellBtn`, `CloseBtn`)로 업그레이드·판매 처리.
- `TowerAttack.cs`: `"Enemy"` 태그 중 `attackRange` 내 최단 거리 적 탐색 → 4방향 공격 애니메이션(`"{animPrefix} up/down/left/right"`) 재생 후 `bulletPrefab` 발사.
- `TowerUpgrade.cs`: 레벨(`1~3`) 및 레벨별 능력치(`LevelUp`) 적용.
- `Bullet.cs`: `target` 추적 이동, 충돌 시 `EnemyHealth.TakeDamage(dmg)` 호출 후 `hitAnimName` 재생 및 `hitDuration` 뒤 파괴.
- `Spawner.cs`: `WP[0]` 위치에서 `spawnInterval`마다 `maxSpawnCount`만큼 `enemyPrefab` 생성 후 `EnemyMove.SetWP(WP)` 전달 (`IsSpawnFinished` 제공).
- `EnemyMove.cs`: `WP` 배열 순차 이동, `animPrefix` 기반 4방향 애니메이션(`"{animPrefix} up/down/left/right"`) 재생.
- `EnemyHealth.cs`: HP 관리, 사망 시 태그 `"Untagged"` 변경 + 이동 중지 + `"{prefix} die"` 재생 + 알파 페이드아웃(`fadeSpeed`) 후 파괴.
- `TitleManager.cs`: 타이틀 화면(`Title.unity`, `TitleUI.uxml`)에서 게임 시작(`Stage1` 로드), 설정 팝업(마스터 볼륨 `PlayerPrefs` 저장 / 전체화면 토글), 게임 종료 처리.
- `StageClearManager.cs`: `Spawner.IsSpawnFinished` + 필드 `"Enemy"` 태그 0마리 감지 시 `TDUI.uxml`의 `#clear-overlay` 팝업 표시 → 다음 스테이지(`Stage1 → Stage2 → Stage3`) 또는 타이틀로 씬 전환.

## 5. 작업 시 유의사항
- 애니메이션 폴더명은 프로젝트 내 기존 철자 그대로 `Assets/aninmation/`을 사용한다.
- `anim.Play()`가 상태 이름 문자열을 직접 호출하므로, 새 몬스터/타워 추가 시 **대소문자와 띄어쓰기**(`"{animPrefix} up"`, `"{animPrefix} down"`, `"{animPrefix} left"`, `"{animPrefix} right"`, `"{animPrefix} die"`)를 정확히 일치시킨다.
- 새 맵 이미지가 `1376 × 768`이면 `64 × 64` 슬라이스 + `Pixels Per Unit = 64`로 맞춰 스테이지 1(`2752 × 1536`, `128px`, PPU `128`)과 월드 크기를 동일하게 유지한다.
