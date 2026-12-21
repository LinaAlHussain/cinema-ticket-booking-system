# ERD Notes
- users (1) -- (N) bookings
- movies (1) -- (N) showtimes
- cinema_halls (1) -- (N) seats / showtimes
- bookings (1) -- (N) booking_seats (UNIQUE on showtime_id, seat_id)
