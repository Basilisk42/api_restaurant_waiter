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
        public string? orderitemstatus { get; set; }
        // Chỉ dùng khi sửa đơn, không lưu vào bảng: 0 = giữ nguyên, 1 = thêm, 2 = sửa, 3 = xóa
        public int status { get; set; }
        // Chỉ dùng khi hiển thị
        public string? itemname { get; set; }
        public string? modifiername { get; set; }
    }
}
