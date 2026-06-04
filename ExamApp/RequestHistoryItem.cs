using System;

namespace ExamApp;

public class RequestHistoryItem
{
    public int Id { get; set; }
    public int Count { get; set; }
    public string SequenceText { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
