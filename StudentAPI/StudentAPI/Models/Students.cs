using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Students
    {
        [Required]
        public string ID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Age {  get; set; }

        [Required]
        public string className {  get; set; }
        public bool Graduate { get; set; }
    }
}
