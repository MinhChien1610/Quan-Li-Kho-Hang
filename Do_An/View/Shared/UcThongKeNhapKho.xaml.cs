using CrystalDecisions.CrystalReports.Engine;
using Do_An.View.Report;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Controls;

namespace Do_An.View.Shared
{
    public partial class UcThongKeNhapKho : UserControl
    {
        public UcThongKeNhapKho()
        {
            InitializeComponent();
            Loaded += UcThongKeNhapKho_Loaded;
        }

        private void UcThongKeNhapKho_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            string query = @"
                SELECT 
                    k.TENKHO AS TENKHO,
                    p.TONGTIEN AS THANHTIEN
                FROM PHIEUNHAP p
                INNER JOIN KHO k ON p.MAKHO = k.MAKHO
                WHERE p.TRANGTHAI <> N'Đã hủy'";

            string connectionString =
                @"Data Source=LAPTOP-J8ASO0N4;Initial Catalog=QUANLI_KHOHANG;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                ThongKeNhapDS ds = new ThongKeNhapDS();
                da.Fill(ds, "ThongKeNhap");

                ReportDocument rpt = new ReportDocument();

                string reportPath = Path.GetFullPath(
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        @"..\..\View\Report\ReportNhapKho.rpt"));

                rpt.Load(reportPath);
                rpt.SetDataSource(ds);

                crNhap.ViewerCore.ReportSource = rpt;
            }
        }
    }
}