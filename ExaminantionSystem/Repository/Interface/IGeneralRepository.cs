namespace ExaminationSystem.Repository.Interface
{
    public interface IGeneralRepository<T> where T : BaseModel
    {
        IQueryable<T> GetAll();
        IQueryable<T> GetAllByExpression(Expression<Func<T, bool>> expression);
        IQueryable<T> GetByIdAsNoTrackingQuery(int id);
        Task<T?> GetByIdAsNoTracking(int id);
        Task<T?> GetByIdAsTracking(int id);
        Task<IEnumerable<T>> FindAsNoTracking(Expression<Func<T, bool>> predicate);
        Task<T?> FindAsTracking(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void HardDelete(T entity);
        void SoftDelete(T entity);
        void Update(T entity);
        void UpdateProperties<TProperty>(T entity, params Expression<Func<T, TProperty>>[] properties);
    }
}