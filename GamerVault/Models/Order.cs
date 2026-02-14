using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace GamerVault.Models 
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }

        public string CustomerEmail { get; set; }

        public string ShippingAddress { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        //public List<OrderItem> Items { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        //System populated
        public string? Username { get; set; }
        public int? UserId { get; set; }



    }
}