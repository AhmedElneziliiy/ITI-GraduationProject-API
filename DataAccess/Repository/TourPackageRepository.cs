using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Context;
using DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccess.Repository
{
    public class TourPackageRepository : ITourPackageRepository
    {
        private readonly EgyptTripDbContext _context;

        public TourPackageRepository(EgyptTripDbContext context)
        {
            _context = context;
        }

        public async Task AddTourPackageAsync(TourPackage tourPackage)
        {
            await _context.TourPackages.AddAsync(tourPackage);
            await _context.SaveChangesAsync();
        }

        public async Task<TourPackage> GetTourPackageByIdAsync(string packageId)
        {
            return await _context.TourPackages.FindAsync(packageId);
        }
        public async Task<IEnumerable<TourPackage>> GetTourPackagesByCompanyIdAsync(string companyId)
        {
            return await _context.TourPackages
                .Where(tp => tp.CompanyID == companyId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TourPackage>> GetAllTourPackagesAsync()
        {
            return await _context.TourPackages.ToListAsync();
        }

        public async Task UpdateTourPackageAsync(TourPackage tourPackage)
        {
            _context.TourPackages.Update(tourPackage);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTourPackageAsync(string packageId)
        {
            var tourPackage = await _context.TourPackages.FindAsync(packageId);
            if (tourPackage != null)
            {
                _context.TourPackages.Remove(tourPackage);
                await _context.SaveChangesAsync();
            }
        }
    }
}
