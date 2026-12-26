using Model;

namespace DAL
{
    public partial interface IEmployeeRepository
    {
        EmployeeModel GetById(string id);
    }
}
