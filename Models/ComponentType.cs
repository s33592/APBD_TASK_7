using System.ComponentModel.DataAnnotations;

namespace TASK_7.Models
{
    public class ComponentType
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(30)]
        public string Abbreviation { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}
