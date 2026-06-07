using CrystalDecisions.CrystalReports.Engine;
using System;
using System.IO;
using System.Windows;

namespace Do_An.View.Shared
{
    public partial class FrNhapKho : Window
    {
        private readonly string _maPhieuNhap;
        private ReportDocument _report;

        public FrNhapKho(string maPhieuNhap)
        {
            InitializeComponent();
            _maPhieuNhap = maPhieuNhap;
            Loaded += FrmInPhieuNhap_Loaded;
        }

        private void FrmInPhieuNhap_Loaded(object sender, RoutedEventArgs e)
        {
            string reportPath = Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    @"..\..\View\Report\PhieuNhap.rpt"));

            _report = new ReportDocument();
            _report.Load(reportPath);

            _report.SetParameterValue("MAPN", _maPhieuNhap);

            crViewerPN.ViewerCore.ReportSource = _report;
        }
    }
}