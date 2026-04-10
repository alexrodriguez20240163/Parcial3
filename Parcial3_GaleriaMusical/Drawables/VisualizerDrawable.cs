using System;
using System.Collections.Generic;
using System.Text;

namespace Parcial3_GaleriaMusical.Drawables
{
    internal class VisualizerDrawable : IDrawable
    {
        public float Progress { get; set; } // 0.0 a 1.0
        public float Volume { get; set; } // 0.0 a 1.0
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            // Fondo
            canvas.FillColor = Colors.Black;
            canvas.FillRectangle(dirtyRect);
            // Barra de progreso
            float progressWidth = dirtyRect.Width * Progress;
            canvas.FillColor = Colors.Green;
            canvas.FillRectangle(0, dirtyRect.Height - 10, progressWidth, 10);
            // Indicador de volumen (3 círculos)
            float volumeRadius = 20 * Volume;
            canvas.FillColor = Colors.Blue;
            canvas.FillCircle(50, dirtyRect.Height / 2, volumeRadius);
            canvas.FillCircle(150, dirtyRect.Height / 2, volumeRadius * 0.7f);
            canvas.FillCircle(250, dirtyRect.Height / 2, volumeRadius * 0.5f);
        }
    }
}
