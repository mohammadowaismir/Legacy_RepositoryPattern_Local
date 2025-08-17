using Microsoft.EntityFrameworkCore.Storage;
using SharedLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    [ScopedService(typeof(Repository))]
    public interface IRepository
    {
        void Add<T>(T model) where T : class;


        IQueryable<T> GetAll<T>() where T : class;


        T GetById<T>(Guid id) where T : class;


        void Delete<T>(Guid id) where T : class, IRootModel, new();


        void DeleteRange<T>(List<Guid> ids) where T : class, IRootModel, new();


        void Update<T>(T model) where T : class;


        IQueryable<T> FindBy<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class;


        T FirstOrDefault<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class;


        long GetCount<T>() where T : class;


        void AddList<T>(IEnumerable<T> obj) where T : class;


        bool IsExist<T>(System.Linq.Expressions.Expression<Func<T, bool>> predicate) where T : class;


        int Save();


        int AddAndSave<T>(T model) where T : class;


        int UpdateAndSave<T>(T model) where T : class;


        int PartialUpdate<T>(T model, params string[] properties);


        int DeleteAndSave<T>(Guid id) where T : class, IRootModel, new();


        IDbContextTransaction BeginTransaction();


        Task<int> DeleteAndSaveAsync<T>(Guid id) where T : class, IRootModel, new();


        Task<int> UpdateAndSaveAsync<T>(T model) where T : class;


        Task<int> AddAndSaveAsync<T>(T model) where T : class;


        Task<int> SaveAsync();


        IQueryable<T> FromQuery<T>(string sql, params object[] parameters) where T : class;


        T GetObject<T>(string sql, params object[] parameters) where T : class;


        int ExecuteQuery(string query, params object[] parameters);


        public T ExecuteScalar<T>(string query, params object[] parameters);


        void Upsert<T>(T model) where T : class, IRootModel, new();


        int UpsertAndSave<T>(T model) where T : class, IRootModel, new();

    }
}
