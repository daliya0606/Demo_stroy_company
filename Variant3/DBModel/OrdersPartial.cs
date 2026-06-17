using System.Linq;

namespace Variant3.DBModel
{
    public partial class Orders
    {
        public string ArticulesDisplay
        {
            get
            {
                if (Order_sostav == null || !Order_sostav.Any())
                    return string.Empty;

                return string.Join(", ", Order_sostav
                    .Where(s => s.Products != null && !string.IsNullOrEmpty(s.Products.Articule))
                    .Select(s => s.Products.Articule));
            }
        }

        public string AddressDisplay
        {
            get
            {
                if (Punkti_vidachi == null)
                    return string.Empty;

                return Punkti_vidachi.AddressDisplay;
            }
        }
    }
}
