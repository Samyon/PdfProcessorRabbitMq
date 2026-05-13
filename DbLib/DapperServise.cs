using Dapper;
using Npgsql;




namespace DbLib
{
    public class DapperServise : IDapperServise
    {
        private readonly string _connectionString;

        public DapperServise(string connectionString)
        {
            _connectionString = connectionString;
            DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(
        string sql,
        object? parameters = null)
        {
            await using var connection =
                new NpgsqlConnection(_connectionString);

            return await connection.QueryFirstOrDefaultAsync<T>(
                sql,
                parameters);
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? parameters = null)
        {
            await using var connection =
                new NpgsqlConnection(_connectionString);
            //await connection.OpenAsync();
            return await connection.QueryAsync<T>(
                sql,
                parameters);
        }

        public async Task ExecuteAsync(
            string sql,
            object? parameters = null)
        {
            await using var connection =
                new NpgsqlConnection(_connectionString);

            await connection.ExecuteAsync(
                sql,
                parameters);
        }




    }


}
