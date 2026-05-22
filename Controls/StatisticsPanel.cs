using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectPAW_DumitruSimona.Controls
{
    public class StatisticsPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<int> Values { get; set; } = new List<int>();

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Values.Count == 0)
                return;

            Graphics g = e.Graphics;

            int margin = 40;
            int barWidth = 50;
            int maxHeight = Height - 80;
            int maxValue = Values.Max();

            for (int i = 0; i < Values.Count; i++)
            {
                int barHeight = maxValue == 0 ? 0 : Values[i] * maxHeight / maxValue;
                int x = margin + i * 90;
                int y = Height - margin - barHeight;

                g.FillRectangle(Brushes.CornflowerBlue, x, y, barWidth, barHeight);
                g.DrawString($"Year {i + 1}", Font, Brushes.Black, x, Height - 35);
                g.DrawString(Values[i].ToString(), Font, Brushes.Black, x + 10, y - 20);
            }
        }
    }
}
