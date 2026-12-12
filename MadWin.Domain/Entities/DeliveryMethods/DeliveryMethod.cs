using MadWin.Domain.Common;
using MadWin.Domain.Entities.Common;
using MadWin.Domain.Entities.Factors;
using MadWin.Domain.Entities.Orders;
using System.ComponentModel.DataAnnotations;

namespace MadWin.Domain.Entities.DeliveryMethods
{
    public class DeliveryMethod:BaseEntity
    {
        public DeliveryMethod()
        {
                
        }
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = ErrorMessage.Required)]
        [MaxLength(200, ErrorMessage = ErrorMessage.MaxLength)]
        public string Name { get; set; }
        public decimal Cost { get; set; }
         
        public List<Factor> Factors { get; set; }

        public List<Order> Orders { get; set; }


    }
}
