using System.Linq;
using System.Web.Mvc;
using TeaStoreProject.Models;

namespace TeaStoreProject.Controllers
{
    public class ProductController : Controller
    {
        private TeaStoreDBEntities db = new TeaStoreDBEntities();

        // GET: Product/Index
        public ActionResult Index()
        {
            // Kiểm tra nếu chưa đăng nhập thì đẩy về trang Login
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy toàn bộ danh sách sản phẩm từ bảng Products
            var products = db.Products.ToList();
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var product = db.Products.FirstOrDefault(p => p.ProductID == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
    }
}