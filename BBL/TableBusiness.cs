using DAL;
using model;
using Model;

namespace BBL
{
    public partial class TableBusiness : ITableBusiness
    {
        private ITableRepository _res;
        public TableBusiness(ITableRepository TablesGroupRes)
        {
            _res = TablesGroupRes;
        }
        public List<TableModel> GetDataAll()
        {
            return _res.GetDataAll();
        }
        public TableModel GetById(string id)
        {
            return _res.GetById(id);
        }
    }
}
