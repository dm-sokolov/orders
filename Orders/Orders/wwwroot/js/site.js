$(() => {
    setControlsSettings();
});

function setControlsSettings() {
    // открытие выпадашки комобокса по нажатию на поле, а не только на "треугольник"
    $('[data-role=combobox]').each(function () {
        var widget = $(this).getKendoComboBox();
        widget.input.focus(() => {
            widget.open();
            widget.input.select();
        });
        widget.input[0].setAttribute("autocomplete", "off");
    });

    $('input[type=text]').focus(function () {
        var input = $(this);
        clearTimeout(input.data('selectTimeId'));
        const selectTimeId = setTimeout(() => { input.select(); });
        input.data('selectTimeId', selectTimeId);
    }).blur(clearTimeout($(this).data('selectTimeId')));

    $('input').focus(function () {
        $(this).select();
    });
}

function getKendoTextBox(name) {
    return $(`#${name}`);
}

function getKendoComboBox(name) {
    return $(`#${name}`).getKendoComboBox();
}

function getKendoWindow(name) {
    return $(`#${name}`).getKendoWindow();
}

function getKendoGrid(name) {
    return $(`#${name}`).data('kendoGrid');
}

function rebindDataSource(control) {
    if (!control) {
        console.warn(`Rebinding failed, control ${control} wasn't found`);
        return;
    }
    control.dataSource.read();
}