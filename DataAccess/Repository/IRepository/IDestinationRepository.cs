using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Entities;

namespace DataAccess.Repository.IRepository
{
    public interface IDestinationRepository
    {
        Task AddDestinationAsync(Destination destination);
        Task<Destination> GetDestinationByIdAsync(string destinationId);
        Task<IEnumerable<Destination>> GetAllDestinationsAsync();
        Task UpdateDestinationAsync(Destination destination);
        Task DeleteDestinationAsync(string destinationId);
        Task<IEnumerable<Destination>> GetDestinationsByPackageIdAsync(string packageId);
        Task AddPackageDestinationsAsync(IEnumerable<PackageDestinations> packageDestinations);
        Task RemovePackageDestinationsByPackageIdAsync(string packageId);
    }
}
