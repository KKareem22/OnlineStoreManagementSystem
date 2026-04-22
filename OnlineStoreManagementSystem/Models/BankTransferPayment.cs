using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStoreManagementSystem.Models
{
    internal class BankTransferPayment :Payment
    {
        public string BankAccount { get; set; }
    }
}
