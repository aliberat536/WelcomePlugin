using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;

namespace HosgeldinPlugini
{
    public class EventHandlers
    {
        private readonly Config _config;

        public EventHandlers(Config config)
        {
            _config = config;
        }

        public void OnVerified(VerifiedEventArgs ev)
        {
            // Eğer config'de mesaj boşsa hiçbir şey yapma
            if (string.IsNullOrEmpty(_config.WelcomeMessage))
                return;

            // {player} kısmını oyuncunun gerçek ismiyle değiştir
            string message = _config.WelcomeMessage.Replace("{player}", ev.Player.Nickname);

            // Oyuncuya broadcast (duyuru) gönder
            ev.Player.Broadcast(_config.Duration, message);
        }
    }
}