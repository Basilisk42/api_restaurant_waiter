using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public partial interface IItemRepository
    {
        List<Menu_ItemModel> GetDataAll();
        Menu_ItemModel GetDatabyID(string id);
    }
}
