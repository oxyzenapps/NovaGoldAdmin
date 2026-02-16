$(document).ready(function () {
    //alert();
    var pageid = '';
    $("div[id='url']").delegate('.pageurl', 'click', function () {
        pageid = $(this).attr('page_url');



        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "Default2.aspx/pageurl_id",
            data: "{'pageurl':'" + pageid + "'}",
            dataType: "json",
            success: function (data) {
                var s = data;
                //alert(s);

            },
            error: function (Result) {
                alert(error);
            }
        });


    });
});