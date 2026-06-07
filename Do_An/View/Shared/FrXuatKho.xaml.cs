using CrystalDecisions.CrystalReports.Engine;
using System;
using System.IO;
using System.Windows;

namespace Do_An.View.Shared
{
    public partial class FrXuatKho : Window
    {
        private readonly string _maPhieuXuat;

        public FrXuatKho(string maPhieuXuat)
        {
            InitializeComponent();
            _maPhieuXuat = maPhieuXuat;
            Loaded += FrXuatKho_Loaded;
        }

        private void FrXuatKho_Loaded(object sender, RoutedEventArgs e)
        {
            var report = new ReportDocument();

            string path = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\View\Report\PhieuXuat.rpt"));

            report.Load(path);
            report.SetParameterValue("MAPX", _maPhieuXuat);

            crViewPX.ViewerCore.ReportSource = report;
        }
    }
}