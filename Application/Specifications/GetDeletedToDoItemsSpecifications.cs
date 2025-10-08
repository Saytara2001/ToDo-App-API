using Domain.Entities;
using Domain.Specification;

namespace Application.Specifications
{
    public class GetDeletedToDoItemsSpecifications : Specification<TodoItem>
    {
        public GetDeletedToDoItemsSpecifications(int page = 1, int pageSize = 10, string? searchTerm = null, bool? isCompleted = null)
        {
            AddCriteria(t => t.IsDeleted);
            if (isCompleted is not null)
            {
                AddCriteria(t => t.IsCompleted == isCompleted);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                string searchTermLower = searchTerm.ToLower();
                AddCriteria(t => t.Title.ToLower().Contains(searchTermLower) ||
                 (!string.IsNullOrEmpty(t.Description) && t.Description!.ToLower().Contains(searchTermLower)));

            }
            ApplyPaging(pageSize, page);
        }
    }
}
