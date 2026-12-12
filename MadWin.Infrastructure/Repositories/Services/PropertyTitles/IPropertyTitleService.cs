using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MadWin.Domain.DTOs.PropertyTitles;

namespace MadWin.Infrastructure.Repositories.Services.PropertyTitles
{
    public interface IPropertyTitleService
    {
        PropertyTitleForAdminViewModel GetPropertyTitle(int pageId = 1, string title = "");
    }
}
