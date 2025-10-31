using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    public class FinanceInfo
    {
        [Key] // 👈 DÒNG QUAN TRỌNG — định nghĩa khóa chính
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string UserName { get; set; }
        public decimal Balance { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}
