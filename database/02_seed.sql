INSERT INTO users (full_name, email, phone_number, password_hash, role)
VALUES ('Admin User', 'admin@cinema.local', '+962700000000', 'CHANGE_ME_HASH', 'ADMIN');

INSERT INTO users (full_name, email, phone_number, password_hash, role)
VALUES ('Demo Customer', 'customer@cinema.local', '+962700000001', 'CHANGE_ME_HASH', 'CUSTOMER');

INSERT INTO cinema_halls (name, total_rows, seats_per_row)
VALUES ('Hall 1 - IMAX', 6, 8);

INSERT INTO movies (title, description, genre, duration_mins, release_date, age_rating, poster_url, status)
VALUES ('Orbital Horizon', 'A deep-space rescue mission tests human limits.', 'Sci-Fi', 138, DATE '2026-12-18', 'PG-13', '/assets/posters/orbital.jpg', 'FEATURED');

COMMIT;
