using SmallAccountBook.Data;
using SmallAccountBook.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SmallAccountBook.Services
{
    //负责查询账目、执行 SQL数据库操作、读取数据
    public class TransactionService
    {
        //增加分类校验方法
        // 校验账目分类是否合法
        private bool ValidateCategory(int categoryId, string transactionType, int? transactionId)
        {
            using (SQLiteConnection connection =
                DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                c.Type,
                c.IsActive,
                (
                    SELECT CategoryId
                    FROM Transactions
                    WHERE Id = @TransactionId
                ) AS OriginalCategoryId
            FROM Categories AS c
            WHERE c.Id = @CategoryId;
        ";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CategoryId", categoryId);

                    command.Parameters.AddWithValue(
                        "@TransactionId",
                        transactionId.HasValue
                            ? (object)transactionId.Value
                            : DBNull.Value);

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        // 分类不存在
                        if (!reader.Read())
                        {
                            return false;
                        }

                        // 获取分类的收支类型
                        string categoryType = reader.GetString(0);

                        // 获取分类是否启用
                        bool isActive = reader.GetInt32(1) == 1;

                        // 收支类型必须一致
                        if (categoryType != transactionType)
                        {
                            return false;
                        }

                        // 分类已启用，可以使用
                        if (isActive)
                        {
                            return true;
                        }

                        // 分类已停用，新增账目不允许使用
                        if (!transactionId.HasValue)
                        {
                            return false;
                        }

                        // 获取这笔历史账目原来的分类 ID
                        if (reader.IsDBNull(2))
                        {
                            return false;
                        }

                        int originalCategoryId = reader.GetInt32(2);

                        // 只有保留原分类才允许
                        return originalCategoryId == categoryId;
                    }
                }
            }
        }
        //查询最近 5 条账目方法
        public List<SmallAccountBook.Models.Transaction> GetRecentTransactionsByMonth(int year, int month)
        {
            List<SmallAccountBook.Models.Transaction> transactions =
                new List<SmallAccountBook.Models.Transaction>();

            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                t.[Id],
                t.[Type],
                t.[Amount],
                t.[CategoryId],
                c.[Name] AS CategoryName,
                t.[RecordDate],
                t.[Remark]
            FROM Transactions AS t
            INNER JOIN Categories AS c ON t.[CategoryId] = c.[Id]
            WHERE t.[RecordDate] >= @StartDate
              AND t.[RecordDate] < @EndDate
            ORDER BY t.[RecordDate] DESC, t.[Id] DESC
            LIMIT 5;
        ";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    DateTime startDate = new DateTime(year, month, 1);
                    DateTime endDate = startDate.AddMonths(1);

                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SmallAccountBook.Models.Transaction transaction =
                                new SmallAccountBook.Models.Transaction();

                            transaction.Id = reader.GetInt32(0);
                            transaction.Type = reader.GetString(1);
                            transaction.Amount = Convert.ToDecimal(reader.GetValue(2)) / 100m;
                            transaction.CategoryId = reader.GetInt32(3);
                            transaction.CategoryName = reader.GetString(4);
                            transaction.RecordDate = DateTime.Parse(reader.GetString(5));
                            transaction.Remark = reader.IsDBNull(6) ? null : reader.GetString(6);

                            transactions.Add(transaction);
                        }
                    }
                }
            }

            return transactions;
        }

        //定义了一个会返回list集合的GetTransactionsByFilter筛选查询方法。
        public List<SmallAccountBook.Models.Transaction> GetTransactionsByFilter(
            string type,
            int? categoryId,
            DateTime? startDate,
            DateTime? endDate)
        {
            List<SmallAccountBook.Models.Transaction> transactions =
                new List<SmallAccountBook.Models.Transaction>();

            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
                        SELECT
                            t.[Id],
                            t.[Type],
                            t.[Amount],
                            t.[CategoryId],
                            c.[Name] AS CategoryName,
                            t.[RecordDate],
                            t.[Remark]
                        FROM Transactions AS t
                        INNER JOIN Categories AS c
                            ON t.[CategoryId] = c.[Id]
                        WHERE
                            (@Type IS NULL OR t.[Type] = @Type)
                            AND (@CategoryId IS NULL OR t.[CategoryId] = @CategoryId)
                            AND (@StartDate IS NULL OR t.[RecordDate] >= @StartDate)
                            AND (@EndDate IS NULL OR t.[RecordDate] <= @EndDate)
                        ORDER BY t.[RecordDate] DESC, t.[Id] DESC;
                    ";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Type",
                        (object)type ?? DBNull.Value);

                    command.Parameters.AddWithValue("@CategoryId",
                        (object)categoryId ?? DBNull.Value);

                    command.Parameters.AddWithValue("@StartDate",
                        startDate.HasValue
                            ? startDate.Value.ToString("yyyy-MM-dd")
                            : (object)DBNull.Value);

                    command.Parameters.AddWithValue("@EndDate",
                        endDate.HasValue
                            ? endDate.Value.ToString("yyyy-MM-dd")
                            : (object)DBNull.Value);

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SmallAccountBook.Models.Transaction transaction =
                                new SmallAccountBook.Models.Transaction
                                {
                                    Id = reader.GetInt32(0),
                                    Type = reader.GetString(1),
                                    Amount = reader.GetInt64(2) / 100m,
                                    CategoryId = reader.GetInt32(3),
                                    CategoryName = reader.GetString(4),
                                    RecordDate = DateTime.Parse(reader.GetString(5)),
                                    Remark = reader.IsDBNull(6)
                                        ? null
                                        : reader.GetString(6)
                                };

                            transactions.Add(transaction);
                        }
                    }
                }
            }

            return transactions;
        }
        //定义了一个会返回list集合的GetAllTransactionsNew读取账目数据方法。
        public List<SmallAccountBook.Models.Transaction> GetAllTransactionsNew()
        {
            List<SmallAccountBook.Models.Transaction> transactions =
                new List<SmallAccountBook.Models.Transaction>();
            //获取数据库连接。
            using (SQLiteConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();//打开连接
                //执行 SELECT SQL。
                string sql = @" 
                        SELECT
                            t.[Id],
                            t.[Type],
                            t.[Amount],
                            t.[CategoryId],
                            c.[Name] AS CategoryName,
                            t.[RecordDate],
                            t.[Remark]
                        FROM Transactions AS t
                        INNER JOIN Categories AS c
                            ON t.[CategoryId] = c.[Id]
                        ORDER BY t.[RecordDate] DESC, t.[Id] DESC;
                    ";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                using (SQLiteDataReader reader = command.ExecuteReader())//使用 SQLiteDataReader 逐行读取
                {
                    while (reader.Read())
                    {
                        //把每一行转换成 Transaction 对象。
                        var transaction = new SmallAccountBook.Models.Transaction
                        {
                            Id = reader.GetInt32(0),
                            Type = reader.GetString(1),
                            Amount = reader.GetInt64(2) / 100m,
                            CategoryId = reader.GetInt32(3),
                            CategoryName = reader.GetString(4),
                            RecordDate = DateTime.Parse(reader.GetString(5)),
                            Remark = reader.IsDBNull(6) ? null : reader.GetString(6)
                        };

                        transactions.Add(transaction);//将对象加入 List。
                    }
                }
            }

            // 返回 List
            return transactions;
        }

        //定义一个需要传入Transaction参数，会返回bool类型的AddTransaction添加账目的方法
        public bool AddTransaction(SmallAccountBook.Models.Transaction transaction)
        {
            using (SQLiteConnection connection=DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT INTO Transactions
                    (Type, Amount, CategoryId, RecordDate, Remark, CreatedAt)
                    VALUES
                    (@Type, @Amount, @CategoryId, @RecordDate, @Remark, @CreatedAt);
                ";
                long amountInCents;

                // 检查金额是否合法
                if (!TryConvertAmountToCents(
                    transaction.Amount,
                    out amountInCents))
                {
                    return false;
                }
                // 检查分类是否合法
                if (!ValidateCategory(transaction.CategoryId,transaction.Type, null))
                {
                    return false;
                }
                using (SQLiteCommand command =new SQLiteCommand(sql, connection))
                {
                    

                    // 给 SQL 参数赋值
                    command.Parameters.AddWithValue(
                        "@Type", transaction.Type);

                    command.Parameters.AddWithValue(
                        "@Amount", amountInCents);

                    command.Parameters.AddWithValue(
                        "@CategoryId", transaction.CategoryId);

                    command.Parameters.AddWithValue(
                        "@RecordDate",
                        transaction.RecordDate.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@Remark",
                        (object)transaction.Remark ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@CreatedAt",
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    // 执行新增操作
                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }
        }
        //定义一个需要传入Transaction参数，会返回bool类型的UpdateTransaction修改账目的方法
        public bool UpdateTransaction(SmallAccountBook.Models.Transaction transaction)
        {
            using (SQLiteConnection connection =DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                string sql = @"
                    UPDATE Transactions
                    SET
                        Type = @Type,
                        Amount = @Amount,
                        CategoryId = @CategoryId,
                        RecordDate = @RecordDate,
                        Remark = @Remark
                    WHERE Id = @Id;
                ";
                long amountInCents;

                // 检查金额是否合法
                if (!TryConvertAmountToCents(
                    transaction.Amount,
                    out amountInCents))
                {
                    return false;
                }
                // 检查分类是否合法
                if (!ValidateCategory(transaction.CategoryId, transaction.Type, null))
                {
                    return false;
                }
                using (SQLiteCommand command =new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", transaction.Id);
                    command.Parameters.AddWithValue("@Type", transaction.Type);

                    command.Parameters.AddWithValue(
                        "@Amount", amountInCents);

                    command.Parameters.AddWithValue(
                        "@CategoryId", transaction.CategoryId);

                    command.Parameters.AddWithValue(
                        "@RecordDate",
                        transaction.RecordDate.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@Remark",
                        (object)transaction.Remark ?? DBNull.Value);

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }
        }
        //定义一个需要传入int类型的要删除的账目id参数，返回bool类型的DeleteTransaction删除账目的方法
        public bool DeleteTransaction(int id)
        {
            using (SQLiteConnection connection =
                DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            DELETE FROM Transactions
            WHERE Id = @Id;
        ";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }
        }

        //增加一个统一的金额转换方法
        // 将元转换为分，并检查金额是否合法
        private bool TryConvertAmountToCents(decimal amount,out long amountInCents)
        {
            amountInCents = 0;

            // 金额必须大于 0
            if (amount <= 0)
            {
                return false;
            }

            // 最多只能有两位小数
            if (amount * 100m != decimal.Truncate(amount * 100m))
            {
                return false;
            }

            // 元转换为分
            amountInCents = (long)(amount * 100m);

            return true;
        }
    }
}