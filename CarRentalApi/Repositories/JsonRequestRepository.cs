using CarRentalApi.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace CarRentalApi.Repositories
{
    public class JsonRequestRepository : IRequestRepository
    {
        private readonly string _filePath;
        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

        public JsonRequestRepository(string filePath)
        {
            _filePath = filePath;
            EnsureFileExists();
        }

        private void EnsureFileExists()
        {
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        private async Task<List<UserRequest>> ReadDataAsync()
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<UserRequest>>(json) ?? new List<UserRequest>();
        }

        private async Task WriteDataAsync(List<UserRequest> data)
        {
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<UserRequest>> GetAllAsync() => await ReadDataAsync();

        public async Task<UserRequest?> GetByIdAsync(Guid id)
        {
            var all = await ReadDataAsync();
            return all.FirstOrDefault(r => r.Id == id);
        }

        public async Task AddAsync(UserRequest request)
        {
            var all = await ReadDataAsync();
            all.Add(request);
            await WriteDataAsync(all);
        }

        public async Task UpdateAsync(UserRequest request)
        {
            var all = await ReadDataAsync();
            var index = all.FindIndex(r => r.Id == request.Id);
            if (index != -1)
            {
                all[index] = request;
                await WriteDataAsync(all);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var all = await ReadDataAsync();
            var item = all.FirstOrDefault(r => r.Id == id);
            if (item != null)
            {
                all.Remove(item);
                await WriteDataAsync(all);
            }
        }
    }
}