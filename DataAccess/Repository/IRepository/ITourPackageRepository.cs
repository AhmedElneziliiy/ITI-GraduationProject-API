using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.Entities;

namespace DataAccess.Repository.IRepository
{
    public interface ITourPackageRepository
    {
        Task AddTourPackageAsync(TourPackage tourPackage);
        Task<TourPackage> GetTourPackageByIdAsync(string packageId);
        Task<IEnumerable<TourPackage>> GetTourPackagesByCompanyIdAsync(string companyId);
        Task<IEnumerable<TourPackage>> GetAllTourPackagesAsync();
        Task UpdateTourPackageAsync(TourPackage tourPackage);
        Task DeleteTourPackageAsync(string packageId);
    }
}
