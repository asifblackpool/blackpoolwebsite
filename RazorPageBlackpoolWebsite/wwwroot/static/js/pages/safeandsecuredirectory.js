/**
 * safeAndSecureDirectory
 *
 * Page wiring for the Safe & Secure directory.
 * Fetches the main Handlebars template and every component partial from
 *   /static/SiteElements/ChannelShift/includes/handlebar-templates/safeandsecure/
 * registers them, compiles the main template, and re-renders on pager clicks
 * or filter checkbox changes.
 *
 * Usage:
 *     safeandsecuredirectory.init();
 *
 * Debug:
 *     safeandsecuredirectory.setDebug(true);
 *     safeandsecuredirectory.setDebug('warn');
 */
window.safeandsecuredirectory = (function () {
    'use strict';

    var LOG_PREFIX = '[safeandsecuredirectory]';
    var ROOT_ID = 'directory-root';

    var TEMPLATE_BASE = '/static/SiteElements/ChannelShift/includes/handlebar-templates/safeandsecure/';

    var PARTIAL_NAMES = [
        'header',
        'jumbotron',
        'filter-panel',
        'results-panel',
        'results-item',
        'pager',
        'footer'
    ];

    var PAGE_WINDOW_SIZE = 1;
    var MIN_LOADING_MS = 1200;

    var debug = false;

    var STATE = {
        page: 1,
        pageSize: 12,
        versionStatus: undefined,
        pageTitle: 'Safe & Secure  Finder - Directory',
        search: '',
        filters: {
            category: [],
            subCategory: [],
            town: []
        },
        expanded: {
            subCategory: false,
            town: false
        }
    };

    var renderDirectory = null;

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

    function fetchText(url) {
        return fetch(url).then(function (res) {
            if (!res.ok) {
                throw new Error('Failed to load ' + url + ' (' + res.status + ')');
            }
            return res.text();
        });
    }

    function loadTemplates() {
        var mainUrl = TEMPLATE_BASE + 'template-directory.inc';
        log('loading main template', mainUrl);

        var mainPromise = fetchText(mainUrl).then(function (text) {
            renderDirectory = Handlebars.compile(text);
            log('compiled main template');
        });

        var partialPromises = PARTIAL_NAMES.map(function (name) {
            var url = TEMPLATE_BASE + 'components/' + name + '.inc';
            return fetchText(url).then(function (text) {
                Handlebars.registerPartial('components/' + name, text);
                log('  registered partial components/' + name);
            });
        });

        return Promise.all([mainPromise].concat(partialPromises));
    }

    function buildPageWindow(currentPage, totalPages, windowSize) {
        windowSize = windowSize || 1;
        if (totalPages <= 0) { return []; }

        var pages = [];
        var left = Math.max(1, currentPage - windowSize);
        var right = Math.min(totalPages, currentPage + windowSize);

        pages.push({ number: 1, current: currentPage === 1, ellipsis: false });

        if (left > 2) {
            pages.push({ ellipsis: true });
        } else {
            for (var i = 2; i < left; i++) {
                pages.push({ number: i, current: currentPage === i, ellipsis: false });
            }
        }

        for (var p = left; p <= right; p++) {
            if (p === 1) { continue; }
            pages.push({ number: p, current: currentPage === p, ellipsis: false });
        }

        if (right < totalPages - 1) {
            pages.push({ ellipsis: true });
        } else {
            for (var j = right + 1; j < totalPages; j++) {
                pages.push({ number: j, current: currentPage === j, ellipsis: false });
            }
        }

        if (totalPages > 1) {
            pages.push({ number: totalPages, current: currentPage === totalPages, ellipsis: false });
        }

        var deduped = [];
        var lastWasEllipsis = false;
        pages.forEach(function (entry) {
            if (entry.ellipsis) {
                if (lastWasEllipsis) { return; }
                lastWasEllipsis = true;
            } else {
                lastWasEllipsis = false;
            }
            if (!entry.ellipsis && deduped.some(function (x) {
                return !x.ellipsis && x.number === entry.number;
            })) {
                return;
            }
            deduped.push(entry);
        });

        return deduped;
    }

    function markSelected(apiFilters) {
        var result = {
            category: [],
            subCategory: [],
            town: []
        };

        if (!apiFilters) { return result; }

        Object.keys(result).forEach(function (key) {
            var options = apiFilters[key] || [];
            var selected = STATE.filters[key] || [];
            result[key] = options.map(function (o) {
                return {
                    value: o.value,
                    label: o.label || o.value,
                    count: o.count || 0,
                    selected: selected.indexOf(o.value) >= 0
                };
            });
        });

        return result;
    }

    function buildActiveFilters(apiFilters) {
        var chips = [];
        if (!apiFilters) { return chips; }

        ['category', 'subCategory', 'town'].forEach(function (key) {
            var selected = STATE.filters[key] || [];
            var options = apiFilters[key] || [];

            selected.forEach(function (value) {
                var opt = options.find(function (o) { return o.value === value; });
                chips.push({
                    key: key,
                    value: value,
                    label: opt && opt.label ? opt.label : value
                });
            });
        });

        return chips;
    }

    function enrich(env) {
        var page = env.page;
        var pageSize = env.pageSize;
        var totalItems = env.totalItems;
        var totalPages = env.totalPages;

        var pages = buildPageWindow(page, totalPages, PAGE_WINDOW_SIZE);

        var filters = markSelected(env.filters);
        filters.subCategoryExpanded = !!STATE.expanded.subCategory;
        filters.townExpanded = !!STATE.expanded.town;

        var activeFilters = buildActiveFilters(env.filters);

        return {
            contentTypeId: env.contentTypeId,
            versionStatus: env.versionStatus,
            page: page,
            pageSize: pageSize,
            totalItems: totalItems,
            totalPages: totalPages,
            items: env.items || [],

            from: totalItems === 0 ? 0 : (page - 1) * pageSize + 1,
            to: Math.min(page * pageSize, totalItems),
            hasPrev: page > 1,
            hasNext: page < totalPages,
            prevPage: page - 1,
            nextPage: page + 1,
            pages: pages,

            currentYear: new Date().getFullYear(),
            pageTitle: STATE.pageTitle,
            filters: filters,

            search: STATE.search,
            activeFilters: activeFilters,
            hasActiveFilters: activeFilters.length > 0
        };
    }

    function rebuild() {
        var root = document.getElementById(ROOT_ID);
        if (!root) {
            warn('#' + ROOT_ID + ' not found — nothing to render into');
            return Promise.resolve();
        }
        if (!renderDirectory) {
            warn('main template not compiled — call init() first');
            return Promise.resolve();
        }
        if (!window.safeandsecureservices) {
            warn('window.safeandsecureservices not found — service script not loaded');
            return Promise.resolve();
        }

        var startedAt = Date.now();

        root.classList.add('is-loading');
        log('fetching', STATE);

        return window.safeandsecureservices.list({
            page: STATE.page,
            pageSize: STATE.pageSize,
            versionStatus: STATE.versionStatus,
            search: STATE.search,
            filters: STATE.filters
        })
            .then(function (env) {
                log('got envelope', env);
                root.innerHTML = renderDirectory(enrich(env));
                log('rendered');
            })
            .catch(function (err) {
                warn('load failed', err);
                root.innerHTML =
                    '<p class="pcg-service-finder__error">Could not load results. Please try again.</p>';
            })
            .then(function () {
                var elapsed = Date.now() - startedAt;
                var remaining = Math.max(0, MIN_LOADING_MS - elapsed);
                log('overlay will hide in', remaining, 'ms');
                return new Promise(function (resolve) {
                    setTimeout(function () {
                        root.classList.remove('is-loading');
                        resolve();
                    }, remaining);
                });
            });
    }

    function wirePager() {
        document.addEventListener('click', function (e) {
            var btn = e.target.closest('[data-page]');
            if (!btn || btn.disabled) { return; }

            var next = Number(btn.dataset.page);
            if (!isFinite(next) || next < 1) { return; }
            if (next === STATE.page) { return; }

            log('pager click ->', next);
            STATE.page = next;
            rebuild();
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }

    function wireFilters() {
        document.addEventListener('change', function (e) {
            if (!e.target.matches('input[type="checkbox"][name]')) { return; }

            var group = e.target.name;
            var value = e.target.value;

            if (!STATE.filters[group]) { STATE.filters[group] = []; }

            var idx = STATE.filters[group].indexOf(value);
            if (e.target.checked && idx === -1) {
                STATE.filters[group].push(value);
            } else if (!e.target.checked && idx >= 0) {
                STATE.filters[group].splice(idx, 1);
            }

            STATE.page = 1;
            log('filter change ->', group, value, STATE.filters);
            rebuild();
        });

        document.addEventListener('click', function (e) {
            var chip = e.target.closest('.pcg-chip');
            if (!chip) { return; }

            var key = chip.dataset.filter;
            var value = chip.dataset.value;

            if (!key || !value) { return; }

            if (STATE.filters[key]) {
                var idx = STATE.filters[key].indexOf(value);
                if (idx >= 0) {
                    STATE.filters[key].splice(idx, 1);
                }
            }

            STATE.page = 1;
            log('chip remove ->', key, value, STATE.filters);
            rebuild();
        });

        document.addEventListener('click', function (e) {
            var clear = e.target.closest('[data-filter-reset], .pcg-results__clear-all');
            if (!clear) { return; }

            STATE.filters = {
                category: [],
                subCategory: [],
                town: []
            };
            STATE.page = 1;
            log('clear all filters');
            rebuild();
        });
    }

    function wireSearch() {
        document.addEventListener('submit', function (e) {
            if (!e.target.matches('#search-context')) { return; }

            e.preventDefault();

            var input = document.getElementById('searchText');
            var value = input ? input.value.trim() : '';

            STATE.search = value;
            STATE.page = 1;

            log('search submit ->', value);
            rebuild();
        });
    }

    function wireCollapsibles() {
        document.addEventListener('click', function (e) {
            var btn = e.target.closest('.pcg-filter-collapsible__btn');
            if (!btn) { return; }

            var group = btn.dataset.filterGroup;
            if (!group) { return; }

            var expanded = btn.getAttribute('aria-expanded') === 'true';
            var next = !expanded;

            btn.setAttribute('aria-expanded', next ? 'true' : 'false');
            STATE.expanded[group] = next;
            log('collapsible toggle ->', group, 'expanded:', next);
        });
    }

    function start() {
        log('init() invoked (readyState="' + document.readyState + '")');

        var root = document.getElementById(ROOT_ID);
        if (root && root.dataset) {
            if (root.dataset.versionStatus) {
                STATE.versionStatus = root.dataset.versionStatus || undefined;
                log('versionStatus from data attribute:', STATE.versionStatus);
            }
            if (root.dataset.pageTitle) {
                STATE.pageTitle = root.dataset.pageTitle;
                log('pageTitle from data attribute:', STATE.pageTitle);
            }
        }

        Handlebars.registerHelper('eq', function (a, b) { return a === b; });

        if (root) { root.classList.add('is-loading'); }

        loadTemplates()
            .then(function () {
                wirePager();
                wireFilters();
                wireSearch();
                wireCollapsibles();
                return rebuild();
            })
            .catch(function (err) {
                warn('template load failed', err);
                var rootEl = document.getElementById(ROOT_ID);
                if (rootEl) {
                    rootEl.classList.remove('is-loading');
                    rootEl.innerHTML =
                        '<p class="pcg-service-finder__error">Could not load templates.</p>';
                }
            });
    }

    function init() {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', start, { once: true });
        } else {
            start();
        }
    }

    return {
        init: init,
        rebuild: rebuild,
        setDebug: setDebug
    };
})();