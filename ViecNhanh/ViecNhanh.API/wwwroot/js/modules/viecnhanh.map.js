/**
 * ViecNhanh Map Module
 * Leaflet.js integration for maps
 */

(function() {
    'use strict';

    const ViecNhanh = window.ViecNhanh || {};

    ViecNhanh.Map = {
        // Initialize map
        init: function(containerId, center, zoom = 15) {
            if (typeof L === 'undefined') {
                console.error('Leaflet.js is not loaded');
                return null;
            }

            const map = L.map(containerId).setView(center, zoom);
            
            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                attribution: '© OpenStreetMap contributors',
                maxZoom: 19
            }).addTo(map);

            return map;
        },

        // Add marker
        addMarker: function(map, lat, lng, popupContent) {
            if (!map) return null;

            const marker = L.marker([lat, lng]).addTo(map);
            if (popupContent) {
                marker.bindPopup(popupContent);
            }
            return marker;
        },

        // Add circle (for radius)
        addCircle: function(map, lat, lng, radiusKm) {
            if (!map) return null;

            return L.circle([lat, lng], {
                radius: radiusKm * 1000, // Convert km to meters
                fillColor: '#3388ff',
                fillOpacity: 0.2,
                color: '#3388ff',
                weight: 2
            }).addTo(map);
        },

        // Fit bounds to show all markers
        fitBounds: function(map, markers) {
            if (!map || !markers || markers.length === 0) return;

            const group = new L.featureGroup(markers);
            map.fitBounds(group.getBounds().pad(0.1));
        }
    };

    window.ViecNhanh = ViecNhanh;
})();
