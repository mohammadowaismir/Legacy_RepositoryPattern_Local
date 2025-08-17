using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using ModelLayer;

namespace DataLayer
{
    public  class Repository : IRepository
    {
        readonly AppDbContext dbContext;


        public Repository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        public IQueryable<T> GetAll<T>() where T : class
        {
            return dbContext.Set<T>();
        }


        public T GetById<T>(Guid id) where T : class
        {

            return dbContext.Set<T>().Find(id);
        }


        public void Add<T>(T model) where T : class
        {
            dbContext.Set<T>().Add(model);
        }


        public long GetCount<T>() where T : class
        {
            return dbContext.Set<T>().Count();

        }


        public void Delete<T>(Guid id) where T : class, IRootModel, new()
        {
            dbContext.Entry<T>(new T { Id = id }).State = EntityState.Deleted;
        }


        public void DeleteRange<T>(List<Guid> ids) where T : class, IRootModel, new()
        {
            var list = new List<T>();
            ids.ForEach(x => list.Add(new T { Id = x }));
            dbContext.Set<T>().RemoveRange(list);
        }


        public void Update<T>(T model) where T : class
        {
            dbContext.Entry(model).State = EntityState.Modified;
        }


        public IQueryable<T> FindBy<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class
        {
            return dbContext.Set<T>().Where(predicate);
        }


        public bool IsExist<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class
        {
            return dbContext.Set<T>().Any(predicate);
        }


        public void AddList<T>(IEnumerable<T> obj) where T : class
        {
            dbContext.Set<T>().AddRange(obj);
        }


        public int Save()
        {
            return dbContext.SaveChanges();
        }


        public int AddAndSave<T>(T model) where T : class
        {
            dbContext.Set<T>().Add(model);
            return dbContext.SaveChanges();
        }


        public int UpdateAndSave<T>(T model) where T : class
        {
            dbContext.Entry(model).State = EntityState.Modified;

            return dbContext.SaveChanges();
        }


        public int DeleteAndSave<T>(Guid id) where T : class, IRootModel, new()
        {
            dbContext.Entry(new T { Id = id }).State = EntityState.Deleted;
            return dbContext.SaveChanges();
        }


        public IDbContextTransaction BeginTransaction()
        {
            return dbContext.Database.BeginTransaction();
        }


        public int PartialUpdate<T>(T model, params string[] properties)
        {
            foreach (var property in properties)
            {
                dbContext.Entry(model).Property(property).EntityEntry.State = EntityState.Modified;
            }

            return Save();
        }



        #region Async Versions

        public async Task<int> SaveAsync()
        {
            return await dbContext.SaveChangesAsync();
        }


        public async Task<int> AddAndSaveAsync<T>(T model) where T : class
        {
            dbContext.Set<T>().Add(model);
            return await SaveAsync();
        }


        public async Task<int> UpdateAndSaveAsync<T>(T model) where T : class
        {
            dbContext.Entry(model).State = EntityState.Modified;
            return await SaveAsync();
        }


        public async Task<int> DeleteAndSaveAsync<T>(Guid id) where T : class, IRootModel, new()
        {
            dbContext.Entry(new T { Id = id }).State = EntityState.Deleted;
            return await SaveAsync();
        }

        public T FirstOrDefault<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            return dbContext.Set<T>().FirstOrDefault(predicate);
        }

        #endregion Async Versions


        public int ExecuteQuery(string query, params object[] parameters)
        {
            return dbContext.Database.ExecuteSqlRaw(query, parameters);
        }

        public IQueryable<T> FromQuery<T>(string sql, params object[] parameters) where T : class
        {
            return dbContext.SqlQuery<T>(sql, parameters);
        }


        public T GetObject<T>(string sql, params object[] parameters) where T : class
        {
            return dbContext.SqlQuery<T>(sql, parameters).FirstOrDefault();
        }


        public T ExecuteScalar<T>(string query, params object[] parameters)
        {
            var result = dbContext.SqlQuery<SingleValue<T>>(query, parameters)?.FirstOrDefault() ?? new SingleValue<T>();
            return result.Value;
        }


        public void Upsert<T>(T model) where T : class, IRootModel, new()
        {
            if (IsExist<T>(x => x.Id == model.Id))
                dbContext.Entry(model).State = EntityState.Modified;
            else
                dbContext.Set<T>().Add(model);
        }


        public int UpsertAndSave<T>(T model) where T : class, IRootModel, new()
        {
            Upsert(model);
            return dbContext.SaveChanges();
        }

    }


    public static class EFExtensions
    {
        public static IQueryable<T> IncludeNav<T, TProperty>(this IQueryable<T> query, Expression<Func<T, TProperty>> expression) where T : class
        {
            return query.Include(expression);
        }


        public static IQueryable<T> IncludeNav<T>(this IQueryable<T> query, params string[] navProperties) where T : class
        {
            foreach (var navProperty in navProperties)
                query = query.Include(navProperty);
            return query;
        }

        public static IQueryable<T> SqlQuery<T>(this DbContext db, string sql, params object[] parameters) where T : class
        {
            ContextForQueryType<T> db2 = new(db.Database.GetDbConnection());
            return db2.Set<T>().FromSqlRaw(sql, parameters);
        }
    }
   
    
    public class ContextForQueryType<T> : DbContext where T : class
    {
        private readonly DbConnection connection;

        public ContextForQueryType(DbConnection connection)
        {
            this.connection = connection;
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connection, options => options.EnableRetryOnFailure());

            base.OnConfiguring(optionsBuilder);
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<T>().HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }
}
