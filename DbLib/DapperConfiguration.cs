using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace DbLib
{
    public static class DapperConfiguration
    {
        public static void Configure()
        {
            DefaultTypeMap.MatchNamesWithUnderscores = true;
        }
    }
}
