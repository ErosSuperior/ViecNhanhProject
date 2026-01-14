using System.ComponentModel.DataAnnotations;

namespace ViecNhanh.API.ViewModels.Notifications
{
    public class NotificationSettingsViewModel
    {
        public EmailSettings Email { get; set; } = new();
        public PushSettings Push { get; set; } = new();
        public NotificationTypeSettings Types { get; set; } = new();
    }

    public class EmailSettings
    {
        public bool ApplicationUpdates { get; set; } = true;
        public bool JobRecommendations { get; set; } = true;
        public bool SystemAlerts { get; set; } = true;
        public bool MarketingEmails { get; set; } = false;
    }

    public class PushSettings
    {
        public bool ApplicationUpdates { get; set; } = true;
        public bool JobRecommendations { get; set; } = true;
        public bool SystemAlerts { get; set; } = true;
        public bool FlashJobs { get; set; } = true;
    }

    public class NotificationTypeSettings
    {
        public bool JobApplicationReceived { get; set; } = true;
        public bool JobApplicationAccepted { get; set; } = true;
        public bool JobApplicationRejected { get; set; } = true;
        public bool JobApplicationCompleted { get; set; } = true;
        public bool NewJobMatch { get; set; } = true;
        public bool FlashJobAlert { get; set; } = true;
        public bool SystemMaintenance { get; set; } = true;
        public bool ProfileVerificationStatus { get; set; } = true;
    }
}
