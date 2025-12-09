namespace Logistics.Shared
{
    public static class Constants
    {
        public static class ServiceSource
        {
            public const int Erp = 1;
            public const int Fms = 2; 
        }

        public static class EventType
        {
            public const int OrderCreated = 1;
            public const int StatusChanged = 2;
            public const int Error = 3;
        }

        public static class RabbitMq
        {
            public const string HostName = "localhost";

            public const string QueueName = "amr_traceability_queue";
        }
    }
}
