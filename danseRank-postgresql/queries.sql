-- 1. Basic SELECT and ORDER BY.
SELECT *
FROM students
ORDER BY student_id;

-- 2. Calculate each student's average score.
WITH student_averages AS (
    SELECT st.student_id, st.student_name, st.class_name,
           ROUND(AVG(es.score), 2) AS average_score
    FROM students st
    JOIN exam_scores es ON es.student_id = st.student_id
    GROUP BY st.student_id, st.student_name, st.class_name
)
SELECT student_name, class_name, average_score
FROM student_averages
ORDER BY average_score DESC;

-- 3. danseRank: overall ranking with RANK().
WITH student_averages AS (
    SELECT st.student_id, st.student_name, st.class_name,
           ROUND(AVG(es.score), 2) AS average_score
    FROM students st
    JOIN exam_scores es ON es.student_id = st.student_id
    GROUP BY st.student_id, st.student_name, st.class_name
)
SELECT RANK() OVER (ORDER BY average_score DESC) AS rank_number,
       student_name, class_name, average_score
FROM student_averages
ORDER BY rank_number, student_name;

-- 4. Ranking within each subject using PARTITION BY.
SELECT subject,
       RANK() OVER (PARTITION BY subject ORDER BY score DESC) AS subject_rank,
       st.student_name,
       score
FROM exam_scores es
JOIN students st ON st.student_id = es.student_id
ORDER BY subject, subject_rank;

-- 5. Compare RANK(), DENSE_RANK(), and ROW_NUMBER().
WITH student_averages AS (
    SELECT st.student_name, ROUND(AVG(es.score), 2) AS average_score
    FROM students st
    JOIN exam_scores es ON es.student_id = st.student_id
    GROUP BY st.student_id, st.student_name
)
SELECT student_name, average_score,
       RANK() OVER (ORDER BY average_score DESC) AS rank_number,
       DENSE_RANK() OVER (ORDER BY average_score DESC) AS dense_rank_number,
       ROW_NUMBER() OVER (ORDER BY average_score DESC) AS row_number
FROM student_averages
ORDER BY average_score DESC;
