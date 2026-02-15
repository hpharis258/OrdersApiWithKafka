namespace Shared.Contracts;

public class Events
{
    public record OrderCreatedEvent(
        Guid OrderId,
        string CustomerName, 
        decimal Amount, 
        DateTime CreatedAt
    ); 
}


    
