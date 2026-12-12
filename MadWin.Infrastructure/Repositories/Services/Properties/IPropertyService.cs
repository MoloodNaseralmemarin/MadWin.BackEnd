using MadWin.Domain.DTOs.Properties;

namespace MadWin.Infrastructure.Repositories.Services.Properties
{
   public interface IPropertyService
    {
        PropertyForAdminViewModel GetProperty(int pageId = 1, string title = "");
    }
}
