using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.AccountViewModels;
using GymManagementSystemDAL.Entites;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemBLL.Services.Classes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public ApplicationUser? ValidateUsers(LoginViewModel loginVM)
        {
            var User = _userManager.FindByEmailAsync(loginVM.Email).Result;
            if (User is null) return null;
            var IsPassValid = _userManager.CheckPasswordAsync(User, loginVM.Password).Result;
            return IsPassValid ? User : null;
        }
    }
}
