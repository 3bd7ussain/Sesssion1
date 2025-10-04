using System.ComponentModel.DataAnnotations;

namespace Sesssion1.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]//for databasse
        [MinLength (3)]//for C#
        [MaxLength (15)]//for database, C#
        public string Name { get; set; }

        public String Description { get; set; }

    }
}
