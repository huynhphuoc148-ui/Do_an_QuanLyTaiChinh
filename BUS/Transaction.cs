using BUS.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }

        public string Type { get; set; } // "Income" hoặc "Expense"

        public DateTime Date { get; set; }

        public int ExpenseCategoryId { get; set; }

        [ForeignKey("ExpenseCategoryId")]
        public virtual ExpenseCategory ExpenseCategory { get; set; } // <– navigation property
    }
}
