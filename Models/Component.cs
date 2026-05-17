using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TASK_7.Models
{
    public class Component
    {
        [Key]
        [MaxLength(10)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(300)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        int ComponentManufacturersId { get; set; }

        [ForeignKey(nameof(ComponentManufacturersId))]
        public ComponentManufacturer ComponentManufacturer { get; set; }
        int ComponentTypesId { get; set; }
        
        [ForeignKey(nameof(ComponentTypesId))]
        public ComponentType ComponentType { get; set; }

        ICollection<PCComponent> PCComponents = new List<PCComponent>();

    }
}
