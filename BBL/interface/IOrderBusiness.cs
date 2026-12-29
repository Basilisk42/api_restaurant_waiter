using Model;

namespace BBL
{
    public partial interface IOrderBusiness
    {
        Guid Create(OrderModel model);
        bool Update(OrderModel model);
        bool Cancel(string id, Guid? employeeid);
        List<OrderModel> GetPending(Guid? employeeid);
        OrderModel GetDataByID(string id);
        List<OrderModel> GetHistory(Guid employeeid, DateTime? fromdate, DateTime? todate, string? orderstatus);
    }
}
