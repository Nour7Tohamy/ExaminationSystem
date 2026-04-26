namespace ExaminationSystem.Repository.Classes
{
    public class GeneralRepository<T> : IGeneralRepository<T> where T : BaseModel
    {
        protected readonly ApplicationDbContext _db;
        protected readonly DbSet<T> _dbset;

        public GeneralRepository(ApplicationDbContext db)
        {
            _db = db;
            _dbset = db.Set<T>();
        }

        public IQueryable<T> GetAll()
            => _dbset.Where(e => !e.IsDeleted);

        public IQueryable<T> GetAllByExpression(Expression<Func<T, bool>> expression)
            => GetAll().Where(expression);

        public async Task<T?> GetByIdAsNoTracking(int id)
            => await _dbset.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

        public IQueryable<T> GetByIdAsNoTrackingQuery(int id)
            => _dbset.AsNoTracking().Where(e => e.Id == id && !e.IsDeleted);

        public async Task<T?> GetByIdAsTracking(int id)
            => await _dbset.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

        public async Task<IEnumerable<T>> FindAsNoTracking(Expression<Func<T, bool>> predicate)
            => await _dbset.Where(predicate).AsNoTracking().ToListAsync();

        public async Task<T?> FindAsTracking(Expression<Func<T, bool>> predicate)
            => await _dbset.FirstOrDefaultAsync(predicate);

        public void Add(T entity)
            => _dbset.Add(entity);

        public void HardDelete(T entity)
            => _dbset.Remove(entity);

        public void SoftDelete(T entity)
        {
            entity.IsDeleted = true;
            _dbset.Update(entity);
        }

        public void Update(T entity)
            => _dbset.Update(entity);

        public void UpdateProperties<TProperty>(T entity, params Expression<Func<T, TProperty>>[] properties)
        {
            var entry = _db.Entry(entity);
            if (entry.State == EntityState.Detached)
                _db.Attach(entity);
            foreach (var prop in properties)
                entry.Property(prop).IsModified = true;
        }
    }
}