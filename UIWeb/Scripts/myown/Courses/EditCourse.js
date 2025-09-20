var $tagCourseName = $('#courseName'),
    $tagCourseText = $('#courseText'),
    $tagCourseIsPublic = $('#courseIsPublic'),
    $btnDelete = $('#deleteCourse');

$tagCourseName.click(
    function (e) {
        $form = $('<form>');
        $form.attr('method', 'POST');
        $form.attr('action', 'Actions/Course/Edit.cshtml');
        $el = createInput('text', 'val', $tagCourseName.text());
        $el.addClass("fly-edit");
        $el.attr('id', 'flyEdit');
        $el.attr('maxlength', '2500');
        $form.append($el);
        $form.append(createInput('hidden', 'act', 'name'));
        $form.append(createInput('hidden', 'course', courseId));
        CreateEdit(e, $tagCourseName, $form);
    });

$tagCourseText.click(
   function (e) {
       $form = $('<form>');
       $form.attr('method', 'POST');
       $form.attr('action', 'Actions/Course/Edit.cshtml');
       $el = createTextarea('val', $tagCourseText.text());
       $el.addClass("fly-edit");
       $el.attr('id', 'flyEdit');
       $el.attr('maxlength', '255');
       $form.append($el);
       $form.append(createInput('hidden', 'act', 'text'));
       $form.append(createInput('hidden', 'course', courseId));
       CreateEdit(e, $tagCourseText, $form);
   });
$tagCourseIsPublic.click(
  function (e) {
      $form = $('<form>');
      $form.attr('method', 'POST');
      $form.attr('action', 'Actions/Course/Edit.cshtml');
      $el = createInput('checkbox', 'val', '1');
      if (courseIsPublic) {
          $el.attr('checked', 'checked');
      }
      $el.attr('id', 'flyEdit');
      $el.attr('maxlength', '255');
      $form.append($el);
      $form.append($("<span>").text("Открытый курс"));
      $form.append(createInput('hidden', 'act', 'isPublic'));
      $form.append(createInput('hidden', 'course', courseId));
      CreateEdit(e, $tagCourseIsPublic, $form);
  });

$btnDelete.click(
    function (e) {
        mainModal($("<div>").text("Вы действительно хотите удалить курс?. Вы точно уверены?"),
        "ВНИМАНИЕ!!! УДАЛЕНИЕ КУРСА",
        "Да, я хочу удалить курс",
        function (e) {
            if (ajFree) {
                ajFree = false;
                $.ajax({
                    type: "POST",
                    url: "Actions/Course/Delete.cshtml",
                    data: { id: courseId }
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