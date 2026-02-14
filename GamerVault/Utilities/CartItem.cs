using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Collections.Generic;
using GamerVault.Models;
using GamerVault.Utilities;


namespace GamerVault.Utilities
{
    namespace GamerVault.Utilities
    {
        public class CartHelper
        {
            public class CartItemViewModel
            {
                public int ProductId { get; set; }
                public string Name { get; set; } = string.Empty;
                public int Quantity { get; set; }
                public decimal Price { get; set; }
            }

            private readonly IHttpContextAccessor _httpContextAccessor;
            private const string CartSessionKey = "CartItems";

            public CartHelper(IHttpContextAccessor httpContextAccessor)
            {
                _httpContextAccessor = httpContextAccessor;
            }

            public List<CartItemViewModel> GetCart()
            {
                var session = _httpContextAccessor.HttpContext?.Session;
                if (session == null)
                {
                    Console.WriteLine("⚠️ Session is NULL!");
                    return new List<CartItemViewModel>();
                }

                var cartJson = session.GetString(CartSessionKey);
                Console.WriteLine($"📦 Retrieved Cart: {cartJson}");

                return cartJson != null ? JsonConvert.DeserializeObject<List<CartItemViewModel>>(cartJson) : new List<CartItemViewModel>();
            }

            public void AddToCart(CartItemViewModel item)
            {
                var cart = GetCart();

                // Find the item in the cart, and if it exists, increase its quantity
                var existingItem = cart.Find(p => p.ProductId == item.ProductId);
                if (existingItem != null)
                {
                    existingItem.Quantity += 1;  // Increase quantity of existing item
                }
                else
                {
                    cart.Add(item);  // Add the new item to the cart
                }

                // Save the updated cart to the session
                SaveCart(cart);
            }

            public void RemoveFromCart(int productId)
            {
                var cart = GetCart();
                cart.RemoveAll(p => p.ProductId == productId);
                SaveCart(cart);
            }

            public void ClearCart()
            {
                SaveCart(new List<CartItemViewModel>());
            }

            private void SaveCart(List<CartItemViewModel> cart)
            {
                var session = _httpContextAccessor.HttpContext?.Session;
                if (session != null)
                {
                    var json = JsonConvert.SerializeObject(cart);
                    session.SetString(CartSessionKey, json);
                    Console.WriteLine($"✅ Cart Saved: {json}");
                }
            }
        }
    }

}
