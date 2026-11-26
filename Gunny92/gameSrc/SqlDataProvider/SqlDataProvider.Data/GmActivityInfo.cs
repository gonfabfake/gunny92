using System;
using System.Collections.Generic;
using System.Text;

namespace SqlDataProvider.Data
{
    public class GmActivityInfo
    {
        public GmActivityInfo()
        {
            GiftsGroup = new Dictionary<string, GmGiftInfo>();
        }
        public string activityId { get; set; }
        public string activityName { get; set; }
        public int activityType { get; set; }
        public int activityChildType { get; set; }
        public int getWay { get; set; }
        public string desc { get; set; }
        public string rewardDesc { get; set; }
        public DateTime beginTime { get; set; }
        public DateTime beginShowTime { get; set; }
        public DateTime endTime { get; set; }
        public DateTime endShowTime { get; set; }
        public int icon { get; set; }
        public int isContinue { get; set; }
        public int status { get; set; }
        public int remain1 { get; set; }
        public string remain2 { get; set; }
        //public int order { get; set; }

        public Dictionary<string, GmGiftInfo> GiftsGroup;
        private static bool IsWindowOpen(DateTime begin, DateTime end)
        {
            // FIX 2026-11-08 (core-eventos): registros do banco com begin == end
            // (ex.: 26 GM Activities com begin=end=2022-06-05) eram "instantaneos"
            // e nunca apareciam. begin == end passa a significar janela aberta
            // (permanente a partir de begin), sem data final.
            // Guardas anti-corrupcao: sem data (MinValue) ou janela invertida
            // (end < begin) continuam fechados.
            if (begin == DateTime.MinValue && end == DateTime.MinValue)
                return false;
            if (end < begin)
                return false;
            if (end == begin)
                return DateTime.Now >= begin;
            return begin <= DateTime.Now && end >= DateTime.Now;
        }

        public bool IsAvalible
        {
            get { return IsWindowOpen(beginTime, endTime); }
        }

        public bool IsAvalibleShow
        {
            get { return IsWindowOpen(beginShowTime, endShowTime); }
        }
    }
}
