-- Default password for both employees: password123
-- BCrypt.Net.BCrypt.HashPassword("password123", workFactor: 10)
INSERT INTO employee (employee_code, first_name, last_name, email, identification_number, password_hash, unit_code)
VALUES
    ('EMP001', 'Maria',  'García',    'maria.garcia@udistrital.edu.co',   '12345678',
     '$2a$10$xUJfZyn.dmz2OCDZyXJocOhi8ZiKw0QA5ZSTMb0spEt3SpbKhAaUm', 'DEPT_TEATRO'),
    ('EMP002', 'Carlos', 'Rodríguez', 'carlos.rodriguez@udistrital.edu.co','87654321',
     '$2a$10$xUJfZyn.dmz2OCDZyXJocOhi8ZiKw0QA5ZSTMb0spEt3SpbKhAaUm', 'DEPT_TEATRO')
ON CONFLICT DO NOTHING;

INSERT INTO stage_play_staff (play_id, employee_code, unit_code, role_id, term_id)
VALUES
    ('RADJ',  'EMP001', 'DEPT_TEATRO', 'DRTR1',
        (SELECT term_id FROM academic_term WHERE term_code = '2023-2')),
    ('HAMLT', 'EMP002', 'DEPT_TEATRO', 'DRTR1',
        (SELECT term_id FROM academic_term WHERE term_code = '2022-1'))
ON CONFLICT DO NOTHING;
