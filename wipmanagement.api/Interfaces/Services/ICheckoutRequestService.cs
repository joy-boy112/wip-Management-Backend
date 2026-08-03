using System.Collections.Generic;
using System.Threading.Tasks;
using wipmanagement.api.DTOs;

namespace wipmanagement.api.Interfaces.Services
{
    public interface ICheckoutRequestService
    {
        Task<CheckoutRequestDto> CreateRequestAsync(CreateCheckoutRequestDto dto);
        Task<IEnumerable<CheckoutRequestDto>> GetPendingRequestsAsync();
        Task<CheckoutRequestDto> ApproveRequestAsync(int requestId, int approvedBy);
        Task<CheckoutRequestDto> RejectRequestAsync(int requestId, int rejectedBy, string reason);
    }
}
