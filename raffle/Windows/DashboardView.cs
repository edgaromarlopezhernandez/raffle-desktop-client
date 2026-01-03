using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Raffle.DTOs;
using Raffle.Util;
using YourNamespace.Services;

namespace raffle.Windows
{
    public partial class DashboardView: Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ApiService _apiService;
        private readonly CustomAppContext _customAppContext;
        public DashboardView(IServiceProvider serviceProvider, ApiService apiService, CustomAppContext customAppContext)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider ?? throw new ArgumentException(nameof(serviceProvider));
            _apiService = apiService ?? throw new ArgumentException(nameof(apiService));
            _customAppContext = customAppContext ?? throw new ArgumentException(nameof(customAppContext));
            FillOutRaffleData();
        }

        private async void FillOutRaffleData()
        {
            try
            {
                var currentRaffleId = _customAppContext.CurrentRaffleId;
                // Fetch raffle details
                var raffle = await _apiService.GetAsync<RaffleDto>("/v1/raffle/details-by-id/" + currentRaffleId);
                if (raffle != null)
                {
                    lblRaffleName.Text = lblRaffleName.Text + " " + raffle.Name;
                    lblRafleDescription.Text = lblRafleDescription.Text + " " + raffle.Description;
                    lblRaffleInitialDate.Text = lblRaffleInitialDate.Text + " " + raffle.StartDate;
                    lblRaffleDate.Text = lblRaffleDate.Text + " " + raffle.EndDate;
                    // Parse the EndDate string into a DateTime object
                    if (DateTime.TryParseExact(raffle.EndDate, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime endDate))
                    {
                        lblRaffleDaysLeft.Text = lblRaffleDaysLeft.Text + " " + (endDate.Date - DateTime.Today).Days;
                    }
                    else
                    {
                        MessageBox.Show("Invalid date format for EndDate. Please ensure it is in the format dd-MM-yyyy.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    labRaffleTotalTickets.Text = labRaffleTotalTickets.Text + " " + raffle.NumberOfTickets;
                    lblRaffleTicketPrize.Text = lblRaffleTicketPrize.Text + " $" + raffle.Prize;
                    // Fetch tickets for the raffle
                    var tickets = await _apiService.GetAsync<List<TicketDto>>("/v1/raffle/all-tickets-by-raffle-id/" + currentRaffleId);
                    if (tickets != null)
                    {
                        // Calculate ticket counts based on status
                        var soldTickets = tickets.Count(t => string.Equals(t.Status, "VENDIDO", StringComparison.Ordinal));
                        var sectionedTickets = tickets.Count(t => string.Equals(t.Status, "APARTADO", StringComparison.Ordinal));
                        var availableTickets = tickets.Count(t => string.Equals(t.Status, "DISPONIBLE", StringComparison.Ordinal));
                        // Update the labels
                        lblRaffleSoldTickets.Text = lblRaffleSoldTickets.Text + " " + soldTickets;
                        lblRaffleSectionedTickets.Text = lblRaffleSectionedTickets.Text + " " + sectionedTickets;
                        lblRaffleAvailableTickets.Text = lblRaffleAvailableTickets.Text + " " + availableTickets;
                    }
                    else
                    {
                        MessageBox.Show("No tickets found for the current raffle.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblRaffleSoldTickets.Text = "N/A";
                        lblRaffleSectionedTickets.Text = "N/A";
                        lblRaffleAvailableTickets.Text = "N/A";
                    }
                }
                else
                {
                    MessageBox.Show("No active raffle found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblRaffleName.Text = "No active raffle";
                    lblRafleDescription.Text = "No active raffle";
                    lblRaffleInitialDate.Text = "N/A";
                    lblRaffleDate.Text = "N/A";
                    lblRaffleDaysLeft.Text = "N/A";
                    labRaffleTotalTickets.Text = "N/A";
                    lblRaffleSoldTickets.Text = "N/A";
                    lblRaffleSectionedTickets.Text = "N/A";
                    lblRaffleAvailableTickets.Text = "N/A";
                    lblRaffleTicketPrize.Text = "N/A";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
