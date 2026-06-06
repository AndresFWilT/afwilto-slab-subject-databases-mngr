INSERT INTO student (student_code, id_number, id_type, first_name, last_name, email, unit_code)
VALUES
    ('20201020', '1001001001', 'C.C', 'Ana',   'Martínez', 'ana.martinez@correo.udistrital.edu.co',  'DEPT_TEATRO'),
    ('20201021', '1001001002', 'C.C', 'Luis',  'Pérez',    'luis.perez@correo.udistrital.edu.co',    'DEPT_TEATRO'),
    ('20201022', '1001001003', 'C.C', 'Sofia', 'Vargas',   'sofia.vargas@correo.udistrital.edu.co',  'DEPT_TEATRO'),
    ('20201023', '1001001004', 'T.I', 'Juan',  'Torres',   'juan.torres@correo.udistrital.edu.co',   'DEPT_TEATRO')
ON CONFLICT DO NOTHING;

INSERT INTO character_student (character_id, student_code, play_id) VALUES
    ((SELECT character_id FROM character_role WHERE character_name = 'Juliet'   AND play_id = 'RADJ'), '20201020', 'RADJ'),
    ((SELECT character_id FROM character_role WHERE character_name = 'Romeo'    AND play_id = 'RADJ'), '20201021', 'RADJ'),
    ((SELECT character_id FROM character_role WHERE character_name = 'Mercutio' AND play_id = 'RADJ'), '20201022', 'RADJ'),
    ((SELECT character_id FROM character_role WHERE character_name = 'Tybalt'   AND play_id = 'RADJ'), '20201023', 'RADJ')
ON CONFLICT DO NOTHING;
