/**
 * ViecNhanh Core JavaScript Module
 * Common utilities and helpers
 */

(function() {
    'use strict';

    const ViecNhanh = window.ViecNhanh || {};

    // Format currency
    ViecNhanh.formatCurrency = function(amount) {
        if (!amount) return 'Thỏa thuận';
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(amount);
    };

    // Format number
    ViecNhanh.formatNumber = function(num) {
        return new Intl.NumberFormat('vi-VN').format(num);
    };

    // Get time ago
    ViecNhanh.getTimeAgo = function(date) {
        const now = new Date();
        const diff = now - new Date(date);
        const seconds = Math.floor(diff / 1000);
        const minutes = Math.floor(seconds / 60);
        const hours = Math.floor(minutes / 60);
        const days = Math.floor(hours / 24);
        const months = Math.floor(days / 30);

        if (months > 0) return `${months} tháng trước`;
        if (days > 0) return `${days} ngày trước`;
        if (hours > 0) return `${hours} giờ trước`;
        if (minutes > 0) return `${minutes} phút trước`;
        return 'Vừa xong';
    };

    // Show toast notification
    ViecNhanh.showToast = function(message, type = 'success') {
        const toast = $(`
            <div class="toast align-items-center text-white bg-${type} border-0 position-fixed bottom-0 end-0 m-3" role="alert">
                <div class="d-flex">
                    <div class="toast-body">${message}</div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
                </div>
            </div>
        `);
        $('body').append(toast);
        const bsToast = new bootstrap.Toast(toast[0]);
        bsToast.show();
        toast.on('hidden.bs.toast', function() { toast.remove(); });
    };

    // Confirm dialog
    ViecNhanh.confirm = function(message, callback) {
        if (confirm(message)) {
            callback();
        }
    };

    // Debounce function
    ViecNhanh.debounce = function(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    };

    window.ViecNhanh = ViecNhanh;
})();
