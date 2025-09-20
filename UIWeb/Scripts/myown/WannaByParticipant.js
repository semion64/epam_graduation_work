(function () {
    $particBtn = $('#wannaBeParticipant');
    $particBtn.click(function () {
        $.ajax({
            method: 'POST',
            url: 'Actions/Course/WannaBeParticipant.cshtml',
            data: {act : $particBtn.attr('value'), course : $particBtn.attr('course')}
        }).success(function (msg) {
            var response = JSON.parse(msg);
            switch (response.result) {
                case "add": {
                    if (!response.request) {
                        $particBtn.attr('value', 'remove');
                        $particBtn.addClass('btn-danger');
                        $particBtn.removeClass('btn-success');
                        $particBtn.text("Отказаться от участия");
                    }
                    else {
                        $particBtn.text("Это закрытый курс. Ждите подтверждения админом");
                        $particBtn.attr('disabled', true);
                    }
                }
                    break;
                case "remove": {
                    $particBtn.attr('value', 'add');
                    $particBtn.addClass('btn-success');
                    $particBtn.removeClass('btn-danger');
                    $particBtn.text("Принять участие");
                }
                    break;
                default: {
                    $particBtn.text("Ошибка, попробуйте позже");
                    $particBtn.attr('disabled', true);
                }
            }
        })
    });
})();