using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public class CreateRaffleValidator
    {
        public bool ValidateRaffleName(string raffleName, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(raffleName))
            {
                errorMessage = "El nombre de la rifa no puede estar vacio.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
        public bool ValidateRaffleDescription(string raffleDescription, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(raffleDescription))
            {
                errorMessage = "La descripcion de la rifa no puede estar vacia.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
        public bool ValidateRaffleInitialDate(DateTime raffleDate, out string errorMessage)
        {
            if (raffleDate < DateTime.Now)
            {
                errorMessage = "El dia de inicio de la rifa debe ser como minimo a partir de hoy en adelante.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
        public bool ValidateRaffleDate(DateTime raffleDate, DateTime raffleInitialDate, out string errorMessage)
        {
            if (raffleDate < raffleInitialDate)
            {
                errorMessage = "El dia de la rifa no puede ser menor al dia de inicio de la rifa";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
        public bool ValidateRaffleTicketPrice(string rafflePrice, out string errorMessage)
        {
            if (!decimal.TryParse(rafflePrice, out decimal price) || price <= 0)
            {
                errorMessage = "El precio debe ser mayor a cero y numérico.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}
