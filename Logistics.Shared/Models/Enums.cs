namespace Logistics.Shared.Models
{
    public enum OrderStatusEnum
    {
        Pending = 1,
        Accepted = 2,
        PickedUp = 3,
        Delivered = 4
    }

    public enum ServiceSourceEnum
    {
        Erp = 1,
        Fms = 2
    }

    public enum EventTypeEnum
    {
        OrderCreated = 1,
        StatusChanged = 2,
        Error = 3
    }
}
