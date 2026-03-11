namespace WeightTrack.Domain.Entities
{
    /// <summary>
    /// Entité de la relation Repas/Aliments
    /// </summary>
    public class RepasAlimentEntity
    {
        /// <summary>
        /// Définit l'identifiant de la relation
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Définit l'identifiant du repas
        /// </summary>
        public int RepasId { get; set; }

        /// <summary>
        /// Définit l'identifiant de l'aliment
        /// </summary>
        public int AlimentId { get; set; }

        /// <summary>
        /// Définit la quantité en grammes de l'aliment
        /// </summary>
        public decimal QuantiteGrammes { get; set; }

        /// <summary>
        /// Définit l'entité Repas correspondant à RepasId
        /// </summary>
        public RepasEntity Repas { get; set; } = null!;

        /// <summary>
        /// Définit l'entité aliment correspondant à AlimentId
        /// </summary>
        public AlimentEntity Aliment { get; set; } = null!;
    }
}
