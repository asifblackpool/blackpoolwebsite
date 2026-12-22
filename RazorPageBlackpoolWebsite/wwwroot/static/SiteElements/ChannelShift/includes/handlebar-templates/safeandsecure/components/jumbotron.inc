{{! components/jumbotron — breadcrumb, title, search bar, saved searches }}

{{! components/jumbotron — title, search bar }}

<div class="pcg-content-jumbotron">
    <div class="pcg-content-jumbotron__wrapper container">

        <!-- Page title -->
        <h1 class="pcg-content-jumbotron__title">{{pageTitle}}</h1>

        <!-- Search row -->
        <div class="pcg-content-jumbotron__row">

            <!-- Search form -->
            <form class="pcg-search-bar pcg-content-jumbotron__search"
                  id="search-context"
                  action="#"
                  method="get">
                <input id="searchText"
                       name="searchText"
                       type="text"
                       class="pcg-search-bar__input"
                       aria-label="Search the safe and secure directory"
                       placeholder="Search the safe and secure directory"
                       value="{{search}}">
                <button type="submit" class="pcg-main-button pcg-search-bar__btn">Search</button>
            </form>

        </div>
    </div>
</div>