/**
 * ViecNhanh Charts Module
 * Dashboard charts and analytics visualization
 */

(function() {
    'use strict';

    const ViecNhanh = window.ViecNhanh || {};

    ViecNhanh.Charts = {
        // Default chart options
        defaultOptions: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: true,
                    position: 'bottom'
                }
            }
        },

        // Create line chart (for trends)
        createLineChart: function(canvasId, data, options = {}) {
            if (typeof Chart === 'undefined') {
                console.error('Chart.js is not loaded');
                return null;
            }

            const ctx = document.getElementById(canvasId);
            if (!ctx) return null;

            return new Chart(ctx, {
                type: 'line',
                data: data,
                options: {
                    ...this.defaultOptions,
                    ...options,
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: function(value) {
                                    return ViecNhanh.formatNumber(value);
                                }
                            }
                        }
                    }
                }
            });
        },

        // Create bar chart (for comparisons)
        createBarChart: function(canvasId, data, options = {}) {
            if (typeof Chart === 'undefined') {
                console.error('Chart.js is not loaded');
                return null;
            }

            const ctx = document.getElementById(canvasId);
            if (!ctx) return null;

            return new Chart(ctx, {
                type: 'bar',
                data: data,
                options: {
                    ...this.defaultOptions,
                    ...options,
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });
        },

        // Create doughnut chart (for distributions)
        createDoughnutChart: function(canvasId, data, options = {}) {
            if (typeof Chart === 'undefined') {
                console.error('Chart.js is not loaded');
                return null;
            }

            const ctx = document.getElementById(canvasId);
            if (!ctx) return null;

            return new Chart(ctx, {
                type: 'doughnut',
                data: data,
                options: {
                    ...this.defaultOptions,
                    ...options
                }
            });
        },

        // Create pie chart
        createPieChart: function(canvasId, data, options = {}) {
            if (typeof Chart === 'undefined') {
                console.error('Chart.js is not loaded');
                return null;
            }

            const ctx = document.getElementById(canvasId);
            if (!ctx) return null;

            return new Chart(ctx, {
                type: 'pie',
                data: data,
                options: {
                    ...this.defaultOptions,
                    ...options
                }
            });
        },

        // Application status chart
        createApplicationStatusChart: function(canvasId, statusData) {
            const data = {
                labels: ['Pending', 'Accepted', 'Rejected', 'Completed', 'Cancelled'],
                datasets: [{
                    data: [
                        statusData.pending || 0,
                        statusData.accepted || 0,
                        statusData.rejected || 0,
                        statusData.completed || 0,
                        statusData.cancelled || 0
                    ],
                    backgroundColor: [
                        'rgba(255, 193, 7, 0.8)',  // warning - pending
                        'rgba(40, 167, 69, 0.8)',   // success - accepted
                        'rgba(220, 53, 69, 0.8)',   // danger - rejected
                        'rgba(13, 110, 253, 0.8)',  // primary - completed
                        'rgba(108, 117, 125, 0.8)'  // secondary - cancelled
                    ],
                    borderWidth: 2,
                    borderColor: '#fff'
                }]
            };

            return this.createDoughnutChart(canvasId, data);
        },

        // Jobs posted over time chart
        createJobsTimelineChart: function(canvasId, timelineData) {
            const data = {
                labels: timelineData.labels,
                datasets: [{
                    label: 'Jobs Posted',
                    data: timelineData.values,
                    borderColor: 'rgba(13, 110, 253, 1)',
                    backgroundColor: 'rgba(13, 110, 253, 0.1)',
                    tension: 0.4,
                    fill: true
                }]
            };

            return this.createLineChart(canvasId, data);
        },

        // Trust score distribution chart
        createTrustScoreChart: function(canvasId, scoreData) {
            const data = {
                labels: ['Excellent', 'Good', 'Neutral', 'Low'],
                datasets: [{
                    data: [
                        scoreData.excellent || 0,
                        scoreData.good || 0,
                        scoreData.neutral || 0,
                        scoreData.low || 0
                    ],
                    backgroundColor: [
                        'rgba(16, 185, 129, 0.8)',  // green - excellent
                        'rgba(59, 130, 246, 0.8)',   // blue - good
                        'rgba(107, 114, 128, 0.8)',  // gray - neutral
                        'rgba(239, 68, 68, 0.8)'     // red - low
                    ],
                    borderWidth: 2,
                    borderColor: '#fff'
                }]
            };

            return this.createDoughnutChart(canvasId, data);
        },

        // Category distribution chart
        createCategoryChart: function(canvasId, categoryData) {
            const data = {
                labels: categoryData.map(c => c.name),
                datasets: [{
                    label: 'Jobs by Category',
                    data: categoryData.map(c => c.count),
                    backgroundColor: [
                        'rgba(255, 99, 132, 0.8)',
                        'rgba(54, 162, 235, 0.8)',
                        'rgba(255, 206, 86, 0.8)',
                        'rgba(75, 192, 192, 0.8)',
                        'rgba(153, 102, 255, 0.8)',
                        'rgba(255, 159, 64, 0.8)'
                    ],
                    borderWidth: 1
                }]
            };

            return this.createBarChart(canvasId, data);
        },

        // Revenue/Earnings chart
        createRevenueChart: function(canvasId, revenueData) {
            const data = {
                labels: revenueData.labels,
                datasets: [{
                    label: 'Revenue',
                    data: revenueData.values,
                    borderColor: 'rgba(16, 185, 129, 1)',
                    backgroundColor: 'rgba(16, 185, 129, 0.1)',
                    tension: 0.4,
                    fill: true
                }]
            };

            return this.createLineChart(canvasId, data, {
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            callback: function(value) {
                                return ViecNhanh.formatCurrency(value);
                            }
                        }
                    }
                }
            });
        },

        // User growth chart
        createUserGrowthChart: function(canvasId, userData) {
            const data = {
                labels: userData.labels,
                datasets: [
                    {
                        label: 'Job Seekers',
                        data: userData.jobSeekers,
                        borderColor: 'rgba(59, 130, 246, 1)',
                        backgroundColor: 'rgba(59, 130, 246, 0.1)',
                        tension: 0.4
                    },
                    {
                        label: 'Employers',
                        data: userData.employers,
                        borderColor: 'rgba(239, 68, 68, 1)',
                        backgroundColor: 'rgba(239, 68, 68, 0.1)',
                        tension: 0.4
                    }
                ]
            };

            return this.createLineChart(canvasId, data);
        },

        // Destroy chart instance
        destroyChart: function(chart) {
            if (chart && typeof chart.destroy === 'function') {
                chart.destroy();
            }
        }
    };

    window.ViecNhanh = ViecNhanh;

})();
