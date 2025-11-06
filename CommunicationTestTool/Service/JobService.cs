using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace CommunicationTestTool.Service;

public class JobService
{
    private readonly ConcurrentDictionary<uint, ConcurrentDictionary<string, Action>> _jobs = [];

    public void AddJob(uint time,  Action job)
    {
        if (_jobs.TryGetValue(time, out var dictionary))
            dictionary.TryAdd(job.Target!.ToString()!, job);
        else
        {
            dictionary = new  ConcurrentDictionary<string, Action>();
            dictionary.TryAdd(job.Target!.ToString()!, job);
            _jobs.TryAdd(time, dictionary);
        }
    }

    public void RemoveJob(uint time, Action job)
    {
        if (_jobs.TryGetValue(time, out var dictionary))
            dictionary.TryRemove(job.Target!.ToString()!, out _);
    }

    public ConcurrentDictionary<uint, ConcurrentDictionary<string, Action>> GetJob()
    {
        return _jobs;
    }
}