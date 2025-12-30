using Bloggie.web.Models.Domain;

namespace Bloggie.web.Repositories
{
	public interface ITagRepositorie
	{
		//Recuperation de tous les tags
		Task<IEnumerable<Tag>> GetAllAsync();

		Task<Tag?> GetAsync(Guid id);

		Task<Tag> AddAsync(Tag tag);

		Task<Tag?> UpdateAsync(Tag tag);

		Task<Tag?> DeleteAsync(Tag tag);
	}
}
