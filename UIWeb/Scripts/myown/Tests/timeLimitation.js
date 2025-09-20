(function(){
    var timeLimit = $("#timeLimit").val(),
        timePast = $("#timePast").val(),
        $tagPastTime = $("#viewPastTime"),
        timer = setInterval(tick, 1000);

    function tick() {
        var timespan = TimeSpan.FromSeconds(++timePast);
        $tagPastTime.text(
            (timespan.hours() < 10 ? "0" : "") + timespan.hours() + ":"
            + (timespan.minutes() < 10 ? "0" : "") + timespan.minutes() + ":"
            + (timespan.seconds()<10 ?"0":"") + timespan.seconds());
        if (timeLimit > 0 && timespan.totalMinutes() > timeLimit) {
            clearInterval(timer);
            endTest($("#userId").val(), $("#passedId").val(), true);
        }
    }
})();