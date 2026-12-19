# 2026-12-19: Functionality cleanup

## Done
- PR #5: wired up "Forgot password?" (validates email, shows confirmation notice; frontend only).
- Removed the no-op "Remember me" checkbox.
- Removed unused imports, variables and props; `tsc` clean with `--noUnusedLocals --noUnusedParameters`.

## Next
- Back Settings toggles (2FA, auto-close, email notifications, digest) and Profile notification toggles with real persistence.
- Add a real password-reset flow once a backend/auth is in place.

## Blockers / open issues
- Settings and Profile toggles only change local state; they need a backend.

## Related
- PR #5
