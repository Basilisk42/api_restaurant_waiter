using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Order_ItemModel
    {
        public Guid orderdetailid { get; set; }
        public Guid orderid { get; set; }
        public Guid modifierid { get; set; }
        public int quantity { get; set; }
        public string orderitemstatus { get; set; }
    }
}
