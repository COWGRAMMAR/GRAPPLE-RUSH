# Susunan Prefab

Panduan susunan prefab, komponen, dan reference penting berdasarkan prefab aktual di `Assets/Prefabs/`. Dokumen ini untuk membantu menyusun ulang prefab di Unity tanpa menebak.

## Catatan Umum
- Sumber kebenaran susunan = file `.prefab` di folder `Assets/Prefabs/`.
- Field `null`/belum terisi berarti wajib di-assign di prefab atau instance scene sesuai kebutuhan.
- Jangan edit file `.meta` secara manual; biarkan Unity mengelola GUID/metadata.
- Format pohon: satu baris per GameObject, komponen penting di baris yang sama dalam kurung siku.

## Player (`Assets/Prefabs/Player/Player.prefab`)

```text
Player [CharacterController] [PlayerMovement] [PlayerLook] [GrappleController]
├── Canvas [Layer: UI] [Canvas ScreenSpaceOverlay] [CanvasScaler] [GraphicRaycaster]
│   └── Crosshair [Layer: UI] [Image] [CrosshairUI]
└── Player Camera [Tag: MainCamera] [Camera] [AudioListener] [UniversalAdditionalCameraData]
    └── Rope Origin [BoxCollider]
        └── Line Renderer [LineRenderer]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `PlayerMovement` | `moveAction` | `InputSystem_Actions/Move` | |
| `PlayerMovement` | `jumpAction` | `InputSystem_Actions/Jump` | |
| `PlayerMovement` | `sprintAction` | `InputSystem_Actions/Sprint` | |
| `PlayerMovement` | `grappleController` | `Player (GrappleController)` | |
| `PlayerMovement` | `walkSpeed` | 9 | |
| `PlayerMovement` | `sprintSpeed` | 12 | |
| `PlayerMovement` | `jumpHeight` | 2 | |
| `PlayerMovement` | `gravity` | 32 | |
| `PlayerMovement` | `groundStickForce` | 5 | |
| `PlayerMovement` | `groundCheckDistance` | 0.2 | |
| `PlayerMovement` | `groundCheckRadiusScale` | 0.95 | |
| `PlayerMovement` | `groundMask` | Everything | |
| `PlayerMovement` | `steepSlideSpeed` | 8 | |
| `PlayerLook` | `lookAction` | `InputSystem_Actions/Look` | |
| `PlayerLook` | `cameraTransform` | `Player Camera` | |
| `PlayerLook` | `sensitivity` | 0.1 | |
| `PlayerLook` | `verticalLookMin` | -89 | |
| `PlayerLook` | `verticalLookMax` | 89 | |
| `PlayerLook` | `lockCursorOnStart` | true | |
| `GrappleController` | `playerCamera` | `Player Camera (Camera)` | |
| `GrappleController` | `ropeOrigin` | `Rope Origin` | |
| `GrappleController` | `lineRenderer` | `Line Renderer (LineRenderer)` | |
| `GrappleController` | `grappleAction` | `InputSystem_Actions/Grapple` | |
| `GrappleController` | `cancelAction` | `InputSystem_Actions/GrappleCancel` | |
| `GrappleController` | `maxGrappleDistance` | 90 | |
| `GrappleController` | `pullSpeed` | 45 | |
| `GrappleController` | `cooldownDuration` | 0.1 | |
| `GrappleController` | `grappleLayerMask` | `GrapplePoint` (bit 512) | |
| `GrappleController` | `minimumPullDistance` | 0.3 | |
| `GrappleController` | `sphereCastRadius` | 0.4 | |
| `GrappleController` | `ropeExtendSpeed` | 140 | |
| `GrappleController` | `crosshairUI` | `Crosshair (CrosshairUI)` | |
| `CrosshairUI` | `targetImage` | `Image` (self) | |
| `CrosshairUI` | `normalColor` | merah `(0.9299, 0.1191, 0.1191, 1)` | |
| `CrosshairUI` | `targetColor` | hijau `(0, 1, 0, 1)` | |
| `LineRenderer` | `useWorldSpace` | 1 | |
| `LineRenderer` | `width` | ~ 0.151 | |

## CheckPoint (`Assets/Prefabs/Environment/Checkpoints/CheckPoint.prefab`)

```text
CheckPoint [Tag: CheckPoint] [MeshFilter] [MeshRenderer] [BoxCollider]
├── Body [MeshFilter] [MeshRenderer] [BoxCollider]
├── SpawnPoint [MeshFilter] [MeshRenderer]
└── TriggerArea [MeshFilter] [BoxCollider isTrigger] [Checkpoint]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `Checkpoint` | `respawnPoint` | `SpawnPoint` | |
| `Checkpoint` | `respawnHeightOffset` | 6 | |
| `Checkpoint` | `indicatorRenderer` | `null` | |

- Catatan: root punya `MeshFilter`/`MeshRenderer`/`BoxCollider` duplikatif dengan `Body`.

## StartPoint (`Assets/Prefabs/Environment/Checkpoints/StartPoint.prefab`)

```text
StartPoint [Tag: CheckPoint] [MeshFilter] [MeshRenderer] [BoxCollider]
├── Body [MeshFilter] [MeshRenderer] [BoxCollider]
├── SpawnPoint [MeshFilter] [MeshRenderer]
└── TriggerArea [MeshFilter] [BoxCollider isTrigger] [Checkpoint]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `Checkpoint` | `respawnPoint` | `SpawnPoint` | |
| `Checkpoint` | `respawnHeightOffset` | 1 | |
| `Checkpoint` | `indicatorRenderer` | `null` | |

- Catatan: root punya `MeshFilter`/`MeshRenderer`/`BoxCollider` duplikatif dengan `Body`.

## GrapplePlatform (`Assets/Prefabs/Environment/GrapplePoints/GrapplePlatform.prefab`)

```text
GrapplePlatform [Layer: GrapplePoint]
├── Body [Layer: GrapplePoint] [MeshFilter] [MeshRenderer] [BoxCollider]
└── Anchor [Layer: GrapplePoint] [MeshFilter] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| - | - | - | Tidak ada script khusus; hanya susunan objek/collider. |

- Catatan: `Anchor` tidak punya `MeshRenderer` (hanya titik anchor/collider).

## GrapplePlatformMove (`Assets/Prefabs/Environment/GrapplePoints/GrapplePlatformMove.prefab`)

```text
GrapplePlatformMove [Layer: GrapplePoint] [MovingPlatform]
├── PathOrigin [Layer: GrapplePoint]
└── Body [Layer: GrapplePoint] [MeshFilter] [MeshRenderer] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `MovingPlatform` | `movementAxis` | `LocalX` | |
| `MovingPlatform` | `travelDistance` | 5 | |
| `MovingPlatform` | `speed` | 2 | |
| `MovingPlatform` | `waitTime` | 1 | |
| `MovingPlatform` | `pathOrigin` | `PathOrigin` | |
| `MovingPlatform` | `showPath` | true | |
| `MovingPlatform` | `showEndpoints` | true | |

## KillZone (`Assets/Prefabs/Environment/KillZones/KillZone.prefab`)

```text
KillZone
├── Body [MeshFilter] [MeshRenderer] [BoxCollider]
└── TriggerArea [MeshFilter] [BoxCollider isTrigger] [KillZone]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `KillZone` | `respawnCooldown` | 0.5 | |

## MovingPlatform (`Assets/Prefabs/Environment/MovingPlatforms/MovingPlatform.prefab`)

```text
MovingPlatform [MovingPlatform]
├── PathOrigin
└── Body [MeshFilter] [MeshRenderer] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `MovingPlatform` | `movementAxis` | `LocalX` | |
| `MovingPlatform` | `travelDistance` | 5 | |
| `MovingPlatform` | `speed` | 2 | |
| `MovingPlatform` | `waitTime` | 1 | |
| `MovingPlatform` | `pathOrigin` | `PathOrigin` | |
| `MovingPlatform` | `showPath` | true | |
| `MovingPlatform` | `showEndpoints` | true | |

## FinishPlatform (`Assets/Prefabs/Environment/Platforms/FinishPlatform.prefab`)

```text
FinishPlatform [MeshFilter] [MeshRenderer] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| - | - | - | Tidak ada script khusus; platform statis. |

## Platform1 (`Assets/Prefabs/Environment/Platforms/Platform1.prefab`)

```text
Platform1 [MeshFilter] [MeshRenderer] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| - | - | - | Tidak ada script khusus; platform statis. |

## Platform2 (`Assets/Prefabs/Environment/Platforms/Platform2.prefab`)

```text
Platform2 [MeshFilter] [MeshRenderer] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| - | - | - | Tidak ada script khusus; platform statis. |

## StartPlatform (`Assets/Prefabs/Environment/Platforms/StartPlatform.prefab`)

```text
StartPlatform [MeshFilter] [MeshRenderer] [BoxCollider]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| - | - | - | Tidak ada script khusus; platform statis. |

## StartLine (`Assets/Prefabs/Environment/StartorFinish/StartLine.prefab`)

```text
StartLine
├── Body [MeshFilter] [MeshRenderer] [BoxCollider]
└── TriggerArea [MeshFilter] [BoxCollider isTrigger] [StartLine]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `StartLine` | `gameManager` | `null` | Wajib assign di scene/Inspector. |

## FinishLine (`Assets/Prefabs/Environment/StartorFinish/FinishLine.prefab`)

```text
FinishLine
├── Body [MeshFilter] [MeshRenderer] [BoxCollider]
└── TriggerArea [MeshFilter] [BoxCollider isTrigger] [FinishLine]
```

| Komponen/Script | Field | Nilai/Target | Catatan |
|---|---|---|---|
| `FinishLine` | `gameManager` | `null` | Wajib assign di scene/Inspector. |
