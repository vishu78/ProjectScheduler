using Microsoft.AspNetCore.Mvc;
using ProjectScheduler.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace ProjectScheduler.Controllers
{
    [ApiController]
    [Route("api/v1/projects/{projectId}/[controller]")]
    public class ScheduleController : ControllerBase
    {
        [HttpPost]
        public IActionResult GenerateSchedule(string projectId, [FromBody] ScheduleRequest request)
        {
            if (request?.Tasks == null || !request.Tasks.Any())
                return BadRequest("No tasks provided.");

            // Build graph and indegree map
            var graph = new Dictionary<string, List<string>>();
            var indegree = new Dictionary<string, int>();
            var taskInfo = request.Tasks.ToDictionary(t => t.Title, t => t);

            foreach (var task in request.Tasks)
            {
                if (!indegree.ContainsKey(task.Title))
                    indegree[task.Title] = 0;

                foreach (var dep in task.Dependencies)
                {
                    if (!graph.ContainsKey(dep))
                        graph[dep] = new List<string>();
                    graph[dep].Add(task.Title);

                    indegree[task.Title] = indegree.ContainsKey(task.Title) ? indegree[task.Title] + 1 : 1;
                }
            }

            // Sort by due date for deterministic order
            var sortedTasks = request.Tasks.OrderBy(t => t.DueDate).Select(t => t.Title).ToList();

            // Initialize queue with tasks having indegree 0
            var queue = new Queue<string>(sortedTasks.Where(t => indegree[t] == 0));
            var result = new List<string>();

            while (queue.Any())
            {
                var current = queue.Dequeue();
                result.Add(current);

                if (graph.ContainsKey(current))
                {
                    foreach (var neighbor in graph[current])
                    {
                        indegree[neighbor]--;
                        if (indegree[neighbor] == 0)
                            queue.Enqueue(neighbor);
                    }
                }
            }

            if (result.Count != request.Tasks.Count)
                return BadRequest("Cycle detected or invalid dependencies.");

            return Ok(new ScheduleResponse { RecommendedOrder = result });
        }
    }
}
