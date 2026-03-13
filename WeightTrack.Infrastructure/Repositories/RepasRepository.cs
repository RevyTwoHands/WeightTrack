using WeightTrack.Domain.Entities;
using WeightTrack.Infrastructure.Data;

namespace WeightTrack.Infrastructure.Repositories
{
    public class RepasRepository
    {
        private readonly AppDbContext _context;

        public RepasRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(RepasEntity repas)
        {
            _context.Repas.Add(repas);
            _context.SaveChanges();
        }

        public List<RepasEntity> GetCollection()
        {
            return _context.Repas.ToList();
        }

        public void Update(RepasEntity repas)
        {
            _context.Repas.Update(repas);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var repas = _context.Repas.Find(id);
            if (repas != null)
            {
                _context.Repas.Remove(repas);
                _context.SaveChanges();
            }
        }
    }
}
