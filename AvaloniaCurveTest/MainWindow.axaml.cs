using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using LiveChartsCore.Defaults;

namespace AvaloniaCurveTest
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var random = new Random();
            ScottAvaPlot.Plot.Title("ScottPlot");
            var axis = ScottAvaPlot.Plot.Axes.DateTimeTicksBottom();
            var tickGen = (ScottPlot.TickGenerators.DateTimeAutomatic)axis.TickGenerator;
            tickGen.LabelFormatter = DateTimeFormatter;
            var logger = ScottAvaPlot.Plot.Add.DataLogger();
            var points = new ObservableCollection<DateTimePoint>();
            XamlLineSeries.Values = points;
            XamlDateTimeAxis.DateFormatter = DateTimeFormatter;
            Task.Run(async () =>
            {
                for (var i = 0; i < 1000; i++)
                {
                    var dt = DateTime.Now;
                    var value = random.Next(0, 50);
                    logger.Add(dt.ToOADate(), value);
                    ScottAvaPlot.Refresh();
                    lock (CartesianChart.SyncContext)
                    {
                        points.Add(new DateTimePoint(dt, value));
                    }
                    await Task.Delay(10);
                }
            });
        }
        
        private static string DateTimeFormatter(DateTime dt)
        {
            return dt.ToString("HH:mm:ss.fff");
        }
    }
}