using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TraSuaDamTra.Models;

namespace TraSuaDamTra.Controllers
{
    public class InvoiceController : Controller
    {
        private TraSuaDbContext db = new TraSuaDbContext();

        // GET: /Invoice/Details/HD-...
        public ActionResult Details(string id)
        {
            if (Session["UserAccount"] == null)
                return RedirectToAction("Login", "Account");

            string account = Session["UserAccount"].ToString();
            var hoaDon = string.IsNullOrEmpty(id)
                ? db.HoaDons.Include(h => h.ChiTietHoaDons).Where(h => h.Account == account).OrderByDescending(h => h.NgayLap).FirstOrDefault()
                : db.HoaDons.Include(h => h.ChiTietHoaDons).FirstOrDefault(h => h.MaHD == id);

            if (hoaDon == null) return RedirectToAction("Index", "Product");

            ViewBag.History = db.HoaDons
                .Where(h => h.Account == account)
                .OrderByDescending(h => h.NgayLap)
                .ToList();

            return View(hoaDon);
        }
    }
}
