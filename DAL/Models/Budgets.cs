using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    public class Budget
    {
        [Key] // 👈 DÒNG QUAN TRỌNG — định nghĩa khóa chính
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string TenKhoan { get; set; }
        public string LoaiKhoan { get; set; }
        public decimal SoTien { get; set; }
        public DateTime NgayChi { get; set; }
        public object LoaiChiTieu { get; set; }
    }
}
