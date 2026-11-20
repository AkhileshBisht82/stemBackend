namespace STEMApp.Core.Entities
{
    public class InstructionStep : BaseEntity
    {
        public Guid BuildingModelId { get; set; }
        public BuildingModel BuildingModel { get; set; } = null!;

        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? PartsJson { get; set; } // JSON list of required parts for this step
        public string? HighlightPartsJson { get; set; }
        public int? CameraAngle { get; set; } // for 3D view
    }
}
