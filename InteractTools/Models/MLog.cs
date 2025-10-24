using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InteractTools.Models
{
    public class MLog
    {
        public string BrowserId { get; set; }
        public string Email { get; set; }
        public string SelectedKeyword { get; set; }
        public DateTime InteractTime { get; set; }
        public string InteractKeyword { get; set; }
        public int PageCount { get; set; }
        public int InteractProduct { get; set; }
        public int LikeCount { get; set; }

        public MLog(string browserId, string email, string selectedKeyword, DateTime interactTime, string interactKeyword, int pageCount, int interactProduct, int likeCount)
        {
            BrowserId = browserId;
            Email = email;
            SelectedKeyword = selectedKeyword;
            InteractTime = interactTime;
            InteractKeyword = interactKeyword;
            PageCount = pageCount;
            InteractProduct = interactProduct;
            LikeCount = likeCount;
        }

        public override string ToString()
        {
            return $"{BrowserId}|{Email}|{SelectedKeyword}|{InteractTime}|{InteractKeyword}|{PageCount}|{InteractProduct}|{LikeCount}";
        }
    }
}
