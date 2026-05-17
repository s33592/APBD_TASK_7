using System.ComponentModel.DataAnnotations;

namespace TASK_7.Models
{
    public class ComponentManufacturer
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(30)]
        public string Abbreviation { get; set; } = string.Empty;

        [MaxLength(300)]
        public string FullName { get; set; } = string.Empty;

        public DateOnly FoundationDate { get; set; }

        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}
