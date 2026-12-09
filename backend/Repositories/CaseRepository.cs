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
                OriginalBalanceCents / 100,
                AmountPaidCents / 100,
                Status,
                CreatedAt
            FROM Cases
            ORDER BY Id;
        ";

        return connection.Query<Case>(sql).ToList();
    }
}