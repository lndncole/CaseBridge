CREATE TABLE IF NOT EXISTS Cases (
    Id INTEGER PRIMARY KEY,
    DebtorName TEXT NOT NULL,
    OriginalBalanceCents INTEGER NOT NULL,
    AmountPaidCents INTEGER NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'Open',
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CHECK (OriginalBalanceCents >= 0),
    CHECK (AmountPaidCents >= 0)
);