# danseRank Video Teaching Script

## Title

**danseRank: Understand SQL Ranking Functions in PostgreSQL**

## Opening

Welcome to this PostgreSQL lesson. The project is called `danseRank`, and the focus is the SQL ranking concept—not a particular business domain.

We will use a tiny students-and-scores example so we can concentrate on how ranking works.

## Step 1: Understand the data

The `students` table contains a student and class. The `exam_scores` table contains one score for a student and subject.

## Step 2: Learn the prerequisites

Before ranking, we need `SELECT` to read data, `ORDER BY` to sort data, `AVG()` to calculate an average, and `GROUP BY` to produce one average per student.

## Step 3: Use RANK

The key expression is `RANK() OVER (ORDER BY average_score DESC)`. The `OVER` clause tells PostgreSQL that this is a window calculation. Because we sort descending, the highest average receives rank one.

## Step 4: Use PARTITION BY

`PARTITION BY subject` creates a separate ranking for Math and Science. The rank starts at one inside each subject.

## Step 5: Compare the ranking functions

`RANK()` gives tied rows the same rank and leaves a gap after the tie. `DENSE_RANK()` gives tied rows the same rank without a gap. `ROW_NUMBER()` always gives every row a unique number.

For example, scores of 95, 95, and 90 receive `RANK()` values 1, 1, and 3; `DENSE_RANK()` values 1, 1, and 2; and `ROW_NUMBER()` values 1, 2, and 3.

## Closing

That is the `danseRank` SQL concept. The essential pattern is: first aggregate the data, then apply a window ranking function to the result.
