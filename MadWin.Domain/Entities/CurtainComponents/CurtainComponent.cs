using MadWin.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;


namespace MadWin.Domain.Entities.CurtainComponents
{
    public class CurtainComponent:BaseEntity
    {
        [Display(Name="عنوان")]
        public string Name { get; set; }
        [Display(Name = "قیمت")]
        public decimal Cost { get; set; }


        public virtual List<CurtainComponentDetail> CurtainComponentDetails { get; set; }


    }
}
