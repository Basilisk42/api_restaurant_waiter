using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public EmployeeRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
       
        public EmployeeModel GetById(string id)=>
            _dbHelper.QueryFirstOrDefault<EmployeeModel>("sp_sltemployeedetail",
                new { employeeid = id }, CommandType.StoredProcedure);
    }
}
