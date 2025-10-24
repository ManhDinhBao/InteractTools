using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InteractTools.Models
{
    public class MSet
    {
        public int PageMin { get; set; }
        public int PageMax { get; set; }
        public int ProductCount { get; set; }
        public int KeywordCount { get; set; }
        public DateTime StartTime { get; set; }
        public int RunType { get; set; }
        public int ThreadCount { get; set; }
        public int LikeCount { get; set; }

        public MSet(int pageMin, int pageMax, int productCount, int keywordCount, DateTime startTime, int runType, int threadCount, int likeCount)
        {
            PageMin = pageMin;
            PageMax = pageMax;
            ProductCount = productCount;
            KeywordCount = keywordCount;
            StartTime = startTime;
            RunType = runType;
            ThreadCount = threadCount;
            LikeCount = likeCount;
        }
    }
}
