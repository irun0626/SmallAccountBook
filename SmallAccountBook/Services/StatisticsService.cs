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
    //负责从数据库获取数据并完成统计。
    public class StatisticsService
    {
        public List<CategoryStatistics> GetCategoryStatistics(
            int year,
            int month,
            string type)
        {
            // 创建集合，用来保存查询结果
            List<CategoryStatistics> statistics =
                new List<CategoryStatistics>();

            using (SQLiteConnection connection =
                DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                c.[Name],
                SUM(t.[Amount]) AS TotalAmount
            FROM Transactions AS t
            INNER JOIN Categories AS c
                ON t.[CategoryId] = c.[Id]
            WHERE t.[Type] = @Type
              AND t.[RecordDate] >= @StartDate
              AND t.[RecordDate] < @EndDate
            GROUP BY c.[Id], c.[Name]
            ORDER BY TotalAmount DESC;
        ";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    DateTime startDate = new DateTime(year, month, 1);
                    DateTime endDate = startDate.AddMonths(1);

                    command.Parameters.AddWithValue("@Type", type);
                    command.Parameters.AddWithValue(
                        "@StartDate",
                        startDate.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue(
                        "@EndDate",
                        endDate.ToString("yyyy-MM-dd"));

                    using (SQLiteDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CategoryStatistics item =
                                new CategoryStatistics();

                            item.CategoryName = reader.GetString(0);

                            item.TotalAmount =
                                Convert.ToDecimal(reader.GetValue(1)) / 100m;

                            statistics.Add(item);
                        }
                    }
                }
            }

            return statistics;
        }

        public StatisticsSummary GetMonthlySummary(int year, int month)
        {
            StatisticsSummary summary = new StatisticsSummary();

            using (SQLiteConnection connection =DbConnectionFactory.CreateConnection())
            {////CASE WHEN：判断条件，Type = 'Income'：判断是不是收入
                //THEN Amount：如果是收入，就取金额
                //ELSE 0：如果不是收入，就按 0 计算
                //SUM()：把所有结果加起来
                connection.Open();
                string sql = @"SELECT
                        COALESCE(SUM(CASE WHEN Type = 'Income' THEN Amount ELSE 0 END), 0) AS TotalIncome,
                        COALESCE(SUM(CASE WHEN Type = 'Expense' THEN Amount ELSE 0 END), 0) AS TotalExpense
                    FROM Transactions
                    WHERE RecordDate >= @StartDate AND RecordDate < @EndDate;
                "; 

                using (SQLiteCommand command =new SQLiteCommand(sql, connection))
                {
                    DateTime startDate = new DateTime(year, month, 1);
                    DateTime endDate = startDate.AddMonths(1);
                    command.Parameters.AddWithValue("@StartDate",startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate",endDate.ToString("yyyy-MM-dd"));
                    using (SQLiteDataReader reader =command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // 获取数据库返回的值，再转换成 decimal
                            decimal incomeInCents = Convert.ToDecimal(reader.GetValue(0));
                            decimal expenseInCents = Convert.ToDecimal(reader.GetValue(1));

                            // 分转换为元
                            summary.TotalIncome = incomeInCents / 100m;
                            summary.TotalExpense = expenseInCents / 100m;
                        }
                    }
                }
            }
            summary.Balance = summary.TotalIncome - summary.TotalExpense;
            return summary;
        }
    }
}
