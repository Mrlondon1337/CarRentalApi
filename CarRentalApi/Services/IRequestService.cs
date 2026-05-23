using CarRentalApi.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalApi.Services
{
    public interface IRequestService
    {
        Task<List<UserRequest>> GetAllRequestsAsync();
        Task<UserRequest?> GetRequestByIdAsync(Guid id);
        Task CreateRequestAsync(UserRequest request);
        Task UpdateRequestAsync(UserRequest request);
        Task UpdateRequestStatusAsync(Guid id, RequestStatus newStatus);
        Task DeleteRequestAsync(Guid id);
    }
}