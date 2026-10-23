using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Web;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Linq;


namespace SDRUSBStation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    

    public class MessageLog
    {
        public string Message { get; set; } = string.Empty;
        public string Message_Color { get; set; } = "Black";
    }
    public partial class MainWindow : Window
    {
        public static bool isNewVersion = true;

        private Process process = new Process();
        public ObservableCollection<MessageLog> _message = new ObservableCollection<MessageLog>();
        public ObservableCollection<EslItem> _esls = new ObservableCollection<EslItem>();
        int count = 1;
        string IPAddress = "";
        string storeid = "";

        List<string> esl_List = new List<string>();

        public MainWindow()
        {
            InitializeComponent();

            this.WindowStyle = WindowStyle.ToolWindow;

            combo_ip.Items.Add("202.39.254.130");
            combo_ip.Items.Add("192.168.100.32");
            combo_ip.Items.Add("192.168.100.45");
            combo_ip.SelectedIndex = 0;
            //Txt_Ip.Text = "119.29.73.40";
            //Txt_Ip.Text = "192.168.100.32"; 
            Txt_storeId.Text = "yhiot";
            IPAddress = combo_ip.Text;
            storeid = Txt_storeId.Text;

            Txt_F1.Text = "";
            Txt_F2.Text = "";
            Txt_F3.Text = "";
            Txt_F4.Text = "";
            Txt_F5.Text = "";
            Txt_F6.Text = "";
            Txt_F7.Text = "";
            Txt_F8.Text = "";
            Txt_F9.Text = "";
            Txt_F10.Text = "";
            Txt_F11.Text = "";
            Txt_PC.Text = "";
            Txt_PN.Text = "";

            isNewVersion = CheckBox_NewVersion.IsChecked == true ? true : false;

            ListBox_Log.ItemsSource = _message;
            Listview_EinkID.ItemsSource = _esls;

            FindAndKill();

            //FetchAndParseESLAsync();
            FetchTemplate();


            Combi_Temp.SelectedIndex = 0;

            //ListBox_Log.Margin= new Thickness(0, 0, 0, 40);

        }

        private void Btn_Start_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                start();
            });

            Btn_Start.IsEnabled = false;
        }

        private void FindAndKill()
        {
            string targetProcessName = "gopod_win32_184_afe39"; // 不需要加 .exe

            // 取得所有符合名稱的處理程序
            Process[] processes = Process.GetProcessesByName(targetProcessName);

            foreach (Process proc in processes)
            {
                try
                {
                    Log($"正在結束：{proc.ProcessName} (ID: {proc.Id})");
                    proc.Kill(); // 結束處理程序
                    proc.WaitForExit(); // 等待結束
                    Log("已成功結束。");
                }
                catch (Exception ex)
                {
                    Log($"無法結束處理程序：{ex.Message}");
                }
            }

            if (processes.Length == 0)
            {
                Log("找不到指定的背景程式。");
            }
        }


        public void start()
        {

            process.StartInfo.FileName = "gopod_win32_184_afe39.exe"; // 替換成你的程式
            process.StartInfo.Arguments = ""; // 如果有參數可以加在這裡
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;

            // 綁定事件：每次輸出一行就觸發
            process.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    Log("--> " + e.Data);
                }
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {

                    if (e.Data.ToLower().Contains("error") == true || e.Data.ToLower().Contains("timeout") == true)
                        Log("-->" + e.Data, "Red");
                    else
                        Log("--> " + e.Data);

                }
            };

            process.Start();

            // 開始非同步讀取輸出
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            // 等待程式結束（如果你希望它跑完）
            process.WaitForExit();
        }

        public void Log(string message, string color = "Black")
        {
            MessageLog _m = new MessageLog();
            _m.Message = message;
            _m.Message_Color = color;

            Dispatcher.Invoke(() =>
            {
                _message.Add(_m);
                //ListBox_Log.Items.Add(message);
                ListBox_Log.ScrollIntoView(ListBox_Log.Items[ListBox_Log.Items.Count - 1]);
            });
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(); // 強制結束 console 程式
                }
            }
            catch (Exception ex)
            {
            }

        }

        private void Btn_Cls_Click(object sender, RoutedEventArgs e)
        {
            //ListBox_Log.Items.Clear();
            foreach (var item in _esls)
            {
                item.IsChecked = false;
            }

            Listview_EinkID.Items.Refresh();

            CheckBox_ALLERRS.IsChecked = false;
            CheckBox_ESLALL.IsChecked = false;
            _message.Clear();
        }



        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateColor();
        }

        private void UpdateColor()
        {
            double max = Math.Max(RedSlider.Value, Math.Max(GreenSlider.Value, BlueSlider.Value));
            double min = Math.Min(RedSlider.Value, Math.Min(GreenSlider.Value, BlueSlider.Value));

            //max = max - min;
            min = 0;

            byte r = (byte)((RedSlider.Value - min) / max * 255);
            byte g = (byte)((GreenSlider.Value - min) / max * 255);
            byte b = (byte)((BlueSlider.Value - min) / max * 255);

            ColorRectangle.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private void Btn_LED_Click(object sender, RoutedEventArgs e)
        {
            LED_Enable(CheckBox_ESLALL.IsChecked);
        }

        private void LED_Enable(bool? AllEnable)
        {
            string serialno = "";
            int r = (int)RedSlider.Value;
            int g = (int)GreenSlider.Value;
            int b = (int)BlueSlider.Value;
            List<string> serialnos = new List<string>();

            foreach (var esl in _esls)
            {
                if (esl.IsChecked == true)
                {
                    serialnos.Add(esl.esl_code);
                }
            }

            Task.Run(() =>
            {
                List<F1Item> f1Items = new List<F1Item>();
                for (int i = 0; i < serialnos.Count; i++)
                {
                    //serialno = serialnos[i];
                    //SendWebCallAsync(serialno, r, g, b);
                    //Log($"serialnos.Count: {serialnos.Count}--{serialno}");
                    //Thread.Sleep(500);
                    F1Item item = new F1Item
                    {
                        esl_code = serialnos[i],
                        template_id = 1,
                        led = new List<Led>
                        {
                            new Led { r = r, g = g, b = b, time_on = 30, time = 1 }
                        }
                    };

                    f1Items.Add(item);
                }

                if (f1Items.Count > 0)
                    SendWebCallAsync(f1Items);
            });
        }
        //public async Task SendWebCallAsync(List<F1Item> items, int _r, int _g, int _b)
        public async Task SendWebCallAsync(List<F1Item> items)
        {
            var payload = new Payload
            {
                store_code = storeid,
                is_base64 = "0",
                sign = "80805d794841f1b4",

                f1 = items
                //f1 = new List<F1Item>
                //{
                //    new F1Item
                //    {
                //        esl_code = serialno,
                //        template_id = 1,
                //        led = new List<Led>
                //        {
                //            new Led { r = _r, g = _g, b = _b, time_on = 30, time = 1 }
                //        }
                //    }
                //}
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var client = new HttpClient();
            var response = await client.PostAsync("http://" + IPAddress + "/api/" + storeid + "/esl/direct", content);

            string result = await response.Content.ReadAsStringAsync();
            Log(result);
        }

        private void Btn_Update_Click(object sender, RoutedEventArgs e)
        {
            int r = (int)RedSlider.Value;
            int g = (int)GreenSlider.Value;
            int b = (int)BlueSlider.Value;
            


            string _pc = Txt_PC.Text;
            string _pn = Txt_PN.Text;
            string _f1 = Txt_F1.Text;
            string _f2 = Txt_F2.Text;
            string _f3 = Txt_F3.Text;
            string _f4 = Txt_F4.Text;
            string _f5 = Txt_F5.Text;
            string _f6 = Txt_F6.Text;
            string _f7 = Txt_F7.Text;
            string _f8 = Txt_F8.Text;
            string _f9 = Txt_F9.Text;
            string _f10 = Txt_F10.Text;
            string _f11 = Txt_F11.Text;
            string str = Combi_Temp.SelectedValue.ToString();
            int i = str.IndexOf(":");
            int _temp = int.Parse(Combi_Temp.SelectedValue.ToString().Substring(0, i));

            foreach (var esl in _esls)
            {
                if (esl.IsChecked == true)
                {
                    if (checkbox_init.IsChecked == true)
                    {
                        Txt_F5.Text = _f5 = esl.esl_code;
                    }
                    UpdatePanel(esl.esl_code, r, g, b, _pc, _pn, _f1, _f2, _f3, _f4, _f5, _f6, _f7, _f8, _f9, _f10, _f11, _temp);
                }
            }

        }
        public async Task UpdatePanel(string serialno, int _r, int _g, int _b, string _pc, string _pn,
            string _f1, string _f2, string _f3, string _f4, string _f5, string _f6, string _f7, string _f8, string _f9, string _f10, string _f11, int _temp)
        {
            var payload = new
            {
                store_code = storeid,
                f1 = new[]
                {
                new
                {
                    esl_code = serialno,
                    template_id = _temp,
                    product = new
                    {
                        pc = _pc,
                        pn = _pn,
                        f1 = _f1,
                        f2 = _f2,
                        f3 = _f3,
                        f4 = _f4,
                        f5 = _f5,
                        f6 = _f6,
                        f7 = _f7,
                        f8 = _f8,
                        f9 = _f9,
                        f10 = _f10,
                        f11 = _f11
                    },
                    led = new[]
                    {
                        new
                        {
                            r = _r,
                            g = _g,
                            b = _b,
                            time_on = 30,
                            time = 1
                        }
                    }
                }
            },
                is_base64 = "0",
                sign = "80805d794841f1b4"
            };

            string json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var client = new HttpClient();
            string url = "http://" + IPAddress + "/api/" + storeid + "/esl/direct"; // ← 替換成實際 API URL

            try
            {
                HttpResponseMessage response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();
                Log($"回應狀態：{response.StatusCode}");
                Log($"回應內容：{result}");
            }
            catch (Exception ex)
            {
                Log($"錯誤：{ex.Message}");
            }
        }




        private void MM_OpenIE_Click(object sender, RoutedEventArgs e)
        {
            string url = "http://127.0.0.1:8080";
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

        }

        private void MM_TestCount_Click(object sender, RoutedEventArgs e)
        {
            count = count + 600;
            Log($"count: {count}");
        }

        async Task FetchTemplate()
        {
            using var client = new HttpClient();

            var baseUrl = "http://" + IPAddress + "/api/" + storeid + "/template/query";
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["store_code"] = storeid;
            query["f2"] = 10.ToString();
            query["is_base64"] = "0";
            query["sign"] = "80805d794841f1b4";

            var fullUrl = $"{baseUrl}?{query}";

            var response = await client.GetAsync(fullUrl);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            //Log("Response: " + responseBody);

            var json = responseBody;
            Log($"{json}");
            if (json.Contains(",\"error_code\":0") == true)
            {
                json = json.Replace(",\"error_code\":0", "");
                Log("Error Code: 0");
            }
            var root = JsonDocument.Parse(json).RootElement;
            int index = 1;

            if (isNewVersion == false)
            {
                //
                // OLD Version
                //
                foreach (var property in root.EnumerateObject())
                {
                    if (int.TryParse(property.Name, out int _index))
                    {
                        var eslData = property.Value;
                        //Log($"index:{_index}, json:{eslData}");

                        var Template = JsonSerializer.Deserialize<EslTemplate>(property.Value.ToString());
                        Log($"ESL Code: {Template.id}, esltype_code: {Template.esltemplate_name}");
                        Dispatcher.Invoke(() =>
                        {
                            Combi_Temp.Items.Add($"{Template.id}:{Template.esltemplate_name}");
                            //if (Combi_Temp.Items.Contains($"{eslItem.esltemplate_id} : {eslItem.esltype_code}") == false)
                            //    Combi_Temp.Items.Add($"{eslItem.esltemplate_id} : {eslItem.esltype_code}");
                        });
                    }
                }
            }
            else
            {
                //
                // New Version
                //
                if (root.ValueKind == JsonValueKind.Array)
                {
                    foreach (var element in root.EnumerateArray())
                    {
                        var Template = JsonSerializer.Deserialize<EslTemplate>(element.GetRawText());
                        Dispatcher.Invoke(() => Combi_Temp.Items.Add($"{Template.id}:{Template.esltemplate_name}"));
                    }
                }
            }
            


            Dispatcher.Invoke(() =>
            {
                Combi_Temp.SelectedIndex = 0;
            });

        }

        async Task FetchAndParseESLAsync()
        {
            using var client = new HttpClient();

            var baseUrl = "http://" + IPAddress + "/api/" + storeid + "/esl/query";
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["store_code"] = storeid;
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
            Log($"{json}");
            if (json.Contains(",\"error_code\":0") == true)
            {
                json = json.Replace(",\"error_code\":0", "");
                Log("Error Code: 0");
            }

            if(isNewVersion == false)
            {
                oldVersionESL(json);
                return;
            }

            // new Version
            var root = JsonDocument.Parse(json).RootElement;
            int index = 1;
            try
            {
                foreach (var element in root.EnumerateArray())
                {
                    var eslItem = JsonSerializer.Deserialize<EslItem>(element.GetRawText());
                    Dispatcher.Invoke(() => _esls.Add(eslItem));
                }

            }
            catch (Exception ex)
            {
                Log(ex.ToString());
            }

            var view = CollectionViewSource.GetDefaultView(_esls);
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(new SortDescription(nameof(EslItem.NumericCode), ListSortDirection.Ascending));


            Dispatcher.Invoke(() =>
            {
                Lbl_ESLCount.Content = $"ESL: {_esls.Count}";
            });

        }

        private void oldVersionESL(string jsonString)
        {
            
            // jsonString = 你的 JSON 字串
            var root = JsonDocument.Parse(jsonString).RootElement;

            foreach (var prop in root.EnumerateObject())
            {
                EslItem eslItem = new EslItem();

                // 跳過非資料欄位
                if (prop.Name == "error_code")
                    continue;

                var item = prop.Value;

                Log(item.ToString());

                eslItem.esl_code = item.GetProperty("esl_code").GetString();
                eslItem.esl_version = item.GetProperty("esl_version").GetString();
                eslItem.action = item.GetProperty("action").GetInt32();
                if(eslItem.action != 0)
                {
                //    eslItem.error_code = item.GetProperty("error_code").GetInt32();
                //    if(eslItem.error_code != 0)
                        eslItem.BgColor = "RED";
                }
                
                eslItem.action_from = item.GetProperty("action_from").GetString();
                eslItem.online = item.GetProperty("online").GetInt32();
                eslItem.adv_group = item.GetProperty("adv_group").GetInt32();
                
                eslItem.id = item.GetProperty("id").GetInt32();
                //eslItem.ap_code = item.GetProperty("ap_code").GetString();
                eslItem.esltype_code = item.GetProperty("esltype_code").GetString();

                Dispatcher.Invoke(() => _esls.Add(eslItem));
                //        
                //Console.WriteLine($"[{prop.Name}] ESL={eslCode}, ID={id}, RSSI={item.GetProperty("master_rssi")}");
            }

            var view = CollectionViewSource.GetDefaultView(_esls);
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(new SortDescription(nameof(EslItem.NumericCode), ListSortDirection.Ascending));


            Dispatcher.Invoke(() =>
            {
                Lbl_ESLCount.Content = $"ESL: {_esls.Count}";
            });
        }


        private void MM_Reload_Click(object sender, RoutedEventArgs e)
        {
            isNewVersion = CheckBox_NewVersion.IsChecked == true ? true : false;

            IPAddress = combo_ip.Text;
            storeid = Txt_storeId.Text;
            CheckBox_ESLALL.IsChecked = false;
            Combi_Temp.Items.Clear();
            _esls.Clear();

            _ = FetchAndParseESLAsync();
            _ = FetchTemplate();
        }

        private void Txt_ESLID_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (esl_List.Contains(Txt_ESLID.Text))
                {
                    Log($"重複掃描: {Txt_ESLID.Text}", "Red");
                    Console.Beep(3600, 1000);
                    return;
                }

                esl_List.Add(Txt_ESLID.Text);
                SendPostAsync(Txt_ESLID.Text, Txt_storeId.Text, combo_ip.Text);

                Txt_ESLID.Text = "";
                //ListBox_Log.Items.Clear();
            }

        }

        private async Task SendPostAsync(string esl, string storecode, string IPAddress)
        {
            //var url = "http://" + IPAddress + "/api/" + storeid + "/esl/search"; // 替換為實際 API URL

            var payload = new
            {
                store_code = storecode,
                f1 = new[] { esl },
                is_base64 = "0",
                sign = "80805d794841f1b4"
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var client = new HttpClient();
            var response = await client.PostAsync("http://" + IPAddress + "/api/" + storecode + "/esl/search", content);

            string result = await response.Content.ReadAsStringAsync();
            Log($"{esl}--{result}");

            if (result.Contains(":1"))
            {
                Console.Beep();
            }
            else
            {
                Console.Beep(3600, 1000);
            }
        }

        private void CheckBox_ESLALL_Click(object sender, RoutedEventArgs e)
        {
            if (CheckBox_ESLALL.IsChecked == true)
            {
                foreach (var item in _esls)
                {
                    item.IsChecked = true;
                }
            }
            else
            {
                foreach (var item in _esls)
                {
                    item.IsChecked = false;
                }
            }

            Listview_EinkID.Items.Refresh();
        }

        private void CheckBox_ALLERRS_Click(object sender, RoutedEventArgs e)
        {
            if (CheckBox_ALLERRS.IsChecked == false)
            {
                foreach (var item in _esls)
                {
                    item.IsChecked = false;
                }
            }
            else
            {
                foreach (var item in _esls)
                {
                    if (item.error_code != 0)
                        item.IsChecked = true;
                    else
                        item.IsChecked = false;
                }
            }
            Listview_EinkID.Items.Refresh();
        }

        private void Btn_BindTask_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                BindTask(storeid);
            });

        }

        public async void BindTask(string storeid)
        {
            
            var task = new BingTask
            {
                store_code = storeid,
                is_base64 = "0",
                sign = "80805d794841f1b4",
            };

            var json = JsonSerializer.Serialize(task);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            Log(json);

            using var client = new HttpClient();
            var response = await client.PostAsync("http://" + IPAddress + "/api/" + storeid + "/esl/bind_task", content);

            string result = await response.Content.ReadAsStringAsync();
            Log(result);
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

    }
}
