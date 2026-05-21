-- ============================================================
-- DermaClinic Information System - Database Setup
-- Activity 6: Primary Transactions
-- ============================================================

USE dermatology_clinic;

-- Drop old legacy tables/views if they exist
DROP TABLE IF EXISTS appointment_logs;
DROP TABLE IF EXISTS appointment_revenue;
DROP TABLE IF EXISTS completed_appointments;
DROP TABLE IF EXISTS doctor_appointment_count;

-- Drop transaction tables if they exist to ensure clean schema updates
DROP TABLE IF EXISTS procedures;
DROP TABLE IF EXISTS prescriptions;
DROP TABLE IF EXISTS consultations;
DROP TABLE IF EXISTS appointments;
DROP TABLE IF EXISTS doctors;
DROP TABLE IF EXISTS patients;

-- ============================================================
-- TABLE: patients
-- ============================================================
CREATE TABLE IF NOT EXISTS patients (
    patient_id     INT AUTO_INCREMENT PRIMARY KEY,
    first_name     VARCHAR(80)  NOT NULL,
    last_name      VARCHAR(80)  NOT NULL,
    date_of_birth  DATE         NOT NULL,
    gender         ENUM('Male','Female','Other') NOT NULL DEFAULT 'Other',
    contact_number VARCHAR(20),
    email          VARCHAR(120),
    address        TEXT,
    skin_type      VARCHAR(50),
    allergies      TEXT,
    is_active      TINYINT(1)   NOT NULL DEFAULT 1,
    registered_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    registered_by  VARCHAR(80)
);

-- ============================================================
-- TABLE: doctors
-- ============================================================
CREATE TABLE IF NOT EXISTS doctors (
    doctor_id    INT AUTO_INCREMENT PRIMARY KEY,
    full_name    VARCHAR(160) NOT NULL,
    specialization VARCHAR(120),
    contact      VARCHAR(20),
    is_active    TINYINT(1)   NOT NULL DEFAULT 1
);

-- Seed some doctors (only if table is empty)
INSERT IGNORE INTO doctors (doctor_id, full_name, specialization, contact) VALUES
  (1, 'Dr. Maria Santos',    'Dermatology',          '0917-111-0001'),
  (2, 'Dr. Jose Reyes',      'Cosmetology',          '0917-111-0002'),
  (3, 'Dr. Ana Cruz',        'Pediatric Dermatology','0917-111-0003');

-- ============================================================
-- TABLE: appointments
-- ============================================================
CREATE TABLE IF NOT EXISTS appointments (
    appointment_id   INT AUTO_INCREMENT PRIMARY KEY,
    patient_id       INT          NOT NULL,
    doctor_id        INT          NOT NULL,
    appointment_date DATE         NOT NULL,
    appointment_time TIME         NOT NULL,
    reason           VARCHAR(255),
    status           ENUM('Scheduled','Completed','Cancelled','No Show') NOT NULL DEFAULT 'Scheduled',
    notes            TEXT,
    created_at       DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by       VARCHAR(80),
    FOREIGN KEY (patient_id) REFERENCES patients(patient_id),
    FOREIGN KEY (doctor_id)  REFERENCES doctors(doctor_id)
);

-- ============================================================
-- TABLE: consultations
-- ============================================================
CREATE TABLE IF NOT EXISTS consultations (
    consultation_id  INT AUTO_INCREMENT PRIMARY KEY,
    appointment_id   INT          NOT NULL,
    patient_id       INT          NOT NULL,
    doctor_id        INT          NOT NULL,
    consultation_date DATE        NOT NULL,
    diagnosis        TEXT,
    treatment        TEXT,
    prescription     TEXT,
    follow_up_date   DATE,
    fee              DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    recorded_by      VARCHAR(80),
    recorded_at      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (appointment_id) REFERENCES appointments(appointment_id),
    FOREIGN KEY (patient_id)     REFERENCES patients(patient_id),
    FOREIGN KEY (doctor_id)      REFERENCES doctors(doctor_id)
);
