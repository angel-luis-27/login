using System;

namespace Service.UserServices.DTOs
{
    public class UserDTO
    {
        public Guid Id { get; set; }
        public string Names { get; set; }
        public string LastNames { get; set; }
        public Int16 age { get; set; }
    }
}