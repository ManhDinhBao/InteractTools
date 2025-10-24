using System;
using System.Threading;
using System.Windows.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace InteractTools.Commons
{
    public class SeleniumHelper
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        Random rand = new Random();

        private NumericUpDown numMinType;
        private NumericUpDown numMaxType;

        private NumericUpDown numMinStep;
        private NumericUpDown numMaxStep;

        public SeleniumHelper () { }

        public SeleniumHelper(NumericUpDown numMinType, NumericUpDown numMaxType, NumericUpDown numMinStep, NumericUpDown numMaxStep)
        {
            this.numMinType = numMinType;
            this.numMaxType = numMaxType;
            this.numMinStep = numMinStep;
            this.numMaxStep = numMaxStep;
        }


        public bool WaitUntilEnabled(By locator, int timeoutSeconds = 10)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            try
            {
                return wait.Until(driver =>
                {
                    try
                    {
                        var el = driver.FindElement(locator);
                        var disabledAttr = el.GetAttribute("disabled");
                        var ariaDisabled = el.GetAttribute("aria-disabled");
                        return el.Displayed && el.Enabled && string.IsNullOrEmpty(disabledAttr) && !string.Equals(ariaDisabled, "true", StringComparison.OrdinalIgnoreCase);
                    }
                    catch
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
        public void SetDriver(IWebDriver newDriver)
        {
            this.driver = newDriver;
        }

        public IWebDriver Connect(string debuggerAddress, string driverPath)
        {
            var service = ChromeDriverService.CreateDefaultService(driverPath);
            service.HideCommandPromptWindow = true;
            var options = new ChromeOptions();
            options.DebuggerAddress = debuggerAddress;
            driver = new ChromeDriver(service, options);
            return driver;
        }

        public IWebDriver GetDriver() => driver;

        public void Quit() => driver?.Quit();

        public void GoTo(string url) => driver.Navigate().GoToUrl(url);

        public void WaitToClick(By selector, int timeoutSeconds = 10)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            var element = wait.Until(ExpectedConditions.ElementToBeClickable(selector));

            int min = 0, max = 0;
            if (numMinStep.InvokeRequired)
            {
                numMinStep.Invoke(new Action(() =>
                {
                    min = (int)numMinStep.Value;
                    max = (int)numMaxStep.Value;
                }));
            }
            else
            {
                min = (int)numMinStep.Value;
                max = (int)numMaxStep.Value;
            }

            //int delay = rand.Next(min, max + 1);
            int delay = rand.Next(500, 1000);
            Thread.Sleep(delay);

            element.Click();
        }


        public void ScrollToAndClick(By selector, int timeoutSeconds = 10)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            var element = wait.Until(ExpectedConditions.ElementExists(selector));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({ behavior: 'smooth', block: 'center' });", element);
            Thread.Sleep(1000);

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }

        public void WaitToSendKeys(By selector, string value, int timeoutSeconds = 10, int delayPerCharMs = 100)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            var element = wait.Until(ExpectedConditions.ElementIsVisible(selector));

            element.Clear();

            int min = 0, max = 0;
            if (numMinType.InvokeRequired)
            {
                numMinType.Invoke(new Action(() =>
                {
                    min = (int)numMinType.Value;
                    max = (int)numMaxType.Value;
                }));
            }
            else
            {
                min = (int)numMinType.Value;
                max = (int)numMaxType.Value;
            }

            //int delay = rand.Next(min, max + 1);
            int delay = rand.Next(300, 800);

            foreach (char c in value)
            {
                element.SendKeys(c.ToString());
                Thread.Sleep(delay);
            }
        }
        public void SendKeyJS(By selector, string value, int delayMinMs = 200, int delayMaxMs = 300)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var element = wait.Until(ExpectedConditions.ElementIsVisible(selector));

            // Focus vào input
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].focus();", element);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].value = '';", element); // Xóa trước

            foreach (char c in value)
            {
                string script = @"
                    var el = arguments[0];
                    el.value = el.value + arguments[1];
                    el.dispatchEvent(new Event('input', { bubbles: true }));
                    el.dispatchEvent(new Event('change', { bubbles: true }));
                ";
                ((IJavaScriptExecutor)driver).ExecuteScript(script, element, c.ToString());
                Thread.Sleep(rand.Next(delayMinMs, delayMaxMs)); // delay ngẫu nhiên giữa các ký tự
            }

            // Trigger blur (rời khỏi input) nếu cần
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].blur();", element);
        }


        public void WaitToSendKeys2(By selector, string value, int timeoutSeconds = 10, int delayMinMs = 200, int delayMaxMs = 300)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            var element = wait.Until(ExpectedConditions.ElementIsVisible(selector));
            element.Clear();
            foreach (char c in value)
            {
                element.SendKeys(c.ToString());
                Thread.Sleep(rand.Next(delayMinMs, delayMaxMs));  // Delay ngẫu nhiên 200–300 ms
            }
        }

        public void SelectDropDown(By selector, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            var dropdown = new SelectElement(wait.Until(ExpectedConditions.ElementIsVisible(selector)));
            dropdown.SelectByText(text);
        }

        public IWebElement WaitUntilVisible(By selector, int timeoutSeconds = 10)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(ExpectedConditions.ElementIsVisible(selector));
        }

        public IWebElement WaitAndSwitchToElement(IWebDriver driver, By by, int timeoutSeconds = 15, bool switchToFrame = true)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));

            IWebElement element = wait.Until(ExpectedConditions.ElementExists(by));

            // Nếu là iframe và được yêu cầu switch vào
            if (switchToFrame && element.TagName.Equals("iframe", StringComparison.OrdinalIgnoreCase))
            {
                driver.SwitchTo().Frame(element);
                Console.WriteLine($"✅ Đã switch vào iframe: {by}");
            }
            else
            {
                Console.WriteLine($"✅ Đã tìm thấy element: {by}");
            }

            return element;
        }

        public void ScrollToTop(IWebDriver driver)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0,0);");
        }

        public void HumanLikeScroll(IWebDriver driver, int minStep, int maxStep, int minDelayMs, int maxDelayMs)
        {
            Random rand = new Random();
            long lastHeight = Convert.ToInt64(
                ((IJavaScriptExecutor)driver).ExecuteScript("return document.body.scrollHeight")
            );
            long currentPos = 0;

            while (true)
            {
                // Random bước cuộn (px)
                int step = rand.Next(minStep, maxStep);
                currentPos += step;

                ((IJavaScriptExecutor)driver).ExecuteScript($"window.scrollTo(0, {currentPos});");

                // Random delay giữa các bước (giả người)
                int delay = rand.Next(minDelayMs, maxDelayMs);
                Thread.Sleep(delay);

                // Kiểm tra nếu trang load thêm nội dung
                long newHeight = Convert.ToInt64(
                    ((IJavaScriptExecutor)driver).ExecuteScript("return document.body.scrollHeight")
                );
                if (newHeight > lastHeight)
                {
                    lastHeight = newHeight;
                }

                // Dừng khi gần cuối
                if (currentPos >= lastHeight - 100)
                    break;
            }

        // Scroll đến đáy để đảm bảo
        ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        }

        public bool ExistsElement(By by, int timeoutSeconds = 5)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
                wait.Until(d => d.FindElement(by).Displayed);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void WaitUntilUrlContains(string partialUrl, int maxWait = 10)
        {
            new WebDriverWait(driver, TimeSpan.FromSeconds(maxWait))
                .Until(d => d.Url.Contains(partialUrl));
        }

        public string GetImageSource(By imageSelector, int timeoutSeconds = 10)
        {
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            var img = wait.Until(ExpectedConditions.ElementIsVisible(imageSelector));
            return img.GetAttribute("src");
        }

        public bool IsElementPresent(By by)
        {
            try
            {
                return driver.FindElements(by).Count > 0;
            }
            catch { return false; }
        }

    }
}
