INSERT INTO playwright (playwright_name, country_id) VALUES
    ('William Shakespeare', (SELECT country_id FROM country WHERE country_name = 'England')),
    ('Federico García Lorca', (SELECT country_id FROM country WHERE country_name = 'Spain')),
    ('Molière', (SELECT country_id FROM country WHERE country_name = 'France'))
ON CONFLICT DO NOTHING;

INSERT INTO play (play_id, title, playwright_id, play_type_id, is_active) VALUES
    ('RADJ',  'Romeo and Juliet',
        (SELECT playwright_id FROM playwright WHERE playwright_name = 'William Shakespeare'),
        (SELECT play_type_id  FROM play_type   WHERE type_name      = 'Tragedy'),
        true),
    ('HAMLT', 'Hamlet',
        (SELECT playwright_id FROM playwright WHERE playwright_name = 'William Shakespeare'),
        (SELECT play_type_id  FROM play_type   WHERE type_name      = 'Tragedy'),
        false),
    ('BODA',  'Bodas de Sangre',
        (SELECT playwright_id FROM playwright WHERE playwright_name = 'Federico García Lorca'),
        (SELECT play_type_id  FROM play_type   WHERE type_name      = 'Drama'),
        false)
ON CONFLICT DO NOTHING;

INSERT INTO character_role (play_id, character_name) VALUES
    ('RADJ',  'Romeo'),
    ('RADJ',  'Juliet'),
    ('RADJ',  'Mercutio'),
    ('RADJ',  'Tybalt'),
    ('HAMLT', 'Hamlet'),
    ('HAMLT', 'Ophelia'),
    ('BODA',  'La Novia'),
    ('BODA',  'El Novio')
ON CONFLICT DO NOTHING;

INSERT INTO play_function (play_id, theater_id, modality_id, function_date, start_time, end_time) VALUES
    ('RADJ', 3,
        (SELECT modality_id FROM function_modality WHERE modality_name = 'Rehearsal'),
        CURRENT_DATE, '09:00', '13:00'),
    ('RADJ', 2,
        (SELECT modality_id FROM function_modality WHERE modality_name = 'Performance'),
        CURRENT_DATE + INTERVAL '30 days', '18:00', '21:00')
ON CONFLICT DO NOTHING;
