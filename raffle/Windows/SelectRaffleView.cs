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
using raffle;
using Raffle.DTOs;
using Raffle.Util;
using YourNamespace.Services;

namespace Raffle.Windows
{
    public partial class SelectRaffleView : Form
    {
        private readonly ApiService _apiService;
        private readonly IServiceProvider _serviceProvider;
        private readonly CustomAppContext _customAppContext;
        public SelectRaffleView(ApiService apiService, IServiceProvider serviceProvider, CustomAppContext customAppContext)
        {
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
            InitializeComponent();
            // Call the method to load raffles into the ComboBox during initialization
            LoadRafflesIntoComboBox();
            _serviceProvider = serviceProvider;
            _customAppContext = customAppContext;
        }
        private async void LoadRafflesIntoComboBox()
        {
            try
            {
                // Fetch the list of raffles from the API
                var raffles = await _apiService.GetAsync<List<RaffleDto>>("/v1/raffle/all");
                // Bind the combobox to the list of raffles
                cmbboxSelectRaffle.DataSource = raffles;
                cmbboxSelectRaffle.DisplayMember = "Name"; // Display the "Name" field in the dropdown
                cmbboxSelectRaffle.ValueMember = "Id";    // Use the "Id" field as the value
                // Set the ComboBox to prevent user editing
                cmbboxSelectRaffle.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                // Handle errors and display them
                MessageBox.Show($"Error loading raffles: {ex.Message}");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            //Validate and set the raffle id in the Custom App Context
            if (cmbboxSelectRaffle.SelectedValue == null)
            {
                MessageBox.Show("Please select a raffle to continue.");
                return;
            }

            // Set the raffle id in the App Context
            var selectedRaffleId = (string)cmbboxSelectRaffle.SelectedValue;
            _customAppContext.CurrentRaffleId = selectedRaffleId;
            
            //Open de Menu view
            var menuView = _serviceProvider.GetRequiredService<MenuView>();
            this.Hide();
            menuView.ShowDialog();
            _customAppContext.ClearRaffleId();
            this.Dispose();
        }
    }
}
