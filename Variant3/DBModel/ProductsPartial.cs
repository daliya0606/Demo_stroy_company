using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Variant3.DBModel
{
    public partial class Products
    {
        public bool HasDiscount => Skidka.HasValue && Skidka > 0;
        public bool IsHighDiscount => Skidka.HasValue && Skidka > 12;
        public bool IsOutOfStock => !Quantity.HasValue || Quantity <= 0;
        public int? FinalPrice
        {
            get
            {
                if (!Skidka.HasValue) return null;
                if (!HasDiscount) return Price;
                return (int)(Price.Value * ((100 - Skidka.Value) / 100.0));
            }
        }
    }
}
