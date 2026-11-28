## 2026-11-28 auto-pause on focus loss (feat/autopause)
- PauseMenu opens itself when the app is backgrounded (mobile OnApplicationPause) or loses focus (built player only), so the player returns to the pause card instead of a live wraith. Never stacks on an open pause card, a dismissable overlay, a catch fade or the escape (GameManager.HasEscaped added, read-only).
- Pure rule PauseMenu.ShouldAutoPause covered by PauseAutoPauseTests. Not verified in the editor or on a device; CI compile and EditMode tests are the only signal.
