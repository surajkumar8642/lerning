# Video Script: Dance Ranking with PostgreSQL

## Opening

Today we are building a Dance Ranking System with PostgreSQL. We will store dancers, dance styles, competitions, judges, and scores. Then we will calculate rankings with SQL.

## Database design

We have five tables. The `scores` table connects a dancer, competition, and judge. A score is restricted to a value between 0 and 10.

## Average scores

First, we use `AVG()` to calculate the average score for every dancer. `GROUP BY` makes sure each dancer gets one result.

## Overall ranking

Next, we use `RANK() OVER (ORDER BY average_score DESC)`. Sorting in descending order means the highest average receives rank one.

## Ranking by style

`PARTITION BY style_name` creates a separate leaderboard for Hip-Hop, Ballet, Salsa, and Contemporary. The ranking restarts inside each style.

## Ranking by competition

We can use the same technique to rank dancers separately in every competition.

## Window functions

`RANK()` allows ties and skips a number after a tie. `DENSE_RANK()` allows ties without skipping numbers. `ROW_NUMBER()` always assigns a unique sequence.

## Closing

We have now created a complete dance ranking database using PostgreSQL. The key ideas are table relationships, aggregation with `AVG()`, grouping with `GROUP BY`, and ranking with window functions.
