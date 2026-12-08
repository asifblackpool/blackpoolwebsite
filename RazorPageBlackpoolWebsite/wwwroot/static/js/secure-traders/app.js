/* =========================================================
   Secure Traders / Lancashire Service Finder — app.js
   Vanilla JS. No dependencies.
   Boots only after <include> tags have been replaced
   (includes.js dispatches "includes:ready").
   ========================================================= */
(() => {
    "use strict";

    /* ---------------------------------------------------------
       BOOT LOADER
       --------------------------------------------------------- */
    function boot() {
        initFilterAccordions();
        initMobileFilterToggle();
        initSavedSearchPopover();
        initFilterChips();
        initFavouriteButtons();
        initViewToggle();
        initSearchForm();
        syncFormFromURL();
        initBackToTop();
        logReady();
    }

    function start() {
        // includes.js sets window.__includesReady = true and dispatches
        // "includes:ready" once every <include> has been swapped in.
        if (window.__includesReady) {
            boot();
        } else {
            document.addEventListener("includes:ready", boot, { once: true });
        }

        // Fallback: if includes.js never runs (e.g. SSI build), boot
        // after DOMContentLoaded anyway so the page still works.
        document.addEventListener("DOMContentLoaded", () => {
            // Give includes.js a tick to set the flag.
            setTimeout(() => {
                if (!window.__includesReady && !window.__appBooted) boot();
            }, 0);
        });
    }

    function logReady() {
        window.__appBooted = true;
        console.info("[app.js] Initialised after includes.");
    }

    /* ---------------------------------------------------------
       1. Filter accordions (Age, Care and housing, etc.)
       --------------------------------------------------------- */
    function initFilterAccordions() {
        document.querySelectorAll(".pcg-filter-collapsible__btn").forEach((btn) => {
            // Avoid double-binding if boot runs twice
            if (btn.dataset.bound) return;
            btn.dataset.bound = "1";

            btn.addEventListener("click", () => {
                const expanded = btn.getAttribute("aria-expanded") === "true";
                btn.setAttribute("aria-expanded", String(!expanded));
            });
        });
    }

    /* ---------------------------------------------------------
       2. Mobile "Filters" show/hide button
       --------------------------------------------------------- */
    function initMobileFilterToggle() {
        const btn = document.querySelector(".pcg-search-filter__mobile-btn");
        const list = document.querySelector(".pcg-search-filter__list");
        if (!btn || !list || btn.dataset.bound) return;
        btn.dataset.bound = "1";

        btn.addEventListener("click", () => {
            const expanded = btn.getAttribute("aria-expanded") === "true";
            btn.setAttribute("aria-expanded", String(!expanded));
            list.hidden = expanded;
        });
    }

    /* ---------------------------------------------------------
       3. Saved-search popover ("Save this search")
       --------------------------------------------------------- */
    function initSavedSearchPopover() {
        const trigger = document.querySelector(".pcg-saved-search__button");
        const popover = document.querySelector(".pcg-saved-search__popover");
        if (!trigger || !popover || trigger.dataset.bound) return;
        trigger.dataset.bound = "1";

        trigger.addEventListener("click", (e) => {
            e.stopPropagation();
            popover.hidden = !popover.hidden;
        });

        document.addEventListener("click", (e) => {
            if (!popover.hidden && !popover.contains(e.target) && e.target !== trigger) {
                popover.hidden = true;
            }
        });

        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape") popover.hidden = true;
        });

        const saveBtn = popover.querySelector(".pcg-search-popover__button");
        if (saveBtn) {
            saveBtn.addEventListener("click", () => {
                const title = document.getElementById("search-name")?.value.trim();
                const desc = document.getElementById("search-description")?.value.trim();
                if (!title) {
                    document.getElementById("search-name")?.focus();
                    return;
                }

                const params = new URLSearchParams(window.location.search);
                const payload = {
                    title,
                    description: desc || "",
                    query: Object.fromEntries(params.entries()),
                };

                // TODO: point at your real saved-searches endpoint
                fetch("/lancashire-service-finder-directory/saved-searches/", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(payload),
                })
                    .then((r) => {
                        if (!r.ok) throw new Error(`HTTP ${r.status}`);
                        popover.hidden = true;
                        trigger.textContent = "Search saved ✓";
                    })
                    .catch((err) => {
                        console.error("Failed to save search", err);
                        alert("Sorry, we couldn't save your search. Please try again.");
                    });
            });
        }
    }

    /* ---------------------------------------------------------
       4. Active filter chips — remove + clear all
       --------------------------------------------------------- */
    function initFilterChips() {
        document.querySelectorAll(".pcg-chip").forEach((chip) => {
            if (chip.dataset.bound) return;
            chip.dataset.bound = "1";
            chip.addEventListener("click", () => chip.remove());
        });

        const clearAll = document.querySelector(".pcg-results__clear-all");
        if (clearAll && !clearAll.dataset.bound) {
            clearAll.dataset.bound = "1";
            clearAll.addEventListener("click", () => {
                document
                    .querySelectorAll(".pcg-filter input[type='checkbox']")
                    .forEach((cb) => (cb.checked = false));

                document.querySelectorAll(".pcg-chip").forEach((c) => c.remove());

                const pc = document.getElementById("postcode-input");
                const dist = document.getElementById("distance-input");
                if (pc) pc.value = "";
                if (dist) dist.value = "";

                const params = new URLSearchParams(window.location.search);
                ["searchText", "postcode", "distance", "topLevelCategoryIds.0", "pageNumber"]
                    .forEach((k) => params.delete(k));
                window.location.search = params.toString();
            });
        }
    }

    /* ---------------------------------------------------------
       5. Favourite ("Save") buttons on each result
       --------------------------------------------------------- */
    function initFavouriteButtons() {
        document.querySelectorAll(".pcg-result__favourite").forEach((btn) => {
            if (btn.dataset.bound) return;
            btn.dataset.bound = "1";

            btn.addEventListener("click", () => {
                const pressed = btn.getAttribute("aria-pressed") === "true";
                btn.setAttribute("aria-pressed", String(!pressed));

                const icon = btn.querySelector(".pcg-result__favourite-icon");
                const text = btn.querySelector(".pcg-result__favourite-text");
                if (icon) icon.textContent = pressed ? "☆" : "★";
                if (text) text.textContent = pressed ? "Save" : "Saved";

                // TODO: persist
                // const id = btn.closest(".pcg-result").dataset.serviceId;
                // fetch("/api/favourites", { method: pressed ? "DELETE" : "POST", ... });
            });
        });
    }

    /* ---------------------------------------------------------
       6. List / Map view toggle
       --------------------------------------------------------- */
    function initViewToggle() {
        const buttons = document.querySelectorAll(".pcg-results__view-btn");
        if (!buttons.length) return;

        buttons.forEach((btn) => {
            if (btn.dataset.bound) return;
            btn.dataset.bound = "1";

            btn.addEventListener("click", () => {
                buttons.forEach((b) => {
                    b.classList.toggle("is-active", b === btn);
                    b.setAttribute("aria-pressed", String(b === btn));
                });
                // TODO: showMap() / hideMap() here
            });
        });
    }

    /* ---------------------------------------------------------
       7. Search form — preserve sortOption behaviour
       --------------------------------------------------------- */
    function initSearchForm() {
        const form = document.querySelector(".pcg-content-jumbotron__search");
        const input = document.getElementById("searchText");
        if (!form || !input || form.dataset.bound) return;
        form.dataset.bound = "1";

        form.addEventListener("submit", (e) => {
            e.preventDefault();
            const params = new URLSearchParams(window.location.search);
            params.set("searchText", input.value);
            params.set("sortOption", input.value.trim() ? "Rank;asc" : "Name;asc");
            params.delete("pageNumber");
            window.location.href =
                "/lancashire-service-finder-directory/?" + params.toString();
        });
    }

    /* ---------------------------------------------------------
       8. Pre-fill search input from URL
       --------------------------------------------------------- */
    function syncFormFromURL() {
        const input = document.getElementById("searchText");
        if (!input) return;
        const existing = new URLSearchParams(window.location.search).get("searchText");
        if (existing) input.value = existing;
    }

    /* ---------------------------------------------------------
       9. "Back to top" (optional nicety)
       --------------------------------------------------------- */
    function initBackToTop() {
        const existing = document.querySelector(".pcg-back-to-top");
        if (existing) return;

        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "pcg-back-to-top";
        btn.setAttribute("aria-label", "Back to top");
        btn.textContent = "↑";
        btn.hidden = true;
        document.body.appendChild(btn);

        btn.addEventListener("click", () =>
            window.scrollTo({ top: 0, behavior: "smooth" })
        );

        window.addEventListener(
            "scroll",
            () => {
                btn.hidden = window.scrollY < 400;
            },
            { passive: true }
        );
    }

    /* ---------------------------------------------------------
       START
       --------------------------------------------------------- */
    start();
})();