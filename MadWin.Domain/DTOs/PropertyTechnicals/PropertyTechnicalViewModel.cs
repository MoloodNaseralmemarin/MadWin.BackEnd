using MadWin.Domain.Entities.Properties;

namespace MadWin.Domain.DTOs.PropertyTechnicals
{
    public class PropertyTechnicalForAdminViewModel
    { 
        public List<PropertyTechnical> PropertyTechnicals { get; set; }
        public int CurrentPage { get; set; }
        public int PageCount { get; set; }
    }
}
