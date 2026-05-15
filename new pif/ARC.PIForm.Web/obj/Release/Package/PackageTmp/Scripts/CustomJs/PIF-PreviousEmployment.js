//<script src="~/Scripts/jquery.validate.unobtrusive.min.js"></script>

function getPreviousEmploymentDetails(previousEmploymentId) {
    AjaxCall.init("/PreviousEmployment/CreatePreviousEmployMent", { 'previousEmploymentId': previousEmploymentId });
    var data = AjaxCall.getData();
    $("#previousemployment-modal").html(data);
    $("#previousemployment-modal").modal();
    loadDefaultScripts();
    showEmployementDatePickers();
    $(".datepicker").css("background-color", "#ffff")
}

function getPreviousEmploymentDetailsResignationMail(previousEmploymentId) {
    debugger;
    AjaxCall.init("/PreviousEmployment/CreatePreviousEmployMentResignationMail", { 'previousEmploymentId': previousEmploymentId });
    var data = AjaxCall.getData();
    $("#previousemployment-modal").html(data);
    $("#previousemployment-modal").modal();
    loadDefaultScripts();
   // showEmployementDatePickers();
    $(".datepicker").css("background-color", "#ffff")
}

function showDeletePreviousEmploymentConfirmPopup(employmentid) {
    $("#previousemployment-delete-confirm").modal();
    $("#btnDeleteEmployement").attr("employmentid", employmentid);
}

$(document).on("click", "#btnDeleteEmployement", function () {
    deletePreviousEmploymentDetails($(this).attr("employmentid"))
});

$(document).on("focusout", "#expInMonths", function () {

    var exp = $(this).val();

    if (exp != null & exp >= 0 & exp.trim() != "") {
        if ($("#expInMonths").valid()) {
            saveJustNow = true;//declared in initializeMenu.js
            $("#partialSaveModal").modal("show");
            $(document).on("click", "#partialok", function () {
                AjaxCall.init("/PreviousEmployment/SavePrevExpinMonths", { 'expInMonths': exp });
                var data = AjaxCall.getData();
                //alert(data);
                window.location.href = "/PreviousEmployment/Create";
            })


        }
    }

});


$(document).on("click", "#btnSubmitPreviousEmploymentDetails", function () {
    debugger
    var startDate = $(".employementstartdate").val();
    var endDate = $(".employementenddate").val();
    var previousEmployementId = $("#hdnPreviousEmployeementId").val();
    var pixelNotValidCount = 0;
    var appointmentLettercount = $('#hdnAppointmentLetter').val();
    var serviceLettercount = $('#hdnServiceLetter').val();
    var appointmentLetters = $('#AppointmentLetter')[0].files.length;
    var servicetLetters = $('#ServiceLetter')[0].files.length;
    var hdnFlagVal = $("#location").val();
    if (hdnFlagVal == "India") {


        if ((appointmentLettercount == 0 || appointmentLettercount == undefined) && (appointmentLetters == 0) || appointmentLetters == undefined) {
            $('#AppointmentLetter').next().text("Please Upload Appointment Letter!");
            if ((serviceLettercount == 0 || serviceLettercount == undefined) && (servicetLetters == 0) || servicetLetters == undefined) {
                $('#ServiceLetter').next().text("Please Upload Service Letter!");

            }
            return false;
        }
        if ((serviceLettercount == 0 || serviceLettercount == undefined) && ($("#ServiceLetter")[0].files.length == 0) || $("#ServiceLetter")[0].files.length == undefined) {
            $('#ServiceLetter').next().text("Please Upload Service Letter!");
            return false;
        }
    }
    $("#frm-employeementDetails input").each(function () {
        debugger
        if ($(this).hasClass("extensioncheck")) {
            //$(this).next().text("");
            var files = $(this)[0].files;
            if (files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    //var ext = $(this).val().split('.').pop().toLowerCase();
                    var fileName = files[i].name;
                    if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                        isRequiredFlag = false;
                        $(this).next().text("File name should not contain special character");
                    }
                    var ext = files[i].name.split('.').pop().toLowerCase();
                    if ($.inArray(ext, ['pdf', 'doc', 'docx', 'png', 'jpg', 'jpeg']) == -1) {
                        isRequiredFlag = false;
                        if (isRequiredFlag == false) {
                            $(this).next().text("Please upload pdf or doc or docx or png or jpg or jpeg files only");
                        }
                    }
                }
            }

        }
        if ($(this).hasClass("PhotoPixelCheck")) {
            debugger
            var pixelValid = $(this).attr('isValid');
            if (pixelValid == "false") {
                pixelNotValidCount = pixelNotValidCount + 1;
            }
        }
    });
    if ($("#frm-employeementDetails").valid()) {
        var isOvelapping = validateCanidateEmploymentDates(previousEmployementId, startDate, endDate);
        if (isOvelapping == false && isRequiredFlag && pixelNotValidCount == 0) {
            $.showLoading({ "name": "circle-fade" });
            $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
            $("#frm-employeementDetails").submit();
        } else if (isOvelapping == true) {
            $("#emplomentOverlapValidation").text("Employment dates are ovelapping with existing employment details");
        }
    }
});

$(document).on("click", "#btnSubmitPreviousEmploymentDetailsResignationMail", function () {
    
    //var startDate = $(".employementstartdate").val();
    //var endDate = $(".employementenddate").val();
    var previousEmployementId = $("#hdnPreviousEmployeementIds").val();
    var pixelNotValidCount = 0;
    $("#frm-employeementDetailsResignationMail input").each(function () {
        debugger
        if ($(this).hasClass("extensioncheck")) {
            //$(this).next().text("");
            var files = $(this)[0].files;
            if (files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    //var ext = $(this).val().split('.').pop().toLowerCase();
                    var fileName = files[i].name;
                    if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                        isRequiredFlag = false;
                        $(this).next().text("File name should not contain special character");
                    }
                    var ext = files[i].name.split('.').pop().toLowerCase();
                    if ($.inArray(ext, ['pdf', 'doc', 'docx', 'png', 'jpg', 'jpeg']) == -1) {
                        isRequiredFlag = false;
                        if (isRequiredFlag == false) {
                            $(this).next().text("Please upload pdf or doc or docx or png or jpg or jpeg files only");
                        }
                    }
                }
            }

        }
        if ($(this).hasClass("PhotoPixelCheck")) {
            debugger
            var pixelValid = $(this).attr('isValid');
            if (pixelValid == "false") {
                pixelNotValidCount = pixelNotValidCount + 1;
            }
        }
    });
    if ($("#frm-employeementDetailsResignationMail").valid()) {
       // var isOvelapping = validateCanidateEmploymentDates(previousEmployementId);
        if ( isRequiredFlag && pixelNotValidCount == 0) {
            $.showLoading({ "name": "circle-fade" });
            $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
            $("#frm-employeementDetailsResignationMail").submit();
        }
        //else if (isOvelapping == true) {
        //    $("#emplomentOverlapValidation").text("Employment dates are ovelapping with existing employment details");
        //}
    }
});


$('#btnNavNext').click(function () {
    AjaxCall.init("/PreviousEmployment/CheckResignationLetter");
    var data = AjaxCall.getData();
    console.log(data);
    var exp = $('#expInMonths').val();
     var Location = $('#ps').val();
    if (Location == 'India') {
        if (exp != null & exp >= 0 & exp.trim() != "" & data == true) {
            return true;
        }
        else {
            if (data == true) {
                $('#myModalLabel').text('Alert');
                $('.modal-body').text('Experience can\'t be empty! Please fill the Previous Employment Details first');
                $('#myModal').modal('show');
            }
            else {              
                /* alert("Please Upload Resigation Letter!!");*/
                $('#myModalLabel').text('Alert');
                $('.modal-body').text('Please Upload Resignation Letter!!');
                $('#myModal').modal('show');
            }
            return false;
        }
    }
    else {
        return true;
    }
})


$(document).on("click", "#btnNavPrevious", function () {
    
    //var startDate = $(".employementstartdate").val();
    //var endDate = $(".employementenddate").val();
    var previousEmployementId = $("#hdnPreviousEmployeementIds").val();
    var pixelNotValidCount = 0;
    $("#frm-frmPrevEmployementInfo input").each(function () {
        debugger
        if ($(this).hasClass("extensioncheck")) {
            //$(this).next().text("");
            var files = $(this)[0].files;
            if (files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    //var ext = $(this).val().split('.').pop().toLowerCase();
                    var fileName = files[i].name;
                    if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                        isRequiredFlag = false;
                        $(this).next().text("File name should not contain special character");
                    }
                    var ext = files[i].name.split('.').pop().toLowerCase();
                    if ($.inArray(ext, ['pdf', 'doc', 'docx', 'png', 'jpg', 'jpeg']) == -1) {
                        isRequiredFlag = false;
                        if (isRequiredFlag == false) {
                            $(this).next().text("Please upload pdf or doc or docx or png or jpg or jpeg files only");
                        }
                    }
                }
            }

        }
        if ($(this).hasClass("PhotoPixelCheck")) {
            debugger
            var pixelValid = $(this).attr('isValid');
            if (pixelValid == "false") {
                pixelNotValidCount = pixelNotValidCount + 1;
            }
        }
    });
    if ($("#frm-frmPrevEmployementInfo").valid()) {
    //    var isOvelapping = validateCanidateEmploymentDates(previousEmployementId);
    //    if (isOvelapping == false && isRequiredFlag && pixelNotValidCount == 0) {
            $.showLoading({ "name": "circle-fade" });
           $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
        $("#frm-frmPrevEmployementInfo").submit();
    //    } else if (isOvelapping == true) {
    //        $("#emplomentOverlapValidation").text("Employment dates are ovelapping with existing employment details");
    //    }
    }
});


function validateCanidateEmploymentDates(previousEmployementId, startDate, endDate) {

    if (startDate != "") {

        if (previousEmployementId == "")
            previousEmployementId = 0;

        AjaxCall.init("/PreviousEmployment/ValidateCanidateEmploymentDates", { 'previousEmployementId': previousEmployementId, 'startDate': startDate, 'endDate': endDate });
        var count = AjaxCall.getData();
        if (count > 0)
            return true; // if overlapping with exsisting employment details
    }
    return false;
}


function deletePreviousEmploymentDetails(previousEmploymentId) {
    AjaxCall.init("/PreviousEmployment/DeletePreviousEmployMent", { 'previousEmploymentId': previousEmploymentId });
    var data = AjaxCall.getData();
    window.location.href = "/PreviousEmployment/Create";
}

function showEmployementDatePickers() {
    var dateFormat = "mm/dd/yy",
      from = $(".employementstartdate")
        .datepicker({
            defaultDate: "+1w",
            changeMonth: true,
            changeYear: true,
            yearRange: "-80:+20",
            maxDate: 0,
            onClose: function () {
            }
        })
        .on("change", function () {
            to.datepicker("option", "minDate", $(this).val());
            $("#emplomentOverlapValidation").text("");
        }),
      to = $(".employementenddate").datepicker({
          defaultDate: "+1w",
          changeMonth: true,
          changeYear: true,
          yearRange: "-80:+20",
          maxDate: 0,
          onClose: function () {
          }
      })
      .on("change", function () {
          from.datepicker("option", "maxDate", $(this).val());
          $("#emplomentOverlapValidation").text("");
      });
}
$(document).ready(function () {
    $(".datepicker").attr('readonly', 'readonly');
    if ($("#ReasonForLeaving").text() == "NA") {
        $("#ReasonForLeaving").css('font-style', 'italic');
    } else {
        $("#ReasonForLeaving").css('font-style', '');
    }

 //$('#btnNavNext').click(function () {
    //    debugger;
        
    //    var exp = $('#expInMonths').val();

    //    if (exp != null & exp >= 0 & exp.trim() != "" & data == true) {
    //        return true;
    //    }
    //    else {
    //        //alert("Experience can't be empty!");
            
    //        if (!data) {
    //            alert("Please Upload Resigation Letter!!");
    //        }
    //        else {
    //            alert("Experience can't be empty!");
    //            alert("Please fill the Previous Employment Details first");
    //        }
    //        return false;
    //    }
    //})
 })
//$(document).on('keypress', '#expInMonths', function () {
     
//        if ($(this).val().length > 3)
//            return false;
//        else
//            return true;
    
//})


