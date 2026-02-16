$(document).ready(function () {
    var firstName;
    var LastName;
    var Name;
    var MobileNo;
    var title;
    $("#UpdatePanel2").delegate("#txtFName", "focusout", function () {
        firstName = $("#txtFName").val();
        $("#txtEnquiryTitle").val(firstName);
    });

    $("#UpdatePanel2").delegate("#txtLname", "focusout", function () {
        LastName = $("#txtLname").val();
        if (LastName == '') {

            Name = firstName;
            $("#txtEnquiryTitle").val(Name);
        }
        else {
            Name = firstName + ' ' + LastName + '-';
            $("#txtEnquiryTitle").val(Name);
        }
    });

    $("#UpdatePanel2").delegate("#txtPhone", "focusout", function () {
        MobileNo = $("#txtPhone").val();
        if (Name == undefined) {
            Name = firstName;
            title = Name + ' Mobile No. (' + MobileNo + ')';
            $("#txtEnquiryTitle").val(title);
        }
        else {
            title = Name + ' Mobile No. (' + MobileNo + ')';
            $("#txtEnquiryTitle").val(title);
        }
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