

function getEductaionDetails(educationId) {
    AjaxCall.init("/EducationDetails/CreateEducation", { 'educationId': educationId });
    var data = AjaxCall.getData();
    $("#education-modal").html(data);
    $("#education-modal").modal();
    loadDefaultScripts();
    showEducationalLoadDatePickers();
    showOtherEducationTextbox();
    $(".datepicker").css("background-color", "#ffff")
}


function getTrainingDetails(trainingId) {
    AjaxCall.init("/EducationDetails/CreateTraining", { 'trainingId': trainingId });
    var data = AjaxCall.getData();
    $("#training-modal").html(data);
    $("#training-modal").modal();
    loadDefaultScripts();
    showTrainingDatePickers()
    $(".datepicker").css("background-color", "#ffff")
}

function showDeleteEducationConfirmPopup(educationId) {
    $("#education-delete-confirm").modal();
    $("#btnDeleteEducation").attr("educationid", educationId);
}

function showDeleteTrainingConfirmPopup(trainingId) {
    $("#training-delete-confirm").modal();
    $("#btnDeleteTraining").attr("trainingid", trainingId);
}

$(document).on("click", "#btnDeleteEducation", function () {
    deleteEductaionDetails($(this).attr("educationid"))
});

$(document).on("click", "#btnDeleteTraining", function () {
    deleteTrainingDetails($(this).attr("trainingid"))
});

function deleteEductaionDetails(educationId) {
    AjaxCall.init("/EducationDetails/DeleteEducation", { 'educationId': educationId });
    var data = AjaxCall.getData();
    window.location.href = "/EducationDetails/Create";
}

function deleteTrainingDetails(trainingId) {
    AjaxCall.init("/EducationDetails/DeleteTraining", { 'trainingId': trainingId });
    var data = AjaxCall.getData();
    window.location.href = "/EducationDetails/Create";
}

function showEducationalLoadDatePickers() {
    var dateFormat = "mm/dd/yy",
      from = $(".CourseStartDate")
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
        }),
      to = $(".CourseEndsDate").datepicker({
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
      });
}

function showTrainingDatePickers() {
    var dateFormat = "mm/dd/yy",
      from = $(".trainingStartDate")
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
        }),
      to = $(".trainingEndDate").datepicker({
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
      });
}

$(document).on("change", "#dropdownEducationList", function () {
    $('#txtOtherCourse').val("");
    showOtherEducationTextbox();
    var otherEducatuion = ($('#dropdownEducationList :selected').text());
    $("#lblCourseForFile").text(otherEducatuion + " Consolidated year's marks sheet");
});

function showOtherEducationTextbox() {
    var education = ($('#dropdownEducationList :selected').text())
    if (education == "Others")
        $('#txtOtherCourse').show();
    else
        $('#txtOtherCourse').hide();
    $('#divOtherCourseValidation').text('');
}

function validationForTextboxWhenSelectingOther() {
    var isValid = true;
    var otherEducatuion = ($('#dropdownEducationList :selected').text())
    if (otherEducatuion == 'Others' && $('#txtOtherCourse').val() == '') {
        $('#divOtherCourseValidation').text('Course/Degree/Diploma obtained is mandatory');
        isValid = false;
    }
    return isValid;
}
$(document).on("click", "#btnSaveEducationalDetails", function () {
    debugger
    var tenthEducationcount = $('#hdntenthMarkscard').val();
    var certificatecount = $('#hdncertificateFinal').val();
    var tenthEducation = $('#tenthMarkscard')[0].files.length;
    var certificate = $('#certificateFinal')[0].files.length;


    if ((tenthEducationcount == 0 || tenthEducationcount == undefined) && (tenthEducation == 0) || tenthEducation == undefined) {
        $('#tenthMarkscard').next().text("Please Upload Marks Card!");
        if ((certificatecount == 0 || certificatecount == undefined) && (certificate == 0) || certificate == undefined) {
            $('#certificateFinal').next().text("Please Upload Certificate!");

        }
        return false;
    }
    //if ((certificatecount == 0 || certificatecount == undefined) && (certificate == 0) || certificate == undefined) {
    //    $('#certificateFinal').next().text("Please Upload Certificate!");
    //    return false;
    //}
    var isRequiredFlag = $("#educationalDetails").valid();
    if (validationForTextboxWhenSelectingOther() == true && isRequiredFlag == true) {
        $.showLoading({ "name": "circle-fade" });
        $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
        $("#educationalDetails").submit();
    }
})

$(document).on("keypress", "#txtOtherCourse", function () {
    $('#divOtherCourseValidation').text('');
})

