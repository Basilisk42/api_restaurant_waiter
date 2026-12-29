using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private sealed class OrderItems
        {
            public Guid orderid { get; set; }
            public Guid? tableid { get; set; }
            public string ordertype { get; set; }
            public string orderstatus { get; set; }
            public DateTime? createdat { get; set; }
            public DateTime? finishedat { get; set; }
            public Guid? employeeid { get; set; }
            public string listjson_orderitems { get; set; }
        }
        public OrderRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public Guid Create(OrderModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createorder",
        new
        {
            model.tableid,
            model.ordertype,
            model.employeeid,
            listjson_orderitems = model.listjson_orderitems == null
                ? null
                : MessageConvert.SerializeObject(model.listjson_orderitems)
        },
        CommandType.StoredProcedure);
        public bool Update(OrderModel model)
        {
            _dbHelper.Execute("sp_updateorder", new
            {
                model.orderid,
                model.tableid,
                model.ordertype,
                model.employeeid,
                listjson_orderitems = model.listjson_orderitems == null
                    ? null
                    : MessageConvert.SerializeObject(model.listjson_orderitems)
            }, CommandType.StoredProcedure);
            return true;
        }
        public bool Cancel(string id, Guid? employeeid)
        {
            _dbHelper.Execute("sp_cancelorder",
                new { orderid = id, employeeid }, CommandType.StoredProcedure);
            return true;
        }
        public List<OrderModel> GetPending(Guid? employeeid) =>
            _dbHelper.Query<OrderItems>("sp_sltorderpending",
                new { employeeid }, CommandType.StoredProcedure)
                .Select(row => ToModel(row)).ToList();
        public List<OrderModel> GetHistory(Guid employeeid, DateTime? fromdate, DateTime? todate, string? orderstatus) =>
            _dbHelper.Query<OrderItems>("sp_sltorderhistory",
                new { employeeid, fromdate, todate, orderstatus }, CommandType.StoredProcedure)
                .Select(row => ToModel(row)).ToList();
        public OrderModel GetDataByID(string id)
        {
            var row = _dbHelper.QueryFirstOrDefault<OrderItems>("sp_sltorderdetail",
                new { orderid = id }, CommandType.StoredProcedure);
            return ToModel(row);
        }
        private static OrderModel ToModel(OrderItems row)
        {
            if (row == null) return null;
            return new OrderModel
            {
                orderid = row.orderid,
                tableid = row.tableid,
                ordertype = row.ordertype,
                orderstatus = row.orderstatus,
                createdat = row.createdat,
                finishedat = row.finishedat,
                employeeid = row.employeeid,
                listjson_orderitems = string.IsNullOrWhiteSpace(row.listjson_orderitems)
                    ? null
                    : row.listjson_orderitems.DeserializeObject<List<Order_ItemModel>>()
            };
        }
    }
}
