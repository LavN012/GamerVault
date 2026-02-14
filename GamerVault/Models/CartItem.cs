using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace GamerVault.Utilities
{
    public class CartHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "Cart";

        public CartHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public class CartItemViewModel
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        public List<CartItemViewModel> GetCart()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cart = session.GetObjectFromJson<List<CartItemViewModel>>(SessionKey) ?? new List<CartItemViewModel>();
            return cart;
        }

        public void AddToCart(int productId, string productName, decimal price, int quantity = 1)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = productId,
                    ProductName = productName,
                    Price = price,
                    Quantity = quantity
                });
            }

            session.SetObjectAsJson(SessionKey, cart);
        }

        public void RemoveFromCart(int productId)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cart = GetCart();

            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                session.SetObjectAsJson(SessionKey, cart);
            }
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cart = GetCart();

            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item); // Remove if set to 0 or less
                }
                else
                {
                    item.Quantity = quantity;
                }

                session.SetObjectAsJson("Cart", cart);
            }
        }

        public void ClearCart()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.Remove(SessionKey);
        }
    }
}
