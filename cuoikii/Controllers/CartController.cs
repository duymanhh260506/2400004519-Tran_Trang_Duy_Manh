using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TraSuaDamTra.Models;

namespace TraSuaDamTra.Controllers
{
    public class CartController : Controller
    {
        private TraSuaDbContext db = new TraSuaDbContext();

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // GET: /Cart
        public ActionResult Index()
        {
            if (Session["UserAccount"] == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        // POST: /Cart/AddToCart
        [HttpPost]
        public ActionResult AddToCart(int maSP, string size = "M", string sugar = "50%", string ice = "100%", string[] toppings = null, int qty = 1, string note = "")
        {
            if (Session["UserAccount"] == null)
                return RedirectToAction("Login", "Account");

            var sp = db.SanPhams.Find(maSP);
            if (sp == null) return HttpNotFound();

            int extra = (size == "L" ? 8000 : 0);
            var toppingPrices = new Dictionary<string, int>
            {
                { "Trân châu đường đen", 6000 },
                { "Trân châu trắng giòn", 6000 },
                { "Kem cheese muối biển", 10000 },
                { "Thạch Ô Long giòn", 7000 },
                { "Pudding trứng béo", 8000 }
            };
            string toppingText = "";
            if (toppings != null && toppings.Length > 0)
            {
                foreach (var t in toppings)
                    if (toppingPrices.ContainsKey(t)) extra += toppingPrices[t];
                toppingText = string.Join(", ", toppings);
            }

            int unitPrice = sp.DonGia + extra;
            var cart = GetCart();
            var existing = cart.FirstOrDefault(c =>
                c.MaSP == maSP && c.Size == size && c.MucDuong == sugar &&
                c.MucDa == ice && c.Toppings == toppingText && c.GhiChu == (note ?? ""));

            if (existing != null)
            {
                existing.SoLuong += qty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Uid = Guid.NewGuid().ToString("N").Substring(0, 8),
                    MaSP = sp.MaSP,
                    TenSanPham = sp.TenSanPham,
                    HinhAnh = sp.HinhAnh,
                    Size = size,
                    MucDuong = sugar,
                    MucDa = ice,
                    Toppings = toppingText,
                    GhiChu = note ?? "",
                    DonGia = unitPrice,
                    SoLuong = qty
                });
            }

            return RedirectToAction("Index");
        }

        // GET: /Cart/UpdateQuantity?uid=...&delta=1
        public ActionResult UpdateQuantity(string uid, int delta)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Uid == uid);
            if (item != null)
            {
                item.SoLuong += delta;
                if (item.SoLuong <= 0) cart.Remove(item);
            }
            return RedirectToAction("Index");
        }

        // GET: /Cart/RemoveFromCart?uid=...
        public ActionResult RemoveFromCart(string uid)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.Uid == uid);
            return RedirectToAction("Index");
        }

        // POST: /Cart/Checkout
        [HttpPost]
        public ActionResult Checkout(string nguoiNhan, string soDienThoai, string deliveryType = "pickup", string diaChi = "", string phuongThucTT = "Tiền mặt khi nhận", string promoCode = "")
        {
            if (Session["UserAccount"] == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");

            int subtotal = cart.Sum(x => x.ThanhTien);
            int shipping = deliveryType == "ship" ? 15000 : 0;
            int discount = 0;
            if (promoCode == "TRADAM10") discount = (int)(subtotal * 0.1);
            else if (promoCode == "FREESHIP" && deliveryType == "ship") discount = shipping;

            int total = Math.Max(0, subtotal + shipping - discount);
            string maHD = "HD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");

            var hoaDon = new HoaDon
            {
                MaHD = maHD,
                Account = Session["UserAccount"].ToString(),
                NguoiNhan = string.IsNullOrWhiteSpace(nguoiNhan) ? Session["UserName"].ToString() : nguoiNhan,
                SoDienThoai = soDienThoai,
                HinhThucNhan = deliveryType == "ship" ? $"Giao tận nơi ({diaChi})" : "Nhận tại quầy",
                PhuongThucTT = phuongThucTT,
                NgayLap = DateTime.Now,
                TamTinh = subtotal,
                GiamGia = discount,
                PhiGiaoHang = shipping,
                TongTien = total
            };

            db.HoaDons.Add(hoaDon);
            foreach (var item in cart)
            {
                string opts = $"Size {item.Size} • {item.MucDuong} đường • {item.MucDa} đá"
                    + (string.IsNullOrEmpty(item.Toppings) ? "" : " • " + item.Toppings);
                db.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaHD = maHD,
                    MaSP = item.MaSP,
                    TenSanPham = item.TenSanPham,
                    TuyChon = opts,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia,
                    ThanhTien = item.ThanhTien
                });
            }
            db.SaveChanges();

            Session["Cart"] = new List<CartItem>();
            return RedirectToAction("Details", "Invoice", new { id = maHD });
        }
    }
}
