using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDRUSBStation
{
    public class EslItem
    {
        public string esl_code { get; set; }
        public string _esl_version;
        public string esl_version
        {
            get { 
                if(_esl_version.Contains("1004"))
                {
                    return "X";
                }
                else
                {
                    if (_esltype_code.Contains("29"))
                    {
                        return "2.9";
                    }
                    else if (_esltype_code.Contains("58"))
                    {
                        return "5.8";
                    }
                    else
                    {
                        return _esltype_code;
                    }
                }
            }
            set
            {
                _esl_version = value;
            }
        }

        public int action { get; set; }
        public string? action_from { get; set; }
        public int online { get; set; }
        public int adv_group { get; set; }
        public int? _error_code = 0;
        public int? error_code
        {
            get { return _error_code; }
            set { 
                _error_code = value; 
                _BgColor = (_error_code != 0) ? "Red" : "Blue";
            }
        }

        public int? template_id { get; set; } = 0;
        public int? master_rssi { get; set; } = 0;
        public int esl_battery { get; set; }
        public string? product_code { get; set; } = "1000";
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string ap_code { get; set; }
        public string _esltype_code;
        public string esltype_code
        {
            get
            {
                return _esltype_code;
            }
            set
            {
                _esltype_code = value;
            }
        }

        public string? refreshed_at { get; set; }
        public string? retrieved_at { get; set; }
        public int id { get; set; }
        public bool IsChecked { get; set; }

        public string _BgColor = "Blue";
        public string BgColor
        {
            get { return _BgColor; }
            set { _BgColor = value; }
        }
        // 提取數字部分作為排序依據
        public int NumericCode
        {
            get
            {
                var digits = new string(esl_code.Where(char.IsDigit).ToArray());
                return int.TryParse(digits, out int result) ? result : int.MaxValue;
            }
        }

    }

    public class EslTemplate
    {
        public int id { get; set; }
        public string esltype_code { get; set; }
        public string esltemplate_name { get; set; }
        public int esltemplate_default { get; set; }

        public string image { get; set; }
    }

    public class Led
    {
        public int r { get; set; }
        public int g { get; set; }
        public int b { get; set; }
        public int time_on { get; set; }
        public int time { get; set; }
    }

    public class F1Item
    {
        public string esl_code { get; set; }
        public int template_id { get; set; }
        public List<Led> led { get; set; }
    }

    public class Payload
    {
        public string store_code { get; set; }
        public List<F1Item> f1 { get; set; }
        public string is_base64 { get; set; }
        public string sign { get; set; }
    }

    public class BingTask
    {
        public string store_code { get; set; }
        
        public string is_base64 { get; set; }
        public string sign { get; set; }
    }

    public class OptionItem
    {
        public string Text { get; set; }     // 顯示用
        public int Value { get; set; }    // 實際值
    }

    //差ESL
    public class EslRequest
    {
        public string store_code { get; set; }
        public int f1 { get; set; }
        public int f2 { get; set; }
        public string is_base64 { get; set; }
        public string sign { get; set; }
    }

}
