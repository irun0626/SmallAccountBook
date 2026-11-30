using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallAccountBook.Models
{
    //描述一个分类有什么属性
    public class Category
    {
        //分类编号
        public int Id { get; set; }
        //	分类名称
        public string Name { get; set; }
        //	Income 或 Expense,收入或者支出
        public string Type { get; set; }
        //是否启用
        public bool IsActive { get; set; }
        //记录编号

    }
}
