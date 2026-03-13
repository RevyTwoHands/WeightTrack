using Microsoft.EntityFrameworkCore;
using WeightTrack.Domain.Entities;
using WeightTrack.Infrastructure.Data;

namespace WeightTrack.Infrastructure.Repositories
{
    public class JournalRepository
    {
        private readonly AppDbContext _context;

        public JournalRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(JournalEntity journal)
        {
            _context.Journaux.Add(journal);
            _context.SaveChanges();
        }

        public List<JournalEntity> GetCollection()
        {
            return _context.Journaux
                .Include(j => j.Repas)
                .ThenInclude(r => r.RepasAliments)
                .ThenInclude(ra => ra.Aliment)
                .ToList();
        }

        public void Update(JournalEntity journal)
        {
            _context.Journaux.Update(journal);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var journal = _context.Journaux.Find(id);
            if (journal != null)
            {
                _context.Journaux.Remove(journal);
                _context.SaveChanges();
            }
        }
    }
}
