using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStoreManagementSystem.Models
{
    internal class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Email { get; set; } 
        public Address? Address { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
