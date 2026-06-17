namespace Variant3.DBModel
{
    public partial class Punkti_vidachi
    {
        public string AddressDisplay
        {
            get
            {
                var city = Streets?.Citys?.Name ?? string.Empty;
                var street = Streets?.Name ?? string.Empty;
                var house = Number_house?.ToString() ?? string.Empty;
                var index = Punkt_index?.ToString() ?? string.Empty;

                return $"{city}, {street}, д. {house}, индекс {index}".Trim(' ', ',');
            }
        }
    }
}
