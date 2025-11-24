using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_2
{
    public class Order
    { public int Id { get; set; }
        public decimal Total { get; set; }

        public Order(int id, decimal total)
        {
            Id = id;
            Total = total;
        }
        public override string ToString()
        {
            return $"Order(Id={Id}, Total={Total:F2})";
        }

    }
}
