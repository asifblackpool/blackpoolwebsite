{{! components/pager — pagination controls with ellipsis window }}

<nav class="pcg-pagination" aria-label="Search results pages">
    <ul class="pcg-pagination__list">

        {{#if hasPrev}}
        <li class="pcg-pagination__item">
            <button class="pcg-pagination__link pcg-pagination__link--prev"
                    type="button" data-page="{{prevPage}}" rel="prev">
                <span class="pcg-pagination__link-text">Previous</span>
            </button>
        </li>
        {{/if}}

        {{#each pages}}
            {{#if ellipsis}}
            <li class="pcg-pagination__item pcg-pagination__item--ellipsis" aria-hidden="true">
                <span class="pcg-pagination__ellipsis">&hellip;</span>
            </li>
            {{else}}
            <li class="pcg-pagination__item{{#if current}} pcg-pagination__item--current{{/if}}">
                <button class="pcg-pagination__link"
                        type="button"
                        data-page="{{number}}"
                        {{#if current}}aria-current="page"{{/if}}>{{number}}</button>
            </li>
            {{/if}}
        {{/each}}

        {{#if hasNext}}
        <li class="pcg-pagination__item">
            <button class="pcg-pagination__link pcg-pagination__link--next"
                    type="button" data-page="{{nextPage}}" rel="next">
                <span class="pcg-pagination__link-text">Next</span>
            </button>
        </li>
        {{/if}}

    </ul>
</nav>