namespace Service.Incident.DTOs
{
    public class IncidentsResponseDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string StateIncidentTechnical { get; set; }
        public string Priority { get; set; }
        public string UserNamesAndLastNames { get; set; }
        public string TechnicalNamesAndLastNames { get; set; }
    }
}