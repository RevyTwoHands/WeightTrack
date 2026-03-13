using WeightTrack.Domain.Entities;
using WeightTrack.Infrastructure.Data;

namespace WeightTrack.Infrastructure.Repositories
{
    public class AlimentRepository
    {
        private readonly AppDbContext _context;

        public AlimentRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(AlimentEntity aliment)
        {
            _context.Aliments.Add(aliment);
            _context.SaveChanges();
        }

        public List<AlimentEntity> GetCollection()
        {
            return _context.Aliments.ToList();
        }

        public void Update(AlimentEntity aliment)
        {
            _context.Aliments.Update(aliment);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var aliment = _context.Aliments.Find(id);
            if (aliment != null)
            {
                _context.Aliments.Remove(aliment);
                _context.SaveChanges();
            }
        }
    }
}
