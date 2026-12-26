using System;
using System.Collections.Generic;
using System.Linq;
namespace Model
{
    public class OrderModel
    {
        public Guid orderid { get; set; }
        public Guid tableid { get; set; }   
        public string ordertype { get; set; }
        public string orderstatus { get; set; }
        public DateTime createdat {  get; set; }
        public DateTime finishedat { get; set; }
        public Guid waiter { get; set; }
        List<Order_ItemModel> listjson_orderitems { get; set; }
    }
}
