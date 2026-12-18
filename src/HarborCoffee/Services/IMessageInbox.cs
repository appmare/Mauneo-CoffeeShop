using HarborCoffee.Models;

namespace HarborCoffee.Services;

/// <summary>Where messages from the Visit page go.</summary>
public interface IMessageInbox
{
    Task SendAsync(Message message);
}
