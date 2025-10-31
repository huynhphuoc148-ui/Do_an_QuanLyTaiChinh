using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("LoaiChiTieu")] // ✅ Thêm dòng này để EF map đúng bảng thật
    
    public class LoaiChiTieu
    {
        [Key] // 👈 DÒNG QUAN TRỌNG — định nghĩa khóa chính
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaLoai { get; set; }  // tên cột khóa chính

        public string TenLoai { get; set; }

        // Quan hệ 1-n (một loại có nhiều chi tiêu)
        public virtual ICollection<ChiTieu> ChiTieus { get; set; }
    }
}
