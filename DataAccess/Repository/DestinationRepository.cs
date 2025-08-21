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
    public class DestinationRepository : IDestinationRepository
    {
        private readonly EgyptTripDbContext _context;

        public DestinationRepository(EgyptTripDbContext context)
        {
            _context = context;
        }

        public async Task AddDestinationAsync(Destination destination)
        {
            await _context.Destinations.AddAsync(destination);
            await _context.SaveChangesAsync();
        }

        public async Task<Destination> GetDestinationByIdAsync(string destinationId)
        {
            return await _context.Destinations.FindAsync(destinationId);
        }

        public async Task<IEnumerable<Destination>> GetAllDestinationsAsync()
        {
            return await _context.Destinations.ToListAsync();
        }

        public async Task UpdateDestinationAsync(Destination destination)
        {
            _context.Destinations.Update(destination);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDestinationAsync(string destinationId)
        {
            var destination = await _context.Destinations.FindAsync(destinationId);
            if (destination != null)
            {
                _context.Destinations.Remove(destination);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Destination>> GetDestinationsByPackageIdAsync(string packageId)
        {
            return await _context.PackageDestinations
                .Where(pd => pd.PackageID == packageId)
                .Join(_context.Destinations,
                    pd => pd.DestinationID,
                    d => d.DestinationID,
                    (pd, d) => d)
                .ToListAsync();
        }

        public async Task AddPackageDestinationsAsync(IEnumerable<PackageDestinations> packageDestinations)
        {
            await _context.PackageDestinations.AddRangeAsync(packageDestinations);
            await _context.SaveChangesAsync();
        }

        public async Task RemovePackageDestinationsByPackageIdAsync(string packageId)
        {
            var packageDestinations = await _context.PackageDestinations
                .Where(pd => pd.PackageID == packageId)
                .ToListAsync();
            _context.PackageDestinations.RemoveRange(packageDestinations);
            await _context.SaveChangesAsync();
        }
    }
}
