using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TASK_7.Models
{
    public class PC
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "float(5)")]
        public float Weight { get; set; }

        public int Warranty { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

        public int Stock { get; set; }

        public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();

    }
}
