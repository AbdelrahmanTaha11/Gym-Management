using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.ViewModels.AccountViewModel
{
    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
