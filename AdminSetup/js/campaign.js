$(document).ready(function () {

    //alert("campaign");

    $("#UpdatePanel2").delegate("#txtEndDate", "focusout", function () {
        var StartDate = $("#txtStartDate").val();
        var EndDate = $("#txtEndDate").val();
        var s = new Date(StartDate);
        var d = new Date(EndDate);
        if (d < s) {
            alert("Please Select End Date more than Start Date.");
            $("#txtEndDate").val('');
        }
    });


    $("#updatepnltarget").delegate("#txt_conttype", "focusout", function () {
       // alert("target");
        $('input[accesstype="val"]').keyup(function () {
            this.value = this.value.replace(/[^0-9\.]/g, '');
        });

        $('input[accesstype="val"]').focusout(function () {
            this.value = this.value.replace(/[^0-9\.]/g, '');
        });

    });

    $("#updatepnlExpense").delegate("#txtExpenseAmnt", "focusout", function () {
      
        $('input[accesstype="val"]').keyup(function () {
            this.value = this.value.replace(/[^0-9\.]/g, '');
        });

        $('input[accesstype="val"]').focusout(function () {
            this.value = this.value.replace(/[^0-9\.]/g, '');
        });

    });


});