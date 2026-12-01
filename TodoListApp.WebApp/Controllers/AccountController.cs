using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models.Account;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Handles user authentication.
/// </summary>
[Authorize]
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "MVC discovers public controller classes.")]
public sealed class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> signInManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountController"/> class.
    /// </summary>
    /// <param name="signInManager">The Identity sign-in manager.</param>
    public AccountController(SignInManager<IdentityUser> signInManager)
    {
        this.signInManager = signInManager;
    }

    /// <summary>
    /// Displays the login form.
    /// </summary>
    /// <param name="returnUrl">The destination after successful login.</param>
    /// <returns>The login view.</returns>
    [SuppressMessage(
        "Design",
        "CA1054:URI-like parameters should not be strings",
        Justification = "MVC binds and validates local return URLs using string-based APIs.")]
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        var model = new LoginViewModel
        {
            ReturnUrl = this.Url.IsLocalUrl(returnUrl) ? returnUrl : null,
        };

        return this.View(model);
    }

    /// <summary>
    /// Validates credentials and signs the user in.
    /// </summary>
    /// <param name="model">The submitted login information.</param>
    /// <returns>A local redirect or the login view with validation errors.</returns>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Login")]
    public async Task<IActionResult> LoginAsync(LoginViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (!this.ModelState.IsValid)
        {
            return this.View("Login", model);
        }

        var user = await this.signInManager.UserManager
            .FindByEmailAsync(model.Email.Trim());

        if (user is not null)
        {
            var result = await this.signInManager.PasswordSignInAsync(
                user,
                model.Password,
                isPersistent: false,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (this.Url.IsLocalUrl(model.ReturnUrl))
                {
                    return this.LocalRedirect(model.ReturnUrl!);
                }

                return this.RedirectToAction("Index", "Home");
            }
        }

        this.ModelState.AddModelError(
            string.Empty,
            "Unable to sign in. Check your credentials and try again.");

        return this.View("Login", model);
    }

    /// <summary>
    /// Signs the current user out.
    /// </summary>
    /// <returns>A redirect to the home page.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Logout")]
    public async Task<IActionResult> LogoutAsync()
    {
        await this.signInManager.SignOutAsync();

        return this.RedirectToAction("Index", "Home");
    }
}
