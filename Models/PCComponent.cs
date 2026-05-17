using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TASK_7.Models
{
    public class PCComponent
    {
        public int PCId { get; set; }

        [MaxLength(10)]
        [Column(TypeName = "char(10)")]
        public string ComponentCode { get; set; } = string.Empty;
        public int Amount { get; set; }

        [ForeignKey(nameof(PCId))]
        public PC PC { get; set; }

        [ForeignKey(nameof(ComponentCode))]
        public Component Component { get; set; }
    }
}
