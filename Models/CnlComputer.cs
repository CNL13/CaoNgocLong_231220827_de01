using System.ComponentModel.DataAnnotations;

namespace CaoNgocLong_231220827_de01.Models
{
    public class CnlComputer
    {
        [Key]  
        public int cnlId { get; set; } 
        [Required(ErrorMessage ="khong duoc de trong")]
        public string cnlName { get; set; }

        [Range(100,5000, ErrorMessage ="gia tu 100 den 5000")]
        public decimal cnlPrice { get; set; }

        [Display(Name ="Con hang")]
        public bool cnlStatus { get; set; }

        [Required(ErrorMessage ="khong duoc de trong")]
        [RegularExpression(@".+\.(jpg|png|gif|tiff)$", ErrorMessage =" anh sai dinh dang")]
        public string cnlImage { get; set; }    
    }
}
