using CarRentalApi.Models;
using CarRentalApi.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalApi.Services
{
    public class RequestService : IRequestService
    {
        private readonly IRequestRepository _repository;

        public RequestService(IRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<UserRequest>> GetAllRequestsAsync() => await _repository.GetAllAsync();

        public async Task<UserRequest?> GetRequestByIdAsync(Guid id) => await _repository.GetByIdAsync(id);

        public async Task CreateRequestAsync(UserRequest request)
        {
            request.Id = Guid.NewGuid();
            request.CreatedAt = DateTime.Now;
            await _repository.AddAsync(request);
        }

        public async Task UpdateRequestAsync(UserRequest request) => await _repository.UpdateAsync(request);

        public async Task UpdateRequestStatusAsync(Guid id, RequestStatus newStatus)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request != null)
            {
                request.Status = newStatus;
                await _repository.UpdateAsync(request);
            }
        }

        public async Task DeleteRequestAsync(Guid id) => await _repository.DeleteAsync(id);
    }
}