using MadWin.Domain.Entities.Properties;

namespace MadWin.Domain.DTOs.PropertyTitles
{
    public class PropertyTitleForAdminViewModel
    {
        public List<PropertyTitle> PropertyTitles { get; set; }
        public int CurrentPage { get; set; }
        public int PageCount { get; set; }
    }
}
