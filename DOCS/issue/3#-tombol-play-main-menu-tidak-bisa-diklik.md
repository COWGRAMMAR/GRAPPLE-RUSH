# Tombol Play di Main Menu Tidak Bisa Diklik

## Gejala
Saat Play dari scene `MainMenu`, klik tombol Play tidak bereaksi — scene tidak pindah ke `GameLevel`. Tidak ada error yang jelas.

## Root Cause
`EventSystem` di scene `MainMenu` memakai `InputSystemUIInputModule` yang mereferensikan Input Action Asset dengan guid `ca9f5fa95ffab41fb9a615ab714db018`. Guid tersebut **tidak ada di project**, sehingga `m_ActionsAsset`, `m_PointAction`, `m_LeftClickAction`, `m_SubmitAction`, dll. semuanya null → pointer/klik tidak pernah sampai ke Canvas UI.

Satu-satunya Input Action Asset yang ada di project: `Assets/Settings/Input/InputSystem_Actions.inputactions` dengan guid `052faaac586de48259a63d0c4782560b`. Asset ini punya action map `UI` yang lengkap (Navigate, Submit, Cancel, Point, Click, RightClick, MiddleClick, ScrollWheel, TrackedDevicePosition, TrackedDeviceOrientation), jadi bisa dipakai langsung.

Bukan masalah kode: wiring tombol sehat (`PlayButton.m_OnClick` → `MainMenuController.PlayGame`), `MainMenuController.gameSceneName = GameLevel` (MainMenu.unity baris 1962), dan `GameLevel` sudah terdaftar di `ProjectSettings/EditorBuildSettings.asset` dengan GUID `99c9720ab356a0642a771bea13969a05` yang cocok dengan `Assets/Scenes/GameLevel.unity.meta`.

## Dampak
Sama di scene lain:
- `Assets/Scenes/GameLevel.unity` baris 2530–2535 (EventSystem)
- `Assets/Scenes/Testing/build object.unity` baris 196–201 (EventSystem)

→ tombol UI di gameplay (RetryButton, MainMenuButton) juga tidak akan menerima klik.

## Fix (di Unity Editor, tanpa perubahan kode)
1. Buka scene `MainMenu`, pilih GameObject `EventSystem`.
2. Inspector → `Input System UI Input Module` → set **Actions Asset** = `Assets/Settings/Input/InputSystem_Actions.inputactions`, lalu klik **Assign Default Actions**.
3. Verifikasi mapping: Point = `UI/Point`, Left Click = `UI/Click`, Submit = `UI/Submit`, Cancel = `UI/Cancel`, Navigate = `UI/Navigate`.
4. `Ctrl+S`.
5. Ulangi langkah 1–4 di scene `GameLevel` (dan `Testing/build object` bila masih dipakai).
6. Play dari `MainMenu` → hover tombol Play berubah warna, klik → pindah ke `GameLevel`.

## Catatan
- Fix ini menyentuh file scene (`MainMenu.unity`, `GameLevel.unity`) — harus lewat Unity Editor, bukan edit YAML manual.
- Belum diverifikasi setelah perubahan; status: menunggu playtest user.
