using System;

namespace nawab_sweets.Model_classes
{
    public class ActivityLog
    {
        public int      LogId       { get; set; }
        public int?     UserId      { get; set; }
        public string   Username    { get; set; }
        public string   Action      { get; set; }
        public string   EntityType  { get; set; }
        public int?     EntityId    { get; set; }
        public string   Description { get; set; }
        public DateTime LoggedAt    { get; set; }
    }
}
