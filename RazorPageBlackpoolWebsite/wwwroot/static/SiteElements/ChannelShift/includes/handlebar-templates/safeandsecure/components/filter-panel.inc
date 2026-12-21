{{! components/filter-panel — filter sidebar (Category, Services, Location from API) }}

<aside class="pcg-filter" aria-label="Filter services">
    <div class="pcg-filter__content">

        <!-- Category (from API filters.category) -->
        {{#if filters.category.length}}
        <fieldset class="pcg-category">
            <legend class="pcg-category__title">Category</legend>
            <ul class="pcg-category__list">
                {{#each filters.category}}
                <li>
                    <label class="pcg-custom-checkbox">
                        <input type="checkbox"
                               name="category"
                               value="{{value}}"
                               {{#if selected}}checked{{/if}}>
                        <span class="pcg-custom-checkbox__text">{{label}}{{#if count}} ({{count}}){{/if}}</span>
                    </label>
                </li>
                {{/each}}
            </ul>
        </fieldset>
        <hr>
        {{/if}}

        <!-- Facet filters (collapsible groups) -->
        {{#if filters.subCategory.length}}
        <fieldset class="pcg-search-filter">
            <legend class="pcg-search-filter__title">Filters</legend>
            <button class="pcg-search-filter__mobile-btn" type="button" aria-expanded="false">Filters</button>
            <ul class="pcg-search-filter__list">

                <!-- Services offered (from API filters.subCategory) -->
                <li class="pcg-search-filter__item">
                    <div class="pcg-filter-collapsible">
                        <button class="pcg-filter-collapsible__btn" type="button"
                                data-filter-group="subCategory"
                                aria-expanded="{{#if filters.subCategoryExpanded}}true{{else}}false{{/if}}">
                            <span class="pcg-filter-collapsible__label">Services offered</span>
                        </button>
                        <ul class="pcg-filter-collapsible__content">
                            {{#each filters.subCategory}}
                            <li class="pcg-filter-collapsible__item">
                                <label class="pcg-custom-checkbox">
                                    <input type="checkbox"
                                           name="subCategory"
                                           value="{{value}}"
                                           {{#if selected}}checked{{/if}}>
                                    <span class="pcg-custom-checkbox__text">{{label}}{{#if count}} ({{count}}){{/if}}</span>
                                </label>
                            </li>
                            {{/each}}
                        </ul>
                    </div>
                </li>

                <!-- Location / town (from API filters.town) -->
                {{#if filters.town.length}}
                <li class="pcg-search-filter__item" style="display:none;">
                    <div class="pcg-filter-collapsible">
                        <button class="pcg-filter-collapsible__btn" type="button"
                                data-filter-group="town"
                                aria-expanded="{{#if filters.townExpanded}}true{{else}}false{{/if}}">
                            <span class="pcg-filter-collapsible__label">Location</span>
                        </button>
                        <ul class="pcg-filter-collapsible__content">
                            {{#each filters.town}}
                            <li class="pcg-filter-collapsible__item">
                                <label class="pcg-custom-checkbox">
                                    <input type="checkbox"
                                           name="town"
                                           value="{{value}}"
                                           {{#if selected}}checked{{/if}}>
                                    <span class="pcg-custom-checkbox__text">{{label}}{{#if count}} ({{count}}){{/if}}</span>
                                </label>
                            </li>
                            {{/each}}
                        </ul>
                    </div>
                </li>
                {{/if}}

            </ul>
        </fieldset>
        {{/if}}

        <button class="pcg-filter__reset pcg-outlined-button" type="button" data-filter-reset>Reset Filters</button>

    </div>
</aside>