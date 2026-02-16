/// <reference path="JScript-1.9.1.js" />
//=====================================For Add New================================================//
$(document).ready(function () {

    $("#UpdatePanel2").delegate("#txtDueDate", "focusout", function () {
        var StartDate = $("#txtStartDate").val();
        var EndDate = $("#txtDueDate").val();
        var s = new Date(StartDate);
        var d = new Date(EndDate);
        if (d < s) {
            alert("Please Select End Date more than Start Date.");
            $("#txtDueDate").val('');
        }
    });

    $("#UpdatePanel2").delegate("#txtStartDate", "focusout", function () {
        var StartDate = $("#txtStartDate").val();
        $("#txtDueDate").val(StartDate);
    });

    $("#UpdatePanel2").delegate("#ddlendtime", "focusout", function () {

        var StartDate = $("#ddlstarttime").val();
        var EndDate = $("#ddlendtime").val();
        if (EndDate < StartDate) {
            alert("Please Select End Time more than Start Time.");
            $("#ddlendtime").val('');
        }
    });

    $("#UpdatePanel2").delegate("#ddlstarttime", "focusout", function () {

        var StartDate = $("#ddlstarttime").val();
        var value = parseInt(StartDate);
        var s = value + 1;
        $("#ddlendtime").val(s);

    });
    //===================================For Follow up==================================================//


    $("#UpdatePanel4").delegate(".validTime2", "focusout", function () {
        var StartDate1 = $(".validTime1").val();
        var EndDate1 = $(".validTime2").val();
        var s1 = new Date(StartDate1);
        var d1 = new Date(EndDate1);
        if (d1 < s1) {
            alert("Please Select End Date more than Start Date.");
            $(".validTime2").val('');
        }
    });


    $("#UpdatePanel4").delegate(".validTime1", "focusout", function () {
        var StartDate1 = $(".validTime1").val();
        $(".validTime2").val(StartDate1);

    });


    $("#UpdatePanel4").delegate(".validtime4", "focusout", function () {
        var StartDate = $(".validtime3").val();
        var EndDate = $(".validtime4").val();
        var S = parseInt(StartDate);
        var E = parseInt(EndDate);

        if (E < S) {
            alert("Please Select End Time more than Start Time.");
            $(".validtime4").val('');
        }
    });

    $("#UpdatePanel4").delegate(".validtime3", "focusout", function () {

        var StartDate = $(".validtime3").val();
        var value = parseInt(StartDate);
        var s = value + 1;
        $(".validtime4").val(s);
    });

    //=======================================For Closing Notes==============================================//

    $("#UpdatePanel5").delegate(".ClosingDueDate", "focusout", function () {
        var StartDate1 = $(".ClosingStartDate").val();
        var EndDate1 = $(".ClosingDueDate").val();
        var s1 = new Date(StartDate1);
        var d1 = new Date(EndDate1);
        if (d1 < s1) {
            alert("Please Select End Date more than Start Date.");
            $(".ClosingDueDate").val('');
        }
    });


    $("#UpdatePanel5").delegate(".ClosingStartDate", "focusout", function () {
        var StartDate1 = $(".ClosingStartDate").val();
        $(".ClosingDueDate").val(StartDate1);

    });


    $("#UpdatePanel5").delegate(".Cendtime", "focusout", function () {
        var StartDate = $(".Cstarttime").val();
        var EndDate = $(".Cendtime").val();
        var S = parseInt(StartDate);
        var E = parseInt(EndDate);

        if (E < S) {
            alert("Please Select End Time more than Start Time.");
            $(".Cendtime").val('');
        }
    });

    $("#UpdatePanel5").delegate(".Cstarttime", "focusout", function () {

        var StartDate = $(".Cstarttime").val();
        var value = parseInt(StartDate);
        var s = value + 1;
        $(".Cendtime").val(s);
    });



    //=======================================For Activity Edit==============================================//

    $("#UpdatePanel7").delegate(".validTime22", "focusout", function () {
        alert("time");
        var StartDate1 = $(".validTime11").val();
        var EndDate1 = $(".validTime22").val();
        var s1 = new Date(StartDate1);
        var d1 = new Date(EndDate1);
        if (d1 < s1) {
            alert("Please Select End Date more than Start Date.");
            $(".validTime22").val('');
        }
    });


    $("#UpdatePanel7").delegate(".validTime11", "focusout", function () {
        var StartDate1 = $(".validTime11").val();
        $(".validTime22").val(StartDate1);

    });


    $("#UpdatePanel7").delegate(".validtime44", "focusout", function () {
        alert("dd");
        var StartDate = $(".validtime33").val();
        var EndDate = $(".validtime44").val();
        var S = parseInt(StartDate);
        var E = parseInt(EndDate);

        if (E < S) {
            alert("Please Select End Time more than Start Time.");
            $(".validtime44").val('');
        }
    });

    $("#UpdatePanel7").delegate(".validtime33", "focusout", function () {

        var StartDate = $(".validtime33").val();
        var value = parseInt(StartDate);
        var s = value + 1;
        $(".validtime44").val(s);
    });



});

