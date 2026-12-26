using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using model;

namespace BBL
{
    public partial interface ITableBusiness
    {
        TableModel GetById(string id);
        List<TableModel> GetDataAll();
    }
}
