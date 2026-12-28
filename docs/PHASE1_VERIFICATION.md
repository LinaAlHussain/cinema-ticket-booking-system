# Phase 1 Verification — BOOKINGSYSTEM

- Date: December 28, 2026
- Environment: `BOOKINGSYSTEM` schema on `localhost:1521/FREEPDB1`
- Reference Contract: `main` at `9e568ab` (`docs/API_CONTRACT.md`)

## Verified Checks
- Customer & View Attribution: Updated `USER_ID=1` in `USERS` to `Lina Ababneh` and confirmed `V_BOOKING_INFO` reflects the updated name.
- Duplicate-Seat Guard: Calling `BOOKING_PKG.ADD_SEAT` for an already-assigned seat raised `ORA-00001` on `BOOKINGSYSTEM.UQ_BOOKING_SEAT` (`BOOKING_PKG` line 53), blocking double-booking.
- Cancellation Flow: Executed `BOOKING_PKG.CANCEL_BOOKING(P_USER => 1, P_BOOKING => 1)` and committed; `CIN-1` is `CANCELLED`.
- Demo Records & Summary: Test bookings `CIN-2` and `CIN-3` are committed; `DASHBOARD_PKG.GET_SUMMARY` reports `MOVIES = 1`, `SHOWTIMES = 1`, `BOOKINGS = 3`, and `CUSTOMERS = 1`.

## Notes for Handoff
- Package names and `sql/` / `docs/` paths follow the active `BOOKINGSYSTEM` build rather than the earlier draft schedule.
- Optional: attach SQL Developer screenshots in `docs/` and log an invalid-FK check if needed.
