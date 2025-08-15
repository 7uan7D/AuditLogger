using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AuditLogger
{
    public class SqlAuditLogger : IAuditLogger
    {
        private readonly string _connectionString;

        public SqlAuditLogger(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task LogAsync(AuditLogEntry entry)
        {
            var changesJson = JsonConvert.SerializeObject(entry.Changes);
            var metadataJson = JsonConvert.SerializeObject(entry.Metadata);

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(@"
                INSERT INTO AuditLogs (Id, Timestamp, UserId, Action, TableName, ItemId, Changes, Origin, Metadata)
                VALUES (@Id, SYSDATETIMEOFFSET(), @UserId, @Action, @TableName, @ItemId, @Changes, @Origin, @Metadata)",
                connection))
            {
                command.Parameters.AddWithValue("@Id", Guid.NewGuid());
                command.Parameters.AddWithValue("@UserId", (object)entry.UserId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Action", entry.Action);
                command.Parameters.AddWithValue("@TableName", entry.TableName);
                command.Parameters.AddWithValue("@ItemId", entry.ItemId);
                command.Parameters.AddWithValue("@Changes", changesJson);
                command.Parameters.AddWithValue("@Origin", (object)entry.Origin ?? DBNull.Value);
                command.Parameters.AddWithValue("@Metadata", (object)metadataJson ?? DBNull.Value);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
