using DbUp;
using DbUp.Engine;
using Microsoft.Data.Sqlite;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DBMigrator
{
    public class Migrate
    {
        public Migrate(string connectionStr)
        {

            var connection = new NpgsqlConnection(connectionStr);

            var upgrader =
                DeployChanges.To
                .PostgresqlDatabase(connection.ConnectionString)
                //.WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
                .WithScriptsFromFileSystem("Migrations")
                //.WithScriptsFromFileSystem("Functions")
                .LogToConsole()
                .Build();

            var watch = new Stopwatch();
            watch.Start();

            var result = upgrader.PerformUpgrade();

            watch.Stop();
            Display("File", result, watch.Elapsed);


        }

        private void Display(string dbType, DatabaseUpgradeResult result, TimeSpan ts)
        {
            // Display the result
            if (result.Successful)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Success!");
                Console.WriteLine("{0} Database Upgrade Runtime: {1}", dbType,
                    String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10));

#if DEBUG
                Console.ReadLine();
#endif   

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(result.Error);
                Console.WriteLine("Failed!");

#if DEBUG
                Console.ReadLine();
#endif     
            }
        }
    }
}
