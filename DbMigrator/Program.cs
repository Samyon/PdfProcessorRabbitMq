using DbUp;
using DbUp.Engine;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;





namespace DBMigrator
{
    public static class Program
    {
        private static string connectionStr { get; set; } = "Host=localhost;Port=5432;Database=pdfdb;Username=postgres;Password=postgres;";
        static void Main()
        {
            Migrate migrate = new Migrate(connectionStr);
        }

      
    }
}
