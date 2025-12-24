// Services/ShoppingCartService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using EcommerceDemo.Data;
using EcommerceDemo.Models;
using Microsoft.AspNetCore.Http;

namespace EcommerceDemo.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ShoppingCartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCartId()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cartId = session.GetString("CartId");
            
            if (string.IsNullOrEmpty(cartId))
            {
                cartId = Guid.NewGuid().ToString();
                session.SetString("CartId", cartId);
            }
            
            return cartId;
        }

        public void AddToCart(string cartId, int productId, int quantity = 1)
        {
            var cartItem = _context.CartItems
                .FirstOrDefault(c => c.CartId == cartId && c.ProductId == productId);
            
            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    CartId = cartId,
                    ProductId = productId,
                    Quantity = quantity,
                    DateCreated = DateTime.Now
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += quantity;
            }
            
            _context.SaveChanges();
        }

        public void RemoveFromCart(string cartId, int productId)
        {
            var cartItem = _context.CartItems
                .FirstOrDefault(c => c.CartId == cartId && c.ProductId == productId);
            
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            }
        }

        public List<CartItem> GetCartItems(string cartId)
        {
            return _context.CartItems
                .Where(c => c.CartId == cartId)
                .Include(c => c.Product)
                .ToList();
        }

        public decimal GetCartTotal(string cartId)
        {
           var cartItems = _context.CartItems
        .Where(c => c.CartId == cartId)
        .Include(c => c.Product)
        .ToList(); // Execute query first
    
    return cartItems.Sum(c => c.Quantity * c.Product.Price); // Sum in memory
}


        public void ClearCart(string cartId)
        {
            var cartItems = _context.CartItems.Where(c => c.CartId == cartId);
            _context.CartItems.RemoveRange(cartItems);
            _context.SaveChanges();
        }

        public int GetCartItemCount(string cartId)
{
    var cartItems = _context.CartItems
        .Where(c => c.CartId == cartId)
        .ToList(); // Execute query first
    
    return cartItems.Sum(c => c.Quantity); // Sum in memory
}
    }
}