using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyWampSSL
{
    /// <summary>
    /// A compact, themed two-segment EN / FR toggle. Clicking a segment switches the
    /// whole app's language instantly via <see cref="Loc"/>; the active segment is
    /// highlighted in the accent colour. Stays in sync if the language changes elsewhere.
    /// </summary>
    public sealed class LanguageSwitcher : Panel
    {
        private readonly Button _en;
        private readonly Button _fr;

        private static readonly Color Accent     = Color.FromArgb(70, 110, 165);
        private static readonly Color Idle        = Color.White;
        private static readonly Color IdleText    = Color.FromArgb(70, 80, 95);
        private static readonly Color ActiveText  = Color.White;
        private static readonly Color BorderColour = Color.FromArgb(150, 165, 190);
        private static readonly Color HoverIdle   = Color.FromArgb(225, 232, 244);

        public LanguageSwitcher()
        {
            DoubleBuffered = true;
            Size = new Size(108, 28);
            BackColor = BorderColour; // shows through as a 1px divider/frame

            _en = MakeSegment("EN", Loc.English);
            _fr = MakeSegment("FR", Loc.French);
            Controls.Add(_en);
            Controls.Add(_fr);

            Loc.LanguageChanged += UpdateState;
            Resize += (_, _) => LayoutSegments();

            LayoutSegments();
            UpdateState();
        }

        private static Button MakeSegment(string text, string code)
        {
            var b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TabStop = false,
                Cursor = Cursors.Hand,
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (_, _) => Loc.SetLanguage(code);
            return b;
        }

        private void LayoutSegments()
        {
            const int frame = 1;
            int innerW = Width - frame * 2;
            int innerH = Height - frame * 2;
            int half = innerW / 2;
            _en.SetBounds(frame, frame, half, innerH);
            _fr.SetBounds(frame + half, frame, innerW - half, innerH);
        }

        private void UpdateState()
        {
            bool fr = Loc.CurrentLanguage == Loc.French;
            Style(_en, !fr);
            Style(_fr, fr);
        }

        private static void Style(Button b, bool active)
        {
            b.BackColor = active ? Accent : Idle;
            b.ForeColor = active ? ActiveText : IdleText;
            b.FlatAppearance.MouseOverBackColor = active ? Accent : HoverIdle;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Loc.LanguageChanged -= UpdateState;
            base.Dispose(disposing);
        }
    }
}
