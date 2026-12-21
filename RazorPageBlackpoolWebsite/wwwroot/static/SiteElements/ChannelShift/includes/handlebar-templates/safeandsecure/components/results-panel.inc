{{! components/results-panel — header, list of results, pager, feedback }}

<section class="pcg-results" aria-label="Search results">

    <header class="pcg-results__header">
        <h1 class="pcg-results__title" style="display:none;">Safe &amp; Secure</h1>
        <p class="pcg-results__count">
            <strong>{{totalItems}}</strong> {{#if totalItems}}{{#if (eq totalItems 1)}}result{{else}}results{{/if}}{{else}}results{{/if}} found
        </p>

        <div class="pcg-results__toolbar">
            <div class="pcg-results__sort">
                <label class="pcg-results__sort-label" for="sort-select">Sort by</label>
                <select class="pcg-results__sort-select" id="sort-select" name="sort">
                    <option value="business;asc"  {{#if (eq sort "business;asc")}}selected{{/if}}>Name (A–Z)</option>
                    <option value="business;desc" {{#if (eq sort "business;desc")}}selected{{/if}}>Name (Z–A)</option>
                </select>
            </div>
        </div>
    </header>

    {{! Active filter chips }}
    {{#if hasActiveFilters}}
    <div class="pcg-results__active-filters" aria-label="Active filters">
        <span class="pcg-results__active-label">Active filters:</span>
        {{#each activeFilters}}
        <button class="pcg-chip" type="button" data-filter="{{key}}" data-value="{{value}}">
            {{label}} <span class="pcg-chip__remove" aria-hidden="true">&times;</span>
            <span class="pcg-visually-hidden">Remove filter</span>
        </button>
        {{/each}}
        <button class="pcg-results__clear-all" type="button">Clear all</button>
    </div>
    {{/if}}

    {{#if items.length}}

    {{! Top pager }}
    {{> components/pager}}

    <ol class="pcg-results__list">
        {{#each items}}
            {{> components/results-item}}
        {{/each}}
    </ol>

    {{! Bottom pager }}
    {{> components/pager}}

    {{else}}
    <p class="pcg-results__empty">No services matched your search. Try adjusting your filters.</p>
    {{/if}}

    <div class="pcg-results__feedback">
        <p class="pcg-results__feedback-text">Help us improve the Safe &amp; Secure directory</p>
        <a class="pcg-results__feedback-link" href="/feedback">Tell us what you think</a>
    </div>

</section>