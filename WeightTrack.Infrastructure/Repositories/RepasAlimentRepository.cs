using WeightTrack.Domain.Entities;
using WeightTrack.Infrastructure.Data;

namespace WeightTrack.Infrastructure.Repositories
{
    public class RepasAlimentRepository
    {
        private readonly AppDbContext _context;

        public RepasAlimentRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(RepasAlimentEntity repasAliment)
        {
            _context.RepasAliments.Add(repasAliment);
            _context.SaveChanges();
        }

        public List<RepasAlimentEntity> GetCollection()
        {
            return _context.RepasAliments.ToList();
        }

        public void Update(RepasAlimentEntity repasAliment)
        {
            _context.RepasAliments.Update(repasAliment);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var repasAliment = _context.RepasAliments.Find(id);
            if (repasAliment != null)
            {
                _context.RepasAliments.Remove(repasAliment);
                _context.SaveChanges();
            }
        }
    }
}
