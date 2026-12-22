/**
 * safeandsecureservices
 *
 * Thin wrapper around the generic Contensis content API for the
 * Safe & Secure directory.
 *
 * Usage:
 *     safeandsecureservices.list({
 *         page: 1, pageSize: 12, versionStatus: 'latest',
 *         search: 'plumber', filters: { town: ['blackpool'] }
 *     }).then(env => { ... });
 *
 * Debug logging:
 *     safeandsecureservices.setDebug(true);
 */
window.safeandsecureservices = (function () {
    'use strict';

    var LOG_PREFIX   = '[safeandsecureservices]';
    var BASE         = '/bespoke/api/content';
    var CONTENT_TYPE = 'safeAndSecure';

    var debug = false;

    function setDebug(value) {
        debug = value;
        return debug;
    }

    function log() {
        if (debug !== true) { return; }
        var args = Array.prototype.slice.call(arguments);
        args.unshift(LOG_PREFIX);
        console.log.apply(console, args);
    }

    function warn() {
        if (debug !== true && debug !== 'warn') { return; }
        var args = Array.prototype.slice.call(arguments);
        args.unshift(LOG_PREFIX);
        console.warn.apply(console, args);
    }

    function list(opts) {
        opts = opts || {};
        var page          = opts.page || 1;
        var pageSize      = opts.pageSize || 12;
        var versionStatus = opts.versionStatus;
        var search        = opts.search;
        var filters       = opts.filters || {};

        var q = new URLSearchParams();
        q.set('page', page);
        q.set('pageSize', pageSize);
        if (versionStatus) { q.set('versionStatus', versionStatus); }
        if (search && search.trim()) { q.set('search', search.trim()); }

        Object.keys(filters).forEach(function (key) {
            (filters[key] || []).forEach(function (v) { q.append(key, v); });
        });

        var url = BASE + '/' + encodeURIComponent(CONTENT_TYPE) + '/entries?' + q.toString();
        log('GET', url);

        return fetch(url, { headers: { 'Accept': 'application/json' } })
            .then(function (res) {
                if (!res.ok) {
                    return res.text().then(function (body) {
                        warn('request failed', res.status, body.slice(0, 200));
                        throw new Error('SafeAndSecure API ' + res.status + ': ' + body.slice(0, 200));
                    });
                }
                return res.json();
            })
            .then(function (data) {
                log('response', data);
                return data;
            });
    }

    return {
        list: list,
        setDebug: setDebug
    };
})();