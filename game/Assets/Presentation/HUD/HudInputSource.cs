// Eclipsia Framework V2 ticket B - merge semantic input sources.
// Touch HUD + keyboard/gamepad adapter feed ElyraController together:
// strongest move vector wins (thumbs and keys never fight), run/dash OR.
// Lives in the HUD folder for this ticket; integrator may promote it to
// Presentation root when wiring the bootstrap.
using Eclipsia.Gameplay;

namespace Eclipsia.Presentation.Hud
{
    public sealed class CompositeInputSource : IElyraInputSource
    {
        private readonly IElyraInputSource[] _sources;

        public CompositeInputSource(params IElyraInputSource[] sources)
        {
            _sources = sources ?? new IElyraInputSource[0];
        }

        public ElyraInput Read()
        {
            var result = new ElyraInput();
            float bestMagnitude = -1f;
            for (int i = 0; i < _sources.Length; i++)
            {
                if (_sources[i] == null) continue;
                ElyraInput input = _sources[i].Read();
                float magnitude = input.Move.LengthSquared;
                if (magnitude > bestMagnitude)
                {
                    bestMagnitude = magnitude;
                    result.Move = input.Move;
                }
                result.RunHeld |= input.RunHeld;
                result.DashPressed |= input.DashPressed;
            }
            return result;
        }
    }
}
