using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace muhasebeb
{
    internal class helper
    {
        public static void StyleListView(System.Windows.Forms.ListView lv)
        {
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.GridLines = false;
            lv.HideSelection = false;
            lv.BackColor = Color.FromArgb(245, 245, 245);
            lv.ForeColor = Color.FromArgb(30, 30, 30);
            lv.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lv.BorderStyle = BorderStyle.None;

            // Alternatif satır renklendirme
            lv.OwnerDraw = true;
            lv.DrawColumnHeader += (s, e) => {
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(230, 230, 230)), e.Bounds);
                e.Graphics.DrawString(e.Header.Text, lv.Font, Brushes.Black, e.Bounds);
            };
            lv.DrawItem += (s, e) => e.DrawDefault = true;
            lv.DrawSubItem += (s, e) => {
                Color bg = e.ItemIndex % 2 == 0
                    ? Color.FromArgb(255, 255, 255)
                    : Color.FromArgb(240, 240, 240);
                e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lv.Font, e.Bounds, lv.ForeColor);
            };
            lv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }
    }
}
