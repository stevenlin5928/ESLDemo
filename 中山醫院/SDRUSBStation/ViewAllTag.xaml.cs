using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SDRUSBStation
{
    /// <summary>
    /// ViewAllTag.xaml 的互動邏輯
    /// </summary>
    public partial class ViewAllTag : Window
    {
       

        public ViewAllTag()
        {
            InitializeComponent();

            Listview_EinkID.ItemsSource = GlobalSetup._esls;
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GlobalSetup._esls.Clear();
            FetchAndParseESLAsync();
        }
        private void GridView_ESLCode_Click(object sender, RoutedEventArgs e)
        {
            var header = sender as GridViewColumnHeader;
            string sortBy = header.Tag.ToString(); // 通常用 Tag 存欄位名稱
            ICollectionView view = CollectionViewSource.GetDefaultView(Listview_EinkID.ItemsSource);

            // 清除舊的排序
            view.SortDescriptions.Clear();

            // 新增排序條件
            view.SortDescriptions.Add(new SortDescription(sortBy, ListSortDirection.Ascending));
        }

        private void GridView_ESLVersion_Click(object sender, RoutedEventArgs e)
        {
            var header = sender as GridViewColumnHeader;
            string sortBy = header.Tag.ToString(); // 通常用 Tag 存欄位名稱
            ICollectionView view = CollectionViewSource.GetDefaultView(Listview_EinkID.ItemsSource);

            // 清除舊的排序
            view.SortDescriptions.Clear();

            // 新增排序條件
            view.SortDescriptions.Add(new SortDescription(sortBy, ListSortDirection.Ascending));

        }


        async Task FetchAndParseESLAsync()
        {
            using var client = new HttpClient();

            var baseUrl = "http://" + GlobalSetup.IPAddress + "/api/" + GlobalSetup.storeid + "/esl/query";
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["store_code"] = GlobalSetup.storeid;
            query["f1"] = "1";
            query["f2"] = "500";
            query["is_base64"] = "0";
            query["sign"] = "80805d794841f1b4";

            var fullUrl = $"{baseUrl}?{query}";

            var response = await client.GetAsync(fullUrl);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            //Log("Response: " + responseBody);

            var json = responseBody;
            Log.Information($"{json}");
            if (json.Contains(",\"error_code\":0") == true)
            {
                json = json.Replace(",\"error_code\":0", "");
                Log.Information("Error Code: 0");
            }

            // new Version
            var root = JsonDocument.Parse(json).RootElement;
            int index = 1;
            try
            {
                foreach (var element in root.EnumerateArray())
                {
                    var eslItem = JsonSerializer.Deserialize<EslItem>(element.GetRawText());
                    Dispatcher.Invoke(() => GlobalSetup._esls.Add(eslItem));
                }

            }
            catch (Exception ex)
            {
                Log.Information(ex.ToString());
            }

            var view = CollectionViewSource.GetDefaultView(GlobalSetup._esls);
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(new SortDescription(nameof(EslItem.NumericCode), ListSortDirection.Ascending));


            //Dispatcher.Invoke(() =>
            //{
            //    Lbl_ESLCount.Content = $"ESL: {GlobalSetup._esls.Count}";
            //});

        }

    }
}
