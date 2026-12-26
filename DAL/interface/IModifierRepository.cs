using Model;

namespace DAL
{
    public partial interface IModifierRepository
    {
        ModifierModel GetDataByID(string id);
    }
}

