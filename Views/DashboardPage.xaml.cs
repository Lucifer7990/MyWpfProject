using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyWpfApptest.Views;

public partial class DashboardPage : UserControl
{

    public DashboardPage()
    {
        InitializeComponent();

        double[] dataX = { 1, 2, 3, 4, 5 };
        double[] dataY = { 1, 4, 9, 16, 25 };
        WpfPlot1.Plot.Add.Scatter(dataX, dataY);
        // WpfPlot1.Plot.HideGrid();
        WpfPlot1.Plot.Axes.Bottom.FrameLineStyle.Width = 0;
        WpfPlot1.Plot.Axes.Right.FrameLineStyle.Width = 0;
        WpfPlot1.Plot.Axes.Top.FrameLineStyle.Width = 0;
        WpfPlot1.Plot.Axes.Left.FrameLineStyle.Width = 0;
        WpfPlot1.Plot.Axes.Bottom.MajorTickStyle.Length = 0;
        WpfPlot1.Plot.Axes.Left.MajorTickStyle.Length = 0;
        WpfPlot1.Plot.Axes.Bottom.MinorTickStyle.Length = 0;
        WpfPlot1.Plot.Axes.Left.MinorTickStyle.Length = 0;
        ScottPlot.TickGenerators.NumericAutomatic tickGenX = new();
        tickGenX.TargetTickCount = 6;
        WpfPlot1.Plot.Axes.Bottom.TickGenerator = tickGenX;

        ScottPlot.TickGenerators.NumericAutomatic tickGenY = new();
        tickGenY.TargetTickCount = 5;
        WpfPlot1.Plot.Axes.Left.TickGenerator = tickGenY;
        WpfPlot1.Refresh();

        WpfPlot2.Plot.Add.Scatter(dataX, dataY);
        WpfPlot2.Plot.Axes.Bottom.FrameLineStyle.Width = 0;
        WpfPlot2.Plot.Axes.Right.FrameLineStyle.Width = 0;
        WpfPlot2.Plot.Axes.Top.FrameLineStyle.Width = 0;
        WpfPlot2.Plot.Axes.Left.FrameLineStyle.Width = 0;
        WpfPlot2.Plot.Axes.Bottom.MajorTickStyle.Length = 0;
        WpfPlot2.Plot.Axes.Left.MajorTickStyle.Length = 0;
        WpfPlot2.Plot.Axes.Bottom.MinorTickStyle.Length = 0;
        WpfPlot2.Plot.Axes.Left.MinorTickStyle.Length = 0;
        WpfPlot2.Plot.HideGrid();
        WpfPlot2.Refresh();

        // Create a sample DataTable
        DataTable dt = new DataTable();
        dt.Columns.Add("Date", typeof(DateTime));
        dt.Columns.Add("Sales", typeof(decimal));
        dt.Columns.Add("Profit", typeof(decimal));

        // Add sample rows
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);
        dt.Rows.Add(DateTime.Today.AddDays(-4), 1200, 300);
        dt.Rows.Add(DateTime.Today.AddDays(-3), 1500, 400);
        dt.Rows.Add(DateTime.Today.AddDays(-2), 1100, 250);
        dt.Rows.Add(DateTime.Today.AddDays(-1), 1800, 500);
        dt.Rows.Add(DateTime.Today, 2000, 600);

        // Bind DataTable to DataGrid
        SalesDataGrid.ItemsSource = dt.DefaultView;
    }
}