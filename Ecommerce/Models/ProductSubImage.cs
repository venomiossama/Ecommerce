using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace Ecommerce.Models
{
    [PrimaryKey(nameof(ProductId), nameof(Img))]

    public class ProductSubImage
    {
        public string Img { get; set; }
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
    }
}
