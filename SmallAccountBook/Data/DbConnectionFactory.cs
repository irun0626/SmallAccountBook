using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace SmallAccountBook.Data
{
    //负责创建 SQLite 数据库连接
    public static class DbConnectionFactory
    {
        private static readonly string DbPath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "SmallAccountBook.db"
            );

        

        public static SQLiteConnection CreateConnection()
        {
            
            if (!File.Exists(DbPath))
            {
                throw new FileNotFoundException(
                    "数据库文件不存在！",
                    DbPath
                );
            }

            string connectionString = $"Data Source={DbPath}";
            return new SQLiteConnection(connectionString);
        }
    }
}
