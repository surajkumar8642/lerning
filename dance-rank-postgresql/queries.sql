-- 1. Show all recorded scores
SELECT d.dancer_name, ds.style_name, c.competition_name, j.judge_name, s.score
FROM scores s
JOIN dancers d ON s.dancer_id = d.dancer_id
JOIN dance_styles ds ON d.style_id = ds.style_id
JOIN competitions c ON s.competition_id = c.competition_id
JOIN judges j ON s.judge_id = j.judge_id
ORDER BY d.dancer_name, c.competition_date, j.judge_name;

-- 2. Average score for every dancer
SELECT d.dancer_name, ds.style_name,
       ROUND(AVG(s.score), 2) AS average_score,
       COUNT(s.score) AS number_of_scores
FROM dancers d
JOIN dance_styles ds ON d.style_id = ds.style_id
JOIN scores s ON d.dancer_id = s.dancer_id
GROUP BY d.dancer_id, d.dancer_name, ds.style_name
ORDER BY average_score DESC;

-- 3. Overall ranking
WITH dancer_averages AS (
    SELECT d.dancer_id, d.dancer_name, ds.style_name,
           ROUND(AVG(s.score), 2) AS average_score
    FROM dancers d
    JOIN dance_styles ds ON d.style_id = ds.style_id
    JOIN scores s ON d.dancer_id = s.dancer_id
    GROUP BY d.dancer_id, d.dancer_name, ds.style_name
)
SELECT RANK() OVER (ORDER BY average_score DESC) AS overall_rank,
       dancer_name, style_name, average_score
FROM dancer_averages
ORDER BY overall_rank;

-- 4. Ranking within each dance style
WITH dancer_averages AS (
    SELECT d.dancer_id, d.dancer_name, ds.style_name,
           ROUND(AVG(s.score), 2) AS average_score
    FROM dancers d
    JOIN dance_styles ds ON d.style_id = ds.style_id
    JOIN scores s ON d.dancer_id = s.dancer_id
    GROUP BY d.dancer_id, d.dancer_name, ds.style_name
)
SELECT style_name,
       RANK() OVER (PARTITION BY style_name ORDER BY average_score DESC) AS style_rank,
       dancer_name, average_score
FROM dancer_averages
ORDER BY style_name, style_rank;

-- 5. Ranking within every competition
WITH competition_averages AS (
    SELECT c.competition_name, d.dancer_name,
           ROUND(AVG(s.score), 2) AS average_score
    FROM scores s
    JOIN dancers d ON s.dancer_id = d.dancer_id
    JOIN competitions c ON s.competition_id = c.competition_id
    GROUP BY c.competition_id, c.competition_name, d.dancer_id, d.dancer_name
)
SELECT competition_name,
       RANK() OVER (PARTITION BY competition_name ORDER BY average_score DESC) AS competition_rank,
       dancer_name, average_score
FROM competition_averages
ORDER BY competition_name, competition_rank;

-- 6. Top dancer overall
WITH dancer_averages AS (
    SELECT d.dancer_name, ROUND(AVG(s.score), 2) AS average_score
    FROM dancers d
    JOIN scores s ON d.dancer_id = s.dancer_id
    GROUP BY d.dancer_id, d.dancer_name
)
SELECT dancer_name, average_score
FROM dancer_averages
ORDER BY average_score DESC
LIMIT 1;

-- 7. Compare ranking window functions
WITH dancer_averages AS (
    SELECT d.dancer_name, ROUND(AVG(s.score), 2) AS average_score
    FROM dancers d
    JOIN scores s ON d.dancer_id = s.dancer_id
    GROUP BY d.dancer_id, d.dancer_name
)
SELECT dancer_name, average_score,
       RANK() OVER (ORDER BY average_score DESC) AS rank_number,
       DENSE_RANK() OVER (ORDER BY average_score DESC) AS dense_rank_number,
       ROW_NUMBER() OVER (ORDER BY average_score DESC) AS row_number
FROM dancer_averages
ORDER BY average_score DESC;
