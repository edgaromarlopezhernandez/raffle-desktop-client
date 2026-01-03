using Raffle.DTOs;
using Raffle.Util;
using Raffle.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using YourNamespace.Services;

namespace raffle.Windows
{
    public partial class BoletosView : Form
    {
        private readonly ApiService _apiService;
        private readonly CustomAppContext _customAppContext;
        private readonly IServiceProvider _serviceProvider;
        private List<TicketDto> _tickets;
        private int _maxTicketDigits = 0;
        private TicketDto _selectedTicket;
        public BoletosView(ApiService apiService, CustomAppContext customAppContext, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            _customAppContext = customAppContext ?? throw new ArgumentNullException(nameof(customAppContext));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            btnSellTicket.Enabled = false;
            btnEditTicket.Enabled = false;
            InitializeTicketsAndRaffleData();
            dataGridViewRaffleTickets.MultiSelect = false;
            dataGridViewRaffleTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            txtFilterTicketNumber.TextChanged += txtFilterTicketNumber_TextChanged;
            dataGridViewRaffleTickets.CellDoubleClick += dataGridViewRaffleTickets_CellDoubleClick;
        }
        private async void InitializeTicketsAndRaffleData()
        {
            try
            {
                await FetchRaffleDataAndSetMaxDigits();
                await FetchTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during initialization: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task FetchRaffleDataAndSetMaxDigits()
        {
            try
            {
                // Retrieve the active raffle ID
                var currentRaffleId = _customAppContext.CurrentRaffleId;
                if (string.IsNullOrWhiteSpace(currentRaffleId))
                {
                    MessageBox.Show("No active raffle available.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Fetch raffle data
                var raffle = await _apiService.GetAsync<RaffleDto>($"/v1/raffle/details-by-id/{currentRaffleId}");
                if (raffle == null)
                {
                    MessageBox.Show("Failed to retrieve raffle data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // Get the number of tickets and calculate the max digits
                if (int.TryParse(raffle.NumberOfTickets, out int numberOfTickets))
                {
                    _maxTicketDigits = numberOfTickets.ToString().Length; // Calculate the number of digits
                }
                else
                {
                    MessageBox.Show("Invalid number of tickets value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while fetching raffle data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task FetchTickets()
        {
            try
            {
                // Check if the current raffle context is usable
                if (!_customAppContext.IsUsable)
                {
                    MessageBox.Show("No active raffle or tickets available.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Retrieve the current raffle ID
                var currentRaffleId = _customAppContext.CurrentRaffleId;
                if (string.IsNullOrWhiteSpace(currentRaffleId))
                {
                    MessageBox.Show("No active raffle available.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Fetch tickets from the API
                _tickets = await _apiService.GetAsync<List<TicketDto>>($"/v1/raffle/all-tickets-by-raffle-id/{currentRaffleId}");
                if (_tickets == null || _tickets.Count == 0)
                {
                    MessageBox.Show("No tickets found for the current raffle.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _tickets = new List<TicketDto>(); // Initialize an empty list to avoid null reference issues
                }
                // Load tickets into the DataGridView
                LoadTicketsIntoDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while fetching tickets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadTicketsIntoDataGridView()
        {
            try
            {
                // Clear existing data
                dataGridViewRaffleTickets.DataSource = null;
                // Bind the tickets to the DataGridView
                var ticketBinding = _tickets.Select(ticket => new
                {
                    Id = ticket.Id, // Include the Id field
                    TicketNumber = ticket.TicketNumber,
                    Status = ticket.Status,
                    Participant = ticket.Participant?.Name ?? "N/A", // Use participant's name or "N/A" if null
                    Phone = ticket.Participant?.Phone ?? "N/A" // Use participant's phone or "N/A" if null
                }).ToList();
                dataGridViewRaffleTickets.DataSource = ticketBinding;
                // Set column headers
                dataGridViewRaffleTickets.Columns["Id"].Visible = false; // Hide the Id column
                dataGridViewRaffleTickets.Columns["TicketNumber"].HeaderText = "Boleto";
                dataGridViewRaffleTickets.Columns["Status"].HeaderText = "Estatus";
                dataGridViewRaffleTickets.Columns["Participant"].HeaderText = "Participante";
                dataGridViewRaffleTickets.Columns["Phone"].HeaderText = "Telefono";
                // Auto-resize columns for better readability
                dataGridViewRaffleTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading tickets: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtFilterTicketNumber_TextChanged(object sender, EventArgs e)
        {
            // Get the current text
            var textBox = sender as TextBox;
            if (textBox == null) return;
            // Remove non-numeric characters
            string filteredText = new string(textBox.Text.Where(char.IsDigit).ToArray());
            // Restrict the length to the maximum allowed digits
            if (filteredText.Length > _maxTicketDigits)
            {
                filteredText = filteredText.Substring(0, _maxTicketDigits);
            }
            // Update the TextBox with the filtered text
            textBox.Text = filteredText;
            // Move the cursor to the end of the text
            textBox.SelectionStart = filteredText.Length;
            // Perform dynamic filtering
            FilterTicketsByNumber(filteredText);
        }
        private void FilterTicketsByNumber(string ticketNumber)
        {
            try
            {
                // Filter tickets dynamically by ticket number
                var filteredTickets = _tickets
                    .Where(t => t.TicketNumber.Contains(ticketNumber, StringComparison.OrdinalIgnoreCase))
                    .Select(ticket => new
                    {
                        Id = ticket.Id, // Include the Id field
                        TicketNumber = ticket.TicketNumber,
                        Status = ticket.Status,
                        Participant = ticket.Participant?.Name ?? "N/A", // Use participant's name or "N/A" if null
                        Phone = ticket.Participant?.Phone ?? "N/A" // Use participant's phone or "N/A" if null
                    })
                    .ToList();
                // Bind the filtered tickets to the DataGridView
                dataGridViewRaffleTickets.DataSource = filteredTickets;
                // Set column headers
                dataGridViewRaffleTickets.Columns["Id"].Visible = false; // Hide the Id column
                dataGridViewRaffleTickets.Columns["TicketNumber"].HeaderText = "Boleto";
                dataGridViewRaffleTickets.Columns["Status"].HeaderText = "Estatus";
                dataGridViewRaffleTickets.Columns["Participant"].HeaderText = "Participante";
                dataGridViewRaffleTickets.Columns["Phone"].HeaderText = "Telefono";
                // Auto-resize columns for better readability
                dataGridViewRaffleTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al filtrar los boletos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewRaffleTickets_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the double-click is on a valid row (not the header row)
            if (e.RowIndex >= 0)
            {
                // Get the selected row
                var selectedRow = dataGridViewRaffleTickets.Rows[e.RowIndex];
                // Retrieve the ticket data from the selected row
                var ticketId = selectedRow.Cells["Id"].Value as string; // Retrieve the hidden Id
                var ticketNumber = selectedRow.Cells["TicketNumber"].Value as string;
                var status = selectedRow.Cells["Status"].Value as string;
                var participantName = selectedRow.Cells["Participant"].Value as string; // Retrieve participant name
                var phone = selectedRow.Cells["Phone"].Value as string; // Retrieve participant phone
                
                // Create a TicketDto object to store the selected ticket data
                _selectedTicket = new TicketDto
                {
                    Id = ticketId,
                    TicketNumber = ticketNumber,
                    Status = status,
                    Participant = new ParticipantDto
                    {
                        Name = participantName,
                        Phone = phone
                    }
                };
                // Enable or disable buttons based on the ticket status
                if (string.Equals(status, "DISPONIBLE", StringComparison.OrdinalIgnoreCase))
                {
                    btnSellTicket.Enabled = true;
                    btnEditTicket.Enabled = false;
                }
                else if (string.Equals(status, "VENDIDO", StringComparison.OrdinalIgnoreCase))
                {
                    btnSellTicket.Enabled = false;
                    btnEditTicket.Enabled = true;
                }
                else
                {
                    btnSellTicket.Enabled = false;
                    btnEditTicket.Enabled = false;
                }
            }
        }

        private void btnSellTicket_Click(object sender, EventArgs e)
        {
            // Ensure a ticket is selected
            if (_selectedTicket == null)
            {
                MessageBox.Show("No ticket selected. Please select a ticket first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Check if the ticket is available for sale
            if (!string.Equals(_selectedTicket.Status, "DISPONIBLE", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("The selected ticket is not available for sale.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Create and show SellTicketView
                var sellTicketView = new SellTicketView(_selectedTicket, _customAppContext, _apiService)
                {
                    MdiParent = this.MdiParent // Set the MDI parent
                };
                // Hide the current form
                this.Hide();
                // Show SellTicketView
                sellTicketView.FormClosed += (s, args) =>
                {
                    // Show the current form again when SellTicketView is closed
                    this.Show();
                    // Optionally refresh the DataGridView to reflect updated ticket status
                    InitializeTicketsAndRaffleData();
                    LoadTicketsIntoDataGridView();
                };
                sellTicketView.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while selling the ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditTicket_Click(object sender, EventArgs e)
        {
            // Ensure a ticket is selected
            if (_selectedTicket == null)
            {
                MessageBox.Show("No ticket selected. Please select a ticket first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Check if the ticket is available for sale
            if (!string.Equals(_selectedTicket.Status, "VENDIDO", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("The selected ticket is not available to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Create and show SellTicketView
                var editTicketView = new EditTicketView(_selectedTicket, _customAppContext, _apiService)
                {
                    MdiParent = this.MdiParent // Set the MDI parent
                };
                // Hide the current form
                this.Hide();
                // Show SellTicketView
                editTicketView.FormClosed += (s, args) =>
                {
                    // Show the current form again when SellTicketView is closed
                    this.Show();
                    // Optionally refresh the DataGridView to reflect updated ticket status
                    InitializeTicketsAndRaffleData();
                    LoadTicketsIntoDataGridView();
                };
                editTicketView.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while selling the ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
