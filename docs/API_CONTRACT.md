# API Contract (Oracle 26ai / BOOKINGSYSTEM)

Target: `localhost:1521/FREEPDB1` (`BOOKINGSYSTEM`). All listed subprograms use `IN` parameters.

## Auth & Users
- `POST /api/auth/register` -> `USER_PKG.REGISTER_USER(P_NAME, P_EMAIL, P_HASH, P_PHONE)`
- `POST /api/auth/login` -> `USER_PKG.GET_BY_EMAIL(P_EMAIL)` + backend hash check (no PL/SQL verify proc)

## Movies & Showtimes
- `GET /api/movies` -> `MOVIE_PKG.SEARCH_MOVIES(P_TITLE, P_GENRE, P_STATUS)` (pass nulls/defaults for unfiltered list)
- `GET /api/movies/{id}` -> `MOVIE_PKG.GET_MOVIE_BY_ID(P_ID)`
- `GET /api/showtimes/{id}/seats` -> `BOOKING_PKG.GET_SEAT_MAP(P_SHOWTIME)`

## Bookings
- `POST /api/bookings`
  - Body: `{ "showtimeId": 1, "seatIds": [1, 2] }` (`userId` from auth context)
  - DB tx: `BOOKING_PKG.CREATE_BOOKING(P_USER, P_SHOWTIME)`, resolve new `BOOKING_ID`, call `BOOKING_PKG.ADD_SEAT(P_USER, P_BOOKING, P_SEAT)` per seat, `COMMIT` (or `ROLLBACK` on error).
- `GET /api/bookings/me` -> `BOOKING_PKG.GET_MY_BOOKINGS(P_USER)`
- `POST /api/bookings/{id}/cancel` -> `BOOKING_PKG.CANCEL_BOOKING(P_USER, P_BOOKING)`

## Admin
- `GET /api/admin/dashboard` -> `DASHBOARD_PKG.GET_SUMMARY` (admin role required)
- Optional admin CRUD: `MOVIE_PKG` (`ADD_MOVIE`, `UPDATE_MOVIE`, `DELETE_MOVIE`), `HALL_PKG` (`ADD_HALL`, `UPDATE_HALL`, `DELETE_HALL`), `SHOWTIME_PKG` (`ADD_SHOWTIME`, `UPDATE_SHOWTIME`, `CANCEL_SHOWTIME`, `GET_BY_ID`, `GET_BY_MOVIE`).

## Auth Header & Error Codes
- Header: `Authorization: Bearer <token>`
- Errors: `400` invalid input, `403` ownership/role mismatch, `404` not found, `409` duplicate/unavailable seat.
