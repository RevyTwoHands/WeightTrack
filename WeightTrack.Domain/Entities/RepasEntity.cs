using WeightTrack.Domain.Enums;

namespace WeightTrack.Domain.Entities
{
    /// <summary>
    /// Entity correspondant à Repas
    /// </summary>
    public class RepasEntity
    {
        /// <summary>
        /// Définit l'identifiant de l'Aliment
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Définit le type de repas
        /// </summary>
        public TypeRepas TypeRepas { get; set; }

        /// <summary>
        /// Définit l'Id du journal auquel le repas est lié.
        /// </summary>
        public int JournalId { get; set; }

        /// <summary>
        /// Définit la liste des aliments liés à ce repas
        /// </summary>
        public List<RepasAlimentEntity> RepasAliments { get; set; } = new();

        /// <summary>
        /// Définit l'entité correspondant au JournalId.
        /// </summary>
        public JournalEntity Journal { get; set; } = null!;
	}
}
