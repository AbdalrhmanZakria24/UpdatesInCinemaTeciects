using System.ComponentModel.DataAnnotations;

namespace UpdatesInCinemaTeciects.ViewModel
{
    public class ResetConfirmationEmailVM
    {
        [Required(ErrorMessage ="Enter Your Email Or UserName")]
        public string UserNameOrEmail {  get; set; }=string.Empty;
    }
}
