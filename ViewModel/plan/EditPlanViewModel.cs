using System.ComponentModel.DataAnnotations;

namespace MVC_02.ViewModel.plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required (ErrorMessage = "Description is Required")]
        public string Description { get; set; }
        [Display(Name ="Price(EPG)")]
        public decimal Price { get; set; }
        [Range (1,365 , ErrorMessage ="Range Must be between 1 and 365")]
        public int DurationDays { get; set; }
    }
}
