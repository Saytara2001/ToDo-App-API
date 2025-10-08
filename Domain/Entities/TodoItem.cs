using Domain.Primitives;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class TodoItem : Entity<Guid>, IAuditableEntity, IDeleteEntities
    {
        private TodoItem() { }
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public bool IsCompleted { get; private set; }

        public DateTime CreatedOnUtc { get; init; }
        public DateTime? ModifiedOnUtc { get; private set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; private set; } 
        public DateTime? RestoredAtUtc { get; private set; } 

        [JsonIgnore]
        public bool ForceDelete { get; set; }
        public static TodoItem CreateTodoItem(
            string title, string? description, bool isCompleted = false)
        {
            return new TodoItem
            {
                Title = title,
                Description = description,
                IsCompleted = isCompleted
            };
        }

        public void SetTitle(string title)
            => Title = title;
        public void SetDescription(string description)
            => Description = description;
        public void ToggleItemStatus()
            => IsCompleted = !IsCompleted;
        public void MarkAsCompleted()
            => IsCompleted = true;
        public void MarkAsNotCompleted()
            => IsCompleted = false;
        public void SoftDelete()
            => IsDeleted = true;
        public void HardDelete()
            => ForceDelete = true;
        public void Restore()
            => IsDeleted = false;
    }
}
