using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;

namespace InteractTools.Models
{
    public class MProduct
    {
        public string ProductId { get; set; }
        public IWebElement ProductElement { get; set; }
        public bool HaveLikeClick { get; set; }
        public string LikeButtonXPath { get; set; }
        public IWebDriver Controller { get; set; }

        public MProduct(string productId, IWebElement productElement, bool haveLikeClick, string likeButtonXPath, IWebDriver controller)
        {
            ProductId = productId;
            ProductElement = productElement;
            HaveLikeClick = haveLikeClick;
            LikeButtonXPath = likeButtonXPath;
            Controller = controller;
        }

        public void StartAction(out List<MLogger> list)
        {
            List <MLogger> listLog = new List <MLogger>();
            list = listLog;

            // Save handle of current
            string originalWindow = Controller.CurrentWindowHandle;

            // Click -> Open new tab
            ProductElement.Click();
            list.Add(new MLogger(DateTime.Now, $"Start react product: {ProductId}"));

            // Waiting newtab open
            WebDriverWait wait = new WebDriverWait(Controller, TimeSpan.FromSeconds(10));
            wait.Until(d => d.WindowHandles.Count > 1);

            // Get handle of new tab
            string newTab = Controller.WindowHandles.Last();

            // Focus new tab
            Controller.SwitchTo().Window(newTab);

            // Start action
            if (HaveLikeClick == true)
            {
                var btnLikeElement = Controller.FindElement(By.XPath(LikeButtonXPath));
                if (btnLikeElement != null)
                {
                    btnLikeElement.Click();
                    listLog.Add(new MLogger(DateTime.Now, "Liked!"));
                }
            }
            // Wait 3 second
            Thread.Sleep(3000);
            listLog.Add(new MLogger(DateTime.Now, $"Stop react product: {ProductId}"));

            // Close tab
            Controller.Close();

            // Move to parent tab
            Controller.SwitchTo().Window(originalWindow);

            list = listLog;
        }
    }
}

    
