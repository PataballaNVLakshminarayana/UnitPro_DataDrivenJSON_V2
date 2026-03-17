using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace UnitPro_DataDrivenJSON_V2
{
    public class GetJsonData
    {
        public static List<LoginDetails> GetLoginDetails()
        {
            var records = File.ReadAllText("LoginDetails.json");
            return JsonConvert.DeserializeObject<List<LoginDetails>>(records);
        }
    }
}
