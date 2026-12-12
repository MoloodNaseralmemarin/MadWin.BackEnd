using MadWin.Domain.Entities.Products;
using MadWin.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;


namespace MadWin.Domain.Entities.Products
{
    public class UserProduct
    {
        [Key]
        public int userProductId { get; set; }
        public int userId { get; set; }
        public int productId { get; set; }


        public Product Product { get; set; }
        public User User { get; set; }
    }
}
