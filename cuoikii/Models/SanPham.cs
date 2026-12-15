using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TraSuaDamTra.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }
        public string LoaiSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int DonGia { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public int DoDamTra { get; set; }
        public string VungTra { get; set; }
        public string PhuongPhapU { get; set; }
        public string NhanNoiBat { get; set; }
    }
}
