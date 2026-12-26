using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Model;

namespace BBL
{
    public partial class ModifierBusiness : IModifierBusiness
    {
        private IModifierRepository _res;
        public ModifierBusiness(IModifierRepository res)
        {
            _res = res;
        }
        public ModifierModel GetDatabyID(string id)
        {
            return _res.GetDataByID(id);
        }
    }
}
