using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;

namespace InteractTools.Commons
{
    public sealed class BrowserHelper : IDisposable
    {
        private readonly AdsPowerClient _adsClient;
        private readonly SeleniumHelper _seleniumHelper;
        private string _currentProfileId;
        private IWebDriver _driver;

        public BrowserHelper(AdsPowerClient adsClient, SeleniumHelper seleniumHelper)
        {
            _adsClient = adsClient ?? throw new ArgumentNullException(nameof(adsClient));
            _seleniumHelper = seleniumHelper ?? throw new ArgumentNullException(nameof(seleniumHelper));
        }

        /// <summary>
        /// Tạo profile (AdsPower) - wrapper gọi AdsPowerClient.CreateProfile
        /// </summary>
        public async Task<string> CreateProfileAsync(string name, string groupId, object userProxyConfig, object fingerprintConfig, string username = "", string password = "", string twoFAKey = "")
        {
            var profileId = await _adsClient.CreateProfile(name, groupId, userProxyConfig, fingerprintConfig, username, password, twoFAKey);
            return profileId ?? throw new Exception("CreateProfile returned null profile id.");
        }

        /// <summary>
        /// Start profile + connect Selenium (kết quả: driver được set trong SeleniumHelper)
        /// Returns the IWebDriver instance that was created/connected.
        /// </summary>
        public async Task<IWebDriver> StartAndConnectProfileAsync(string profileId, string headless = "0")
        {
            if (string.IsNullOrWhiteSpace(profileId)) throw new ArgumentException("profileId is required", nameof(profileId));

            _currentProfileId = profileId;

            // 1) Start profile via AdsPower API -> lấy debugger address & webdriver path
            var (debuggerAddress, webDriverPath) = await _adsClient.StartProfile(profileId, headless);

            if (string.IsNullOrWhiteSpace(debuggerAddress))
                throw new Exception("StartProfile did not return a debugger address.");

            if (string.IsNullOrWhiteSpace(webDriverPath))
                throw new Exception("StartProfile did not return webdriver path.");

            // AdsPower may return full path to chromedriver.exe; SeleniumHelper.CreateDefaultService expects the directory.
            var driverDirectory = GetDriverDirectory(webDriverPath);

            // 2) Connect SeleniumHelper to that debugger address
            _driver = _seleniumHelper.Connect(debuggerAddress, driverDirectory);

            // 3) inject driver into selenium helper (so other helper methods work)
            _seleniumHelper.SetDriver(_driver);

            return _driver;
        }

        /// <summary>
        /// Stop the current profile (calls AdsPower stop). Does not quit the driver automatically.
        /// </summary>
        public async Task<bool> StopProfileAsync(string profileId = null)
        {
            var id = profileId ?? _currentProfileId;
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("profileId is required either in parameter or previously started.", nameof(profileId));

            var ok = await _adsClient.StopProfile(id);
            return ok;
        }

        /// <summary>
        /// Delete one or many profiles
        /// </summary>
        public async Task<bool> DeleteProfilesAsync(List<string> profileIds)
        {
            if (profileIds == null || profileIds.Count == 0) throw new ArgumentException("profileIds must not be empty.", nameof(profileIds));
            return await _adsClient.DeleteProfile(profileIds);
        }

        /// <summary>
        /// Update proxy config for a profile
        /// </summary>
        public async Task<bool> UpdateProfileProxyAsync(string profileId, object proxyConfig)
        {
            if (string.IsNullOrWhiteSpace(profileId)) throw new ArgumentException("profileId is required", nameof(profileId));
            return await _adsClient.UpdateProfileProxyAsync(profileId, proxyConfig);
        }

        /// <summary>
        /// Convenience: navigate browser (requires StartAndConnectProfileAsync called before)
        /// </summary>
        public void GoTo(string url)
        {
            if (_driver == null) throw new InvalidOperationException("Driver not connected. Call StartAndConnectProfileAsync first.");
            _seleniumHelper.GoTo(url);
        }

        public void SendKeyJS(By selector, string value)
        {
            if (_driver == null) throw new InvalidOperationException("Driver not connected. Call StartAndConnectProfileAsync first.");
            _seleniumHelper.SendKeyJS(selector, value);
        }

        public void Scroll(int minStep, int maxStep, int minDelayMs, int maxDelayMs)
        {
            if (_driver == null) throw new InvalidOperationException("Driver not connected. Call StartAndConnectProfileAsync first.");
            _seleniumHelper.HumanLikeScroll(_driver, minStep, maxStep, minDelayMs, maxDelayMs);
        }

        public void ScrollToTop()
        {
            if (_driver == null) throw new InvalidOperationException("Driver not connected. Call StartAndConnectProfileAsync first.");
            _seleniumHelper.ScrollToTop(_driver);
        }

        public void ScrollAndClick(By selector)
        {
            if (_driver == null) throw new InvalidOperationException("Driver not connected. Call StartAndConnectProfileAsync first.");
            _seleniumHelper.ScrollToAndClick(selector);
        }

        public void Click(By selector)
        {
            if (_driver == null) throw new InvalidOperationException("Driver not connected. Call StartAndConnectProfileAsync first.");
            _seleniumHelper.WaitToClick(selector);
        }

        /// <summary>
        /// Quit Selenium driver and clear internal state.
        /// </summary>
        public void Quit()
        {
            try
            {
                _seleniumHelper.Quit();
            }
            catch
            {
                // ignore
            }
            finally
            {
                _driver = null;
                _currentProfileId = null;
            }
        }

        /// <summary>
        /// Helper: try to extract directory from driver path returned by AdsPower.
        /// If webDriverPath is already a directory, return it.
        /// If it's a file, return Path.GetDirectoryName(file).
        /// Fallback to current directory.
        /// </summary>
        private string GetDriverDirectory(string webDriverPath)
        {
            if (string.IsNullOrWhiteSpace(webDriverPath)) return Environment.CurrentDirectory;

            try
            {
                // Normalize quotes etc.
                var p = webDriverPath.Trim().Trim('"');

                if (Directory.Exists(p))
                    return p;

                if (File.Exists(p))
                {
                    var dir = Path.GetDirectoryName(p);
                    if (!string.IsNullOrEmpty(dir)) return dir;
                }

                // Sometimes AdsPower returns only filename or path with exe: try parent
                var maybeDir = Path.GetDirectoryName(p);
                if (!string.IsNullOrEmpty(maybeDir))
                    return maybeDir;

                return Environment.CurrentDirectory;
            }
            catch
            {
                return Environment.CurrentDirectory;
            }
        }

        #region IDisposable
        private bool _disposed = false;
        public void Dispose()
        {
            if (_disposed) return;
            Quit();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
