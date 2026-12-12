# Dance Rank PostgreSQL Teaching Project

This project demonstrates how to build a dance competition ranking system with PostgreSQL.

## What it covers

- Relational tables for dancers, styles, competitions, judges, and scores
- Sample competition data
- Average-score calculations
- Overall rankings
- Rankings by dance style and competition
- `RANK()`, `DENSE_RANK()`, and `ROW_NUMBER()` window functions

## Run it

Open PostgreSQL, pgAdmin, or DBeaver and run the files in this order:

1. `schema.sql`
2. `seed.sql`
3. `queries.sql`

Example command-line usage:

```bash
psql -U postgres -d dance_rank -f schema.sql
psql -U postgres -d dance_rank -f seed.sql
psql -U postgres -d dance_rank -f queries.sql
```

If the database does not exist yet, create it first:

```sql
CREATE DATABASE dance_rank;
```
