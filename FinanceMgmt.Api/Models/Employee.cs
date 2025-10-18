using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceMgmt.Api.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; } // "Employee", "ReportingManager", "FinanceManager"

        // Foreign Key — Team
        [ForeignKey("Team")]
        public int TeamId { get; set; }
        public required Team Team { get; set; }

        // Self-reference for Reporting Manager
        public int? ReportingManagerId { get; set; }
        public Employee? ReportingManager { get; set; }

        // Navigation properties
        public ICollection<ReimbursementRequest> ReimbursementRequests { get; set; } = new List<ReimbursementRequest>();
    }
}

