using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallAccountBook.Models
{
    //专门存放统计结果
    public class StatisticsSummary
    {
        // 本月收入
        public decimal TotalIncome { get; set; }

        // 本月支出
        public decimal TotalExpense { get; set; }

        // 本月结余
        public decimal Balance { get; set; }
    }
}
