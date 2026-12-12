using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace C48GYM_System_FrontRepo.ViewModels
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage = "Please select a member")]
        [Display(Name = "Member")]
        public int? MemberId { get; set; }

        [Required(ErrorMessage = "Please select a plan")]
        [Display(Name = "Plan")]
        public int? PlanId { get; set; }

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Members { get; set; } = new List<SelectListItem>();

        [BindNever]
        [ValidateNever]
        public IEnumerable<SelectListItem> Plans { get; set; } = new List<SelectListItem>();
    }
}
