// Việc Nhanh - Client-side JavaScript

// Toast notifications
function showToast(message, type = 'success') {
    // Would use Bootstrap toast or custom notification
    console.log(`Toast: ${message} (${type})`);
    alert(message);
}

// Get current location
function getCurrentLocation() {
    return new Promise((resolve, reject) => {
        if (!navigator.geolocation) {
            reject(new Error('Geolocation not supported'));
            return;
        }

        navigator.geolocation.getCurrentPosition(
            position => {
                resolve({
                    lat: position.coords.latitude,
                    lng: position.coords.longitude
                });
            },
            error => reject(error),
            {
                enableHighAccuracy: true,
                timeout: 5000,
                maximumAge: 0
            }
        );
    });
}

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(amount);
}

// Calculate distance between two points (Haversine formula)
function calculateDistance(lat1, lon1, lat2, lon2) {
    const R = 6371; // Radius of Earth in km
    const dLat = toRad(lat2 - lat1);
    const dLon = toRad(lon2 - lon1);
    
    const a =
        Math.sin(dLat / 2) * Math.sin(dLat / 2) +
        Math.cos(toRad(lat1)) * Math.cos(toRad(lat2)) *
        Math.sin(dLon / 2) * Math.sin(dLon / 2);
    
    const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
    return R * c; // Distance in km
}

function toRad(degrees) {
    return degrees * (Math.PI / 180);
}

// Quick Apply (1-click)
async function quickApply(jobId) {
    if (!confirm('Bạn chắc chắn muốn ứng tuyển việc này?')) {
        return;
    }

    try {
        const response = await fetch('/api/applications', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${getAccessToken()}`
            },
            body: JSON.stringify({ jobId })
        });

        if (response.ok) {
            showToast('Ứng tuyển thành công!', 'success');
            window.location.href = '/applications/me';
        } else {
            const error = await response.json();
            showToast(error.message || 'Có lỗi xảy ra', 'error');
        }
    } catch (error) {
        showToast('Có lỗi xảy ra, vui lòng thử lại', 'error');
        console.error(error);
    }
}

function getAccessToken() {
    // Would retrieve from cookie or localStorage
    return document.cookie.split('; ').find(row => row.startsWith('access_token='))?.split('=')[1] || '';
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    console.log('Việc Nhanh - Site JavaScript loaded');
});

