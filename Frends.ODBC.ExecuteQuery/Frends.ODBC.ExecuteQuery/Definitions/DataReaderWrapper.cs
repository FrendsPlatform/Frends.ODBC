using System;
using System.Data.Odbc;
using System.Threading.Tasks;

namespace Frends.ODBC.ExecuteQuery.Definitions
{
    /// <summary>
    /// Wrapper for OdbcDataReader to avoid assembly reference issues.
    /// </summary>
    public class DataReaderWrapper : IAsyncDisposable
    {
        private readonly OdbcDataReader reader;

        internal DataReaderWrapper(OdbcDataReader reader)
        {
            this.reader = reader;
        }

        /// <summary>
        /// Gets the number of columns in the current row.
        /// </summary>
        /// <example>5</example>
        public int FieldCount => reader.FieldCount;

        /// <summary>
        /// Gets the value of the specified column by ordinal.
        /// </summary>
        /// <param name="ordinal">Zero-based column ordinal.</param>
        public object this[int ordinal] => reader[ordinal];

        /// <summary>
        /// Gets the value of the specified column by name.
        /// </summary>
        /// <param name="name">Column name.</param>
        public object this[string name] => reader[name];

        /// <summary>
        /// Advances the reader to the next record.
        /// </summary>
        /// <returns>True if there are more rows; otherwise false.</returns>
        public bool Read()
        {
            return reader.Read();
        }

        /// <summary>
        /// Gets the value of the specified column.
        /// </summary>
        /// <param name="ordinal">Zero-based column ordinal.</param>
        /// <returns>The value of the column.</returns>
        public object GetValue(int ordinal)
        {
            return reader.GetValue(ordinal);
        }

        /// <summary>
        /// Populates an array of objects with the column values of the current row.
        /// </summary>
        /// <param name="values">Array to copy the column values into.</param>
        /// <returns>The number of values copied into the array.</returns>
        public int GetValues(object[] values)
        {
            return reader.GetValues(values);
        }

        /// <summary>
        /// Gets the name of the column at the specified ordinal.
        /// </summary>
        /// <param name="ordinal">Zero-based column ordinal.</param>
        /// <returns>The name of the column.</returns>
        public string GetName(int ordinal)
        {
            return reader.GetName(ordinal);
        }

        /// <summary>
        /// Gets a value indicating whether the specified column contains a null value.
        /// </summary>
        /// <param name="ordinal">Zero-based column ordinal.</param>
        /// <returns>True if the column value is null; otherwise false.</returns>
        public bool IsDBNull(int ordinal)
        {
            return reader.IsDBNull(ordinal);
        }

        /// <summary>
        /// Releases all resources used by the DataReader.
        /// </summary>
        /// <example>await result.DisposeAsync()</example>
        /// <returns>A task that represents the asynchronous dispose operation.</returns>
        public async ValueTask DisposeAsync()
        {
            if (reader != null)
            {
                await reader.DisposeAsync();
            }

            GC.SuppressFinalize(this);
        }
    }
}
