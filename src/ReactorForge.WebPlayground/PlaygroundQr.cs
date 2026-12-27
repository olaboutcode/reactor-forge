using System.Text;
using ZXing;

namespace ReactorForge.WebPlayground;

/// <summary>
/// Draws a share URL as an SVG QR code.
/// </summary>
internal static class PlaygroundQr
{
    internal static string Draw(string text)
    {
        var matrix = new MultiFormatWriter().encode(text, BarcodeFormat.QR_CODE, 0, 0);
        var svg = new StringBuilder();
        svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" shape-rendering=\"crispEdges\" viewBox=\"0 0 ");
        svg.Append(matrix.Width);
        svg.Append(' ');
        svg.Append(matrix.Height);
        svg.Append("\"><rect width=\"");
        svg.Append(matrix.Width);
        svg.Append("\" height=\"");
        svg.Append(matrix.Height);
        svg.Append("\" fill=\"#fff\"/>");
        for (var y = 0; y < matrix.Height; y++)
        {
            for (var x = 0; x < matrix.Width; x++)
            {
                if (!matrix[x, y])
                {
                    continue;
                }

                svg.Append("<rect x=\"");
                svg.Append(x);
                svg.Append("\" y=\"");
                svg.Append(y);
                svg.Append("\" width=\"1\" height=\"1\"/>");
            }
        }

        svg.Append("</svg>");
        return svg.ToString();
    }
}
