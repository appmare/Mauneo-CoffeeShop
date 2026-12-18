using HarborCoffee.Models;

namespace HarborCoffee.Services;

/// <summary>The apps keep messages in memory; the website stores them in its database.</summary>
public sealed class LocalMessageInbox : IMessageInbox
{
    readonly List<Message> _messages = [];

    public Task SendAsync(Message message)
    {
        lock (_messages) _messages.Add(message);
        return Task.CompletedTask;
    }
}
