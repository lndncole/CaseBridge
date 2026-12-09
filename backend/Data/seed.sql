INSERT INTO Cases (
    Id,
    DebtorName,
    OriginalBalanceCents,
    AmountPaidCents,
    Status
)
VALUES
    (1001, 'James Wilson', 500000, 75000, 'Open'),
    (1002, 'Sarah Davis', 1000000, 150000, 'Open'),
    (1003, 'Michael Brown', 250000, 250000, 'Closed'),
    (1004, 'Emily Smith', 600000, 30000, 'Open'),
    (1005, 'Robert Jones', 350000, 0, 'Pending')
ON CONFLICT(Id) DO NOTHING;


WITH RECURSIVE numbers(n) AS (
    SELECT 0

    UNION ALL

    SELECT n + 1
    FROM numbers
    WHERE n < 999
),

first_names(id, name) AS (
    VALUES
        (0, 'James'),     (1, 'Mary'),
        (2, 'Robert'),    (3, 'Patricia'),
        (4, 'John'),      (5, 'Jennifer'),
        (6, 'Michael'),   (7, 'Linda'),
        (8, 'David'),     (9, 'Elizabeth'),
        (10, 'William'),  (11, 'Barbara'),
        (12, 'Richard'),  (13, 'Susan'),
        (14, 'Joseph'),   (15, 'Jessica'),
        (16, 'Thomas'),   (17, 'Sarah'),
        (18, 'Daniel'),   (19, 'Karen'),
        (20, 'Matthew'),  (21, 'Emily'),
        (22, 'Anthony'),  (23, 'Maria'),
        (24, 'Joshua'),   (25, 'Ashley'),
        (26, 'Andrew'),   (27, 'Amanda'),
        (28, 'Christopher'), (29, 'Samantha'),
        (30, 'Benjamin'), (31, 'Olivia')
),

last_names(id, name) AS (
    VALUES
        (0, 'Smith'),     (1, 'Johnson'),
        (2, 'Williams'),  (3, 'Brown'),
        (4, 'Jones'),     (5, 'Garcia'),
        (6, 'Miller'),    (7, 'Davis'),
        (8, 'Rodriguez'), (9, 'Martinez'),
        (10, 'Hernandez'), (11, 'Lopez'),
        (12, 'Gonzalez'), (13, 'Wilson'),
        (14, 'Anderson'), (15, 'Thomas'),
        (16, 'Taylor'),   (17, 'Moore'),
        (18, 'Jackson'),  (19, 'Martin'),
        (20, 'Lee'),      (21, 'Perez'),
        (22, 'Thompson'), (23, 'White'),
        (24, 'Harris'),   (25, 'Clark'),
        (26, 'Lewis'),    (27, 'Robinson'),
        (28, 'Walker'),   (29, 'Hall'),
        (30, 'Allen'),    (31, 'Young')
),

generated_cases AS (
    SELECT
        n,
        1006 + n AS Id,

        first_names.name || ' ' ||
        last_names.name AS DebtorName,

        50000 + ((n * 7919) % 950001)
            AS OriginalBalanceCents,

        CASE
            WHEN n % 20 < 5 THEN 'Closed'
            WHEN n % 20 < 8 THEN 'Pending'
            ELSE 'Open'
        END AS Status,

        datetime(
            'now',
            printf('-%d days', (n * 37) % 730),
            printf('-%d minutes', (n * 53) % 1440)
        ) AS CreatedAt

    FROM numbers

    JOIN first_names
        ON first_names.id = (n * 137 % 1024) % 32

    JOIN last_names
        ON last_names.id = (n * 137 % 1024) / 32
)

INSERT INTO Cases (
    Id,
    DebtorName,
    OriginalBalanceCents,
    AmountPaidCents,
    Status,
    CreatedAt
)

SELECT
    Id,
    DebtorName,
    OriginalBalanceCents,

    CASE
        WHEN Status = 'Closed'
            THEN OriginalBalanceCents

        WHEN Status = 'Pending'
            THEN 0

        ELSE
            OriginalBalanceCents * ((n * 13) % 96) / 100
    END AS AmountPaidCents,

    Status,
    CreatedAt

FROM generated_cases
WHERE 1 = 1

ON CONFLICT(Id) DO NOTHING;