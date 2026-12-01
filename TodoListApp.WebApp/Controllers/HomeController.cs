using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Provides the application's home, privacy, and error pages.
/// </summary>
[SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "MVC requires public controllers for controller discovery.")]
public class HomeController : Controller
{
    /// <summary>
    /// Displays the home page.
    /// </summary>
    /// <returns>The home page view.</returns>
    [HttpGet]
    public IActionResult Index()
    {
        return this.View();
    }

    /// <summary>
    /// Displays the privacy page.
    /// </summary>
    /// <returns>The privacy page view.</returns>
    [HttpGet]
    public IActionResult Privacy()
    {
        return this.View();
    }

    /// <summary>
    /// Displays an error page containing the current request identifier.
    /// </summary>
    /// <returns>The error page view.</returns>
    [SuppressMessage(
        "Security",
        "CA5395:Miss HttpVerb attribute for action methods",
        Justification = "Exception handling re-executes requests using their original HTTP method.")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}
