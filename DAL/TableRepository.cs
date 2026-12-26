using DAL.Helper;
using model;
using Model;
using System.Data;
namespace DAL
{
    public class TableRepository: ITableRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public TableRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<TableModel> GetDataAll() =>
            _dbHelper.Query<TableModel>("sp_slttable",
                commandType: CommandType.StoredProcedure).ToList();
        public TableModel GetById(string id) =>
            _dbHelper.QueryFirstOrDefault<TableModel>("sp_slttabledetail",
                new { tableid = id }, CommandType.StoredProcedure);
    }
}
