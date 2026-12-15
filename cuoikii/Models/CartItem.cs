using System;

namespace TraSuaDamTra.Models
{
    public class CartItem
    {
        public string Uid { get; set; }
        public int MaSP { get; set; }
        public string TenSanPham { get; set; }
        public string HinhAnh { get; set; }
        public string Size { get; set; }
        public string MucDuong { get; set; }
        public string MucDa { get; set; }
        public string Toppings { get; set; }
        public string GhiChu { get; set; }
        public int DonGia { get; set; }
        public int SoLuong { get; set; }
        public int ThanhTien => DonGia * SoLuong;
    }
}
