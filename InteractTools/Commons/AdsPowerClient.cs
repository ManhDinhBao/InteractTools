using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.EMMA;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;

namespace InteractTools.Commons
{
    public class AdsPowerClient
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "http://local.adspower.net:50325";

        public AdsPowerClient(string v)
        {
            _http = new HttpClient();
        }

        public object FingerprintConfig(string uaPlatform)
        {
            uaPlatform = uaPlatform.ToLower();

            // Mặc định danh sách hệ điều hành hợp lệ
            string[] uaSystemVersion = new[]
            {
                "Windows 10", "Windows 11",
                "Mac OS X 12", "Mac OS X 13",
                "Linux"
            };

            // Nếu không random thì lọc theo từng nền tảng cụ thể
            if (!uaPlatform.Contains("random"))
            {
                if (uaPlatform.Contains("win"))
                {
                    uaSystemVersion = new[] { "Windows 10", "Windows 11" };
                }
                else if (uaPlatform.Contains("mac"))
                {
                    uaSystemVersion = new[] { "Mac OS X 12", "Mac OS X 13" };
                }
                else if (uaPlatform.Contains("linux"))
                {
                    uaSystemVersion = new[] { "Linux" };
                }
                else
                {
                    throw new ArgumentException("❌ uaPlatform không hợp lệ. Hợp lệ: win, mac, linux, random.");
                }
            }

            var randomUa = new Dictionary<string, object>
            {
                ["ua_browser"] = new[] { "chrome" },
                ["ua_version"] = new[] { "135", "136", "137" },
                ["ua_system_version"] = uaSystemVersion
            };

            return new
            {
                automatic_timezone = "1",
                webrtc = "disabled",
                language = new[] { "en-US", "en" },
                flash = "block",
                fonts = new[] { "all" },
                random_ua = randomUa
            };
        }

        public object ProxyConfig(string type, string proxyString)
        {
            var parts = proxyString.Split(':');

            if (parts.Length == 4)
            {
                return new
                {
                    proxy_soft = "other",
                    proxy_type = type,
                    proxy_host = parts[0],
                    proxy_port = parts[1],
                    proxy_user = parts[2],
                    proxy_password = parts[3]
                };
            }
            else if (parts.Length == 2)
            {
                return new
                {
                    proxy_soft = "other",
                    proxy_type = type,
                    proxy_host = parts[0],
                    proxy_port = parts[1],
                    proxy_user = "",
                    proxy_password = ""
                };
            }
            else
            {
                throw new ArgumentException("Proxy định dạng sai.");
            }
        }

        public async Task<string> CreateProfile(string name, string groupId, object userProxyConfig, object fingerprintConfig, string username, string password, string twoFAKey)
        {
            var payload = new
            {
                name = name,
                group_id = groupId,
                username = username,
                password = password,
                fakey = twoFAKey,
                user_proxy_config = userProxyConfig,
                fingerprint_config = fingerprintConfig,
                //tabs = new[] { "https://merch.amazon.com/landing" },
                platform = "amazon.com"
            };

            var res = await _http.PostAsync(_baseUrl + "/api/v2/browser-profile/create",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
            var json = JObject.Parse(await res.Content.ReadAsStringAsync());

            if (json["code"]?.ToString() == "0")
                return json["data"]?["profile_id"]?.ToString();

            throw new Exception($"❌ CreateProfileV2 thất bại: {json["msg"]}");
        }

        public async Task<(string DebuggerAddress, string WebDriverPath)> StartProfile(string profileId, string headless = "0")
        {
            string ext_path = Path.Combine(Environment.CurrentDirectory, "omocaptcha-chrome_v1.2.9");
            var payload = new
            {
                profile_id = profileId,
                headless = headless,
                last_opened_tabs = "1",
                cdp_mask = "1",
                launch_args = new[] { "--ignore-certificate-errors", "--disable-notifications", $"--load-extension={ext_path}" },
            };

            var res = await _http.PostAsync(_baseUrl + "/api/v2/browser-profile/start",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
            var json = JObject.Parse(await res.Content.ReadAsStringAsync());

            var debugger = json["data"]?["ws"]?["selenium"]?.ToString();
            var driverPath = json["data"]?["webdriver"]?.ToString();

            return (debugger, driverPath);
        }

        public async Task<bool> StopProfile(string profileId)
        {
            var payload = new { profile_id = profileId };

            var res = await _http.PostAsync(_baseUrl + "/api/v2/browser-profile/stop",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
            var json = JObject.Parse(await res.Content.ReadAsStringAsync());

            return json["code"]?.ToString() == "0";
        }

        public async Task<bool> DeleteProfile(List<string> profileIds)
        {
            var payload = new { profile_id = profileIds };

            var res = await _http.PostAsync(_baseUrl + "/api/v2/browser-profile/delete",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json"));
            var json = JObject.Parse(await res.Content.ReadAsStringAsync());

            return json["code"]?.ToString() == "0";
        }

        public async Task<bool> UpdateProfileProxyAsync(string profileId, object proxyConfig)
        {
            var payload = new
            {
                profile_id = profileId,
                user_proxy_config = proxyConfig
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(_baseUrl + "/api/v2/browser-profile/update", content);
            var responseContent = await response.Content.ReadAsStringAsync();
            var jsonObj = JObject.Parse(responseContent);

            return jsonObj["code"]?.ToString() == "0";
        }
    }
}
