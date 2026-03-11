namespace WeightTrack.Domain.Entities
{
    /// <summary>
    /// Entity correspondant à Aliment
    /// </summary>
    public class AlimentEntity
    {
        /// <summary>
        /// Définit l'identifiant de l'Aliment
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Définit le nom de l'Aliment
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Définit la marque de l'Aliment
        /// </summary>
        public string? Marque { get; set; }

        /// <summary>
        /// Définit le code barre de l'Aliment
        /// </summary>
        public string? CodeBarre { get; set; }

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
		/// Définit la liste des Repas Aliments dans laquelle cet aliment apparait.
		/// </summary>
		public List<RepasAlimentEntity> RepasAliments { get; set; } = new();
	}
}
