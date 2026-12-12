DROP TABLE IF EXISTS scores;
DROP TABLE IF EXISTS judges;
DROP TABLE IF EXISTS competitions;
DROP TABLE IF EXISTS dancers;
DROP TABLE IF EXISTS dance_styles;

CREATE TABLE dance_styles (
    style_id SERIAL PRIMARY KEY,
    style_name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE dancers (
    dancer_id SERIAL PRIMARY KEY,
    dancer_name VARCHAR(100) NOT NULL,
    age INT CHECK (age >= 5),
    country VARCHAR(50) NOT NULL,
    style_id INT NOT NULL REFERENCES dance_styles(style_id)
);

CREATE TABLE competitions (
    competition_id SERIAL PRIMARY KEY,
    competition_name VARCHAR(100) NOT NULL,
    competition_date DATE NOT NULL,
    location VARCHAR(100) NOT NULL
);

CREATE TABLE judges (
    judge_id SERIAL PRIMARY KEY,
    judge_name VARCHAR(100) NOT NULL
);

CREATE TABLE scores (
    score_id SERIAL PRIMARY KEY,
    dancer_id INT NOT NULL REFERENCES dancers(dancer_id),
    competition_id INT NOT NULL REFERENCES competitions(competition_id),
    judge_id INT NOT NULL REFERENCES judges(judge_id),
    score NUMERIC(4,2) NOT NULL CHECK (score >= 0 AND score <= 10),
    UNIQUE (dancer_id, competition_id, judge_id)
);
