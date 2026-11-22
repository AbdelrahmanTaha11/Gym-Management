using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagement.BLL.ViewModels.MemberShipViewModel;

    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Please select a member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required(ErrorMessage = "Please select a plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
    }
