//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace mvc1.View_Models
//{
//    public class RegisterVM
//    {
//        [Required, MaxLength(100)]
//        public string FullName { get; set; }

//        [Required, EmailAddress]
//        public string Email { get; set; }

//        [Required, Column(TypeName = "Password")]
//        public string Password { get; set; }

//        [Required, Column(TypeName = "Password"), Compare("Password", ErrorMessage = "Passwords do not match")]
//        public string ConfirmPassword { get; set; }
//    }
//}
