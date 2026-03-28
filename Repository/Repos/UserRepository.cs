using Cms.Data;
using Lmms.Models;
using Lmms.View_Models;
using Microsoft.AspNetCore.Identity;
using mvc1.View_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repos
{
    public class UserRepository:BaseRepository<ApplicationUser>
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        public UserRepository(AppDBContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : base(context)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
     
        public async Task<IdentityResult> Register(RegisterVM viewModel)
        {
            ApplicationUser user = new ApplicationUser
            {
                FullName = viewModel.FullName,
                UserName = viewModel.Email,
                Email = viewModel.Email,
            };

            IdentityResult res = await userManager.CreateAsync(user, viewModel.Password);
            return res;
        }
        public async Task<SignInResult> Login(LoginVM viewModel)
        {
            var user = await userManager.FindByEmailAsync(viewModel.Email);
            if (user != null)
            {
                SignInResult res = await signInManager
                    .PasswordSignInAsync(user, viewModel.Password, viewModel.RememberMe, true);
                return res;
            }
            else
                return new SignInResult();

        }
        public async Task Logout()
        {
            await signInManager.SignOutAsync();
        }

    }
}
