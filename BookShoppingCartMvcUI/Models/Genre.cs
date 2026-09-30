using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookShoppingCartMvcUI.Models
{
    [Table("Genre")]
    public class Genre
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string GenreName { get; set; }
        [Required]
        public List<Book> Books { get; set; }
    }
}
