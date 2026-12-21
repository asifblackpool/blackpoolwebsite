{{! components/results-item — one directory entry card }}

<li class="pcg-result" data-id="{{sys.id}}">
    <article class="pcg-result__card">

        <div class="pcg-result__main">
            <h2 class="pcg-result__title">
                <a class="pcg-result__link" href="/safe-and-secure/{{sys.slug}}">{{business}}</a>
            </h2>

            <p class="pcg-result__description">{{proprietor}}</p>

            {{! Contact details — only rendered when the field is present }}
            <ul class="pcg-result__contact">

                {{#if telephone}}
                <li class="pcg-result__contact-item">
                    <span class="pcg-result__contact-icon" aria-hidden="true">&#9742;</span>
                    <a class="pcg-result__contact-link" href="tel:{{telephone}}">{{telephone}}</a>
                </li>
                {{/if}}

                {{#if mobile}}
                <li class="pcg-result__contact-item">
                    <span class="pcg-result__contact-icon" aria-hidden="true">&#9742;</span>
                    <a class="pcg-result__contact-link" href="tel:{{mobile}}">{{mobile}}</a>
                </li>
                {{/if}}

                {{#if email}}
                <li class="pcg-result__contact-item">
                    <span class="pcg-result__contact-icon" aria-hidden="true">&#9993;</span>
                    <a class="pcg-result__contact-link" href="mailto:{{email}}">{{email}}</a>
                </li>
                {{/if}}

                {{! Address — assembled from the four fields, whichever are present }}
                {{#if address1}}
                <li class="pcg-result__contact-item">
                    <span class="pcg-result__contact-icon" aria-hidden="true">&#127968;</span>
                    <span class="pcg-result__contact-text">{{address1}}{{#if address2}}, {{address2}}{{/if}}{{#if town}}, {{town}}{{/if}}{{#if postcode}}, {{postcode}}{{/if}}</span>
                </li>
                {{/if}}

                {{#if website}}
                <li class="pcg-result__contact-item">
                    <span class="pcg-result__contact-icon" aria-hidden="true">&#127760;</span>
                    <a class="pcg-result__contact-link" href="{{website}}" target="_blank" rel="noopener">Visit website</a>
                </li>
                {{/if}}

                {{#if gasSafeRegistrationNumber}}
                <li class="pcg-result__contact-item">
                    <span class="pcg-result__contact-icon" aria-hidden="true">&#128295;</span>
                    <span class="pcg-result__contact-text">Gas Safe: {{gasSafeRegistrationNumber}}</span>
                </li>
                {{/if}}

            </ul>

            {{! Categories — human labels }}
            {{#if category.length}}
            <ul class="pcg-result__tags">
                {{#each category}}
                    <li class="pcg-result__tag">{{this}}</li>
                {{/each}}
            </ul>
            {{/if}}
        </div>
    </article>
</li>