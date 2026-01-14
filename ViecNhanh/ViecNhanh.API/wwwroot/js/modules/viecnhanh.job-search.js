/**
 * ViecNhanh Job Search Module
 * Handles job searching, filtering, and map view
 */

(function() {
    'use strict';

    const ViecNhanh = window.ViecNhanh || {};

    ViecNhanh.JobSearch = {
        map: null,
        markers: [],
        currentPage: 1,
        filters: {},

        // Initialize job search page
        init: function() {
            this.bindFilterEvents();
            this.bindSortEvents();
            this.bindViewToggle();
            this.initSalarySlider();
            this.loadSavedFilters();
        },

        // Bind filter input events
        bindFilterEvents: function() {
            const self = this;

            // Keyword search
            $('#searchKeyword').on('input', $.debounce(500, function() {
                self.filters.keyword = $(this).val();
                self.performSearch();
            }));

            // Category filter
            $('#categoryFilter').on('change', function() {
                self.filters.categoryId = $(this).val();
                self.performSearch();
            });

            // Flash job toggle
            $('#flashJobOnly').on('change', function() {
                self.filters.isFlashJob = $(this).is(':checked');
                self.performSearch();
            });

            // Verified employer toggle
            $('#verifiedOnly').on('change', function() {
                self.filters.verifiedOnly = $(this).is(':checked');
                self.performSearch();
            });

            // Distance radius
            $('#distanceRadius').on('change', function() {
                self.filters.radiusKm = $(this).val();
                self.performSearch();
            });

            // Clear filters button
            $('#clearFilters').on('click', function() {
                self.clearFilters();
            });
        },

        // Bind sort events
        bindSortEvents: function() {
            const self = this;
            $('.sort-option').on('click', function() {
                const sortBy = $(this).data('sort');
                $('.sort-option').removeClass('active');
                $(this).addClass('active');
                self.filters.sortBy = sortBy;
                self.performSearch();
            });
        },

        // Toggle between list and map view
        bindViewToggle: function() {
            const self = this;
            $('.view-toggle').on('click', function() {
                const view = $(this).data('view');
                $('.view-toggle').removeClass('active');
                $(this).addClass('active');

                if (view === 'list') {
                    $('#listView').show();
                    $('#mapView').hide();
                } else {
                    $('#listView').hide();
                    $('#mapView').show();
                    self.initMap();
                }
            });
        },

        // Initialize salary range slider
        initSalarySlider: function() {
            const self = this;
            const slider = document.getElementById('salarySlider');
            
            if (!slider) return;

            if (typeof noUiSlider !== 'undefined') {
                noUiSlider.create(slider, {
                    start: [0, 50000000],
                    connect: true,
                    step: 100000,
                    range: {
                        'min': 0,
                        'max': 50000000
                    },
                    format: {
                        to: function(value) {
                            return Math.round(value);
                        },
                        from: function(value) {
                            return Number(value);
                        }
                    }
                });

                slider.noUiSlider.on('change', function(values) {
                    self.filters.minSalary = values[0];
                    self.filters.maxSalary = values[1];
                    self.performSearch();
                });
            }
        },

        // Initialize Leaflet map
        initMap: function() {
            if (this.map) return;

            const mapElement = document.getElementById('jobMap');
            if (!mapElement || typeof L === 'undefined') return;

            this.map = L.map('jobMap').setView([21.0285, 105.8542], 13); // Hanoi default

            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                attribution: '© OpenStreetMap contributors'
            }).addTo(this.map);

            // Add markers for jobs
            this.addJobMarkers();
        },

        // Add job location markers to map
        addJobMarkers: function() {
            if (!this.map) return;

            // Clear existing markers
            this.markers.forEach(marker => marker.remove());
            this.markers = [];

            // Get jobs data from page
            const jobs = window.jobsData || [];

            jobs.forEach(job => {
                if (job.latitude && job.longitude) {
                    const marker = L.marker([job.latitude, job.longitude])
                        .addTo(this.map)
                        .bindPopup(`
                            <div class="map-popup">
                                <h6>${job.title}</h6>
                                <p class="small mb-1">${job.employerName}</p>
                                <p class="small mb-2">${job.salaryDisplay}</p>
                                <a href="/JobsMvc/Details/${job.id}" class="btn btn-sm btn-primary">
                                    Xem chi tiết
                                </a>
                            </div>
                        `);
                    this.markers.push(marker);
                }
            });
        },

        // Perform search with current filters
        performSearch: function() {
            const self = this;
            
            // Show loading state
            $('#jobResults').html('<div class="text-center py-5"><div class="spinner-border"></div></div>');

            // Build query string
            const params = new URLSearchParams(this.filters);
            params.append('page', this.currentPage);

            // Make AJAX request
            fetch(`/Jobs/Search?${params.toString()}`)
                .then(response => response.text())
                .then(html => {
                    $('#jobResults').html(html);
                    self.saveFilters();
                })
                .catch(error => {
                    console.error('Search error:', error);
                    ViecNhanh.showToast('Có lỗi xảy ra khi tìm kiếm', 'danger');
                });
        },

        // Clear all filters
        clearFilters: function() {
            this.filters = {};
            $('#searchKeyword').val('');
            $('#categoryFilter').val('');
            $('#flashJobOnly').prop('checked', false);
            $('#verifiedOnly').prop('checked', false);
            $('#distanceRadius').val('10');
            
            if (document.getElementById('salarySlider')?.noUiSlider) {
                document.getElementById('salarySlider').noUiSlider.reset();
            }

            this.performSearch();
        },

        // Save filters to localStorage
        saveFilters: function() {
            localStorage.setItem('viecnhanh_job_filters', JSON.stringify(this.filters));
        },

        // Load saved filters from localStorage
        loadSavedFilters: function() {
            const saved = localStorage.getItem('viecnhanh_job_filters');
            if (saved) {
                try {
                    this.filters = JSON.parse(saved);
                    this.applyFiltersToUI();
                } catch (e) {
                    console.error('Failed to load saved filters:', e);
                }
            }
        },

        // Apply loaded filters to UI elements
        applyFiltersToUI: function() {
            if (this.filters.keyword) $('#searchKeyword').val(this.filters.keyword);
            if (this.filters.categoryId) $('#categoryFilter').val(this.filters.categoryId);
            if (this.filters.isFlashJob) $('#flashJobOnly').prop('checked', true);
            if (this.filters.verifiedOnly) $('#verifiedOnly').prop('checked', true);
            if (this.filters.radiusKm) $('#distanceRadius').val(this.filters.radiusKm);
        },

        // Quick apply to job
        quickApply: function(jobId) {
            // Redirect to quick apply page or show modal
            window.location.href = `/JobsMvc/QuickApply/${jobId}`;
        }
    };

    // jQuery debounce helper
    $.debounce = function(delay, fn) {
        let timeoutId;
        return function(...args) {
            clearTimeout(timeoutId);
            timeoutId = setTimeout(() => fn.apply(this, args), delay);
        };
    };

    window.ViecNhanh = ViecNhanh;

})();
