using SmallAccountBook.Data;
using SmallAccountBook.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallAccountBook.Services
{
    //专门负责分类数据的查询和管理
    public class CategoryService
    {

        

        //实现停用分类的数据操作方法
        public bool DisableCategory(int id)
        {
            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            UPDATE Categories
            SET IsActive = 0
            WHERE Id = @Id
            AND IsActive = 1;
        ";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
        //实现修改分类数据的操作方法
        public bool UpdateCategory(int id, string name)
        {
            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                // 检查其他分类是否已经使用这个名称
                string checkSql = @"
            SELECT COUNT(*)
            FROM Categories
            WHERE Name = @Name
            AND Type = (
                SELECT Type FROM Categories WHERE Id = @Id
            )
            AND Id != @Id;
        ";

                using (SQLiteCommand checkCommand =
                    new SQLiteCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@Name", name);
                    checkCommand.Parameters.AddWithValue("@Id", id);

                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        return false;
                    }
                }

                // 修改分类名称
                string updateSql = @"
            UPDATE Categories
            SET Name = @Name
            WHERE Id = @Id;
        ";

                using (SQLiteCommand updateCommand =
                    new SQLiteCommand(updateSql, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Name", name);
                    updateCommand.Parameters.AddWithValue("@Id", id);

                    return updateCommand.ExecuteNonQuery() > 0;
                }
            }
        }

        //实现新增分类的数据操作方法
        public bool AddCategory(string name, string type)
        {
            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                // 先检查是否存在相同类型、相同名称的分类
                string checkSql = @"
            SELECT COUNT(*)
            FROM Categories
            WHERE Name = @Name
            AND Type = @Type;
        ";

                using (SQLiteCommand checkCommand =
                    new SQLiteCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@Name", name);
                    checkCommand.Parameters.AddWithValue("@Type", type);

                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        return false;
                    }
                }

                // 不存在重复分类，执行新增
                string insertSql = @"
            INSERT INTO Categories (Name, Type, IsActive)
            VALUES (@Name, @Type, 1);
        ";

                using (SQLiteCommand insertCommand =
                    new SQLiteCommand(insertSql, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Name", name);
                    insertCommand.Parameters.AddWithValue("@Type", type);

                    return insertCommand.ExecuteNonQuery() > 0;
                }
            }
        }
        // 根据收支类型查询分类
        public List<Category> GetCategoriesByType(string type)
        {
            // 创建一个空集合，用来存放分类
            List<Category> categories = new List<Category>();

            // 创建数据库连接
            using (SQLiteConnection connection =
                DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                // SQL 查询语句
                string sql = @"
                    SELECT
                        Id,
                        Name,
                        Type,
                        IsActive
                    FROM Categories
                    WHERE Type = @Type
                    AND IsActive = 1
                    ORDER BY Id;
                ";

                // 创建 SQL 命令
                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    // 给 SQL 参数赋值
                    command.Parameters.AddWithValue("@Type", type);

                    // 执行查询
                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        // 逐行读取分类
                        while (reader.Read())
                        {
                            Category category = new Category
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Type = reader.GetString(2),
                                IsActive = reader.GetInt32(3) == 1
                            };

                            // 将分类对象加入集合
                            categories.Add(category);
                        }
                    }
                }
            }

            // 返回分类集合
            return categories;
        }
        //查询全部有效分类的方法
        public List<Category> GetAllActiveCategories()
        {
            List<Category> categories = new List<Category>();

            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            SELECT Id, Name, Type, IsActive
            FROM Categories
            WHERE IsActive = 1
            ORDER BY Id;
        ";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Category category = new Category
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = reader.GetString(2),
                            IsActive = reader.GetInt32(3) == 1
                        };

                        categories.Add(category);
                    }
                }
            }

            return categories;
        }

        //实现查询所有分类的方法
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();

            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            SELECT Id, Name, Type, IsActive
            FROM Categories
            ORDER BY Id;
        ";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Category category = new Category();

                        category.Id = reader.GetInt32(0);
                        category.Name = reader.GetString(1);
                        category.Type = reader.GetString(2);
                        category.IsActive = reader.GetInt32(3) == 1;

                        categories.Add(category);
                    }
                }
            }

            return categories;
        }
    }
}
