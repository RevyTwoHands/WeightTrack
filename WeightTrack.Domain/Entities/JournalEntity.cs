namespace WeightTrack.Domain.Entities
{
    /// <summary>
    /// Entity correspondant à Repas
    /// </summary>
    public class JournalEntity
    {
        /// <summary>
        /// Définit l'identifiant de l'Aliment
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Définit la Date du repas
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Définit la liste des repas liés à cette journée.
        /// </summary>
        public List<RepasEntity> Repas { get; set; } = new();
	}
}
