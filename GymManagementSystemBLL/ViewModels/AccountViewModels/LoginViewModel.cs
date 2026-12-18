using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemBLL.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email IS Required !")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password IS Required !")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;


        public bool RememberMe { get; set; }
    }
}
