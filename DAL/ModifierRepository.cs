using DAL.Helper;
using model;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ModifierRepository : IModifierRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public ModifierRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;

        public ModifierModel GetDataByID(string id) =>
            _dbHelper.QueryFirstOrDefault<ModifierModel>("sp_sltmodifierwaiter",
                new { modifierid = id }, CommandType.StoredProcedure);
    }
}
