using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Villa_Project.Identity;
using Villa_Project.Models;

namespace Villa_Project.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;


        public AccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IEmailSender emailSender, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    return NotFound();
                }

                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.IsPersistent, true);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            return View(model);
        }
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser();

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.UserName = model.UserName;
                user.Email = model.Email;

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                    string actiomUrl = "https://localhost:5018";

                    string callbackUrl = Url.Action("ConfirmEmail", "Account", new { token = token, userId = user.Id });

                    string activateUrl = $"{actiomUrl}{callbackUrl}";

                    var body = $"Hesabınızı onaylamak için lütfen <a href={activateUrl} target='_blank'>linkine</a> tıklayınız";

                    await _emailSender.SendEmailAsync(user.Email, "Hesap onayı", body);


                    if (result.Errors.Count() > 0)
                    {
                        result.Errors.ToList().ForEach(i => ModelState.AddModelError("", i.Description));
                        return View(model);
                    }

                    TempData["message"] = "Lütfen email adresinize gönderilen doğrulama linki ile hesabınızı doğrulayınız";
                    return RedirectToAction("Login");
                }
                return View(model);
            }
            return View(model);
        }
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if(userId == null || token == null)
            {
                return BadRequest();
            }

            var user = await _userManager.FindByIdAsync(userId);

            if(user == null)
            {
                return NotFound();
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                if(!await _roleManager.RoleExistsAsync("customer"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("customer"));
                }

                await _userManager.AddToRoleAsync(user, "customer");

                TempData["message"] = "Üyelik başarılı giriş yapabilirsin";
                return RedirectToAction("Login");

            }

            TempData["error"] = "Üyelik onaylanmadı";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }

}
