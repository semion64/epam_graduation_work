var nowEdit = false,
    $tagEdit,
    tagText='',
    $editForm;

function CreateEdit(event, $tag, $form) {
    var $edit_element;
    $tagEdit = $tag;
    //if ($tag.attr('id') == $ta) {
    //    event.stopPropagation();
    //}

    if (nowEdit) {
        return;
    } else {
        event.stopPropagation();
    }

    tagText = $tag.text();

    $editForm = $form;
 
    $editForm.submit(function (e) {
        e.preventDefault();
            $editForm.ajaxSubmit(function (msg) {
                ResponseProcess(msg);
            });
    });

    $tag.text("");
    $tag.append($editForm);
    nowEdit = true;
}

function ResponseProcess(msg)
{
    var msg = JSON.parse(msg.trim());

    if (msg.succ) {
        switch(msg.back) {
            case 'val': {
                $tagEdit.text($('#flyEdit').val());
            }
                break;
            case 'specify': {
                $tagEdit.text(msg.text);
            }
                break;
        }

        AlertSuccess("Успешно сохранено");
    }
    else {
        $tagEdit.text(tagText);
        AlertError(msg.errMsg);
    }

    nowEdit = false;
}

$(document).click(function (e) {
    if (nowEdit) {
        if (!$editForm.is(e.target) // если клик был не по нашему блоку
            && $editForm.has(e.target).length === 0) { // и не по его дочерним элементам
            $editForm.submit();
        }
    }
});

function createInput(type, name, value) {
    $el = $("<input>");
    $el.attr('type', type);
    $el.attr('name', name);
    $el.val(value);
    return $el
}

function createTextarea(name, value) {
    $el = $("<textarea>");
    $el.attr('name', name);
    $el.val(value);
    return $el
}