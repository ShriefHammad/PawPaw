namespace Core.Constants
{
    public static class Order_Status_Constants
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Shipped = "Shipped";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";

        public static readonly IReadOnlySet<string> All = new HashSet<string>
        {
            Pending, Confirmed, Shipped, Delivered, Cancelled
        };

        // Allowed transitions: from -> set of valid next statuses.
        // Delivered and Cancelled are terminal.
        private static readonly IReadOnlyDictionary<string, IReadOnlySet<string>> _transitions
            = new Dictionary<string, IReadOnlySet<string>>
            {
                [Pending]   = new HashSet<string> { Confirmed, Cancelled },
                [Confirmed] = new HashSet<string> { Shipped, Cancelled },
                [Shipped]   = new HashSet<string> { Delivered, Cancelled },
                [Delivered] = new HashSet<string>(),
                [Cancelled] = new HashSet<string>(),
            };

        public static bool Is_Valid_Status(string? status)
            => !string.IsNullOrWhiteSpace(status) && All.Contains(status);

        public static bool Is_Valid_Transition(string from, string to)
            => _transitions.TryGetValue(from, out var next) && next.Contains(to);
    }
}
