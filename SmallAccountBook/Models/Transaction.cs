using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallAccountBook.Models
{
    //描述一条账目有什么属性
    public class Transaction 
    {

        public int Id { get; set; }
        //	Income 或 Expense
        public string Type { get; set; }
        //	金额，例如 60.00
        public decimal Amount { get; set; }
        //分类编号
        public int CategoryId { get; set; }
        //记账日期
        public DateTime RecordDate { get; set; }
        //备注
        public string Remark { get; set; }
        //分类名称
        public string CategoryName { get; set; }
    }
}
