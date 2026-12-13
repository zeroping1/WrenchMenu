using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

internal static class GenerateIcon
{
    private static void Main()
    {
        using (var bitmap = new Bitmap(256, 256, PixelFormat.Format32bppArgb))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                graphics.Clear(Color.Transparent);
                using (var path = new GraphicsPath())
                {
                    const int inset = 8, diameter = 54, edge = 248;
                    path.AddArc(inset, inset, diameter, diameter, 180, 90);
                    path.AddArc(edge - diameter, inset, diameter, diameter, 270, 90);
                    path.AddArc(edge - diameter, edge - diameter, diameter, diameter, 0, 90);
                    path.AddArc(inset, edge - diameter, diameter, diameter, 90, 90);
                    path.CloseFigure();
                    using (var fill = new LinearGradientBrush(new Rectangle(8, 8, 240, 240), Color.FromArgb(30, 38, 54), Color.FromArgb(12, 16, 24), 45f)) graphics.FillPath(fill, path);
                    using (var border = new Pen(Color.FromArgb(255, 83, 55), 7f)) graphics.DrawPath(border, path);
                }
                using (var font = new Font("Segoe UI", 145f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var brush = new SolidBrush(Color.White))
                using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    graphics.DrawString("W", font, brush, new RectangleF(14, 9, 228, 225), format);
                using (var pen = new Pen(Color.FromArgb(255, 83, 55), 9f))
                {
                    pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                    graphics.DrawLine(pen, 184, 177, 222, 215);
                }
            }
            using (var png = new MemoryStream())
            {
                bitmap.Save(png, ImageFormat.Png); byte[] image = png.ToArray();
                using (var file = new FileStream("WrenchMenu.ico", FileMode.Create, FileAccess.Write))
                using (var writer = new BinaryWriter(file))
                {
                    writer.Write((ushort)0); writer.Write((ushort)1); writer.Write((ushort)1);
                    writer.Write((byte)0); writer.Write((byte)0); writer.Write((byte)0); writer.Write((byte)0);
                    writer.Write((ushort)1); writer.Write((ushort)32); writer.Write((uint)image.Length); writer.Write((uint)22); writer.Write(image);
                }
            }
        }
    }
}
