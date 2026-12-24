# Electron.Notification

Show native desktop notifications with custom content and actions.

## Overview

The `Electron.Notification` API provides the ability to show native desktop notifications with custom titles, bodies, icons, and actions. Notifications work across Windows, macOS, and Linux with platform-specific behavior.

## Methods

#### 🧊 `Task<bool> IsSupportedAsync()`
Check if desktop notifications are supported on the current platform.

**Returns:**

Whether or not desktop notifications are supported on the current system.

#### 🧊 `void Show(NotificationOptions notificationOptions)`
Create OS desktop notifications with the specified options.

**Parameters:**
- `notificationOptions` - Notification configuration options

## Usage Examples

### Basic Notification

```csharp
// Simple notification
Electron.Notification.Show(new NotificationOptions("My Application", "This is a notification message")
{
    Icon = "assets/notification-icon.png"
});
```

### Notification with Actions

```csharp
// Notification with action buttons (macOS only)
Electron.Notification.Show(new NotificationOptions("New Message", "You have a new message from John")
{
    Icon = "assets/message-icon.png",
    Actions = new[]
    {
        new NotificationAction { Text = "Reply", Type = "button" },
        new NotificationAction { Text = "View", Type = "button" }
    },
    OnClick = () => OpenMessageWindow(),
    OnAction = (index) =>
    {
        if (index == 0) // Reply
        {
            ShowReplyDialog();
        }
        else if (index == 1) // View
        {
            OpenMessageWindow();
        }
    }
});
```

### Rich Notifications

```csharp
// Subtitle, Sound and Actions are macOS only, Urgency is Linux only
Electron.Notification.Show(new NotificationOptions("Download Complete", "document.pdf has been downloaded to your Downloads folder.")
{
    Subtitle = "Your file has finished downloading",
    Icon = "assets/download-icon.png",
    Sound = "Ping",
    Urgency = "normal",
    Actions = new[]
    {
        new NotificationAction { Text = "Open", Type = "button" },
        new NotificationAction { Text = "Show in Folder", Type = "button" }
    },
    OnShow = () => Console.WriteLine("Notification shown"),
    OnClick = () => OpenDownloadedFile(),
    OnClose = () => Console.WriteLine("Notification closed"),
    OnAction = (index) =>
    {
        if (index == 0) // Open
        {
            OpenDownloadedFile();
        }
        else if (index == 1) // Show in Folder
        {
            ShowInFolder();
        }
    }
});
```

### Platform-Specific Notifications

```csharp
// Windows toast notification
if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    Electron.Notification.Show(new NotificationOptions("Background Task", "Your backup is complete")
    {
        Icon = "assets/app-icon.ico",
        OnFailed = (error) => Console.WriteLine($"Notification failed: {error}")
    });
}

// macOS notification with sound
else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
{
    Electron.Notification.Show(new NotificationOptions("Alert", "Something needs your attention")
    {
        Sound = "Ping",
        Actions = new[]
        {
            new NotificationAction { Text = "View", Type = "button" }
        }
    });
}
```

### Notification Management

```csharp
// Check notification support
var isSupported = await Electron.Notification.IsSupportedAsync();
Console.WriteLine($"Notifications supported: {isSupported}");

// Create notification with events
var notification = new NotificationOptions("Task Complete", "Your long-running task has finished")
{
    OnShow = () => Console.WriteLine("Notification displayed"),
    OnClick = () => OpenTaskResults(),
    OnClose = () => Console.WriteLine("Notification dismissed")
};

Electron.Notification.Show(notification);
```

## Related APIs

- [Electron.App](App.md) - Application lifecycle events
- [Electron.Tray](Tray.md) - System tray integration with notifications
- [Electron.Screen](Screen.md) - Position notifications based on screen layout

## Additional Resources

- [Electron Notification Documentation](https://electronjs.org/docs/api/notification) - Official Electron notification API
