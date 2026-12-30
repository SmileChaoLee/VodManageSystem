using System;
namespace VodManageSystem.Models
{
    public class StateOfRequest(string orderBy)
    {
        public int CurrentPageNo { get; set; } = 1;
        public int PageSize { get; set; } = 15;  // default value for View
        public int TotalRecords { get; set; } = 0;
        public int TotalPages { get; set; } = 0;
        public int OrgId { get; set; } = 0;  // there is no Id = 0 in Singer table
        public string OrgNo { get; set; } = "";
        public string OrderBy { get; set; } = orderBy;
        public string QueryCondition { get; set; } = "";
        public int FirstId { get; set; } = 0;    // record the Id of first Singer in this page
        public bool IsFirstAddRecord { get; set; } = true;
        public bool InvalidVideoIdFilter { get; set; } = false;
        public int PageNoBeforeInvalidVideoIdFilter { get; set; } = 0;
        public DateTime StartTime { get; set; } = DateTime.Now;
    }
}
