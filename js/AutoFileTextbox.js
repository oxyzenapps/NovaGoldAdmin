$(document).ready(function () {
    var firstName;
    var LastName;
    var Name;
    var MobileNo;
    var title;
    var startdate;
    var enddate;
    var startTime;
    var Endtime;




    $("#UpdatePanel2").delegate("#txtFName", "focusout", function () {
        firstName = $("#txtFName").val();
        LastName = $("#txtLname").val();
        MobileNo = $("#txtPhone").val();
        title = firstName + ' ' + LastName + ' ' + MobileNo
        //alert(title);
        $("#txtEnquiryTitle").val(title);

    });

    $("#UpdatePanel2").delegate("#txtLname", "focusout", function () {
        firstName = $("#txtFName").val();
        LastName = $("#txtLname").val();
        MobileNo = $("#txtPhone").val();
        title = firstName + ' ' + LastName + ' ' + MobileNo
        //alert(title);
        $("#txtEnquiryTitle").val(title);

    });

    $("#UpdatePanel2").delegate("#txtPhone", "focusout", function () {
        firstName = $("#txtFName").val();
        LastName = $("#txtLname").val();
        MobileNo = $("#txtPhone").val();
        title = firstName + ' ' + LastName + ' ' + MobileNo
        //alert(title);
        $("#txtEnquiryTitle").val(title);

    });

    $("#UpdatePanel2").delegate("#chkFollowUp", "click", function () {
        if ($('#chkFollowUp').is(':checked')) {
            $("#txtPurpose").val(title);
        }
        else {
            var a = '';
            $("#txtPurpose").val(a);
        }
    });

   

});