using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("ChiTieu")] // 👈 Thêm dòng này để EF map đúng bảng trong DB
    public class ChiTieu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaChi { get; set; }
        public int MaLoai { get; set; }
        public decimal SoTien { get; set; }
        public DateTime NgayChi { get; set; }
        public string MoTa { get; set; }

        public virtual LoaiChiTieu LoaiChiTieu { get; set; }
    }
}
