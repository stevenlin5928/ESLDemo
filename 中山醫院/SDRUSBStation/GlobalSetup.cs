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
using System.Windows.Data;
using System.Windows.Threading;

namespace SDRUSBStation
{
    public class GlobalSetup
    {
        public static ObservableCollection<EslItem> _esls = new ObservableCollection<EslItem>();

        public static string IPAddress = "";
        public static string storeid = "";

    }
}
