using CarRentalApi.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalApi.Repositories
{
    public interface IRequestRepository
    {
        Task<List<UserRequest>> GetAllAsync();
        Task<UserRequest?> GetByIdAsync(Guid id);
        Task AddAsync(UserRequest request);
        Task UpdateAsync(UserRequest request);
        Task DeleteAsync(Guid id);
    }
}