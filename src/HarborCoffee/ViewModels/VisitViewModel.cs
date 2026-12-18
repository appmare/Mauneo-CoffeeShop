using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HarborCoffee.Models;
using HarborCoffee.Services;

namespace HarborCoffee.ViewModels;

public partial class VisitViewModel(IMessageInbox inbox) : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string Email { get; set; } = "";
    [ObservableProperty] public partial string Text { get; set; } = "";
    [ObservableProperty] public partial string Status { get; set; } = "";

    [RelayCommand]
    async Task Send()
    {
        if (string.IsNullOrWhiteSpace(Name) || !Email.Contains('@') || string.IsNullOrWhiteSpace(Text))
        {
            Status = "Please fill in your name, a valid email and a message.";
            return;
        }
        await inbox.SendAsync(new Message(Name.Trim(), Email.Trim(), Text.Trim()));
        Status = $"Thanks, {Name.Trim()}. We read every message and reply within a day.";
        Name = Email = Text = "";
    }
}
