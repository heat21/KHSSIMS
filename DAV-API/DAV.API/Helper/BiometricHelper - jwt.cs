using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq.Dynamic.Core.Tokenizer;

namespace DAV.API.Helper
{
    public class BiometricHelper
    {
        private static ApiSettings config;

        public class Transaction
        {
            [JsonPropertyName("emp_code")]
            public string EmpCode { get; set; }

            [JsonPropertyName("punch_time")]
            public string PunchTime { get; set; }
        }

      
        public static void Initialize()
        {
            if (config != null) return; // Prevent reloading

            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var configuration = builder.Build();
            config = configuration.GetSection("ApiSettings").Get<ApiSettings>();
        }

        public static async Task AuthenticateAsync()
        {
            Initialize(); // make sure config is loaded

            var http = new HttpClient();
            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("username", config.Username),
            new KeyValuePair<string, string>("password", config.Password)
            });

            var response = await http.PostAsync($"{config.AuthUrl}", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var obj = JsonConvert.DeserializeObject<JObject>(json);
            //Token = obj["access"]?.ToString();
        }

        public static async Task<bool> IsEmployeePresentAsync(string empCode, DateTime date)
        {
            Initialize();

            var http = new HttpClient();
            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("username", config.Username),
            new KeyValuePair<string, string>("password", config.Password)
            });

            var tokenResponse = await http.PostAsync($"{config.AuthUrl}", content);
            tokenResponse.EnsureSuccessStatusCode();

            var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<JObject>(tokenJson);
            var token = tokenObj["access"]?.ToString();

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int page = 1;
            while (true)
            {
                var response = await http.GetAsync($"{config.BaseUrl}/attendance/attendance-summary/?date={date}&page={page}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var obj = JsonConvert.DeserializeObject<JObject>(json);

                var data = obj["data"] as JArray;
                if (data == null || data.Count == 0)
                    break;

                foreach (var item in data)
                {
                    if (item["emp_code"]?.ToString() == empCode)
                        return true;
                }

                var next = obj["next"]?.ToString();
                if (string.IsNullOrEmpty(next))
                    break;

                page++;
            }

            return false;
        }

        public static async Task CreateEmployeeAsync(string empCode, int departmentId,string firstName,string lastName, List<int> areaIds)
        {
            Initialize();

            var http = new HttpClient();
            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("username", config.Username),
            new KeyValuePair<string, string>("password", config.Password)
            });

            var tokenResponse = await http.PostAsync($"{config.AuthUrl}", content);
            tokenResponse.EnsureSuccessStatusCode();

            var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<JObject>(tokenJson);
            var token = tokenObj["access"]?.ToString();

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var body = new
            {
                emp_code = empCode,
                department = departmentId,
                firstName=firstName,
                lastName= lastName,
                areas = areaIds
            };

            var bodyContent = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            var response = await http.PostAsync($"{config.BaseUrl}/attendance/employees/", bodyContent);
            response.EnsureSuccessStatusCode();
        }

    }
}
