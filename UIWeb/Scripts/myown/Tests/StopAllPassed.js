(function () {
    modalMain($('<div>').text("Вы уже проходите другой тест. Хотите завершить его и начать этот?",
        "Завершение другого теста",
        "Да, завершить",
        function () {
            $.ajax({
                method: 'POST',
                url: 'Actions/Passed/StopAll',
                data: id
            })

        }));
})();