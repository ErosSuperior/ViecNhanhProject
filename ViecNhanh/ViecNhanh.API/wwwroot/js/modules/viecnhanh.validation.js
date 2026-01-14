/**
 * ViecNhanh Validation Module
 * Client-side validation helpers
 */

(function() {
    'use strict';

    const ViecNhanh = window.ViecNhanh || {};

    ViecNhanh.Validation = {
        // Validate email
        isValidEmail: function(email) {
            const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return re.test(email);
        },

        // Validate phone (Vietnamese format)
        isValidPhone: function(phone) {
            const re = /^(0|\+84)[3-9]\d{8,9}$/;
            return re.test(phone.replace(/\s/g, ''));
        },

        // Validate OTP (6 digits)
        isValidOtp: function(otp) {
            const re = /^\d{6}$/;
            return re.test(otp);
        },

        // Validate password strength
        isValidPassword: function(password) {
            // At least 8 characters, 1 uppercase, 1 lowercase, 1 number
            const re = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$/;
            return re.test(password);
        },

        // Get password strength
        getPasswordStrength: function(password) {
            if (!password) return { strength: 0, label: '' };

            let strength = 0;
            if (password.length >= 8) strength++;
            if (/[a-z]/.test(password)) strength++;
            if (/[A-Z]/.test(password)) strength++;
            if (/\d/.test(password)) strength++;
            if (/[^a-zA-Z\d]/.test(password)) strength++;

            const labels = ['Rất yếu', 'Yếu', 'Trung bình', 'Mạnh', 'Rất mạnh'];
            return {
                strength: strength,
                label: labels[strength - 1] || '',
                percentage: (strength / 5) * 100
            };
        },

        // Validate file size
        isValidFileSize: function(file, maxSizeMB) {
            return file.size <= maxSizeMB * 1024 * 1024;
        },

        // Validate file type
        isValidFileType: function(file, allowedTypes) {
            return allowedTypes.includes(file.type);
        }
    };

    window.ViecNhanh = ViecNhanh;
})();
