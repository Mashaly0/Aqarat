var jsLocalizer = function () {
    var _newLocale = "";
    const _Resource = {};

    const setLocale = async (newLocale) => {
        _Resource[newLocale] = await fetchTranslations(newLocale);
        translatePage();

        return _Resource[newLocale];
    };

    const fetchTranslations = async (newLocale) => {
        var _Location = `${location.origin}/Resources/${newLocale}.json`;
        const response = await fetch(_Location);

        if (!response.ok) {

            console.log('Could not fetch translations for locale ${newLocale}');

        }

        return await response.json();

    };

    function translatePage() {

        document.querySelectorAll('[localization-key]').forEach((element) => {

            let key = element.getAttribute('localization-key');

            let translation = _Resource[_newLocale][key];

            element.innerText = translation;
        });

    }

    return {
        //main function to initiate the module
        init: function () {
            _newLocale = $("html").attr("lang")
            if (!_Resource[_newLocale]) {
                setLocale(_newLocale);
            }
            //translations[_newLocale] = await fetchTranslations(_newLocale);

            //setLocale();
        },
        translateThisPage: () => {
            _newLocale = $("html").attr("lang");
            translatePage();
        },
        GetString: (key) => {
            _newLocale = $("html").attr("lang");
            if (!_Resource[_newLocale]) {
                return setLocale(_newLocale)[key];
            }
            else
                return _Resource[_newLocale][key];
        }
    };

}();

jQuery(document).ready(function () {
    jsLocalizer.init();
});