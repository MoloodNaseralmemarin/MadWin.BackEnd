using MadWin.Domain.Entities.Common;

namespace MadWin.Domain.Entities.Advices
{
    public class AdviceModel:BaseEntity
    {
        public string Status { get; set; }
        public string ReturnId { get; set; }
        public string Message { get; set; }
    }
}
