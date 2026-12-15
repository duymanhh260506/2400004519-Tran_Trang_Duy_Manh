using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TraSuaDamTra.Models
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public string MaHD { get; set; }
        public string Account { get; set; }
        public string NguoiNhan { get; set; }
        public string SoDienThoai { get; set; }
        public string HinhThucNhan { get; set; }
        public string PhuongThucTT { get; set; }
        public DateTime NgayLap { get; set; }
        public int TamTinh { get; set; }
        public int GiamGia { get; set; }
        public int PhiGiaoHang { get; set; }
        public int TongTien { get; set; }

        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }

    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        [Key]
        public int Id { get; set; }
        public string MaHD { get; set; }
        public int MaSP { get; set; }
        public string TenSanPham { get; set; }
        public string TuyChon { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }
        public int ThanhTien { get; set; }

        [ForeignKey("MaHD")]
        public virtual HoaDon HoaDon { get; set; }
    }
}
