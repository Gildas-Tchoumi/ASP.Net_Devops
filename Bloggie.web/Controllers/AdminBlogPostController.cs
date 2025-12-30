using Microsoft.AspNetCore.Mvc;

namespace Bloggie.web.Controllers
{
	public class AdminBlogPostController : Controller
	{
		public IActionResult Add()
		{
			return View();
		}

		public IActionResult List()
		{
			return View();
		}
	}
}
