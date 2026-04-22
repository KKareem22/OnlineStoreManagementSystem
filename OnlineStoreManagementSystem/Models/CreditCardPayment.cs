using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStoreManagementSystem.Models
{
    internal class CreditCardPayment:Payment
    {
        public string CardNumber { get; set; }
    }
}
