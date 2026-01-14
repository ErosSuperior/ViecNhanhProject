/**
 * ViecNhanh Notifications Module
 * Real-time notifications with SignalR (when available)
 */

(function() {
    'use strict';

    const ViecNhanh = window.ViecNhanh || {};

    ViecNhanh.Notifications = {
        connection: null,
        unreadCount: 0,

        // Initialize SignalR connection
        init: function(hubUrl) {
            if (typeof signalR === 'undefined') {
                console.warn('SignalR is not loaded. Notifications will use polling.');
                this.startPolling();
                return;
            }

            this.connection = new signalR.HubConnectionBuilder()
                .withUrl(hubUrl)
                .withAutomaticReconnect()
                .build();

            this.connection.on('ReceiveNotification', (notification) => {
                this.handleNotification(notification);
            });

            this.connection.on('UpdateUnreadCount', (count) => {
                this.updateUnreadCount(count);
            });

            this.connection.start()
                .then(() => console.log('SignalR connected'))
                .catch(err => {
                    console.error('SignalR connection error:', err);
                    this.startPolling();
                });
        },

        // Handle incoming notification
        handleNotification: function(notification) {
            // Update unread count
            this.updateUnreadCount(this.unreadCount + 1);

            // Show browser notification if permission granted
            if ('Notification' in window && Notification.permission === 'granted') {
                new Notification(notification.title, {
                    body: notification.body,
                    icon: '/favicon.ico'
                });
            }

            // Update UI
            this.refreshNotificationList();
        },

        // Update unread count badge
        updateUnreadCount: function(count) {
            this.unreadCount = count;
            const badge = document.querySelector('.notification-badge');
            if (badge) {
                badge.textContent = count > 99 ? '99+' : count.toString();
                badge.style.display = count > 0 ? 'inline-block' : 'none';
            }
        },

        // Refresh notification list
        refreshNotificationList: function() {
            // Reload notification dropdown
            fetch('/Notifications/GetLatest?count=5')
                .then(response => response.text())
                .then(html => {
                    const container = document.querySelector('.notification-dropdown');
                    if (container) {
                        container.innerHTML = html;
                    }
                });
        },

        // Start polling if SignalR not available
        startPolling: function() {
            setInterval(() => {
                fetch('/Notifications/UnreadCount')
                    .then(response => response.json())
                    .then(data => {
                        if (data.count !== this.unreadCount) {
                            this.updateUnreadCount(data.count);
                            this.refreshNotificationList();
                        }
                    });
            }, 30000); // Poll every 30 seconds
        },

        // Request notification permission
        requestPermission: function() {
            if ('Notification' in window && Notification.permission === 'default') {
                Notification.requestPermission();
            }
        }
    };

    // Auto-initialize on page load
    document.addEventListener('DOMContentLoaded', function() {
        if (window.location.pathname !== '/Auth/Login' && window.location.pathname !== '/Auth/Register') {
            ViecNhanh.Notifications.init('/notificationHub');
            ViecNhanh.Notifications.requestPermission();
        }
    });

    window.ViecNhanh = ViecNhanh;
})();
