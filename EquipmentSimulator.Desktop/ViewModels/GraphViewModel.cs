// EquipmentSimulator.Desktop/ViewModels/GraphViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using EquipmentSimulator.Desktop.Services;
using EquipmentSimulator.Desktop.ViewModels;
using EquipmentSimulator.Shared.Models;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

public partial class GraphViewModel : BaseViewModel
{
    [ObservableProperty]
    private PlotModel _plotModel;

    private readonly List<MeasurementResult> _measurements = new();

    public GraphViewModel()
    {
        Title = "Графики измерений";
        InitializePlot();
    }

    private void InitializePlot()
    {
        PlotModel = new PlotModel
        {
            Title = "Результаты измерений",
            TitleFontSize = 16
        };

        var xAxis = new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Title = "Время",
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot
        };

        var yAxis = new LinearAxis
        {
            Position = AxisPosition.Left,
            Title = "Напряжение, В",
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot
        };

        PlotModel.Axes.Add(xAxis);
        PlotModel.Axes.Add(yAxis);
    }

    public void AddMeasurement(MeasurementResult result)
    {
        _measurements.Add(result);
        UpdatePlot();
    }

    private void UpdatePlot()
    {
        if (!PlotModel.Series.Any())
        {
            var lineSeries = new LineSeries
            {
                Title = "Измерения",
                MarkerType = MarkerType.Circle,
                MarkerSize = 4,
                MarkerStroke = OxyColors.Blue
            };
            PlotModel.Series.Add(lineSeries);
        }

        var series = PlotModel.Series[0] as LineSeries;
        series?.Points.Clear();

        var ordered = _measurements
            .OrderBy(m => m.Timestamp)
            .TakeLast(100); // Показываем последние 100 точек

        foreach (var measurement in ordered)
        {
            series?.Points.Add(new DataPoint(
                measurement.Timestamp.ToOADate(),
                measurement.Value
            ));
        }

        PlotModel.InvalidatePlot(true);
    }
}