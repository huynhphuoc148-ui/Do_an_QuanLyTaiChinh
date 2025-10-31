using BUS.Entities;
using DAL;
//using DAL.Models;
using DAL.Repository;
using System.Collections.Generic;

namespace BUS
{
    public class CategoryService
    {
        private readonly GenericRepository<ExpenseCategory> _repo;
        public CategoryService(QLTaiChinhContext ctx) { _repo = new GenericRepository<ExpenseCategory>(ctx); }

        public List<ExpenseCategory> GetAll() => new List<ExpenseCategory>(_repo.GetAll());
        public void Add(ExpenseCategory c) => _repo.Add(c);
        public void Update(ExpenseCategory c) => _repo.Update(c);
        public void Delete(ExpenseCategory c) => _repo.Delete(c);
    }
}
