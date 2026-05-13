using System;
using System.Collections.Generic;
using System.Text;

namespace DbLib
{
    public interface IDapperServise
    {
        Task<T?> QueryFirstOrDefaultAsync<T>(
    string sql,
    object? parameters = null);

        Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? parameters = null);

        Task ExecuteAsync(
            string sql,
            object? parameters = null);



    }
}
