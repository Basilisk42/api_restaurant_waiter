using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public partial interface IItemBusiness
    {
        List<Menu_ItemModel> GetDataAll();
        Menu_ItemModel GetDataByID(string id);
    }
}
