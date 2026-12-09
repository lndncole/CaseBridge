using Dapper;
using Microsoft.Data.Sqlite;
using backend.Models;

namespace backend.Repositories;

public class CaseRepository
{
    private readonly string _connectionString;

    public CaseRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Case> GetAllCases()
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        string sql = @"
            SELECT
                Id,
                DebtorName,
                OriginalBalanceCents,
                AmountPaidCents,
                Status,
                CreatedAt
            FROM Cases
            ORDER BY Id;
        ";

        return connection.Query<Case>(sql).ToList();
    }

    public List<Case> GetCasesByBalance(
        decimal minBalance,
        decimal maxBalance
    )
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        string sql = @"
            SELECT *
            FROM Cases
            WHERE (OriginalBalanceCents - AmountPaidCents)
                BETWEEN @MinBalanceCents AND @MaxBalanceCents
            ORDER BY Id;
        ";

        var parameters = new {
            MinBalanceCents = (long)(minBalance * 100),
            MaxBalanceCents = (long)(maxBalance * 100)
        };

        return connection.Query<Case>(sql, parameters).ToList();
    }
}