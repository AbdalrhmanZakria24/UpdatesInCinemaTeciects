using System.ComponentModel.DataAnnotations;

namespace UpdatesInCinemaTeciects.ViewModel
{
    public class FrogetPasswordVm
    {
        [Required(ErrorMessage ="Enter Your Email Or UserName")]
        public string UserNameOrEmail {  get; set; }=string.Empty;
    }
}
