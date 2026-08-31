using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MostaqlJobHunter.Models;

namespace MostaqlJobHunter.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task EnsureDatabaseCreatedAsync()
    {
        await using var con = new SqlConnection(_connectionString);
        await con.OpenAsync();

        var sql = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Projects' AND xtype='U')
BEGIN
    CREATE TABLE Projects (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        MostaqlId NVARCHAR(50) NOT NULL,
        Title NVARCHAR(500) NULL,
        Url NVARCHAR(1000) NULL,
        Description NVARCHAR(MAX) NULL,
        Owner NVARCHAR(200) NULL,
        Published DATETIME NULL,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END";
        await using var cmd = new SqlCommand(sql, con);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<long> GetLastProjectIdAsync()
    {
        await using var con = new SqlConnection(_connectionString);
        await con.OpenAsync();

        var cmd = new SqlCommand("SELECT MAX(CAST(MostaqlId as bigint)) FROM Projects", con);
        var result = await cmd.ExecuteScalarAsync();

        if (result == DBNull.Value || result == null)
            return 0;

        return Convert.ToInt64(result);
    }

    public async Task<bool> ExistsAsync(string mostaqlId)
    {
        await using var con = new SqlConnection(_connectionString);

        await con.OpenAsync();

        var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Projects WHERE MostaqlId=@id",
            con);

        cmd.Parameters.AddWithValue("@id", mostaqlId);

        var count = (int)await cmd.ExecuteScalarAsync();

        return count > 0;
    }

    public async Task SaveAsync(ProjectModel project)
    {
        await using var con = new SqlConnection(_connectionString);

        await con.OpenAsync();

        var cmd = new SqlCommand(@"
INSERT INTO Projects
(
    MostaqlId,
    Title,
    Url,
    Description,
    Owner,
    Published
)
VALUES
(
    @id,
    @title,
    @url,
    @desc,
    @owner,
    @published
)", con);

        cmd.Parameters.AddWithValue("@id", project.Id);
        cmd.Parameters.AddWithValue("@title", project.Title);
        cmd.Parameters.AddWithValue("@url", project.Url);
        cmd.Parameters.AddWithValue("@desc", project.Description);
        cmd.Parameters.AddWithValue("@owner", project.Owner);
        cmd.Parameters.AddWithValue("@published", project.Published);

        await cmd.ExecuteNonQueryAsync();
    }
}