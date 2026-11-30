using System;
using System.Data.SQLite;
using SmallAccountBook.Data;

namespace SmallAccountBook.Services
{
    public class SettingsService
    {
        // 保存一项设置
        public void SaveSetting(string key, string value)
        {
            using (SQLiteConnection conn =
                DbConnectionFactory.CreateConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT OR REPLACE INTO Settings
                    ([Key], [Value])
                    VALUES
                    (@Key, @Value);";

                using (SQLiteCommand cmd =
                    new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Key", key);
                    cmd.Parameters.AddWithValue("@Value", value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 读取一项设置
        public string GetSetting(string key)
        {
            using (SQLiteConnection conn =
                DbConnectionFactory.CreateConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT [Value]
                    FROM Settings
                    WHERE [Key] = @Key;";

                using (SQLiteCommand cmd =
                    new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Key", key);

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }

                    return result.ToString();
                }
            }
        }
    }
}