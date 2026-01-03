using Raffle.DTOs;
using Raffle.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using YourNamespace.Services;

namespace Raffle.Windows
{
    public partial class SellTicketView : Form
    {
        private readonly TicketDto _ticket;
        private readonly ErrorProvider _errorProvider;
        private readonly CustomAppContext _customAppContext;
        private readonly ApiService _apiService;
        public SellTicketView(TicketDto ticket, CustomAppContext customAppContext, ApiService apiService)
        {
            InitializeComponent();
            _ticket = ticket ?? throw new ArgumentNullException(nameof(ticket));
            _errorProvider = new ErrorProvider();
            _customAppContext = customAppContext ?? throw new ArgumentNullException(nameof(customAppContext));
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            LoadTicketData();
        }

        private void LoadTicketData()
        {
            // Use _ticket data to populate the form fields
            lblTicketNumber.Text = lblTicketNumber.Text + " " + _ticket.TicketNumber;
            lblTicketStatus.Text = lblTicketStatus.Text + " " + _ticket.Status;
            lblPossibleSellDate.Text = lblPossibleSellDate.Text + " " + DateTime.Today.ToString("dd-MM-yyyy");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSellTicket_Click(object sender, EventArgs e)
        {
            SellTicketLogic();
        }

        private bool ValidateParticipantData()
        {
            bool isValid = true;
            // Validate Participant Name
            if (string.IsNullOrWhiteSpace(txbParticipantName.Text))
            {
                _errorProvider.SetError(txbParticipantName, "Participant name cannot be empty.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(txbParticipantName, string.Empty);
            }
            // Validate Participant Last Name
            if (string.IsNullOrWhiteSpace(txbParticipantLastName.Text))
            {
                _errorProvider.SetError(txbParticipantLastName, "Participant last name cannot be empty.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(txbParticipantLastName, string.Empty);
            }
            // Validate Participant Mother's Last Name
            if (string.IsNullOrWhiteSpace(txbParticipantMothersLastName.Text))
            {
                _errorProvider.SetError(txbParticipantMothersLastName, "Participant mother's last name cannot be empty.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(txbParticipantMothersLastName, string.Empty);
            }
            // Validate Participant Celular Phone
            string phone = txbParticipantCelularPhone.Text;
            if (phone.Length != 10 || !phone.All(char.IsDigit))
            {
                _errorProvider.SetError(txbParticipantCelularPhone, "Phone number must be exactly 10 numeric digits.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(txbParticipantCelularPhone, string.Empty);
            }
            return isValid;
        }

        public async void SellTicketLogic()
        {
            try
            {
                // Validate participant data
                if (!ValidateParticipantData())
                {
                    MessageBox.Show("Please fix the errors before proceeding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Fetch raffle data to retrieve the prize value
                var raffleResponse = await _apiService.GetAsync<JsonElement>($"/v1/raffle/details-by-id/{_customAppContext.CurrentRaffleId}");
                if (raffleResponse.TryGetProperty("prize", out JsonElement prizeElement) && prizeElement.ValueKind == JsonValueKind.String)
                {
                    var prize = prizeElement.GetString();
                    // Ask the user to confirm collecting the money
                    var confirmationResult = MessageBox.Show(
                        $"El precio del boleto es: ${prize}\nCobra el precio total antes de continuar con la venta. ¿Quieres continuar?",
                        "Confirmar venta",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                    if (confirmationResult != DialogResult.Yes)
                    {
                        // User chose not to proceed
                        MessageBox.Show("The ticket sale was canceled.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Failed to retrieve the raffle prize. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Prepare the payload
                var payload = new
                {
                    raffleId = _customAppContext.CurrentRaffleId, // Get the current raffle ID from the context
                    ticketId = _ticket.Id, // Get the ticket ID from the ticket DTO passed in the constructor
                    participantName = txbParticipantName.Text.Trim(),
                    participantLastName = txbParticipantLastName.Text.Trim(),
                    participantSecondLastName = txbParticipantMothersLastName.Text.Trim(),
                    participantEmail = txtParticipantEmail.Text.Trim(),
                    participantPhone = txbParticipantCelularPhone.Text.Trim(),
                    sellDate = DateTime.Today.ToString("dd-MM-yyyy") // Format today's date
                };
                // Call the API endpoint
                var response = await _apiService.PostAsync<JsonElement>("/v1/raffle/sell-ticket-by-raffle-id", payload);
                // Handle the response
                if (response.TryGetProperty("message", out JsonElement messageElement) && messageElement.ValueKind == JsonValueKind.String)
                {
                    // Display the message from the API response
                    MessageBox.Show(messageElement.GetString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Close the form and return to the previous one
                }
                else
                {
                    MessageBox.Show("The ticket sale was unsuccessful. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                MessageBox.Show($"An error occurred while selling the ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
