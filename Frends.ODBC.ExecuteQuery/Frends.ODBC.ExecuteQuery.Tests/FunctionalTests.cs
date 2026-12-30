using System.Data.Odbc;
using System.Diagnostics;
using Frends.ODBC.ExecuteQuery.Definitions;
using NUnit.Framework;

namespace Frends.ODBC.ExecuteQuery.Tests;

[TestFixture]
public class FunctionalTests
{
    private const string TableName = "AnimalTypes";
    private const string LargeResultQuery = "SELECT TOP 3000000 a.object_id FROM sys.all_objects a CROSS JOIN sys.all_objects b";

    private static string ConnString => SetupContainer.ConnectionString;

    [TearDown]
    public void CleanUp()
    {
        using var connection = new OdbcConnection(ConnString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM {TableName} WHERE ID > 2";
        command.ExecuteNonQuery();
    }

    [Test]
    public async Task ShouldReadFromMsSQLViaOdbc_ExecuteTypes_Auto()
    {
        var input = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.Auto,
            ParametersInOrder = new[] { new QueryParameter { Value = "Mammal" }, new QueryParameter { Value = "Bird" } },
            Query = "SELECT Animal FROM AnimalTypes WHERE Animal = ? OR Animal = ?",
        };

        var options = new Options
        {
            CommandTimeoutSeconds = 30,
            ThrowErrorOnFailure = true,
        };

        var result = await ODBC.ExecuteQuery(input, options, default);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Success, Is.True);
        Assert.That(result.RecordsAffected, Is.EqualTo(-1));
        Assert.That(result.Data.First.Animal.ToString(), Is.EqualTo("Mammal"));
        Assert.That(result.Data.Last.Animal.ToString(), Is.EqualTo("Bird"));
    }

    [Test]
    public async Task ShouldReadFromMsSQLViaOdbc_ExecuteTypes_Scalar()
    {
        var input = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.Scalar,
            ParametersInOrder = new[] { new QueryParameter { Value = "Mammal" }, new QueryParameter { Value = "Bird" } },
            Query = "SELECT Animal FROM AnimalTypes WHERE Animal = ? OR Animal = ?",
        };

        var options = new Options
        {
            CommandTimeoutSeconds = 30,
            ThrowErrorOnFailure = true,
        };

        var result = await ODBC.ExecuteQuery(input, options, default);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Success, Is.True);
        Assert.That(result.RecordsAffected, Is.EqualTo(1));
        Assert.That(result.Data.Value.ToString(), Is.EqualTo("Mammal"));
    }

    [Test]
    public async Task ShouldReadFromMsSQLViaOdbc_ExecuteTypes_ExecuteReader()
    {
        var input = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.ExecuteReader,
            ParametersInOrder = new[] { new QueryParameter { Value = "Mammal" }, new QueryParameter { Value = "Bird" } },
            Query = "SELECT Animal FROM AnimalTypes WHERE Animal = ? OR Animal = ?",
        };

        var options = new Options
        {
            CommandTimeoutSeconds = 30,
            ThrowErrorOnFailure = true,
        };

        var result = await ODBC.ExecuteQuery(input, options, default);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Success, Is.True);
        Assert.That(result.RecordsAffected, Is.EqualTo(-1));
        Assert.That(result.Data.First.Animal.ToString(), Is.EqualTo("Mammal"));
        Assert.That(result.Data.Last.Animal.ToString(), Is.EqualTo("Bird"));
    }

    [Test]
    public async Task ShouldReadFromMsSQLViaOdbc_ExecuteTypes_NonQuery()
    {
        var selectInput = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.NonQuery,
            ParametersInOrder = new[] { new QueryParameter { Value = "Mammal" }, new QueryParameter { Value = "Bird" } },
            Query = "SELECT Animal FROM AnimalTypes WHERE Animal = ? OR Animal = ?",
        };

        var insertInput = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.NonQuery,
            ParametersInOrder = new[] { new QueryParameter { Value = "Fish" } },
            Query = $@"INSERT INTO AnimalTypes VALUES (3, ?)",
        };

        var updateInput = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.NonQuery,
            ParametersInOrder = new[] { new QueryParameter { Value = "Reptile" }, new QueryParameter { Value = "Fish" } },
            Query = "UPDATE AnimalTypes SET Animal = ? WHERE Animal = ?",
        };

        var deleteInput = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.NonQuery,
            ParametersInOrder = new[] { new QueryParameter { Value = "Reptile" } },
            Query = "DELETE FROM AnimalTypes WHERE Animal = ?",
        };

        var options = new Options
        {
            CommandTimeoutSeconds = 30,
            ThrowErrorOnFailure = true,
        };

        var queryResult = await ODBC.ExecuteQuery(selectInput, options, default);
        Assert.That(queryResult, Is.Not.Null);
        Assert.That(queryResult.Success, Is.True);
        Assert.That(queryResult.RecordsAffected, Is.EqualTo(-1));
        Assert.That(int.Parse(queryResult.Data.AffectedRows.ToString()), Is.EqualTo(-1));

        var insertResult = await ODBC.ExecuteQuery(insertInput, options, default);
        Assert.That(insertResult, Is.Not.Null);
        Assert.That(insertResult.Success, Is.True);
        Assert.That(insertResult.RecordsAffected, Is.EqualTo(1));
        Assert.That(int.Parse(insertResult.Data.AffectedRows.ToString()), Is.EqualTo(1));

        Assert.That(GetCount(), Is.EqualTo(3));

        var updateResult = await ODBC.ExecuteQuery(updateInput, options, default);
        Assert.That(updateResult, Is.Not.Null);
        Assert.That(updateResult.Success, Is.True);
        Assert.That(updateResult.RecordsAffected, Is.EqualTo(1));
        Assert.That(int.Parse(updateResult.Data.AffectedRows.ToString()), Is.EqualTo(1));

        var deleteResult = await ODBC.ExecuteQuery(deleteInput, options, default);
        Assert.That(deleteResult, Is.Not.Null);
        Assert.That(deleteResult.Success, Is.True);
        Assert.That(deleteResult.RecordsAffected, Is.EqualTo(1));
        Assert.That(int.Parse(deleteResult.Data.AffectedRows.ToString()), Is.EqualTo(1));

        Assert.That(GetCount(), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldReadFromMsSQLViaOdbc_ExecuteTypes_ExecuteReader_DataReader()
    {
        var input = new Input
        {
            ConnectionString = ConnString,
            ExecuteType = ExecuteTypes.ExecuteReader,
            ParametersInOrder = new[] { new QueryParameter { Value = "Mammal" }, new QueryParameter { Value = "Bird" } },
            Query = "SELECT Animal FROM AnimalTypes WHERE Animal = ? OR Animal = ?",
        };
        var options = new Options
        {
            CommandTimeoutSeconds = 30,
            ThrowErrorOnFailure = true,
            OutputMode = OutputMode.DataReader,
        };

        await using var result = await ODBC.ExecuteQuery(input, options, default);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Success, Is.True);
        Assert.That(result.RecordsAffected, Is.EqualTo(-1));
        Assert.That(result.Data, Is.Null);
        Assert.That(result.DataReader, Is.Not.Null);

        Assert.That(result.DataReader.Read(), Is.True);
        Assert.That(result.DataReader.GetValue(0).ToString(), Is.EqualTo("Mammal"));

        Assert.That(result.DataReader.Read(), Is.True);
        Assert.That(result.DataReader.GetValue(0).ToString(), Is.EqualTo("Bird"));

        Assert.That(result.DataReader.Read(), Is.False);
    }

    [TestCase(ExecuteTypes.Auto, "WAITFOR DELAY '00:00:10'")]
    [TestCase(ExecuteTypes.NonQuery, "WAITFOR DELAY '00:00:10'")]
    [TestCase(ExecuteTypes.Scalar, "WAITFOR DELAY '00:00:10'; SELECT 1")]
    [TestCase(ExecuteTypes.ExecuteReader, "WAITFOR DELAY '00:00:10'; SELECT 1 AS Value")]
    public async Task ShouldTimeout_WhenQueryExecutionExceedsCommandTimeout(ExecuteTypes executeType, string query)
    {
        var input = new Input { ConnectionString = ConnString, ExecuteType = executeType, Query = query };
        var options = new Options { CommandTimeoutSeconds = 2, ThrowErrorOnFailure = false };

        var stopwatch = Stopwatch.StartNew();
        var result = await ODBC.ExecuteQuery(input, options, default);
        stopwatch.Stop();

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.Contain("timeout"));
        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(6)), $"Task ran for {stopwatch.Elapsed}.");
    }

    // The query itself starts returning rows immediately, so the time is spent fetching the result set,
    // which CommandTimeoutSeconds does not cover. CancelAfterSeconds limits the whole Task execution.
    [TestCase(ExecuteTypes.Auto)]
    [TestCase(ExecuteTypes.ExecuteReader)]
    public async Task ShouldTimeout_WhenReadingResultExceedsCancelAfter(ExecuteTypes executeType)
    {
        var input = new Input { ConnectionString = ConnString, ExecuteType = executeType, Query = LargeResultQuery };
        var options = new Options { CommandTimeoutSeconds = 60, CancelAfterSeconds = 1, ThrowErrorOnFailure = false };

        var stopwatch = Stopwatch.StartNew();
        var result = await ODBC.ExecuteQuery(input, options, default);
        stopwatch.Stop();

        Assert.That(result.Success, Is.False, $"Task did not time out and succeeded after {stopwatch.Elapsed}.");
        Assert.That(result.Error.Message, Does.Contain("timeout"));
        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(5)), $"Task ran for {stopwatch.Elapsed}.");
    }

    [Test]
    public async Task ShouldReturnFailure_WhenCancelAfterExceedsSupportedTimeout()
    {
        var input = new Input();
        var options = new Options
        {
            CancelAfterSeconds = 4294968,
            ThrowErrorOnFailure = false,
            ErrorMessageOnFailure = "Configured failure",
        };

        var result = await ODBC.ExecuteQuery(input, options, default);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Does.Contain("Configured failure"));
    }

    [Test]
    public async Task ShouldTimeout_WhenQueryExecutionExceedsCancelAfterBeforeCommandTimeout()
    {
        var input = new Input { ConnectionString = ConnString, ExecuteType = ExecuteTypes.NonQuery, Query = "WAITFOR DELAY '00:00:10'" };
        var options = new Options { CommandTimeoutSeconds = 30, CancelAfterSeconds = 2, ThrowErrorOnFailure = true };

        var stopwatch = Stopwatch.StartNew();
        var ex = await Assert.CatchAsync<TimeoutException>(() => ODBC.ExecuteQuery(input, options, default));
        stopwatch.Stop();

        Assert.That(ex, Is.Not.Null);
        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(6)), $"Task ran for {stopwatch.Elapsed}.");
    }

    [Test]
    public async Task ShouldSucceed_WhenTaskFinishesWithinCancelAfter()
    {
        var input = new Input { ConnectionString = ConnString, ExecuteType = ExecuteTypes.Auto, Query = "SELECT Animal FROM AnimalTypes ORDER BY Id" };
        var options = new Options { CommandTimeoutSeconds = 30, CancelAfterSeconds = 30, ThrowErrorOnFailure = true };

        var result = await ODBC.ExecuteQuery(input, options, default);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Data.First.Animal.ToString(), Is.EqualTo("Mammal"));
    }

    [Test]
    public async Task ShouldStop_WhenCancelledWhileReadingResult()
    {
        var input = new Input { ConnectionString = ConnString, ExecuteType = ExecuteTypes.Auto, Query = LargeResultQuery };
        var options = new Options { CommandTimeoutSeconds = 0, ThrowErrorOnFailure = true };
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));

        var stopwatch = Stopwatch.StartNew();
        var ex = await Assert.CatchAsync<Exception>(() => ODBC.ExecuteQuery(input, options, cts.Token));
        Assert.That(ex, Is.Not.Null);

        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(5)), $"Task ran for {stopwatch.Elapsed}.");
    }

    private static int GetCount()
    {
        using var connection = new OdbcConnection(ConnString);
        connection.Open();
        var getRows = connection.CreateCommand();
        getRows.CommandText = $"SELECT COUNT(*) FROM {TableName}";
        var count = getRows.ExecuteScalar();
        connection.Close();
        connection.Dispose();
        return count != null ? (int)count : -1;
    }
}
