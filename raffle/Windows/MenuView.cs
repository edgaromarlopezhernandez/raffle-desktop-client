using Microsoft.Extensions.DependencyInjection;
using raffle.Windows;
using Raffle.DTOs;
using Raffle.Util;
using YourNamespace.Services;
namespace raffle
{
    public partial class MenuView : Form
    {
        private readonly CustomAppContext _customAppContext;
        private readonly ApiService _apiService;
        private readonly IServiceProvider _serviceProvider;
        public MenuView(ApiService apiService, CustomAppContext customAppContext, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
            this._apiService = apiService;
            this._customAppContext = customAppContext;
            this._serviceProvider = serviceProvider;
            //Validate if context is not null
            if (!_customAppContext.IsUsable)
            {
                throw new ArgumentException("No hay rifa seleccionada para trabajar :(");
            }
            ShowDashboard();
        }

        private async void LoadRaffleDetails()
        {
            try
            {

                //MessageBox.Show(_customAppContext.CurrentRaffleId);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
        private void dashboardToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ShowDashboard();
        }
        private void ShowDashboard()
        {
            try
            {
                // Check if the DashboardView is already open
                foreach (Form form in this.MdiChildren)
                {
                    if (form is DashboardView)
                    {
                        form.Activate();
                        return;
                    }
                }
                // Resolve DashboardView from the service provider
                var dashboardView = _serviceProvider.GetRequiredService<DashboardView>();
                // Set the MDI parent and show the form
                dashboardView.MdiParent = this;
                dashboardView.Show();
                LoadRaffleDetails();
            }
            catch (InvalidOperationException ex)
            {
                // Handle errors related to resolving the service
                MessageBox.Show($"Failed to load the DashboardView: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void boletosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowBoletos();
        }
        private void ShowBoletos()
        {
            try
            {
                // Check if the BoletosView is already open
                foreach (Form form in this.MdiChildren)
                {
                    if (form is BoletosView)
                    {
                        form.Activate();
                        return;
                    }
                }
                // Resolve BoletosView from the service provider
                var boletosView = _serviceProvider.GetRequiredService<BoletosView>();
                boletosView.MdiParent = this;
                boletosView.Show();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Failed to load the BoletosView: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "¿En verdad deseas salir de la app?",
                "Confirmacion de salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void cambiarDeSorteoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "¿En verdad deseas cambiar de sorteo?",
                "Confirmacion de salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
