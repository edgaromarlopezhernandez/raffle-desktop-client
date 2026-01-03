using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Persistence.Repositories
{
    public class RaffleRepository
    {
        private readonly AppDbContext _context;
        public RaffleRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateRaffleAsync(RaffleEntity raffle)
        {
            try
            {
                await _context.Set<RaffleEntity>().AddAsync(raffle);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the raffle.", ex);
            }
        }
        public async Task<RaffleEntity> GetRaffleByIdAsync(long id)
        {
            return await _context.Set<RaffleEntity>().FindAsync(id);
        }
        public async Task<IEnumerable<RaffleEntity>> GetAllRafflesAsync()
        {
            return await _context.Set<RaffleEntity>().ToListAsync();
        }
        public async Task<IEnumerable<RaffleEntity>> GetRafflesAsync(int pageNumber, int pageSize)
        {
            return await _context.Set<RaffleEntity>()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task UpdateRaffleAsync(RaffleEntity raffle)
        {
            _context.Set<RaffleEntity>().Update(raffle);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteRaffleAsync(long id)
        {
            var raffle = await GetRaffleByIdAsync(id);
            if (raffle != null)
            {
                _context.Set<RaffleEntity>().Remove(raffle);
                await _context.SaveChangesAsync();
            }
        }
    }
}