using FinanceMgmt.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceMgmt.Api.Services
{
    public interface IReportingManagerService
    {
        Task<IEnumerable<ReimbursementRequest>> GetRequestsByManagerAsync(int managerId);
        Task<IEnumerable<ReimbursementRequest>> GetRequestsByStatusAsync(int managerId, string status);
        Task<bool> ApproveRequestAsync(int requestId);
        Task<bool> RejectRequestAsync(int requestId);
        Task<object> GetSummaryAsync(int managerId);
    }
}
