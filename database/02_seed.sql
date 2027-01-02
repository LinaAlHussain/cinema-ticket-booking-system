SET SERVEROUTPUT ON;

DECLARE
    V_USER_COUNT NUMBER;
    V_HALL_COUNT NUMBER;
    V_MOVIE_COUNT NUMBER;
    V_SHOWTIME_COUNT NUMBER;

    V_MOVIE_ID NUMBER;
    V_HALL_ID NUMBER;

    V_START_DATE DATE := TRUNC(SYSDATE) + 2 + (19 / 24);

BEGIN
    -- 1. Create Demo Customer
    SELECT COUNT(*)
    INTO V_USER_COUNT
    FROM USERS
    WHERE EMAIL = 'customer@cinema.local';

    IF V_USER_COUNT = 0 THEN
        USER_PKG.REGISTER_USER(
            'Demo Customer',
            'customer@cinema.local',
            'AQAAAAIAAYagAAAAEPCsKdgYzKkwivJAVIMfeXQu5+N9C2B7E6IwVfRx2tTx/UztW2hw2Rt4stYR2eH7Fw==',
            '+962700000001'
        );

        DBMS_OUTPUT.PUT_LINE('Demo Customer created.');
    ELSE
        DBMS_OUTPUT.PUT_LINE('Demo Customer already exists.');
    END IF;


    -- 2. Create Demo Hall
    SELECT COUNT(*)
    INTO V_HALL_COUNT
    FROM CINEMA_HALLS
    WHERE HALL_NAME = 'Seed Hall'
      AND IS_DELETED = 0;

    IF V_HALL_COUNT = 0 THEN
        HALL_PKG.ADD_HALL(
            'Seed Hall',
            6,
            8
        );

        DBMS_OUTPUT.PUT_LINE('Seed Hall created.');
    ELSE
        DBMS_OUTPUT.PUT_LINE('Seed Hall already exists.');
    END IF;


    -- 3. Create Demo Movie
    SELECT COUNT(*)
    INTO V_MOVIE_COUNT
    FROM MOVIE
    WHERE TITLE = 'Orbital Horizon'
      AND IS_DELETED = 0;

    IF V_MOVIE_COUNT = 0 THEN
        MOVIE_PKG.ADD_MOVIE(
            'Orbital Horizon',
            'Sci-Fi',
            'A deep-space rescue mission tests human limits.',
            138,
            DATE '2026-12-18',
            'PG-13',
            '/assets/posters/orbital.jpg',
            'CURRENTLY_SHOWING',
            1
        );

        DBMS_OUTPUT.PUT_LINE('Orbital Horizon created.');
    ELSE
        DBMS_OUTPUT.PUT_LINE('Orbital Horizon already exists.');
    END IF;


    -- 4. Get Movie ID
    SELECT MOVIE_ID
    INTO V_MOVIE_ID
    FROM MOVIE
    WHERE TITLE = 'Orbital Horizon'
      AND IS_DELETED = 0
      AND ROWNUM = 1;


    -- 5. Get Hall ID
    SELECT HALL_ID
    INTO V_HALL_ID
    FROM CINEMA_HALLS
    WHERE HALL_NAME = 'Seed Hall'
      AND IS_DELETED = 0;


    -- 6. Create Demo Showtime
    SELECT COUNT(*)
    INTO V_SHOWTIME_COUNT
    FROM SHOWTIME
    WHERE MOVIE_ID = V_MOVIE_ID
      AND HALL_ID = V_HALL_ID
      AND START_DATETIME = V_START_DATE
      AND SHOWTIME_STATUS = 'ACTIVE';

    IF V_SHOWTIME_COUNT = 0 THEN
        SHOWTIME_PKG.ADD_SHOWTIME(
            V_MOVIE_ID,
            V_HALL_ID,
            5.00,
            V_START_DATE
        );

        DBMS_OUTPUT.PUT_LINE('Demo Showtime created.');
    ELSE
        DBMS_OUTPUT.PUT_LINE('Demo Showtime already exists.');
    END IF;

    DBMS_OUTPUT.PUT_LINE('Seed process completed.');

END;
/