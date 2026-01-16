using Exiled.API.Features;
using System;
using Player = Exiled.Events.Handlers.Player;

namespace HosgeldinPlugini
{
    public class Plugin : Plugin<Config>
    {
        public override string Author => "AliberatDev7";
        public override string Name => "HosgeldinPlugini";
        public override string Prefix => "hosgeldin_msg";
        public override Version RequiredExiledVersion => new Version(9, 0, 0); // Exiled 9.x ile uyumlu

        private EventHandlers _handlers;

        public override void OnEnabled()
        {
            // Handler sınıfını başlat
            _handlers = new EventHandlers(Config);

            // Eventi kaydet (Oyuncu doğrulandığında)
            Player.Verified += _handlers.OnVerified;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            // Event kaydını sil (Plugin kapatıldığında hata vermemesi için)
            Player.Verified -= _handlers.OnVerified;

            _handlers = null;

            base.OnDisabled();
        }
    }
}