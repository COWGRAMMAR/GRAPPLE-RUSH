# Setup Scene Gameplay

Panduan men-setup scene baru agar alur gameplay-nya sama seperti `Assets/Scenes/Testing/gameplayl lifecycle.unity` (dari sisi gameplay).

## Struktur Manager (contoh dari scene gameplay lifecycle)

```text
manager (Default layer, aktif) [Transform saja, tidak ada script]
├── Lifecycle [GameManager]
├── Checkpoint [CheckpointManager]
├── Time [TimerManager]
└── MovingPlatformSync [MovingPlatformSync]
```

## Isi Komponen Manager

| Object | Komponen | Field | Isi/Nilai | Kegunaan singkat |
|---|---|---|---|---|
| `manager` (root) | - | - | - | Root kosong (hanya Transform) sebagai wadah manager. |
| `Lifecycle` | `GameManager` | `postFinishAction` | `0` (AutoRestart) | Aksi setelah finish: restart otomatis. |
| `Lifecycle` | `GameManager` | `restartDelay` | `1` | Jeda (detik) sebelum restart otomatis. |
| `Lifecycle` | `GameManager` | `player` | Instance `Player` | Referensi player yang di-reset/dipindah saat start/finish/respawn. |
| `Lifecycle` | `GameManager` | `spawnPoint` | `StartPlatform` | Titik spawn yang dipakai GameManager (pakai object `StartPlatform`, bukan object bernama `SpawnPoint`). |
| `Lifecycle` | `GameManager` | `timerManager` | `Time/TimerManager` | Referensi timer untuk mulai/stop/reset waktu lari. |
| `Lifecycle` | `GameManager` | `checkpointManager` | `Checkpoint/CheckpointManager` | Referensi checkpoint untuk respawn/reset. |
| `Checkpoint` | `CheckpointManager` | `player` | Instance `Player` | Player yang dipindahkan saat respawn. |
| `Checkpoint` | `CheckpointManager` | `initialRespawnPoint` | `(0, 0, 0)` | Fallback posisi respawn awal; saat `Start` akan pakai posisi player jika ada. |
| `Time` | `TimerManager` | `showDebugTimer` | `1` (true) | Menampilkan timer debug. |
| `MovingPlatformSync` | `MovingPlatformSync` | - | (tidak ada field serialized) | Singleton sinkronisasi physics platform bergerak; `DefaultExecutionOrder(-50)`. |

## Langkah Setup Scene (urut)

1. **Buat root manager.** Buat GameObject kosong bernama `manager` (Default layer, aktif). Biarkan hanya punya `Transform` (tanpa script).
2. **Buat 4 child manager.** Di bawah `manager`, buat child: `Lifecycle`, `Checkpoint`, `Time`, `MovingPlatformSync`.
3. **Tambah script manager.**
   - `Lifecycle` -> tambah komponen `GameManager`.
   - `Checkpoint` -> tambah komponen `CheckpointManager`.
   - `Time` -> tambah komponen `TimerManager`.
   - `MovingPlatformSync` -> tambah komponen `MovingPlatformSync`.
4. **Isi field manager (Inspector).** Assign referensi sesuai tabel di atas: `GameManager.player` ke instance Player, `GameManager.spawnPoint` ke object `StartPlatform`, `GameManager.timerManager` ke `Time/TimerManager`, `GameManager.checkpointManager` ke `Checkpoint/CheckpointManager`, `CheckpointManager.player` ke instance Player. (GameManager/CheckpointManager punya fallback resolve otomatis, tapi lebih aman assign manual.)
5. **Taruh Player.** Letakkan instance prefab `Assets/Prefabs/Player/Player.prefab` di scene.
6. **Taruh StartPlatform + StartLine.** Letakkan `StartPlatform`, lalu letakkan instance `StartLine` sebagai child/di atas `StartPlatform` (parent-nya `StartPlatform`). Isi field `StartLine.gameManager` ke `GameManager` di `Lifecycle`.
7. **Taruh FinishPlatform + FinishLine.** Letakkan `FinishPlatform`, lalu letakkan instance `FinishLine` sebagai child/di atas `FinishPlatform` (parent-nya `FinishPlatform`). Isi field `FinishLine.gameManager` ke `GameManager` di `Lifecycle`.
8. **Taruh KillZone.** Letakkan instance prefab `KillZone` di area jatuh/arena. Pastikan komponen `KillZone`-nya aktif (script `KillZone` memanggil `CheckpointManager.Respawn` saat player masuk trigger; `respawnCooldown` default 0.5). Jangan tiru contoh object `deadzone/killzone` yang komponen `KillZone`-nya disabled (`m_Enabled 0`).
9. **Taruh GrapplePlatform / GrapplePlatformMove.** Letakkan instance prefab grapple point sesuai kebutuhan (lihat section **Jenis GrapplePoint**). Gunakan prefab `GrapplePlatform` atau `GrapplePlatformMove`, bukan object bernama `GrapplePoint`. Tambahkan `MovingPlatform` biasa jika perlu platform bergerak.
10. **Pastikan layer & input action sudah ada.** Pastikan layer `GrapplePoint` ada di project dan dipakai pada object grapple. Pastikan Input Actions yang dipakai Player (Move/Jump/Sprint/Look/Grapple/GrappleCancel) sudah ter-assign di prefab/instance Player.

## Jenis GrapplePoint

Ada 2 jenis grapple point (prefab di `Assets/Prefabs/Environment/GrapplePoints/`):

| Jenis | Prefab | Isi/Komponen utama | Perilaku |
|---|---|---|---|
| Statis | `GrapplePlatform.prefab` | Root `GrapplePlatform` (layer `GrapplePoint`) dengan child `Body` + `Anchor` (collider). | Tidak bergerak; titik grapple diam. |
| Moving | `GrapplePlatformMove.prefab` | Root `GrapplePlatformMove` (layer `GrapplePoint`) dengan komponen `MovingPlatform`, child `PathOrigin` + `Body`. | Bergerak bolak-balik mengikuti path `MovingPlatform`. |

## Checklist Cepat

- [ ] Ada GameObject `manager` dengan 4 child: `Lifecycle`, `Checkpoint`, `Time`, `MovingPlatformSync`.
- [ ] `GameManager` terpasang di `Lifecycle` dan field `player`, `spawnPoint`, `timerManager`, `checkpointManager` sudah diisi.
- [ ] `CheckpointManager` terpasang di `Checkpoint` dan field `player` sudah diisi.
- [ ] `TimerManager` terpasang di `Time` (`showDebugTimer` aktif).
- [ ] `MovingPlatformSync` terpasang di `MovingPlatformSync`.
- [ ] Ada instance `Player` dari `Assets/Prefabs/Player/Player.prefab`.
- [ ] `StartLine` jadi child `StartPlatform` dan `StartLine.gameManager` menunjuk ke `GameManager`.
- [ ] `FinishLine` jadi child `FinishPlatform` dan `FinishLine.gameManager` menunjuk ke `GameManager`.
- [ ] `KillZone` prefab aktif di arena (komponen `KillZone` enabled).
- [ ] Object grapple pakai `GrapplePlatform` / `GrapplePlatformMove` (bukan object bernama `GrapplePoint`), dan layer `GrapplePoint` sudah benar.
- [ ] Input Actions Player sudah ter-assign.

## Catatan Penting / Gotcha

- `GameManager.spawnPoint` memakai object `StartPlatform`, **bukan** object bernama `SpawnPoint`.
- `StartLine.gameManager` dan `FinishLine.gameManager` **wajib diisi** ke `GameManager` di `Lifecycle` (jangan dibiarkan kosong).
- `GameManager` dan `CheckpointManager` punya fallback resolve otomatis, tapi tetap lebih aman assign semua referensi di Inspector.
- `CheckpointManager.initialRespawnPoint` default `(0,0,0)`, tetapi saat `Start` ia akan memakai posisi player jika player ada.
- `KillZone`: gunakan instance prefab dengan komponen `KillZone` aktif. Di scene contoh ada object `deadzone/killzone` dengan komponen `KillZone` disabled (`m_Enabled 0`) — itu contoh yang **jangan ditiru**.
- Tidak ada object bernama `GrapplePoint`; yang dipakai adalah instance `GrapplePlatform` / `GrapplePlatformMove`.
- `MovingPlatformSync` adalah singleton dengan `DefaultExecutionOrder(-50)` dan tidak punya field serialized; cukup satu di scene.
- Root `manager` sengaja tanpa script (hanya Transform) agar rapi sebagai wadah.
