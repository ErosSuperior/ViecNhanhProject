// API Base URL
const API_BASE_URL = 'https://localhost:5001/api';

// Token Management
let accessToken = localStorage.getItem('accessToken');
let refreshToken = localStorage.getItem('refreshToken');
let currentUser = JSON.parse(localStorage.getItem('currentUser') || 'null');

// Initialize
document.addEventListener('DOMContentLoaded', function() {
    if (currentUser) {
        updateUIForLoggedInUser();
    }
    loadJobs();
});

// Show Login Modal
function showLogin() {
    const loginModal = new bootstrap.Modal(document.getElementById('loginModal'));
    loginModal.show();
}

// Show Register Modal
function showRegister() {
    const registerModal = new bootstrap.Modal(document.getElementById('registerModal'));
    registerModal.show();
}

// Handle Login Form
document.getElementById('loginForm')?.addEventListener('submit', async function(e) {
    e.preventDefault();
    
    const email = document.getElementById('loginEmail').value;
    const password = document.getElementById('loginPassword').value;
    
    try {
        const response = await fetch(`${API_BASE_URL}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                emailOrPhone: email,
                password: password
            })
        });
        
        if (response.ok) {
            const data = await response.json();
            accessToken = data.accessToken;
            refreshToken = data.refreshToken;
            currentUser = data.user;
            
            localStorage.setItem('accessToken', accessToken);
            localStorage.setItem('refreshToken', refreshToken);
            localStorage.setItem('currentUser', JSON.stringify(currentUser));
            
            bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
            updateUIForLoggedInUser();
            alert('Đăng nhập thành công!');
        } else {
            const error = await response.json();
            alert('Đăng nhập thất bại: ' + (error.message || 'Vui lòng thử lại'));
        }
    } catch (error) {
        console.error('Login error:', error);
        alert('Có lỗi xảy ra. Vui lòng thử lại.');
    }
});

// Handle Register Form
document.getElementById('registerForm')?.addEventListener('submit', async function(e) {
    e.preventDefault();
    
    const name = document.getElementById('registerName').value;
    const email = document.getElementById('registerEmail').value;
    const phone = document.getElementById('registerPhone').value;
    const password = document.getElementById('registerPassword').value;
    const role = document.getElementById('registerRole').value;
    
    try {
        const response = await fetch(`${API_BASE_URL}/auth/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                email: email,
                phone: phone,
                password: password,
                displayName: name,
                role: role
            })
        });
        
        if (response.ok) {
            const data = await response.json();
            bootstrap.Modal.getInstance(document.getElementById('registerModal')).hide();
            alert('Đăng ký thành công! Vui lòng kiểm tra email để xác thực tài khoản.');
            document.getElementById('registerForm').reset();
        } else {
            const error = await response.json();
            alert('Đăng ký thất bại: ' + (error.message || 'Vui lòng thử lại'));
        }
    } catch (error) {
        console.error('Register error:', error);
        alert('Có lỗi xảy ra. Vui lòng thử lại.');
    }
});

// Load Jobs
async function loadJobs() {
    try {
        const response = await fetch(`${API_BASE_URL}/jobs?page=1&pageSize=10`);
        
        if (response.ok) {
            const data = await response.json();
            displayJobs(data.items);
        }
    } catch (error) {
        console.error('Error loading jobs:', error);
    }
}

// Display Jobs
function displayJobs(jobs) {
    const jobsList = document.getElementById('jobsList');
    
    if (!jobs || jobs.length === 0) {
        jobsList.innerHTML = '<p class="text-muted">Chưa có việc làm nào.</p>';
        return;
    }
    
    jobsList.innerHTML = jobs.map(job => `
        <div class="job-card">
            <div class="d-flex justify-content-between align-items-start">
                <div class="flex-grow-1">
                    <h5 class="mb-2">
                        ${job.title}
                        ${job.isFlashJob ? '<span class="badge badge-flash ms-2">FLASH JOB</span>' : ''}
                        ${job.employerVerified ? '<span class="badge badge-verified ms-2">✓ Đã xác minh</span>' : ''}
                    </h5>
                    <p class="text-muted mb-2">${job.description?.substring(0, 150)}...</p>
                    <div class="mb-2">
                        <span class="badge bg-secondary">${job.jobType}</span>
                        ${job.salaryMin && job.salaryMax ? 
                            `<span class="badge bg-success">${formatCurrency(job.salaryMin)} - ${formatCurrency(job.salaryMax)}</span>` : ''}
                    </div>
                    <div class="text-muted small">
                        <span>Cần tuyển: ${job.positionsAvailable} người</span>
                        <span class="mx-2">|</span>
                        <span>Đã tuyển: ${job.positionsFilled} người</span>
                    </div>
                </div>
                <div>
                    <button class="btn btn-primary" onclick="quickApply(${job.id})">
                        Ứng tuyển ngay
                    </button>
                </div>
            </div>
        </div>
    `).join('');
}

// Search Jobs
async function searchJobs() {
    const keyword = document.getElementById('searchKeyword').value;
    
    try {
        const response = await fetch(`${API_BASE_URL}/jobs?keyword=${encodeURIComponent(keyword)}`);
        
        if (response.ok) {
            const data = await response.json();
            displayJobs(data.items);
        }
    } catch (error) {
        console.error('Search error:', error);
    }
}

// Quick Apply
async function quickApply(jobId) {
    if (!accessToken) {
        alert('Vui lòng đăng nhập để ứng tuyển');
        showLogin();
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE_URL}/applications`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${accessToken}`
            },
            body: JSON.stringify({
                jobId: jobId,
                seekerId: currentUser.id
            })
        });
        
        if (response.ok) {
            alert('Ứng tuyển thành công!');
        } else {
            const error = await response.json();
            alert('Ứng tuyển thất bại: ' + (error.message || 'Vui lòng thử lại'));
        }
    } catch (error) {
        console.error('Apply error:', error);
        alert('Có lỗi xảy ra. Vui lòng thử lại.');
    }
}

// Update UI for logged in user
function updateUIForLoggedInUser() {
    // TODO: Update navbar to show user info and logout button
    console.log('User logged in:', currentUser);
}

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { 
        style: 'currency', 
        currency: 'VND' 
    }).format(amount);
}

// Logout
function logout() {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('currentUser');
    accessToken = null;
    refreshToken = null;
    currentUser = null;
    window.location.reload();
}
