using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp.DAL.Repository
{
    public static class EnvironmentAwareSettings
    {
        private static readonly string ConnectionStringKey = ConfigurationManager.ConnectionStrings["ToDoDb"].ConnectionString;
        public static string GetConnectionString()
        {
            string DatabbaseConectionString = string.Empty;
            DatabbaseConectionString = ConnectionStringKey;
            return DatabbaseConectionString;
        }
    }
}
