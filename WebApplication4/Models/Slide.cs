using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication4.Models.Base;


namespace WebApplication4.Models
{
    public class Slide : BaseEntity
    {
        [MaxLength(30, ErrorMessage ="30 simvoldan cox istifade etmek olmaz")]
     
        public string Name { get; set; }
        public string Job { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        public IFormFile Photo { get; set; }    
      

    }
}
