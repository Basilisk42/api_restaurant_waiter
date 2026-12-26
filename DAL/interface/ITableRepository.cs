using model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public partial interface ITableRepository
    {
        List<TableModel> GetDataAll();
        TableModel GetById(string Id);
    }
}