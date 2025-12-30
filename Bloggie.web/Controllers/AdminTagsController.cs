using Bloggie.web.Data;
using Bloggie.web.Models.Domain;
using Bloggie.web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bloggie.web.Controllers
{
	public class AdminTagsController : Controller
	{
		private readonly ITagRepositorie _tagRepositorie;

		public AdminTagsController(ITagRepositorie tagRepositorie)
		{
			this._tagRepositorie = tagRepositorie;
		}
		[HttpGet]
		public IActionResult Add()
		{
			return View();
		}

		[HttpPost]
		//recuperation de donnees du formulaire apres soumission
		//public IActionResult StoreTag() 
		//{ 
		//	var name = Request.Form["name"];
		//	var displayname = Request.Form["DisplayName"];

		//	return View("Add");
		//}

		//Model Binding
		public async Task<IActionResult> StoreTag(Tag tags)
		{
			await _tagRepositorie.AddAsync(tags);
			return RedirectToAction("List");
		}

		[HttpGet]
		public async Task<IActionResult> List()
		{
			var tag = await _tagRepositorie.GetAllAsync();
			return View(tag);
		}

		public async Task<IActionResult> Edit(Guid id)
		{
			var tag = await _tagRepositorie.GetAsync(id);
			return View(tag);
		}

		[HttpPost]
		public async Task<IActionResult> Edit(Tag tag)
		{
			await _tagRepositorie.UpdateAsync(tag);
			return RedirectToAction("List");
		}

		public async Task<IActionResult> Delete(Guid id)
		{
			var tag = await _tagRepositorie.GetAsync(id);
			return View(tag);
		}

		[HttpPost]
		public async Task<IActionResult> Delete(Tag tag)
		{
			await _tagRepositorie.DeleteAsync(tag);
			return RedirectToAction("List");
		}
	}
}
