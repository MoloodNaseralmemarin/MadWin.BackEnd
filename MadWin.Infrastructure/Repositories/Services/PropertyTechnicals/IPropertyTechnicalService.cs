using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MadWin.Domain.DTOs.PropertyTechnicals;

namespace MadWin.Infrastructure.Repositories.Services.PropertyTechnicals
{
    public interface IPropertyTechnicalService
    {
        PropertyTechnicalForAdminViewModel GetPropertyTechnical(int pageId = 1, string title = "", int topicId = 0);
    }
}
