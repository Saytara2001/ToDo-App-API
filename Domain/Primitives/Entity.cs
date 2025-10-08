
namespace Domain.Primitives
{
    public abstract class Entity<TKey> 
    {
        public TKey Id { get; init; }
        protected Entity() { }
        protected Entity(TKey id)
        {
            Id = id;
        }
    }
}
