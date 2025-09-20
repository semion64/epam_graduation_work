(function () {
    var $formQuestion = $('#questForm'),
    $formQuestionText = $('#questText'),
    $formQuestionAva = $('#questAva'),
    $questionsContainer = $('#questionsContainer');

    $formQuestion.submit(function (e) {
        e.preventDefault();
        if (ajFree) {
            ajFree = false;
            $formQuestion.ajaxSubmit(function (msg) {
                ajFree = true;
                AddQuestionResponse(msg);
            });
        }
    });

    function AddQuestionResponse(msg) {
        msg = JSON.parse(msg.trim());
        if (!msg.succ) {
            AlertError(msg.cause);
        }
        else {
            $q = $('#questTemplate').clone();
            $q.attr('id', '');
            $q.attr('quest-id', msg.id);
            $q.removeClass('template');
            $q.find('.quest-text').text($formQuestionText.val());
            $questionsContainer.append($q);

            $formQuestionText.val('');
            $formQuestionAva.val('');
        }
    }

    //$tagCourseName.click(
    //    function (e) {
    //        $form = $('<form>');
    //        $form.attr('method', 'POST');
    //        $form.attr('action', 'Actions/Course/Edit.cshtml');
    //        $el = createInput('text', 'val', $tagCourseName.text());
    //        $el.addClass("fly-edit");
    //        $el.attr('id', 'flyEdit');
    //        $el.attr('maxlength', '255');
    //        $form.append($el);
    //        $form.append(createInput('hidden', 'act', 'name'));
    //        $form.append(createInput('hidden', 'course', courseId));
    //        CreateEdit(e, $tagCourseName, $form);
    //    });

    //$tagCourseText.click(
    //   function (e) {
    //       $form = $('<form>');
    //       $form.attr('method', 'POST');
    //       $form.attr('action', 'Actions/Course/Edit.cshtml');
    //       $el = createTextarea('val', $tagCourseText.text());
    //       $el.addClass("fly-edit");
    //       $el.attr('id', 'flyEdit');
    //       $el.attr('maxlength', '255');
    //       $form.append($el);
    //       $form.append(createInput('hidden', 'act', 'name'));
    //       $form.append(createInput('hidden', 'course', courseId));
    //       CreateEdit(e, $tagCourseText, $form);
    //   });
    //$tagCourseIsPublic.click(
    //  function (e) {
    //      $form = $('<form>');
    //      $form.attr('method', 'POST');
    //      $form.attr('action', 'Actions/Course/Edit.cshtml');
    //      $el = createInput('checkbox', 'val', '1');
    //      if (courseIsPublic) {
    //          $el.attr('checked', 'checked');
    //      }

    //      $el.addClass("fly-edit");
    //      $el.attr('id', 'flyEdit');
    //      $el.attr('maxlength', '255');
    //      $form.append($el);
    //      $form.append(createInput('hidden', 'act', 'name'));
    //      $form.append(createInput('hidden', 'course', courseId));
    //      CreateEdit(e, $tagCourseIsPublic, $form);
    //  });

    //function createInput(type, name, value){
    //    $el = $("<input>");
    //    $el.attr('type', type);
    //    $el.attr('name', name);
    //    $el.val(value);
    //    return $el
    //}

    //function createTextarea(name, value) {
    //    $el = $("<textarea>");
    //    $el.attr('name', name);
    //    $el.val(value);
    //    return $el
    //}
})();