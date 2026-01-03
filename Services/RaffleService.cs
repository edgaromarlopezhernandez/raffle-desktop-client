using Services.DTOs;
using Domain.Entities;
using Persistence.Repositories;

namespace Services
{
    public class RaffleService
    {
        private readonly RaffleRepository _raffleRepository;
        public RaffleService(RaffleRepository raffleRepository)
        {
            _raffleRepository = raffleRepository;
        }
        
        public Boolean IsARaffleActive()
        {
            return true;
        }

        public void CreateRaffle(CreateRaffleDto dto)
        {
            //Implementation to create a raffle
            var raffle = new RaffleEntity()
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Prize = dto.Prize,
                Status = "ACTIVE"//aDD ENUM
            };
            _raffleRepository.CreateRaffleAsync(raffle);
        }

        public Boolean IsActualRaffleOnTime()
        {
            return true;
        }
        
        public void EndRaffle()
        {
            //Implementation to end a raffle
        }

        public void CancelRaffle()
        {
            //Implementation to cancel a raffle
        }

        public void EditActiveRaffle()
        {
            
        }
    }
}
