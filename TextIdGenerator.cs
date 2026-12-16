using Microsoft.Data.SqlClient;

namespace practica
{
    // Следующий номер вида R001, R002... Старые номера другого формата пропускаются.
    internal static class TextIdGenerator
    {
        public static string Next(SqlConnection connection, SqlTransaction? transaction,
            string table, string column, string prefix)
        {
            using var cmd = new SqlCommand($@"
                SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(RTRIM([{column}]), {prefix.Length + 1}, 9) AS int)), 0) + 1
                FROM [{table}] WITH (UPDLOCK, HOLDLOCK)
                WHERE [{column}] LIKE '{prefix}%'
                  AND SUBSTRING(RTRIM([{column}]), {prefix.Length + 1}, 9) NOT LIKE '%[^0-9]%'
                  AND LEN(RTRIM([{column}])) BETWEEN {prefix.Length + 1} AND 7",
                connection, transaction);

            int next = (int)cmd.ExecuteScalar();
            return $"{prefix}{next:D3}";
        }
    }
}
