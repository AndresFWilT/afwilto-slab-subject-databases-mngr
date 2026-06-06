-- Theater Management System — PostgreSQL Schema
-- Translated from Oracle 19c. PostgreSQL-native syntax throughout.

CREATE TABLE IF NOT EXISTS country (
    country_id   SERIAL PRIMARY KEY,
    country_name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS play_type (
    play_type_id SERIAL PRIMARY KEY,
    type_name    VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS function_modality (
    modality_id   SERIAL PRIMARY KEY,
    modality_name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS staff_role (
    role_id          VARCHAR(20) PRIMARY KEY,
    role_description VARCHAR(200) NOT NULL
);

CREATE TABLE IF NOT EXISTS academic_term (
    term_id          SERIAL PRIMARY KEY,
    term_code        VARCHAR(20) NOT NULL UNIQUE,
    term_description VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS organizational_unit (
    unit_code        VARCHAR(20) PRIMARY KEY,
    unit_name        VARCHAR(200) NOT NULL,
    parent_unit_code VARCHAR(20) REFERENCES organizational_unit(unit_code)
);

CREATE TABLE IF NOT EXISTS playwright (
    playwright_id   SERIAL PRIMARY KEY,
    playwright_name VARCHAR(200) NOT NULL,
    country_id      INTEGER NOT NULL REFERENCES country(country_id)
);

CREATE TABLE IF NOT EXISTS theater (
    theater_id   SERIAL PRIMARY KEY,
    theater_name VARCHAR(200) NOT NULL,
    location     VARCHAR(300),
    capacity     INTEGER
);

CREATE TABLE IF NOT EXISTS play (
    play_id      VARCHAR(20) PRIMARY KEY,
    title        VARCHAR(300) NOT NULL,
    playwright_id INTEGER REFERENCES playwright(playwright_id),
    play_type_id  INTEGER REFERENCES play_type(play_type_id),
    is_active    BOOLEAN NOT NULL DEFAULT TRUE,
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS character_role (
    character_id   SERIAL PRIMARY KEY,
    play_id        VARCHAR(20) NOT NULL REFERENCES play(play_id),
    character_name VARCHAR(200) NOT NULL
);

CREATE TABLE IF NOT EXISTS employee (
    employee_code        VARCHAR(20) PRIMARY KEY,
    first_name           VARCHAR(100) NOT NULL,
    last_name            VARCHAR(100) NOT NULL,
    email                VARCHAR(200) NOT NULL UNIQUE,
    identification_number VARCHAR(50) NOT NULL,
    password_hash        VARCHAR(255) NOT NULL,
    unit_code            VARCHAR(20) REFERENCES organizational_unit(unit_code),
    created_at           TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS student (
    student_code VARCHAR(20) PRIMARY KEY,
    id_number    VARCHAR(50) NOT NULL,
    id_type      VARCHAR(20) NOT NULL DEFAULT 'C.C',
    first_name   VARCHAR(100) NOT NULL,
    last_name    VARCHAR(100) NOT NULL,
    email        VARCHAR(200) NOT NULL,
    birth_date   DATE,
    unit_code    VARCHAR(20) REFERENCES organizational_unit(unit_code),
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS play_function (
    function_id   SERIAL PRIMARY KEY,
    play_id       VARCHAR(20) NOT NULL REFERENCES play(play_id),
    theater_id    INTEGER REFERENCES theater(theater_id),
    modality_id   INTEGER REFERENCES function_modality(modality_id),
    function_date DATE NOT NULL,
    start_time    TIME NOT NULL,
    end_time      TIME NOT NULL
);

CREATE TABLE IF NOT EXISTS character_student (
    character_id INTEGER      NOT NULL REFERENCES character_role(character_id),
    student_code VARCHAR(20)  NOT NULL REFERENCES student(student_code),
    play_id      VARCHAR(20)  NOT NULL REFERENCES play(play_id),
    PRIMARY KEY (character_id, student_code, play_id)
);

CREATE TABLE IF NOT EXISTS stage_play_staff (
    staff_id      SERIAL PRIMARY KEY,
    play_id       VARCHAR(20) NOT NULL REFERENCES play(play_id),
    employee_code VARCHAR(20) NOT NULL REFERENCES employee(employee_code),
    unit_code     VARCHAR(20) NOT NULL REFERENCES organizational_unit(unit_code),
    role_id       VARCHAR(20) REFERENCES staff_role(role_id),
    term_id       INTEGER REFERENCES academic_term(term_id)
);

CREATE TABLE IF NOT EXISTS student_attendance (
    attendance_id SERIAL PRIMARY KEY,
    student_code  VARCHAR(20) NOT NULL REFERENCES student(student_code),
    play_id       VARCHAR(20) NOT NULL REFERENCES play(play_id),
    function_id   INTEGER NOT NULL REFERENCES play_function(function_id),
    marked_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (student_code, play_id, function_id)
);

CREATE TABLE IF NOT EXISTS audition (
    audition_id  SERIAL PRIMARY KEY,
    student_code VARCHAR(20) NOT NULL REFERENCES student(student_code),
    play_id      VARCHAR(20) NOT NULL REFERENCES play(play_id),
    scheduled_at TIMESTAMPTZ NOT NULL,
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
