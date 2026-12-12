INSERT INTO dance_styles (style_name)
VALUES ('Hip-Hop'), ('Ballet'), ('Salsa'), ('Contemporary');

INSERT INTO dancers (dancer_name, age, country, style_id)
VALUES
    ('Aarav Sharma', 21, 'India', 1),
    ('Maya Johnson', 22, 'USA', 2),
    ('Liam Garcia', 20, 'Spain', 3),
    ('Sofia Rossi', 23, 'Italy', 4),
    ('Noah Williams', 19, 'UK', 1),
    ('Ananya Patel', 21, 'India', 2);

INSERT INTO competitions (competition_name, competition_date, location)
VALUES
    ('Global Dance Championship', '2026-01-15', 'Mumbai'),
    ('International Dance Cup', '2026-02-20', 'London'),
    ('World Dance Finals', '2026-03-10', 'New York');

INSERT INTO judges (judge_name)
VALUES ('Judge Anderson'), ('Judge Brown'), ('Judge Chen'), ('Judge Davis');

INSERT INTO scores (dancer_id, competition_id, judge_id, score)
VALUES
    (1,1,1,9.20),(1,1,2,9.00),(1,1,3,9.40),(1,1,4,9.10),
    (1,2,1,9.50),(1,2,2,9.30),(1,2,3,9.60),(1,2,4,9.40),
    (2,1,1,9.70),(2,1,2,9.80),(2,1,3,9.60),(2,1,4,9.90),
    (2,3,1,9.50),(2,3,2,9.70),(2,3,3,9.80),(2,3,4,9.60),
    (3,1,1,8.80),(3,1,2,9.00),(3,1,3,8.90),(3,1,4,9.10),
    (3,2,1,9.10),(3,2,2,9.00),(3,2,3,9.20),(3,2,4,9.30),
    (4,2,1,9.80),(4,2,2,9.70),(4,2,3,9.90),(4,2,4,9.80),
    (4,3,1,9.90),(4,3,2,9.80),(4,3,3,9.70),(4,3,4,9.90),
    (5,1,1,8.50),(5,1,2,8.70),(5,1,3,8.60),(5,1,4,8.80),
    (5,3,1,8.90),(5,3,2,9.00),(5,3,3,8.80),(5,3,4,9.10),
    (6,2,1,9.20),(6,2,2,9.30),(6,2,3,9.10),(6,2,4,9.40),
    (6,3,1,9.30),(6,3,2,9.50),(6,3,3,9.40),(6,3,4,9.20);
