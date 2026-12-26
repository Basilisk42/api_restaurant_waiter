using Model;

namespace BBL
{
    public partial interface IEmployeeBusiness
    {
        EmployeeModel GetById(string id);
    }
}
