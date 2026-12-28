# Cinema Ticket Booking System (Oracle 26ai)

Deployed in `FREEPDB1` under the `BOOKINGSYSTEM` schema.

## Database Objects
- **Tables (7):** `USERS`, `MOVIE`, `CINEMA_HALLS`, `SEAT`, `SHOWTIME`, `BOOKING`, `BOOKING_SEAT`
- **View (1):** `V_BOOKING_INFO`
- **Sequence (1):** `BOOKING_REF_SEQ`
- **Packages (6):** `USER_PKG`, `MOVIE_PKG`, `HALL_PKG`, `SHOWTIME_PKG`, `BOOKING_PKG`, `DASHBOARD_PKG`

## Deployment Order
1. Connect to `localhost:1521/FREEPDB1` as `BOOKINGSYSTEM`.
2. Run `sql/01_schema_and_packages.sql`.
3. Run `sql/02_seed_and_smoke_test.sql` and verify `DASHBOARD_PKG.GET_SUMMARY`.
