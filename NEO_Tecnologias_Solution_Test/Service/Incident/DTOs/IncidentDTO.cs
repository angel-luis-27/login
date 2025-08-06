using System;

namespace Service.Incident.DTOs
{
    public class IncidentDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid IdStateIncidentTechnical { get; set; }
        public Guid IdPriority { get; set; }
        public Guid IdUser { get; set; }
        public Guid IdTechnical { get; set; }
    }
}