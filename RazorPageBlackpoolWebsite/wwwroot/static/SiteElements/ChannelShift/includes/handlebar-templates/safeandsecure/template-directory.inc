

	{{! tpl-directory — main page shell }}
    {{> components/header}}

    {{> components/jumbotron}}

<div class="pcg-service-finder">
    <aside class="pcg-service-finder__sidebar">
        {{> components/filter-panel}}
    </aside>

    <main class="pcg-service-finder__content" id="main-content">
        {{> components/results-panel}}
    </main>
</div>

{{> components/footer}}

