using DAL;
using Model;

namespace BBL
{
    public partial class EmployeeBusiness : IEmployeeBusiness
    {
        private IEmployeeRepository _res;
        public EmployeeBusiness(IEmployeeRepository EmployeesGroupRes)
        {
            _res = EmployeesGroupRes;
        }
        
        public EmployeeModel GetById(string id)
        {
            return _res.GetById(id);
        }
    }
}
