using System.Linq;
using System.Web.Mvc;
using TraSuaDamTra.Models;

namespace TraSuaDamTra.Controllers
{
    public class ProductController : Controller
    {
        private TraSuaDbContext db = new TraSuaDbContext();

        // GET: /Product
        public ActionResult Index(string category = "all", string search = "", string sort = "default")
        {
            if (Session["UserAccount"] == null)
                return RedirectToAction("Login", "Account");

            var query = db.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "all")
                query = query.Where(p => p.LoaiSanPham == category);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.TenSanPham.Contains(search) || p.MoTa.Contains(search));

            switch (sort)
            {
                case "price-asc": query = query.OrderBy(p => p.DonGia); break;
                case "price-desc": query = query.OrderByDescending(p => p.DonGia); break;
                case "tea-desc": query = query.OrderByDescending(p => p.DoDamTra); break;
                default: query = query.OrderBy(p => p.MaSP); break;
            }

            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentSort = sort;
            return View(query.ToList());
        }

        // GET: /Product/Details/1
        public ActionResult Details(int? id)
        {
            if (Session["UserAccount"] == null)
                return RedirectToAction("Login", "Account");

            if (id == null)
                return RedirectToAction("Index");

            var product = db.SanPhams.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

    }
}