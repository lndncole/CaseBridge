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