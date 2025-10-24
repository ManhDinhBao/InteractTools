using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InteractTools.Models
{
    public class MPage
    {
        public int OrderNumber { get; set; }
        public int ProductCount { get; set; }

        public MPage(int orderNumber, int productCount)
        {
            OrderNumber = orderNumber;
            ProductCount = productCount;
        }
    }
}
