var $modal = $('#modal'),
    $modalBody = $("#modalBody", $modal),
    $modalTitle = $("#modalTitle", $modal),
    $modalButton = $("#modalButton"),
    $modalButtonClose = $("#modalButtonClose"),
    ajFree= true;

function AlertError(msg) {
    alert(msg);
}

function AlertSuccess(msg) {
    alert(msg);
}

$modal.on("hide.sb.modal", function () {
    $modalBody.text('');
    $modalButton.unbind();
});

function mainModal($body, title, btn, btnFunc) {
    $modalBody.text('');
    $modalBody.append($body);
    $modalTitle.text(title);
    $modalButton.text(btn);
    if (btnFunc != null) {
        $modalButton.click(function (e) { btnFunc(e); });
    }
}

function mainModalClose() {
    $modalBody.text('');
    $modalButton.unbind();
    $modalButtonClose.click();
}

function AjaxSync(func) {
    if (ajFree) {
        ajFree = false;
        return func().always(function () { ajFree = true; });
    }

    return false;
}

