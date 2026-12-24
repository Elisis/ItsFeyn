using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Point = System.Windows.Point;

namespace ItsFeyn
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private int MAX_COLORS = 2;

        private Point currentMousePos;
        bool mouseDownOnCanvas = false;
        private int lastAddedLine = -1;

        private int colorWheel = 0;

        public MainWindow()
        {
            currentMousePos = new Point();
            InitializeComponent();
            
        }

        public MainWindow(Uri fileToOpen) : this() { }

        private void Draw_Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && mouseDownOnCanvas)
            {
                if (lastAddedLine != -1)
                {
                    Draw_Canvas.Children.RemoveAt(lastAddedLine); // Remove preview line
                    // Debug.WriteLine($"Removed index {lastAddedLine}");
                }


                Line line = new Line();
                line.MouseUp += Draw_Canvas_MouseUp; // Ensure the event still triggers when the mouse is over a line

                line.Stroke = new SolidColorBrush(GetColor(colorWheel));
                line.X1 = currentMousePos.X;
                line.Y1 = currentMousePos.Y;
                line.X2 = e.GetPosition(Draw_Canvas).X;
                line.Y2 = e.GetPosition(Draw_Canvas).Y;

                lastAddedLine = Draw_Canvas.Children.Add(line);
                // Debug.WriteLine($"Written to index {lastAddedLine}");
            }


        }

        private void Draw_Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) {

                mouseDownOnCanvas = true;

                this.currentMousePos = e.GetPosition(Draw_Canvas);

                // Debug.WriteLine($"Index at {lastAddedLine} at MD");
            } else if (e.MiddleButton == MouseButtonState.Pressed)
            {
                Draw_Canvas.Children.Clear();
            }

            


        }

        private void Draw_Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            lastAddedLine = -1;
            mouseDownOnCanvas = false;
            // Debug.WriteLine("MouseUP triggered");
        }

        private void Draw_Canvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                incrementColorWheel();
            }
            else
            {
                decrementColorWheel();
            }

            Color_Rect.Fill = new SolidColorBrush(GetColor(colorWheel));

        }

        private void incrementColorWheel()
        {
            
            if (colorWheel >= MAX_COLORS - 1)
            {
                colorWheel = 0;
            } else
            {
                colorWheel++;
            }

        }

        private void decrementColorWheel()
        {
            if (colorWheel == 0)
            {
                colorWheel = MAX_COLORS - 1;
            } else
            {
                this.colorWheel--;
            }

            
        }

        private static System.Windows.Media.Color GetColor(int n)
        {
            switch (n) {

                case 0:
                    return Colors.Red;
                case 1:
                    return Colors.Blue;


                default:
                    return Colors.Green;


            }
        }

        
    }
}
