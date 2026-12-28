using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Frends.ODBC.ExecuteQuery.Definitions;

/// <summary>
/// Optional parameters.
/// </summary>
public class Options
{
    /// <summary>
    /// (true) Throw an exception or (false) stop the Task and return result object containing Result.Success = false and Result.ErrorMessage = 'exception message'.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool ThrowErrorOnFailure { get; set; }

    /// <summary>
    /// Overrides the error message on failure.
    /// </summary>
    /// <example>ODBC query failed: check connection string and query syntax</example>
    [DisplayFormat(DataFormatString = "Text")]
    [DefaultValue("")]
    public string ErrorMessageOnFailure { get; set; } = string.Empty;

    /// <summary>
    /// Number of seconds for the operation to complete before it times out. It counts only for command execution, withuot connection time etc.
    /// </summary>
    /// <example>60</example>
    [DefaultValue(60)]
    public int CommandTimeoutSeconds { get; set; }

    /// <summary>
    /// Maximum number of seconds the whole Task may run (connecting, executing the query, reading the result and converting it to JToken).
    /// When exceeded, the Task is cancelled and fails with a timeout error.
    /// 0 means no limit.
    /// </summary>
    /// <example>300</example>
    [DefaultValue(0)]
    public int CancelAfterSeconds { get; set; }

    /// <summary>
    /// Output mode. Default is JToken.
    /// DataReader is valid only for ExecuteReader queries.
    /// For JToken output, the data is returned in Data property as a dynamic JToken type.
    /// For DataReader output, the data is returned in DataReader property as OdbcDataReader type.
    /// If using DataReader, remember to dispose task result at end of scope.
    /// </summary>
    /// <example>JToken</example>
    public OutputMode OutputMode { get; set; }
}
