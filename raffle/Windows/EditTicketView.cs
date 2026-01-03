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
    public partial class EditTicketView : Form
    {
        private readonly TicketDto _ticket;
        private readonly ErrorProvider _errorProvider;
        private readonly CustomAppContext _customAppContext;
        private readonly ApiService _apiService;
        public EditTicketView(TicketDto ticket, CustomAppContext customAppContext, ApiService apiService)
        {
            InitializeComponent();
            _errorProvider = new ErrorProvider();
            _ticket = ticket;
            _customAppContext = customAppContext;
            _apiService = apiService;
            LoadTicketData();
        }

        private async void LoadTicketData()
        {
            try
            {
                // Fetch ticket data from the API
                var raffleResponse = await _apiService.GetAsync<JsonElement>($"/v1/raffle/ticket-by-id-and-raffle-id/{_ticket.Id}/{_customAppContext.CurrentRaffleId}");
                // Parse the response and populate the UI controls
                if (raffleResponse.ValueKind == JsonValueKind.Object)
                {
                    // Update ticket data
                    if (raffleResponse.TryGetProperty("ticketNumber", out JsonElement ticketNumberElement))
                    {
                        lblTicketNumber.Text += $" {ticketNumberElement.GetString()}";
                        _ticket.TicketNumber = ticketNumberElement.GetString();
                    }
                    if (raffleResponse.TryGetProperty("status", out JsonElement statusElement))
                    {
                        lblTicketStatus.Text += $" {statusElement.GetString()}";
                        _ticket.Status = statusElement.GetString();
                    }
                    if (raffleResponse.TryGetProperty("soldDate", out JsonElement soldDateElement) && soldDateElement.ValueKind == JsonValueKind.String)
                    {
                        lblPossibleSellDate.Text += $" {soldDateElement.GetString()}";
                        _ticket.SoldDate = soldDateElement.GetString();
                    }
                    if (raffleResponse.TryGetProperty("raffleId", out JsonElement raffleIdElement))
                    {
                        _ticket.RaffleId = raffleIdElement.GetString();
                    }
                    // Update participant data
                    if (raffleResponse.TryGetProperty("participant", out JsonElement participantElement) && participantElement.ValueKind == JsonValueKind.Object)
                    {
                        var participant = new ParticipantDto();
                        if (participantElement.TryGetProperty("id", out JsonElement participantIdElement))
                        {
                            participant.Id = participantIdElement.GetString();
                        }
                        if (participantElement.TryGetProperty("name", out JsonElement nameElement))
                        {
                            participant.Name = nameElement.GetString();
                            txbParticipantName.Text = nameElement.GetString();
                        }
                        if (participantElement.TryGetProperty("lastName", out JsonElement lastNameElement))
                        {
                            participant.LastName = lastNameElement.GetString();
                            txbParticipantLastName.Text = lastNameElement.GetString();
                        }
                        if (participantElement.TryGetProperty("secondLastName", out JsonElement secondLastNameElement))
                        {
                            participant.SecondLastName = secondLastNameElement.GetString();
                            txbParticipantMothersLastName.Text = secondLastNameElement.GetString();
                        }
                        if (participantElement.TryGetProperty("email", out JsonElement emailElement))
                        {
                            participant.Email = emailElement.GetString();
                            txtParticipantEmail.Text = emailElement.GetString();
                        }
                        if (participantElement.TryGetProperty("phone", out JsonElement phoneElement))
                        {
                            participant.Phone = phoneElement.GetString();
                            txbParticipantCelularPhone.Text = phoneElement.GetString();
                        }
                        // Update the _ticket's ParticipantDto
                        _ticket.Participant = participant;
                    }
                }
                else
                {
                    MessageBox.Show("Failed to retrieve ticket data. The response format is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                MessageBox.Show($"An error occurred while loading the ticket data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSaveTicket_Click(object sender, EventArgs e)
        {
            try
            {
                // Step 1: Validate participant data
                if (!ValidateParticipantData())
                {
                    MessageBox.Show("Please fix the errors before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Step 2: Double-check if the Participant ID is set
                if (string.IsNullOrWhiteSpace(_ticket.Participant?.Id))
                {
                    MessageBox.Show("Participant ID is missing. Please ensure the participant data is complete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Step 3: Create the JSON payload
                var payload = new
                {
                    id = _ticket.Id,
                    ticketNumber = _ticket.TicketNumber,
                    status = _ticket.Status,
                    sectionDate = string.IsNullOrWhiteSpace(_ticket.SectionDate) ? null : DateTime.Parse(_ticket.SectionDate).ToString("dd-MM-yyyy"), // Format date to dd-MM-yyyy, // This date should be null because the feature is not implemented yet
                    soldDate = string.IsNullOrWhiteSpace(_ticket.SoldDate) ? null : DateTime.Parse(_ticket.SoldDate).ToString("dd-MM-yyyy"), // Format date to dd-MM-yyyy
                    raffleId = _customAppContext.CurrentRaffleId,
                    participant = new
                    {
                        id = _ticket.Participant.Id, // Ensure Participant ID is correctly set
                        name = txbParticipantName.Text.Trim(),
                        lastName = txbParticipantLastName.Text.Trim(),
                        secondLastName = txbParticipantMothersLastName.Text.Trim(),
                        email = txtParticipantEmail.Text.Trim(),
                        phone = txbParticipantCelularPhone.Text.Trim()
                    }
                };
                // Step 4: Call the API endpoint
                var response = await _apiService.PutAsync<JsonElement>("http://localhost:8777/v1/raffle/update-ticket-by-raffle-id", payload);
                // Step 5: Handle the response
                if (response.TryGetProperty("message", out JsonElement messageElement) && messageElement.ValueKind == JsonValueKind.String)
                {
                    // Display the message from the API response
                    MessageBox.Show(messageElement.GetString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("An unexpected error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                MessageBox.Show($"An error occurred while saving the ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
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
            // Validate Participant Email
            if (string.IsNullOrWhiteSpace(txtParticipantEmail.Text) || !IsValidEmail(txtParticipantEmail.Text))
            {
                _errorProvider.SetError(txtParticipantEmail, "Please enter a valid email address.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(txtParticipantEmail, string.Empty);
            }
            return isValid;
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnFreeTicket_Click(object sender, EventArgs e)
        {
            //To free a ticket we should call the follow endpoint: /v1/raffle/free-ticket/{ticketId}/{raffleId} ticketId should be taken by _ticket.Id and raffleId in _customAppContext.CurrentRaffleId. To perform the operation wrap the functionality in a messagebox.show questioning if the user really want to liberate the ticket and if so then perform the operation and close this form and show the api response just like this one: if (response.TryGetProperty("message", out JsonElement messageElement) && messageElement.ValueKind == JsonValueKind.String)
            // {
            //     // Display the message from the API response
            //     MessageBox.Show(messageElement.GetString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //     this.Close();
            // }
            // else
            // {
            //     MessageBox.Show("An unexpected error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //     this.Close();
            // }
            FreeTicketLogic();
        }

        private async void FreeTicketLogic()
        {
            try
            {
                // Confirm the operation with the user
                var confirmationResult = MessageBox.Show(
                    "Are you sure you want to free this ticket?",
                    "Confirm Free Ticket",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (confirmationResult != DialogResult.Yes)
                {
                    // User chose not to proceed
                    return;
                }
                // Perform the API call to free the ticket
                var endpoint = $"/v1/raffle/free-ticket/{_ticket.Id}/{_customAppContext.CurrentRaffleId}";
                var response = await _apiService.PutAsync<JsonElement>(endpoint, null);
                // Handle the API response
                if (response.TryGetProperty("message", out JsonElement messageElement) && messageElement.ValueKind == JsonValueKind.String)
                {
                    // Display the message from the API response
                    MessageBox.Show(messageElement.GetString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Close the form
                }
                else
                {
                    MessageBox.Show("An unexpected error occurred. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close(); // Close the form
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                MessageBox.Show($"An error occurred while freeing the ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}
