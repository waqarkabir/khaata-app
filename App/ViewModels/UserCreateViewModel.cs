using System.ComponentModel.DataAnnotations;

namespace App.ViewModels
{
    public record UserCreateViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public decimal? CurrentBalance { get; set; }
        public string Username { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [Required(ErrorMessage = "{0} is required")]
        [StringLength(25, ErrorMessage = "{0} must be {2} - {1} characters", MinimumLength = 8)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "{0} is required")]
        [StringLength(25, ErrorMessage = "{0} must be {2} - {1} characters", MinimumLength = 8)]
        [Compare("Password", ErrorMessage = "Password must match")]
        public string ConfirmPassword { get; set; }

        public decimal GrandBalance { get; set; }
        public bool IsActive { get; set; }
    }
}
