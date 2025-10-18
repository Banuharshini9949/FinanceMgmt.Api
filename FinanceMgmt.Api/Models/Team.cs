using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinanceMgmt.Api.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; }

        public required string TeamName { get; set; }

        // Navigation property
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}

