using Microsoft.Extensions.DependencyInjection;
using raffle.Windows;
using Raffle.DTOs;
using Raffle.Services;
using Raffle.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YourNamespace.Services;

namespace Raffle.Windows
{
    public partial class PrincipalView : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ApiService _apiService;
        private readonly CustomAppContext _customAppContext;
        private readonly BackendManager _backendManager;
        // Constructor injection for IServiceProvider
        public PrincipalView(IServiceProvider serviceProvider, ApiService apiService, CustomAppContext customAppContext, BackendManager backendManager)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            _customAppContext = customAppContext ?? throw new ArgumentNullException(nameof(customAppContext));
            _backendManager = backendManager ?? throw new ArgumentNullException(nameof(backendManager));
            InitializeComponent();
            ManageBackendServices();
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                // Hide the current form
                this.Hide();
                // Use _serviceProvider to resolve the CreateRaffle form
                var createRaffleView = _serviceProvider.GetRequiredService<CreateRaffleView>();
                // Show the CreateRaffle form as a dialog
                createRaffleView.ShowDialog();
            }
            catch (Exception ex)
            {
                // Log or display the error
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure the current form is shown again after the dialog is closed
                if (!this.IsDisposed)
                {
                    this.Show();
                }
            }
        }

        private void btnSelectRaffle_Click(object sender, EventArgs e)
        {
            CheckIfTheresRafflesToContinue();
        }
        private async Task<int> CheckTotalNumberOfRaffles()
        {
            try
            {
                var totalNumberOfRaffles = await _apiService.GetAsync<int>("/v1/raffle/total-number-of-raffles");
                return totalNumberOfRaffles;
            }
            catch (Exception ex)
            {
                // Handle errors and display them
                MessageBox.Show($"Error: {ex.Message}");
                return 0; // Return a default value in case of an error
            }
        }

        private async void CheckIfTheresRafflesToContinue()
        {
            try
            {
                _customAppContext.ClearRaffleId();
                var totalNumberOfRaffles = await CheckTotalNumberOfRaffles(); // Await the asynchronous method
                if (totalNumberOfRaffles < 1)
                {
                    MessageBox.Show("No hay sorteos disponibles, crea uno para continuar!!!");
                    
                }
                else
                {
                    var selectRaffleView = _serviceProvider.GetRequiredService<SelectRaffleView>();
                    this.Hide();
                    selectRaffleView.ShowDialog();
                    this.Show();
                }

            }
            catch (Exception ex)
            {
                // Handle errors and display them
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        private async void ManageBackendServices()
        {
            try
            {
                // Initialize and start the backend
                _backendManager.StartBackend();
                bool isBackendHealthy = false;
                int retries = 15; // 30 seconds timeout (15 * 2 seconds)
                for (int i = 0; i < retries; i++)
                {
                    if (await _backendManager.IsBackendHealthy())
                    {
                        isBackendHealthy = true;
                        break;
                    }
                    await Task.Delay(2000); // Wait 2 seconds before retrying
                }
                if (!isBackendHealthy)
                {
                    throw new InvalidOperationException("The backend is not responding or failed to start.");
                }
                // Inform the user that the backend is running
                MessageBox.Show("The backend is running and healthy. The application is ready to use.",
                    "Backend Running",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Handle errors during backend startup or health check
                MessageBox.Show($"Failed to start or validate the backend: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Environment.Exit(1); // Exit the application if the backend cannot start or is unhealthy
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try
            {
                // Stop the backend when the application is closing
                _backendManager?.StopBackend();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to stop the backend: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}