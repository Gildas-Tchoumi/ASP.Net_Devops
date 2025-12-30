using Azure;
using Bloggie.web.Data;
using Bloggie.web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bloggie.web.Repositories
{
	public class TagRepositorie : ITagRepositorie
	{
		private readonly BloggieDbContext _bloggieDbContext;

		public TagRepositorie(BloggieDbContext db)
		{
			_bloggieDbContext = db;
		}

		
		public async Task<Tag> AddAsync(Tag tag)
		{
			await _bloggieDbContext.Tags.AddAsync(tag);
			await _bloggieDbContext.SaveChangesAsync();
			return tag;
		}

		public async Task<Tag?> DeleteAsync(Tag tag)
		{
			_bloggieDbContext.Tags.Remove(tag);
			await _bloggieDbContext.SaveChangesAsync();
			return tag;
		}

		public async Task<IEnumerable<Tag>> GetAllAsync()
		{
			var listTag = await _bloggieDbContext.Tags.ToListAsync();
			return listTag;
		}

		public async Task<Tag?> GetAsync(Guid id)
		{
			var tag = await _bloggieDbContext.Tags.FirstOrDefaultAsync(t => t.Id == id);
			return tag;
		}

		public async Task<Tag?> UpdateAsync(Tag tag)
		{
			_bloggieDbContext.Tags.Update(tag);
			await _bloggieDbContext.SaveChangesAsync();
			return tag;
		}
	}
}
