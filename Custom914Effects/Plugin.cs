using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Custom914Effects.Utils;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Scp914;
using LabApi.Features.Console;

namespace Custom914Effects
{
    public class Plugin: Plugin<Config>
    {
        public override string Name => "Custom914Effects";
        public override string Prefix => "Custom914Effects";
        public override string Author => "saucepan";
        public override Version Version => new Version(1, 0, 0);

        public override void OnEnabled()
        {
            Exiled.Events.Handlers.Scp914.UpgradingPlayer += On914UpgradingPlayer;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Scp914.UpgradingPlayer -= On914UpgradingPlayer;

            base.OnDisabled();
        }

        private void On914UpgradingPlayer(UpgradingPlayerEventArgs ev)
        {
            Player player = ev.Player;
            if (player.IsScp) { return; }
            Random random = new Random();

            switch (random.Next(3))
            {
                case 0:
                    CustomEffect effect = Config.RandomEffects[random.Next(Config.RandomEffects.Length)];
                    player.EnableEffect(effect.Type, effect.Intensity, effect.Duration);
                    break;
                case 1:
                    player.Kill("Убит 914");
                    break;
                case 2:
                    int min = Config.MinAhp;
                    int max = Config.MaxAhp;
                    player.AddAhp(random.Next(max - min + 1) + min, decay: 0);
                    break;
                default:
                    Logger.Debug("Ошибка с эффектом 914");
                    break;
            }
        }
    }
}
