using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace App.Repositories
{
    public class khaataRepository : IRepository
    {
        public string connectionstring { get; set; }

        public khaataRepository(IConfiguration _config) : base(_config)
        {
            connectionstring = _config.GetConnectionString("khaataDbConnectionString");
        }

        public DataTable fetchKhaata()
        {
            SqlConnection connection = new SqlConnection(connectionstring);
            SqlCommand  cmd = new ("dbo.TotalData" ,connection);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable table = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            
            var rows = adapter.Fill(table);

            return table;
        }
    }
}
