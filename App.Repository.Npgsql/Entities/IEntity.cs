namespace App.Repository.Npgsql.Entities
{
    public interface IEntity<T>
    {
        public T Id { get; set; }
    }
}
