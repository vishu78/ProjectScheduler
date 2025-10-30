using System;
using System.Collections.Generic;

namespace ProjectScheduler.Models
{
    public class TaskModel
    {
        public required string Title { get; set; }
        public int EstimatedHours { get; set; }
        public DateTime DueDate { get; set; }
        public List<string> Dependencies { get; set; } = new();
    }

    public class ScheduleRequest
    {
        public List<TaskModel> Tasks { get; set; } = new();
    }

    public class ScheduleResponse
    {
        public List<string> RecommendedOrder { get; set; } = new();
    }
}
