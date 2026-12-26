using DAL;
using model;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public partial class ItemBusiness:IItemBusiness
    {
        private IItemRepository _res;
        public ItemBusiness(IItemRepository ItemsGroupRes)
        {
            _res = ItemsGroupRes;
        }
        public List<Menu_ItemModel> GetDataAll()
        {
            return _res.GetDataAll();
        }   
        public Menu_ItemModel GetDataByID(string id)
        {
            return _res.GetDatabyID(id);
        }
    }
}
