using FinanceMgmt.Api.Data;
using FinanceMgmt.Api.Models;
using FinanceMgmt.Api.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceMgmt.Api.Services
{
    public class ReportingManagerService : IReportingManagerService
    {
        private readonly AppDbContext _context;
        private readonly IRepository<ReimbursementRequest> _reimbursementRepo;

        public ReportingManagerService(AppDbContext context, IRepository<ReimbursementRequest> reimbursementRepo)
        {
            _context = context;
            _reimbursementRepo = reimbursementRepo;
        }

        public async Task<IEnumerable<ReimbursementRequest>> GetRequestsByManagerAsync(int managerId)
        {
            return await _context.ReimbursementRequests
                .Include(r => r.Employee)
                .Where(r => r.Employee.ReportingManagerId == managerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReimbursementRequest>> GetRequestsByStatusAsync(int managerId, string status)
        {
            var requests = await GetRequestsByManagerAsync(managerId);
            return requests.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> ApproveRequestAsync(int requestId)
        {
            var request = await _reimbursementRepo.GetByIdAsync(requestId);
            if (request == null) return false;

            request.Status = "Approved";
            request.ApprovedDate = DateTime.UtcNow;
            request.ManagerComments = "Approved by Reporting Manager";

            await _reimbursementRepo.UpdateAsync(request);
            return true;
        }

        public async Task<bool> RejectRequestAsync(int requestId)
        {
            var request = await _reimbursementRepo.GetByIdAsync(requestId);
            if (request == null) return false;

            request.Status = "Rejected";
            request.ApprovedDate = DateTime.UtcNow;
            request.ManagerComments = "Rejected by Reporting Manager";

            await _reimbursementRepo.UpdateAsync(request);
            return true;
        }

        public async Task<object> GetSummaryAsync(int managerId)
        {
            var requests = await GetRequestsByManagerAsync(managerId);

            return new
            {
                TotalRequests = requests.Count(),
                Pending = requests.Count(r => r.Status == "Pending"),
                Approved = requests.Count(r => r.Status == "Approved"),
                Rejected = requests.Count(r => r.Status == "Rejected"),
                TotalAmountApproved = requests.Where(r => r.Status == "Approved").Sum(r => r.Amount)
            };
        }
    }
}

