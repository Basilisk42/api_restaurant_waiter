using Model;

namespace DAL
{
    public partial interface IOrderRepository
    {
        Guid Create(OrderModel model);
        bool Update(OrderModel model);
        bool Cancel(string id, Guid? employeeid);
        List<OrderModel> GetPending(Guid? employeeid);
        OrderModel GetDataByID(string id);
    }
}
