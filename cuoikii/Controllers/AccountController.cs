using System.Linq;
using System.Web.Mvc;
using TraSuaDamTra.Models;

namespace TraSuaDamTra.Controllers
{
    public class AccountController : Controller
    {
        private TraSuaDbContext db = new TraSuaDbContext();

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            var user = db.UserDBs.FirstOrDefault(u =>
                u.Account == username && u.Password == password && u.IsDeleted == "F");

            if (user == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu chưa đúng.";
                return View();
            }

            Session["UserAccount"] = user.Account;
            Session["UserName"] = user.UserName;
            return RedirectToAction("Index", "Product");
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string fullname, string username, string password)
        {
            if (db.UserDBs.Any(u => u.Account == username))
            {
                ViewBag.RegError = "Tên đăng nhập này đã được sử dụng.";
                return View("Login");
            }

            var newUser = new UserDB
            {
                Account = username,
                Password = password,
                UserName = fullname,
                Age = 20,
                IsNewlyAccount = "T",
                IsActivated = "T",
                IsDeleted = "F"
            };
            db.UserDBs.Add(newUser);
            db.SaveChanges();

            Session["UserAccount"] = newUser.Account;
            Session["UserName"] = newUser.UserName;
            return RedirectToAction("Index", "Product");
        }

        // GET: /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
