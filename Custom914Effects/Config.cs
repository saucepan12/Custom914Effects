using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Custom914Effects.Utils;
using Exiled.API.Interfaces;
using Exiled.API.Enums;

namespace Custom914Effects
{
    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;

        public int MinAhp { get; set; } = 5;
        public int MaxAhp { get; set; } = 40;
        public CustomEffect[] RandomEffects = new[] {
            new CustomEffect(EffectType.MovementBoost, float.MaxValue, 20),
            new CustomEffect(EffectType.Scp207, float.MaxValue, 1),
            new CustomEffect(EffectType.AntiScp207, float.MaxValue, 1)
        };
    }
}
