using System.Data.Odbc;
using NUnit.Framework;
using Testcontainers.MsSql;

namespace Frends.ODBC.ExecuteQuery.Tests;

// Starts SQL Server in Docker for the whole test run, so Docker must be running on the machine that executes the tests.
// The tests connect to it through ODBC, so a SQL Server ODBC driver must be installed on that machine as well.
[SetUpFixture]
public sealed class SetupContainer
{
    private const string Image = "mcr.microsoft.com/mssql/server:2022-latest";
    private const string Password = "yourStrong!Password";

    private const string InitScript = """
        CREATE DATABASE UnitTests;
        GO
        USE UnitTests;
        GO
        CREATE TABLE AnimalTypes (Id INT, Animal nvarchar(255), PRIMARY KEY(Id));
        GO
        INSERT INTO AnimalTypes (Id, Animal) VALUES (1, 'Mammal'), (2, 'Bird');
        GO
        """;

    // Newest first; "SQL Server" is the legacy driver shipped with Windows.
    private static readonly string[] Drivers =
    [
        "ODBC Driver 18 for SQL Server",
        "ODBC Driver 17 for SQL Server",
        "SQL Server",
    ];

    private MsSqlContainer container;

    internal static string ConnectionString { get; private set; }

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        container = new MsSqlBuilder(Image)
            .WithName($"test-container-{Guid.NewGuid()}")
            .WithPassword(Password)
            .Build();

        await container.StartAsync();

        var initResult = await container.ExecScriptAsync(InitScript);
        if (initResult.ExitCode != 0)
            throw new InvalidOperationException($"Database initialization failed: {initResult.Stderr}");

        var server = $"{container.Hostname},{container.GetMappedPublicPort(MsSqlBuilder.MsSqlPort)}";
        ConnectionString = BuildConnectionString(FindInstalledDriver(server), server);
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        if (container != null)
            await container.DisposeAsync();
    }

    private static string BuildConnectionString(string driver, string server) =>
        $"Driver={{{driver}}};Server={server};Database=UnitTests;Uid=sa;Pwd={Password};TrustServerCertificate=yes;";

    private static string FindInstalledDriver(string server)
    {
        var errors = new List<string>();
        foreach (var driver in Drivers)
        {
            try
            {
                using var connection = new OdbcConnection(BuildConnectionString(driver, server));
                connection.Open();
                return driver;
            }
            catch (OdbcException ex)
            {
                errors.Add($"{driver}: {ex.Message}");
            }
        }

        throw new InvalidOperationException(
            $"Could not connect to the test database with any SQL Server ODBC driver. Install one of: {string.Join(", ", Drivers)}.{Environment.NewLine}{string.Join(Environment.NewLine, errors)}");
    }
}
