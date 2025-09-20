(function(){
    var $tagQuestContainer = $('#questionsContainer'),
        $btnAddAnswer = $('.btn-add-answer'),
        $formAddAnswer,
        $addAnswerQuest,
        $answerMenu = $("<div>"),
        $deleteAnswer,
        $setCorrectAnswer,
        $deleteQuestionMenu = $("<div>");
        
    $deleteAnswer = $("<button>").text('[X]').addClass("btn btn-danger").attr('data-toggle','modal').attr('data-target', '#modal');
    $setCorrectAnswer = $("<button>").text('Правильный ответ');

    $deleteAnswer.click(function (e) {
        mainModal($("<div>").text("Вы действительно хотите удалить ответ"),
            "Удаление ответа",
            "Удалить",
            function (e) {
                if(ajFree){
                    ajFree=false;
                    $.ajax({
                            type: "POST",
                            url: "Actions/Answer/Delete.cshtml",
                            data: { id : $deleteAnswer.parents(".answer-container").attr('answer-id') }
                        }).success(
                            function (msg) {
                                msg = JSON.parse(msg.trim());
                                if (!msg.succ) {
                                    AlertError("Ошибка при удалении");
                                }
                                else {
                                    $deleteAnswer.parents(".answer-container").detach();
                                    AlertSuccess("Ответ успешно удален");
                                }
                            }
                        ).always(function () { ajFree = true; mainModalClose(); });
                    }
            });
    });

    $setCorrectAnswer.click(function (e) {
        alert($setCorrectAnswer.parents(".answer-container").attr('answer-id'));
    });

    $answerMenu.append($deleteAnswer).append($setCorrectAnswer);

    $deleteQuestionMenu.append($("<button>").text('[x]').addClass("btn btn-danger")).attr('data-toggle', 'modal').attr('data-target', '#modal');

    $deleteQuestionMenu.click(function (e) {
        mainModal($("<div>").text("Вы действительно хотите удалить вопрос?"),
            "Удаление вопроса",
            "Удалить",
            function (e) {
                if (ajFree) {
                    ajFree = false;
                    $.ajax({
                        type: "POST",
                        url: "Actions/Question/Delete.cshtml",
                        data: { id: $deleteQuestionMenu.parents(".quest-container").attr('quest-id') }
                    }).success(
                        function (msg) {
                            msg = JSON.parse(msg.trim());
                            if (!msg.succ) {
                                AlertError("Ошибка при удалении");
                            }
                            else {
                                $deleteQuestionMenu.parents(".quest-container").detach();
                                AlertSuccess("Вопрос успешно удален");
                            }
                        }
                    ).always(function () { mainModalClose(); ajFree = true; });
                }
            });
    });

    $tagQuestContainer.on('mouseenter click', '.answer-text', function (e) {
        $(this).after($answerMenu);

    });

    $tagQuestContainer.on('mouseenter click', '.quest-container', function (e) {
        $(this).append($deleteQuestionMenu);
    });

    $tagQuestContainer.on('click', '.quest-text', function (e) {
        var $cont = $(this).parents(".quest-container"),
            $text = $(this);
        $form = $('<form>');
        $form.attr('method', 'POST');
        $form.attr('action', 'Actions/Question/Edit.cshtml');
        $el = createTextarea('val', $text.text());
        $el.addClass("fly-edit");
        $el.attr('id', 'flyEdit');
        $el.attr('maxlength', '255');
        $form.append($el);
        $form.append(createInput('hidden', 'act', 'text'));
        $form.append(createInput('hidden', 'quest', $cont.attr('quest-id')));
        CreateEdit(e, $text, $form);
    });

    $tagQuestContainer.on('click', '.btn-add-answer',function (e) {
        $addAnswerQuest = $(this).parents(".quest-container");
        $form = $('<form>');
        $form.attr('method', 'POST');
        $form.attr('action', 'Actions/Answer/Add.cshtml');
        $el = createTextarea('text', '');
        $el.attr('maxlength', '2500');
        $form.append($el);
        $form.append(createInput('hidden', 'quest', $addAnswerQuest.attr('quest-id')));
        $form.submit(function (e) {
            e.preventDefault();
            $form.ajaxSubmit(function (msg) {
                AddAnswerResponse(msg);
            });
        });

        $formAddAnswer = $form;
        mainModal($form, "Добавление ответа", "Добавить", function (e) { $form.submit(); });
    });

    function AddAnswerResponse(msg) {
        msg = JSON.parse(msg.trim());
        if (!msg.succ) {
            AlertError(msg.cause);
        }
        else {
            $q = $('#answerTemplate').clone();
            $q.attr('id', '');
            $q.attr('answer-id', msg.id);
            $q.removeClass('template');
            $q.find('.answer-text').text($('textarea', $formAddAnswer).val());
            $formAddAnswer = null;
            $addAnswerQuest.append($q);
            mainModalClose();
        }
    }
})();