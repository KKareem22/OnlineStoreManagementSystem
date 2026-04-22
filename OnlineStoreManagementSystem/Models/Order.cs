using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStoreManagementSystem.Models
{
    internal class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;

        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

        public Payment Payment { get; set; } = default!;
    }
}
