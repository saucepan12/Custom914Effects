using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Enums;

namespace Custom914Effects.Utils
{
    public class CustomEffect
    {
        public EffectType Type;
        public float Duration;
        public byte Intensity;

        public CustomEffect(EffectType type, float duration, byte intensity)
        {
            Type = type;
            Duration = duration;
            Intensity = intensity;
        }
    }
}
