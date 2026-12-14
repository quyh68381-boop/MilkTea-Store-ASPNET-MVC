using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using TeaStoreProject.Models;

namespace TeaStoreProject.Controllers
{
    public class AccountController : Controller
    {
        private TeaStoreDBEntities db = new TeaStoreDBEntities(); 
        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["User"] = user;
                return RedirectToAction("Index", "Product");
            }
            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        // Đăng xuất
        public ActionResult Logout()
        {
            Session["User"] = null;
            return RedirectToAction("Login");
        }

    }
}