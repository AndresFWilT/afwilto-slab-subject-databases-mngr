INSERT INTO country (country_name) VALUES
    ('Colombia'), ('Spain'), ('France'), ('England'),
    ('Russia'), ('Germany'), ('United States'), ('Greece')
ON CONFLICT DO NOTHING;

INSERT INTO play_type (type_name) VALUES
    ('Drama'), ('Comedy'), ('Tragedy'), ('Musical'), ('Farce')
ON CONFLICT DO NOTHING;

INSERT INTO function_modality (modality_name) VALUES
    ('Rehearsal'), ('Audition'), ('Performance'), ('Dress Rehearsal')
ON CONFLICT DO NOTHING;

INSERT INTO staff_role (role_id, role_description) VALUES
    ('DRTR1', 'Director'),
    ('ASST1', 'Assistant Director'),
    ('PROD1', 'Producer'),
    ('CHREO', 'Choreographer')
ON CONFLICT DO NOTHING;

INSERT INTO academic_term (term_code, term_description) VALUES
    ('2022-1', 'First Semester 2022'),
    ('2022-2', 'Second Semester 2022'),
    ('2023-1', 'First Semester 2023'),
    ('2023-2', 'Second Semester 2023')
ON CONFLICT DO NOTHING;

INSERT INTO organizational_unit (unit_code, unit_name, parent_unit_code) VALUES
    ('FAC_ARTES',  'Faculty of Arts',         NULL),
    ('DEPT_TEATRO','Theater Department',       'FAC_ARTES'),
    ('DEPT_MUSIC', 'Music Department',         'FAC_ARTES')
ON CONFLICT DO NOTHING;

INSERT INTO theater (theater_name, location, capacity) VALUES
    ('Teatro Libre',          'Bogotá, La Candelaria', 300),
    ('Auditorio Principal',   'Campus UD, Building F', 500),
    ('Sala de Ensayos',       'Campus UD, Building A',  80)
ON CONFLICT DO NOTHING;
