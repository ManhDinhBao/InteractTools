using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InteractTools.Commons;

namespace InteractTools.Models
{
    public class MWeb
    {
        public string Address { get; set; }
        public string SearchBarXPath { get; set; }
        public string SearchButtonXPath { get; set; }
        public string ProductXPath { get; set; }
        public string ButtonLikeXPath { get; set; }
        public string NextPageXpath { get; set; }
        public EWebsite WebType { get; set; }
        public MWeb(EWebsite webType)
        {
            if (webType == EWebsite.Etsy)
            {
                Address = "www.etsy.com";
                SearchBarXPath = "//*[@id='global-enhancements-search-query']";
                SearchButtonXPath = "//button[@aria-label='Search']";
                ProductXPath = "//h3[contains(@class, 'v2-listing-card__title')]";
                ButtonLikeXPath = "//button[@data-ui='favorite-listing-button']";
                NextPageXpath = "//a[text()='2']";
            }
            else 
            {
                Address = "www.ebay.com";
                SearchBarXPath = "//input[@placeholder='Search for anything']";
                SearchButtonXPath = "//button[@id='gh-search-btn']";
                ProductXPath = "//div[contains(@class,'su-card-container__header')]";
                ButtonLikeXPath = "//div[@data-testid='x-watch-heart']";
                NextPageXpath = "//a[text()='2']";
            }
        }
    }
}
