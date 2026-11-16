using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TeaStoreProject.Models;

namespace TeaStoreProject.Controllers
{
    public class CartController : Controller
    {
        private TeaStoreDBEntities db = new TeaStoreDBEntities();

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

        public ActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        public ActionResult AddToCart(int id)
        {
            var product = db.Products.FirstOrDefault(p => p.ProductID == id);
            if (product != null)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(p => p.ProductID == id);
                if (item == null)
                {
                    cart.Add(new CartItem
                    {
                        ProductID = product.ProductID,
                        Name = product.Name,
                        Price = product.Price, // Đã sửa lỗi kiểu dữ liệu decimal/int
                        Quantity = 1
                    });
                }
                else
                {
                    item.Quantity++;
                }
            }
            return RedirectToAction("Index");
        }

        public ActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(p => p.ProductID == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            var user = Session["User"] as TeaStoreProject.Models.Users;

            // 1. Tạo đơn hàng (Sử dụng UserID khớp với cơ sở dữ liệu)
            Orders order = new Orders
            {
                OrderDate = System.DateTime.Now,
                UserID = user != null ? user.UserID : 0,
                TotalAmount = cart.Sum(x => x.TotalPrice)
            };
            db.Orders.Add(order);
            db.SaveChanges();

            // 2. Lưu chi tiết đơn hàng (Sử dụng UnitPrice thay vì Price)
            foreach (var item in cart)
            {
                OrderDetails detail = new OrderDetails
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();

            // 3. Xóa giỏ hàng
            Session["Cart"] = null;

            return RedirectToAction("Invoice", new { id = order.OrderID });
        }

        public ActionResult Invoice(int id)
        {
            var order = db.Orders.FirstOrDefault(o => o.OrderID == id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }
    }
}