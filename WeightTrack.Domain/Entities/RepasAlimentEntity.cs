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
        /// Définit les Calories pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal CaloriesPour100g { get; set; }

        /// <summary>
        /// Définit les Proteines pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal ProteinesPour100g { get; set; }

        /// <summary>
        /// Définit les Glucides pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal GlucidesPour100g { get; set; }

        /// <summary>
        /// Définit les Lipides pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal LipidesPour100g { get; set; }

        /// <summary>
        /// Définit les Fibres pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal FibresPour100g { get; set; }

        /// <summary>
        /// Définit les Acides Gras Saturés pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal AcidesGrasSaturesPour100g { get; set; }

        /// <summary>
        /// Définit les Sucres pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal SucresPour100g { get; set; }

        /// <summary>
        /// Définit les Sel pour une portion de 100g de l'aliment 
        /// </summary>
        public decimal SelPour100g { get; set; }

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
