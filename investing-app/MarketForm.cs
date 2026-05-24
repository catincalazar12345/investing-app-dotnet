using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace investing_app
{
    public partial class MarketForm : Form
    {
        private BindingList<StockView> _stocks;
        private PortfolioStocksRepository _psRepo = new PortfolioStocksRepository();
        private Random _random = new Random();
        private int _tick = 0;
        public MarketForm(Portfolio portfolio)
        {
            InitializeComponent();
            _stocks = _psRepo.GetStocksByPortfolioId(portfolio.PortfolioId);
            InitChart();
            dgvStocks.DataSource = _stocks;
        }

        private void InitChart()
        {

            chartMarket.Titles.Clear();
            chartMarket.Titles.Add("Market simulation");
            chartMarket.ChartAreas.Clear();
            ChartArea area= new ChartArea("market");
            area.AxisX.Title = "Time";
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.Interval = 1;
            area.AxisY.Title = "Price";
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.LabelStyle.Format = "0.00";
            chartMarket.ChartAreas.Add(area);

            chartMarket.Series.Clear();
            foreach (var stock in _stocks)
            {
                var series = new Series(stock.Symbol);
                series.ChartType = SeriesChartType.Line;
                series.ChartArea = "market";
                series.Points.AddXY(0, stock.CurrentPrice); 
                chartMarket.Series.Add(series);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                btnStartStop.Text = "Start";
            }
            else
            {
                timer1.Start();
                btnStartStop.Text = "Stop";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            _tick++;
            foreach (var stock in _stocks)
            {

                double change = (_random.NextDouble() * 4) - 2;
                stock.CurrentPrice *= (decimal)(1 + change / 100);

                chartMarket.Series[stock.Symbol].Points.AddXY(_tick, stock.CurrentPrice);
            }
        }
    }
}
