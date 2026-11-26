namespace lab14_c_.Models.Entities
{
    /// <summary>
    /// Campos comunes de auditoría y eliminación lógica para todas las entidades.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        /// <summary>false = registro eliminado lógicamente.</summary>
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
