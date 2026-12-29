using DAL;
using Model;

namespace BBL
{
    public partial class OrderBusiness : IOrderBusiness
    {
        private IOrderRepository _res;
        public OrderBusiness(IOrderRepository res)
        {
            _res = res;
        }
        public Guid Create(OrderModel model)
        {
            RemoveTableIfNotDineIn(model);
            model.listjson_orderitems?.ForEach(x => x.orderdetailid = Guid.NewGuid());
            return _res.Create(model);
        }
        public bool Update(OrderModel model)
        {
            RemoveTableIfNotDineIn(model);
            if (model.listjson_orderitems != null)
            {
                foreach (var item in model.listjson_orderitems.Where(x => x.status == 1))
                {
                    item.orderdetailid = Guid.NewGuid();
                }
            }
            return _res.Update(model);
        }
        public bool Cancel(string id, Guid? employeeid) => _res.Cancel(id, employeeid);
        public List<OrderModel> GetPending(Guid? employeeid) => _res.GetPending(employeeid);
        public OrderModel GetDataByID(string id) => _res.GetDataByID(id);
        public List<OrderModel> GetHistory(Guid employeeid, DateTime? fromdate, DateTime? todate, string? orderstatus) =>
            _res.GetHistory(employeeid, fromdate, todate, orderstatus);

        // Đơn delivery, take away không đăng ký bàn
        private static void RemoveTableIfNotDineIn(OrderModel model)
        {
            if (model.ordertype != "dine in")
            {
                model.tableid = null;
            }
        }
    }
}
