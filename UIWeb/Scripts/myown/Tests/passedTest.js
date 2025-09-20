(function(){
    var $tagQuestContainer = $('.answers-container'),
        $buttonBegin = $('#beginTest'),
        $buttonEndTest = $('#endTest');

    $buttonEndTest.click(function () {
        mainModal($('<div>').text("Вы уверены, что хотите завершить тест?"),
                       "Завершение теста",
                       "Да, завершить",
                       function (e) { endTest($buttonEndTest.attr('user-id'), $buttonEndTest.attr('passed-id'), false) });
        $modal.modal('show');
    });

    $buttonBegin.click(function () {
        document.location = "TestPassed.cshtml?start=1&id=" + $buttonBegin.attr('test-id');
    });


    $tagQuestContainer.on('click', '.answer-container', function (e) {
        var $answerCont = $(this),
            $container = $(this).parents('.answers-container'),
            $questCont = $(this).parents('.quest-container');
        if (ajFree) {
            ajFree = false;
            $.ajax({
                type: "POST",
                url: "Actions/Passed/SetAnswer.cshtml",
                data: { answerId : $answerCont.attr('answer-id'), questId: $questCont.attr('quest-id')  }
            }).success(
                function (msg) {
                    ajFree = true;
                    if (msg.trim()!=="ok") {
                        AlertError('ошибка при добавлении');
                    }
                    else {
                        $('.answer-container', $container).removeClass('answer-select');
                        $answerCont.addClass('answer-select');
                    }
                }
                ).always(function () { ajFree = true; });
            
        }
    });
})();

function endTest(user_id, passed_id, limit) {
    if (ajFree) {
        ajFree = false;
        $.ajax({
            type: 'POST',
            url: 'Actions/Passed/StopAll.cshtml',
            data: { userId: user_id }
        }).success(function (msg) {
            ajFree = true;
            if (msg.trim() === "ok") {
                document.location.href = "PassedEnd.cshtml?id=" + passed_id + "&limit=" + limit;
            } else {
                mainModalClose();
                AlertError("Произошла ошибка");
            }
        }).always(function () { ajFree = true; });
    }
}