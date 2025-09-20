    var $tagTestName = $('#testName'),
        $tagTestText = $('#testText'),
        $tagTestTimeLimit = $('#testTimeLimit'),
        testId = $('#testId').val(),
        $btnStart = $('#startTest'),
        $btnDelete = $('#deleteTest');

    $tagTestName.click(
        function (e) {
            $form = $('<form>');
            $form.attr('method', 'POST');
            $form.attr('action', 'Actions/Test/Edit.cshtml');
            $el = createInput('text', 'val', $tagTestName.text());
            $el.addClass("fly-edit");
            $el.attr('id', 'flyEdit');
            $el.attr('maxlength', '255');
            $form.append($el);
            $form.append(createInput('hidden', 'act', 'name'));
            $form.append(createInput('hidden', 'test', testId));
            CreateEdit(e, $tagTestName, $form);
        });

    $tagTestText.click(
       function (e) {
           $form = $('<form>');
           $form.attr('method', 'POST');
           $form.attr('action', 'Actions/Test/Edit.cshtml');
           $el = createTextarea('val', $tagTestText.text());
           $el.addClass("fly-edit");
           $el.attr('id', 'flyEdit');
           $el.attr('maxlength', '2500');
           $form.append($el);
           $form.append(createInput('hidden', 'act', 'text'));
           $form.append(createInput('hidden', 'test', testId));
           CreateEdit(e, $tagTestText, $form);
       });
    $tagTestTimeLimit.click(
      function (e) {
          $form = $('<form>');
          $form.attr('method', 'POST');
          $form.attr('action', 'Actions/Test/Edit.cshtml');
          $el = createInput('text', 'val', $tagTestName.text());
          $el.addClass("fly-edit");
          $el.attr('id', 'flyEdit');
          $el.attr('maxlength', '4');
          $form.append($el);
          $form.append(createInput('hidden', 'act', 'timeLimit'));
          $form.append(createInput('hidden', 'test', testId));
          CreateEdit(e, $tagTestName, $form);
      });

    $btnStart.click(
        function (e) {
            mainModal($("<div>").text("Вы действительно хотите запустить тест? После этого он станет доступен для прохождения, но его уже нельзя будет изменить"),
            "Запуск теста",
            "Да, запустить",
            function (e) {
                if (ajFree) {
                    ajFree = false;
                    $.ajax({
                        type: "POST",
                        url: "Actions/Test/Start.cshtml",
                        data: { id:  testId}
                    }).success(
                            function (msg) {
                                msg = JSON.parse(msg.trim());
                                if (!msg.succ) {
                                    AlertError("Ошибка при запуске");
                                }
                                else {
                                    location.href = "PassedTest.cshtml?id=" + testId;
                                }
                            }
                        ).always(function () { ajFree = true; mainModalClose(); });
                }
            });

            $modal.modal('show');
        });

    $btnDelete.click(
        function (e) {
            mainModal($("<div>").text("Вы действительно хотите удалить тест? Все прохождения этого теста другими пользователями также будут удалены. Вы точно уверены?"),
            "ВНИМАНИЕ!!! УДАЛЕНИЕ ТЕСТА",
            "Да, я хочу удалить тест",
            function (e) {
                if (ajFree) {
                    ajFree = false;
                    $.ajax({
                        type: "POST",
                        url: "Actions/Test/Delete.cshtml",
                        data: { id: testId }
                    }).success(
                            function (msg) {
                                msg = JSON.parse(msg.trim());
                                if (!msg.succ) {
                                    AlertError("Ошибка при удалении");
                                }
                                else {
                                    location.href = "MyCourses.cshtml?byme=1";
                                }
                            }
                        ).always(function () { ajFree = true; mainModalClose(); });
                }
            });

            $modal.modal('show');
        });