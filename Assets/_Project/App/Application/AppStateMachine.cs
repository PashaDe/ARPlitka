using System;
using ARPlitka.App.Domain;

namespace ARPlitka.App.Application
{
    public sealed class AppStateMachine
    {
        public AppStateMachine(AppMode initialMode = AppMode.Scan)
        {
            CurrentMode = initialMode;
        }

        public AppMode CurrentMode { get; private set; }

        public event Action<AppMode> ModeChanged;

        public void SwitchTo(AppMode nextMode)
        {
            if (CurrentMode == nextMode)
            {
                return;
            }

            CurrentMode = nextMode;
            ModeChanged?.Invoke(nextMode);
        }
    }
}
