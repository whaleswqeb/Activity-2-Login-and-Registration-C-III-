using Microsoft.AspNetCore.Mvc;
using RegisterAndLoginApp.Filters;
using RegisterAndLoginApp.Models;

namespace RegisterAndLoginApp.Controllers
{
    public class UserController : Controller
    {
        private static UserCollection users = new UserCollection();

        // GET: /User/Index - Display Login Form
        public IActionResult Index()
        {
            return View();
        }

        // POST: /User/ProcessLogin - Handle Login Form Submission
        [HttpPost]
        public IActionResult ProcessLogin(LoginViewModel loginViewModel)
        {
            if (users.CheckCredentials(loginViewModel.Username, loginViewModel.Password))
            {
                var userData = users.GetUserByUsername(loginViewModel.Username);

                // Save the user data in the session
                string userJson = ServiceStack.Text.JsonSerializer.SerializeToString(userData);
                HttpContext.Session.SetString("User", userJson);

                return View("LoginSuccess", userData);
            }
            else
            {
                ViewBag.Username = loginViewModel.Username;
                return View("LoginFailure");
            }
        }

        // GET: /User/Register - Display Registration Form
        public IActionResult Register()
        {
            return View();
        }

        // POST: /User/ProcessRegistration - Handle Registration Form Submission
        [HttpPost]
        public IActionResult ProcessRegistration(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                // Create a new UserModel from the registration data
                var newUser = new UserModel
                {
                    Username = registerViewModel.Username,
                    PasswordHash = registerViewModel.Password,
                    Salt = "",
                    Groups = string.Join(", ", registerViewModel.Groups)
                };

                users.AddUser(newUser);

                return View("RegistrationSuccess", newUser);
            }

            return View("Register", registerViewModel);
        }

        // GET: /User/MembersOnly - Restricted page for logged-in users
        [SessionCheckFilter]
        public IActionResult MembersOnly()
        {
            var userJson = HttpContext.Session.GetString("User");
            if (!string.IsNullOrEmpty(userJson))
            {
                var user = ServiceStack.Text.JsonSerializer.DeserializeFromString<UserModel>(userJson);
                ViewBag.UserJson = userJson;
                return View("MembersOnly", user);
            }

            return RedirectToAction("Index");
        }

        // GET: /User/Logout - Clear Session and Redirect
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
