using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InteractTools.Commons;

namespace InteractTools.Models
{
    public class MInput
    {
        public bool IsSelected { get; set; }
        public string BrowserId { get; set; }
        public string ProfileId { get; set; }
        public string Keywords { get; set; }
        public List<string> ListKeywords { get; set; }
        public List<string> SelectedKeywords { get; set; }
        public EWebsite Website { get; set; }

        public MInput() { }

        public MInput(bool isSelected, string browserId, string profileId, string keywords)
        {
            IsSelected = isSelected;
            BrowserId = browserId;
            ProfileId = profileId;
            Keywords = keywords;
            ListKeywords = Keywords.Split('|').ToList();
            HanleWebsite();
        } 
        
        private void HanleWebsite()
        {
            if (BrowserId.ToLower().Contains("etsy"))
                Website = EWebsite.Etsy;
            if (BrowserId.ToLower().Contains("ebay"))
                Website = EWebsite.Ebay;
        }
    }
}
