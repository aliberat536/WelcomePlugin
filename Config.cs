using Exiled.API.Interfaces;
using System.ComponentModel;

namespace HosgeldinPlugini
{
    public class Config : IConfig
    {
        [Description("Pluginin aktif olup olmadığını belirler.")]
        public bool IsEnabled { get; set; } = true;

        [Description("Debug mesajlarını konsolda gösterir.")]
        public bool Debug { get; set; } = false;

        [Description("Oyuncu sunucuya girdiğinde ekranda çıkacak mesaj. {player} yazan yere oyuncunun adı gelir.")]
        public string WelcomeMessage { get; set; } = "<color=green>Sunucumuza Hoşgeldin, {player}!</color>\n<color=yellow>İyi eğlenceler dileriz.</color>";

        [Description("Mesajın ekranda kalma süresi (saniye cinsinden).")]
        public ushort Duration { get; set; } = 10;
    }
}