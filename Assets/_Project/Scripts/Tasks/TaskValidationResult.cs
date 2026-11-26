namespace BengkelAlatBerat.Tasks
{
    public enum TaskState
    {
        NotStarted,
        InProgress,
        Completed,
    }

    /// <summary>Hasil validasi satu aksi pemain. Immutable dari sudut pandang konsumen.</summary>
    public sealed class TaskValidationResult
    {
        public bool Accepted { get; internal set; }
        public bool TaskCompleted { get; internal set; }
        public int CompletedSteps { get; internal set; }
        public int TotalSteps { get; internal set; }
        public string Message { get; internal set; } = "";

        public static TaskValidationResult Reject(string message)
        {
            return new TaskValidationResult { Accepted = false, Message = message ?? "" };
        }

        public override string ToString()
        {
            var mark = Accepted ? "OK" : "XX";
            return $"[{mark} {CompletedSteps}/{TotalSteps}] {Message}";
        }
    }
}
