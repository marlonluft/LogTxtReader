using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LogsTxt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            panelCharts.FlowDirection = FlowDirection.TopDown;
            panelCharts.WrapContents = false;
            panelCharts.AutoScroll = true;

            Process();
        }

        static List<DateTime> ReadLogs(string[] folders, string searchTerm)
        {
            var logs = new List<DateTime>();            

            foreach (var file in folders.SelectMany(folder => Directory.GetFiles(folder, "*.txt")))
            {
                foreach (var line in File.ReadLines(file))
                {
                    if (line.Contains(searchTerm))
                    {
                        if (DateTime.TryParse(line.Substring(0, 19), out DateTime dt))
                        {
                            logs.Add(dt);
                        }
                    }
                }
            }

            return logs;
        }

        static List<GroupLog> GroupLogsByTime(List<DateTime> logs, EGroupInterval interval)
        {
            IOrderedEnumerable<GroupLog> grouped;

            switch (interval)
            {
                case EGroupInterval.Day:
                    grouped = logs
                        .GroupBy(dt => new DateTime(dt.Year, dt.Month, dt.Day))
                        .Select(g => new GroupLog { Period = g.Key, Count = g.Count() })
                        .OrderBy(x => x.Period);
                    break;
                case EGroupInterval.Hour:
                    grouped = logs
                        .GroupBy(dt => new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, 0, 0))
                        .Select(g => new GroupLog { Period = g.Key, Count = g.Count() })
                        .OrderBy(x => x.Period);
                    break;
                case EGroupInterval.ThirtyMinutes:
                    grouped = logs
                        .GroupBy(dt => new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, (dt.Minute / 30) * 30, 0))
                        .Select(g => new GroupLog { Period = g.Key, Count = g.Count() })
                        .OrderBy(x => x.Period);
                    break;
                case EGroupInterval.FifteenMinutes:
                    grouped = logs
                        .GroupBy(dt => new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, (dt.Minute / 15) * 15, 0))
                        .Select(g => new GroupLog { Period = g.Key, Count = g.Count() })
                        .OrderBy(x => x.Period);
                    break;
                case EGroupInterval.FiveMinutes:
                default:
                    grouped = logs
                        .GroupBy(dt => new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, (dt.Minute / 5) * 5, 0))
                        .Select(g => new GroupLog { Period = g.Key, Count = g.Count() })
                        .OrderBy(x => x.Period);
                    break;
            }

            return grouped.ToList();
        }

        void AddChart(EGroupInterval interval, string chartIdentifier, List<GroupLog> groupLogs)
        {
            var newChart = CreateChart(chartIdentifier);

            newChart.Height = 200;
            newChart.Width = panelCharts.ClientSize.Width - panelCharts.Padding.Horizontal;

            foreach (var item in groupLogs) 
            {
                newChart.Series[0].Points.AddXY(GetFormattedDate(item.Period, interval), item.Count); 
            }

            if (groupLogs.Count == 1)
                newChart.Series[0].ChartType = SeriesChartType.Column;

            panelCharts.Controls.Add(newChart);
        }

        private string GetFormattedDate(DateTime date, EGroupInterval interval)
        {
            switch (interval)
            {
                case EGroupInterval.Day:
                    return date.ToString("dd-MM-yyyy");
                case EGroupInterval.Hour:
                    return date.ToString("dd-MM-yyyy HH");
                case EGroupInterval.ThirtyMinutes:
                case EGroupInterval.FifteenMinutes:
                case EGroupInterval.FiveMinutes:
                default:
                    return date.ToString("dd-MM-yyyy HH:mm");
            }
        }

        private Chart CreateChart(string chartIdentifier)
        {
            var chartArea2 = new ChartArea();
            var legend2 = new Legend();
            var series2 = new Series();
            var chart = new Chart();

            chartArea2.Name = "ChartArea1";
            chart.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart.Legends.Add(legend2);
            chart.Name = "logsChart";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = chartIdentifier;
            series2.ChartType = SeriesChartType.Line;
            series2.Color = Color.Red;
            series2.BorderWidth = 3;
            chart.Series.Add(series2);
            chart.Text = "chart1";

            return chart;
        }

        void Process()
        {
            string jsonContent = File.ReadAllText(@"C:\Users\marlo\source\repos\LogsTxt\LogsTxt\preferences.json");

            var preferences = JsonSerializer.Deserialize<List<Preferences>>(jsonContent);

            foreach (var preference in preferences)
            {
                foreach (var filter in preference.Filters)
                {
                    var logs = ReadLogs(preference.Folders, filter.SearchTerm);
                    var grouped = GroupLogsByTime(logs, filter.DisplayInterval);
                    AddChart(filter.DisplayInterval, filter.Name, grouped);
                }
            }
        }
    }
}
