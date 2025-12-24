// Controllers/CartController.cs
using Microsoft.AspNetCore.Mvc;
using EcommerceDemo.Services;

namespace EcommerceDemo.Controllers
{
    public class CartController : Controller
    {
        private readonly IShoppingCartService _cartService;

        public CartController(IShoppingCartService cartService)
        {
            _cartService = cartService;
        }

        // GET: /Cart
        public IActionResult Index()
        {
            var cartId = GetCartId();
            var cartItems = _cartService.GetCartItems(cartId);
            ViewBag.CartTotal = _cartService.GetCartTotal(cartId);
            
            return View(cartItems);
        }

        // POST: /Cart/Add/{productId}
        [HttpPost]
        public IActionResult Add(int productId, int quantity = 1)
        {
            var cartId = GetCartId();
            _cartService.AddToCart(cartId, productId, quantity);
            
            TempData["SuccessMessage"] = "Product added to cart!";
            return RedirectToAction("Index", "Products");
        }

        // POST: /Cart/Remove/{productId}
        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cartId = GetCartId();
            _cartService.RemoveFromCart(cartId, productId);
            
            return RedirectToAction("Index");
        }

        // POST: /Cart/Update
        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            var cartId = GetCartId();
            
            if (quantity <= 0)
            {
                _cartService.RemoveFromCart(cartId, productId);
            }
            else
            {
                // For simplicity, we'll remove and re-add with new quantity
                _cartService.RemoveFromCart(cartId, productId);
                _cartService.AddToCart(cartId, productId, quantity);
            }
            
            return RedirectToAction("Index");
        }

        // GET: /Cart/Checkout
        public IActionResult Checkout()
        {
            var cartId = GetCartId();
            var cartItems = _cartService.GetCartItems(cartId);
            
            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty!";
                return RedirectToAction("Index", "Products");
            }
            
            ViewBag.CartTotal = _cartService.GetCartTotal(cartId);
            return View();
        }

        // POST: /Cart/ProcessPayment
        [HttpPost]
        public IActionResult ProcessPayment()
        {
            var cartId = GetCartId();
            var orderTotal = _cartService.GetCartTotal(cartId);
            
            // For now, just clear cart and show confirmation
            _cartService.ClearCart(cartId);
            
            TempData["OrderSuccess"] = $"Order placed successfully! Total: ${orderTotal}";
            return RedirectToAction("OrderConfirmation");
        }

        // GET: /Cart/OrderConfirmation
        public IActionResult OrderConfirmation()
        {
            return View();
        }

        private string GetCartId()
        {
            return HttpContext.Session.GetString("CartId") ?? Guid.NewGuid().ToString();
        }
    }
}