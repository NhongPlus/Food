using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFood.Irepository;
using WebFood.Model.Entities;

namespace WebFood.Repository
{
	public class GenericRepository<T> : IGenericRepository<T> where T : class
	{
		private readonly ShopFoodContext _context;
		private readonly DbSet<T> _entities;
		public GenericRepository()
		{
			_context = new ShopFoodContext();
			_entities = _context.Set<T>();
		}
		public GenericRepository(ShopFoodContext context)
		{
			_context = context;
			_entities = _context.Set<T>();
		}
		public IEnumerable<T> GetAll()
		{
			return _entities.AsEnumerable().ToList();
		}
		public T GetById(int id)
		{
			return _entities.Find(id);
		}
		public int Insert(T entity)
		{
			_entities.Add(entity);
			return _context.SaveChanges();
		}
		public int Update(T entity)
		{
			_entities.Update(entity);
			return _context.SaveChanges();
		}
		public int Delete(int id)
		{
			var entity = _entities.Find(id);
			_entities.Remove(entity);
			return _context.SaveChanges();
		}
	}
}
