using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.DAL.ObjectModel;

namespace ToDoApp.DAL.DAO
{
    public class ToDoActions
    {
        private readonly Database db;
        public ToDoActions()
        {
         
            db = DatabaseFactory.CreateDatabase("ToDoDb");
        }
        public int Create(ToDoItem item)
        {
            const string sql = @"
            INSERT INTO ToDoItems (Title, Description, IsDone, CreatedAt)
            VALUES (@Title, @Description, @IsDone, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() AS INT)";
            var cmd = db.GetSqlStringCommand(sql);
            db.AddInParameter(cmd, "@Title", DbType.String, item.Title);
            db.AddInParameter(cmd, "@Description", DbType.String, item.Description);
            db.AddInParameter(cmd, "@IsDone", DbType.Boolean, item.IsDone);
            var safeDate = (item.CreatedAt < new DateTime(1753, 1, 1))
                    ? DateTime.Now
                    : item.CreatedAt;

            db.AddInParameter(cmd, "@CreatedAt", DbType.DateTime, safeDate);

            var result = db.ExecuteScalar(cmd);
            return Convert.ToInt32(result);
        }

        public ToDoItem Get(int id)
        {
            const string sql = "SELECT Id, Title, Description, IsDone, CreatedAt FROM ToDoItems WHERE Id = @Id";
            var cmd = db.GetSqlStringCommand(sql);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);
            using (var rdr = db.ExecuteReader(cmd))
            {
                if (rdr.Read())
                {
                    return Map(rdr);
                }
                return null;
            }
        }

        public IEnumerable<ToDoItem> GetAll()
        {
            const string sql = "SELECT Id, Title, Description, IsDone, CreatedAt FROM ToDoItems ORDER BY CreatedAt DESC";
            var cmd = db.GetSqlStringCommand(sql);
            using (var rdr = db.ExecuteReader(cmd))
            {
                var list = new List<ToDoItem>();
                while (rdr.Read())
                {
                    list.Add(Map(rdr));
                }
                return list;
            }
        }

        public void Update(ToDoItem item)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("UPDATE ToDoItems ");
            sb.Append("SET ");

            if (!string.IsNullOrEmpty(item.Title))
                sb.Append(" Title=@Title, ");
            if (!string.IsNullOrEmpty(item.Description))
                sb.Append(" Description=@Description, ");
            sb.Append(" IsDone=@IsDone ");
            sb.Append("WHERE Id=@Id");


            var cmd = db.GetSqlStringCommand(sb.ToString());

            db.AddInParameter(cmd, "@Title", DbType.String, item.Title);
            db.AddInParameter(cmd, "@Description", DbType.String, item.Description);
            db.AddInParameter(cmd, "@IsDone", DbType.Boolean, item.IsDone);
            db.AddInParameter(cmd, "@Id", DbType.Int32, item.Id);
            db.ExecuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            const string sql = "DELETE FROM ToDoItems WHERE Id = @Id";
            var cmd = db.GetSqlStringCommand(sql);
            db.AddInParameter(cmd, "@Id", DbType.Int32, id);
            db.ExecuteNonQuery(cmd);
        }
        public void DoneButtonUpdate(ToDoItem item)
        {
            const string sql = "UPDATE ToDoItems SET IsDone = @IsDone WHERE Id = @Id";
            var cmd = db.GetSqlStringCommand(sql);
            db.AddInParameter(cmd, "@Id", DbType.Int32, item.Id);
            db.AddInParameter(cmd, "@IsDone", DbType.Boolean, item.IsDone);
            db.ExecuteNonQuery(cmd);
        }

        private ToDoItem Map(IDataReader rdr)
        {
            return new ToDoItem
            {
                Id = Convert.ToInt32(rdr["Id"]),
                Title = rdr["Title"] as string,
                Description = rdr["Description"] as string,
                IsDone = Convert.ToBoolean(rdr["IsDone"]),
                CreatedAt = Convert.ToDateTime(rdr["CreatedAt"])
            };
        }
    }
}
