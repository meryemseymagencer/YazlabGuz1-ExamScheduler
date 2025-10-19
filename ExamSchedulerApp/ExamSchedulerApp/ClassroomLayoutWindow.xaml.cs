using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ExamSchedulerApp
{
    public partial class ClassroomLayoutWindow : Window
    {
        private int _rowCount;
        private int _columnCount;
        private int _seatType;

        public ClassroomLayoutWindow(int rowCount, int columnCount, int seatType)
        {
            InitializeComponent();
            _rowCount = rowCount;
            _columnCount = columnCount;
            _seatType = seatType;

            DrawLayout();
        }

        private void DrawLayout()
        {
            seatPanel.Children.Clear();

            for (int r = 0; r < _rowCount; r++)
            {
                StackPanel rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(5)
                };

                for (int c = 0; c < _columnCount; c++)
                {
                    Border seatGroup = new Border
                    {
                        Background = Brushes.LightGray,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(1),
                        Margin = new Thickness(3),
                        Padding = new Thickness(5)
                    };

                    StackPanel seatStack = new StackPanel
                    {
                        Orientation = Orientation.Vertical
                    };

                    for (int i = 0; i < _seatType; i++)
                    {
                        seatStack.Children.Add(new Rectangle
                        {
                            Width = 30,
                            Height = 20,
                            Fill = Brushes.Green,
                            Margin = new Thickness(1)
                        });
                    }

                    seatGroup.Child = seatStack;
                    rowPanel.Children.Add(seatGroup);
                }

                seatPanel.Children.Add(rowPanel);
            }
        }
    }
}
