using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace nawab_sweets.Forms
{
    public class CustomCardPanel : Panel
    {
        public string CardTitle { get; set; } = "Card Title";
        public string CardIcon { get; set; } = "🍔"; // Unicode emoji/symbol

        public CustomCardPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent; // Important for the overlapping orange box effect
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Dimensions
            int orangeBoxWidth = 70;
            int orangeBoxHeight = 70;
            int topOffset = 25; // How much the orange box sticks out above the dark card

            Color darkCardColor = Color.FromArgb(22, 30, 35); // #161e23
            Color orangeColor = Color.FromArgb(243, 112, 33); // #f37021

            // Draw dark card
            Rectangle darkRect = new Rectangle(0, topOffset, Width, Height - topOffset);
            using (var darkBrush = new SolidBrush(darkCardColor))
            {
                e.Graphics.FillRectangle(darkBrush, darkRect);
            }

            // Draw orange box
            Rectangle orangeRect = new Rectangle(15, 0, orangeBoxWidth, orangeBoxHeight);
            using (var orangeBrush = new SolidBrush(orangeColor))
            {
                e.Graphics.FillRectangle(orangeBrush, orangeRect);
            }

            // Draw Icon
            StringFormat sfIcon = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            using (var iconFont = new Font("Segoe UI Emoji", 28, FontStyle.Regular))
            using (var iconBrush = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(CardIcon, iconFont, iconBrush, orangeRect, sfIcon);
            }

            // Draw Title Text
            StringFormat sfTitle = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            Rectangle titleRect = new Rectangle(0, orangeRect.Bottom + 10, Width, Height - (orangeRect.Bottom + 10));
            using (var titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(CardTitle, titleFont, titleBrush, titleRect, sfTitle);
            }
        }
    }
}
