using System;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Raffle.Util;
using YourNamespace.Services;
namespace raffle.Windows
{
    public partial class CreateRaffleView : Form
    {
        private readonly ErrorProvider _errorProvider;
        private readonly ApiService _apiService;
        private readonly CustomAppContext _customAppContext;
        private readonly IServiceProvider _serviceProvider;
        public CreateRaffleView(ApiService apiService, IServiceProvider serviceProvider, CustomAppContext customAppContext)
        {
            InitializeComponent();
            _errorProvider = new ErrorProvider();
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _customAppContext = customAppContext ?? throw new ArgumentNullException(nameof(customAppContext));
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ValidateAndCreateNewRaffle();
        }
        private void buttonCloseApp_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool ValidateInputs()
        {
            bool isValid = true;
            // Validate Raffle Name
            if (string.IsNullOrWhiteSpace(textBoxRaffleName.Text))
            {
                _errorProvider.SetError(textBoxRaffleName, "El nombre del sorteo no debe estar vacio.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(textBoxRaffleName, string.Empty);
            }
            // Validate Raffle Description
            if (string.IsNullOrWhiteSpace(textBoxRaffleDescription.Text))
            {
                _errorProvider.SetError(textBoxRaffleDescription, "La descripcion del sorteo no debe estar vacia.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(textBoxRaffleDescription, string.Empty);
            }
            // Validate Raffle Ticket Price
            if (!double.TryParse(textBoxRaffleTicketPrice.Text, out double ticketPrice) || ticketPrice <= 0)
            {
                _errorProvider.SetError(textBoxRaffleTicketPrice, "El precio del boleto debe ser un numero positivo.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(textBoxRaffleTicketPrice, string.Empty);
            }
            // Validate Initial Date
            if (dateTimePickerRaffleInitialDate.Value.Year < DateTime.Now.Year)
            {
                _errorProvider.SetError(dateTimePickerRaffleInitialDate, "La fecha inicial del sorteo no debe ser de años previos al año corriente.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(dateTimePickerRaffleInitialDate, string.Empty);
            }
            // Validate Raffle Date
            if (dateTimePickerRaffleDate.Value <= dateTimePickerRaffleInitialDate.Value)
            {
                _errorProvider.SetError(dateTimePickerRaffleDate, "La fecha del sorteo debe ser posterior a la fecha inicial.");
                isValid = false;
            }
            else
            {
                _errorProvider.SetError(dateTimePickerRaffleDate, string.Empty);
            }
            return isValid;
        }
        private async void ValidateAndCreateNewRaffle()
        {
            try
            {
                if (ValidateInputs())
                {
                    // Prepare the JSON payload
                    var requestPayload = new
                    {
                        name = textBoxRaffleName.Text,
                        description = textBoxRaffleDescription.Text,
                        startDate = dateTimePickerRaffleInitialDate.Value.ToString("dd-MM-yyyy"),
                        endDate = dateTimePickerRaffleDate.Value.ToString("dd-MM-yyyy"),
                        prize = textBoxRaffleTicketPrice.Text,
                        status = "ACTIVE",
                        numberOfTickets = "10"
                    };
                    // Call the API and get the raffle ID
                    var raffleId = await CreateRaffleViaApi(requestPayload);
                    if (!string.IsNullOrEmpty(raffleId))
                    {
                        MessageBox.Show($"El sorteo se creo exitosamente con el ID: {raffleId}!");
                        _customAppContext.CurrentRaffleId = raffleId;
                        var menuView = _serviceProvider.GetRequiredService<MenuView>();
                        this.Hide();
                        menuView.ShowDialog();
                        _customAppContext.ClearRaffleId();
                        this.Dispose();
                    }
                    else
                    {
                        MessageBox.Show("Failed to create the raffle. Please try again.");
                        this.Dispose();
                    }
                }
                else
                {
                    MessageBox.Show("Arregla los errores antes de avanzar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creando el sorteo :(: {ex.Message}");
            }
        }
        private async Task<string> CreateRaffleViaApi(object requestPayload)
        {
            try
            {
                // Send the POST request using ApiService
                var response = await _apiService.PostAsync<JsonElement>("/v1/raffle", requestPayload);
                // Parse the response JSON
                var responseJson = response;
                // Extract the message field
                if (responseJson.TryGetProperty("message", out var messageElement))
                {
                    var message = messageElement.GetString();
                    // Split the message by ":", extract the number, and return it
                    var parts = message.Split(':');
                    if (parts.Length > 1 && int.TryParse(parts[1].Trim(), out var raffleId))
                    {
                        return raffleId.ToString();
                    }
                }
                return null; // Return null if the ID could not be extracted
            }
            catch (Exception ex)
            {
                // Handle errors and display them
                MessageBox.Show($"Error creating raffle: {ex.Message}");
                return null;
            }
        }
    }
}
