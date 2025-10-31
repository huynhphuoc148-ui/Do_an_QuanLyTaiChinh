using DAL;
using DAL.Entities;
//using DAL.Models;
using DAL.Repository;
using System.Collections.Generic;

namespace BUS
{
    public class BudgetService
    {
        private readonly GenericRepository<Budget> _repo;
        public BudgetService(QLTaiChinhContext ctx) { _repo = new GenericRepository<Budget>(ctx); }

        public List<Budget> GetAll() => new List<Budget>(_repo.GetAll());
        public void Add(Budget b) => _repo.Add(b);
        public void Update(Budget b) => _repo.Update(b);
        public void Delete(Budget b) => _repo.Delete(b);
    }
}
