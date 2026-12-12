# danseRank: PostgreSQL Ranking SQL Concept

This project focuses only on the SQL ranking concept. `danseRank` is the project name; the sample data uses simple students and exam scores.

## Concepts covered

- `SELECT` and `ORDER BY`
- `AVG()` and `GROUP BY`
- Common table expressions with `WITH`
- `RANK()` for ranking rows
- `DENSE_RANK()` and `ROW_NUMBER()` comparison
- `PARTITION BY` for ranking within each subject

## Run the project

Create and connect to a PostgreSQL database:

```sql
CREATE DATABASE danserank;
```

Run these files in order:

1. `schema.sql`
2. `seed.sql`
3. `queries.sql`

Command-line example:

```bash
psql -U postgres -d danserank -f schema.sql
psql -U postgres -d danserank -f seed.sql
psql -U postgres -d danserank -f queries.sql
```
