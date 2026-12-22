using HemCongratulations.Filters;
using Microsoft.AspNetCore.Mvc;

namespace HemCongratulations.Controllers
{
    /// <summary>Birthday and anniversary cards page.</summary>
    [Right("congratulations")]
    public class CongratulationsController : Controller
    {
        [HttpGet("Congratulations")]
        [HttpGet("Congratulations/Index")]
        public IActionResult Index() => View();
    }
}
