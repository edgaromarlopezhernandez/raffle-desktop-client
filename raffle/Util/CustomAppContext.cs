namespace Raffle.Util
{
    public class CustomAppContext
    {
        private string? _currentRaffleId;
        public string? CurrentRaffleId
        {
            get => _currentRaffleId;
            set => _currentRaffleId = string.IsNullOrWhiteSpace(value) ? null : value;
        }
        public bool IsUsable => !string.IsNullOrEmpty(_currentRaffleId);
        public void ClearRaffleId()
        {
            _currentRaffleId = null;
        }
    }
}