// Services/IShoppingCartService.cs
using System.Collections.Generic;
using EcommerceDemo.Models;

namespace EcommerceDemo.Services
{
    public interface IShoppingCartService
    {
        void AddToCart(string cartId, int productId, int quantity = 1);
        void RemoveFromCart(string cartId, int productId);
        List<CartItem> GetCartItems(string cartId);
        decimal GetCartTotal(string cartId);
        void ClearCart(string cartId);  // Missing parameter!
        int GetCartItemCount(string cartId);  // Missing parameter!
    }
}