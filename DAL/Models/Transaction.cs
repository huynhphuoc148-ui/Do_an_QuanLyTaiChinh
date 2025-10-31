using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    public class Transaction
    {
        [Key] // 👈 BẮT BUỘC: định nghĩa khóa chính
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public decimal SoTien { get; set; }
        public string MoTa { get; set; }
        public DateTime NgayGiaoDich { get; set; }

        // Nếu có liên kết với User hay LoaiChiTieu thì thêm các khóa ngoại ở đây
        // public int MaUser { get; set; }
        // public virtual User User { get; set; }
    }
}
