using Microsoft.AspNetCore.Mvc;
using Mod2_ITimeProvider.Services;

namespace Mod2_ITimeProvider.Controllers
{
    public class TimeController : Controller
    {
        private readonly ITimeProvider _timeProvider;

        public TimeController(ITimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }

        public IActionResult Index() 
        {
            var currentTime = _timeProvider.Now;
            ViewData["Message"] = $"The current time is : {currentTime}";
            return View();
        }
    }
}
