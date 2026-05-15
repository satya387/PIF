$(function () {
    showOtherQualificationTextBox();
});

$(document).on("change", "#ddlHighestQualification", function () {
    showOtherQualificationTextBox();
});
//FOR USA
$(document).on("click", ".btnPIFSubmit", function () {
    debugger;
    var isSave = $(this).attr("isSave");
    var IsIdentifierValid = IdentifierValidation();
    //if ($("#frmPIForm").valid()) { 
    if (isSave == "true") {
        if ($("#frmPIForm").valid() && IsIdentifierValid) {
            $.showLoading({ "name": "circle-fade" });
            $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
            var formdata = new FormData($("#frmPIForm").get(0));
            $.ajax({
                url: "/piform1/Create",
                type: 'POST',
                cache: false,
                contentType: false,
                processData: false,
                //dataType: "json",
                data: formdata,
                crossDomain: true,
                success: function (success) {
                    saveJustNow = true;//declared in initializeMenu.js
                    $("#partialSaveModal").modal("show");
                    $.hideLoading({ "name": "circle-fade" });
                    $("#_loadingText").remove();
                },
                error: function (xhr, status) {
                }
            });
        }
    } else {
        var isFormValid = $("#frmPIForm").valid();
        if (isFormValid == true) {
            if (IsIdentifierValid) {
                $("#btnNavNext").attr("disabled", true);
                $("#frmPIForm").submit();
            }
        }
    }
});
//FOR CANADA
$(document).on("click", ".btnPIF2Submit", function () {
    debugger;
    var isSave = $(this).attr("isSave");
    var IsIdentifierValid = IdentifierValidation();
    //if ($("#frmPIForm").valid()) { 
    if (isSave == "true") {
        if ($("#frmPIForm").valid() && IsIdentifierValid) {
            $.showLoading({ "name": "circle-fade" });
            $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
            var formdata = new FormData($("#frmPIForm").get(0));
            $.ajax({
                url: "/piform2/Create",
                type: 'POST',
                cache: false,
                contentType: false,
                processData: false,
                //dataType: "json",
                data: formdata,
                crossDomain: true,
                success: function (success) {
                    saveJustNow = true;//declared in initializeMenu.js
                    $("#partialSaveModal").modal("show");
                    $.hideLoading({ "name": "circle-fade" });
                    $("#_loadingText").remove();
                },
                error: function (xhr, status) {
                }
            });
        }
    } else {
        var isFormValid = $("#frmPIForm").valid();
        if (isFormValid == true) {         
                $("#btnNavNext").attr("disabled", true);
                $("#frmPIForm").submit();
        }
    }
});

//For Mexico
$(document).on("click", ".btnPIF3Submit", function () {
    debugger;
    var isSave = $(this).attr("isSave");
    var IsIdentifierValid = IdentifierValidation();
    //if ($("#frmPIForm").valid()) { 
    if (isSave == "true") {
        if ($("#frmPIForm").valid() && IsIdentifierValid) {
            $.showLoading({ "name": "circle-fade" });
            $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
            var formdata = new FormData($("#frmPIForm").get(0));
            $.ajax({
                url: "/piform2/Create",
                type: 'POST',
                cache: false,
                contentType: false,
                processData: false,
                //dataType: "json",
                data: formdata,
                crossDomain: true,
                success: function (success) {
                    saveJustNow = true;//declared in initializeMenu.js
                    $("#partialSaveModal").modal("show");
                    $.hideLoading({ "name": "circle-fade" });
                    $("#_loadingText").remove();
                },
                error: function (xhr, status) {
                }
            });
        }
    } else {
        var isFormValid = $("#frmPIForm").valid();
        if (isFormValid == true) {
            $("#btnNavNext").attr("disabled", true);
            $("#frmPIForm").submit();
        }
    }
});

$(document).on("click", ".btnPISubmit", function () {
    debugger;
    var isSave = $(this).attr("isSave");
    var IsSpaceValid = spaceValidationForNames();
    //if ($("#frmPIForm").valid()) { 
    if (isSave == "true" && IsSpaceValid) {
        if ($("#frmPIForm").valid()) {
            $.showLoading({ "name": "circle-fade" });
            $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
            var formdata = new FormData($("#frmPIForm").get(0));
            $.ajax({
                url: "/piform/Create",
                type: 'POST',
                cache: false,
                contentType: false,
                processData: false,
                //dataType: "json",
                data: formdata,
                crossDomain: true,
                success: function (success) {
                    saveJustNow = true;//declared in initializeMenu.js
                    $("#partialSaveModal").modal("show");
                    $.hideLoading({ "name": "circle-fade" });
                    $("#_loadingText").remove();
                },
                error: function (xhr, status) {
                }
            });
        }
    } else {
        var isFormValid = $("#frmPIForm").valid();
        var isClientSideValid = validateForm();
        if (isFormValid == true && isClientSideValid == true) {
            $("#btnNavNext").attr("disabled", true);
            $("#frmPIForm").submit();
        }
    }
});

//$(document).on("focusout", "#FirstName", function () {
//    debugger

//})

$(document).on("keyup", "#txtOtherQualification", function () {
    $("#errOtherQualification").text("");
});

debugger;
function showOtherQualificationTextBox() {
    if ($("#ddlHighestQualification").val() == "Others") {
        $("#divOtherQualification").show();
    } else {
        $("#txtOtherQualification").val("");
        $("#errOtherQualification").text("");
        $("#divOtherQualification").hide();
    }
}

function validateForm() {
    debugger
    var isValid = true;
    var empType = $("#empType").val();
    if ($.trim($("#txtOtherQualification").val()) == "" && $("#ddlHighestQualification").val() == "Others") {
        $("#errOtherQualification").text("Other highest qualification is mandatory");
        isValid = false;
    } else {
        $("#errOtherQualification").text("");
    }

    if ($("#txtEmergencyContact").length > 0 && $.trim($("#txtmobilenumber").val()) != "" && ($.trim($("#txtEmergencyContact").val()) == $.trim($("#txtmobilenumber").val()))) {
        $("#txtEmergencyContact").next("span").addClass("field-validation-error");
        $("#txtEmergencyContact").next("span").text("The Mobile & Emergency contact Number cannot be the same");
        isValid = false;
    }

    // for mega drive
    //if ($("#txtAnniversary").length > 0 && $("#ddlMaritalStatus").val() == "Married") {
    //    if ($.trim($("#txtAnniversary").val()) == "") {
    //        $("#txtAnniversary").next("span").addClass("field-validation-error");
    //        $("#txtAnniversary").next("span").text("Anniversary date is mandatory");
    //        isValid = false;
    //    }
    //}
    var isVisaValid = validateVisaTable();
    if (!isVisaValid) {
        isValid = false;
    }
    if (empType != "2") {
        var isDependentDetailsValid = validateDependentDetails();
        if (!isDependentDetailsValid) {
            isValid = false;
        }
    }
    return isValid;
}
function validateVisaTable() {
    var isVisaValid = true;
    var count = 0;
    $('#visaTable > tbody  > tr').each(function () {
        var countryName = $(this).find('td:eq(0)').find("select").val();
        if (countryName.length > 0) {
            var visaType = $('#VisaDetails_' + count + '__VisaType').val();
            var visaExpDate = $('#VisaDetails_' + count + '__VisaExpiry').val();
            if (visaType.length < 1) {
                $('#errVisaDetails_VisaType-' + count).text("Visa Type is mandatory");
                isVisaValid = false;
            }
            if (visaExpDate.length < 1) {
                $('#errVisaDetails_VisaExpiry-' + count).text("Visa Expiry is mandatory");
                isVisaValid = false;
            }
        }
        count += 1;
    });
    return isVisaValid;
}
$(document).on("change keyup", ".visaType", function () {
    debugger
    var visaTypeId = $(this).attr("id");
    var numberArray = visaTypeId.split("_");
    var visaTypeIdNumber = numberArray[1];
    if ($(this).val().length > 0) {
        $("#errVisaDetails_VisaType-" + visaTypeIdNumber).text("");
    } else {
        $("#errVisaDetails_VisaType-" + visaTypeIdNumber).text("Visa Type is mandatory");
    }
})
$(document).on("change", ".visaExpiry", function () {
    debugger
    var visaExpId = $(this).attr("id");
    var numberArray = visaExpId.split("_");
    var visaExpIdNumber = numberArray[1];
    if ($(this).val().length > 0) {
        $("#errVisaDetails_VisaExpiry-" + visaExpIdNumber).text("");
    } else {
        $("#errVisaDetails_VisaExpiry-" + visaExpIdNumber).text("Visa Expiry is mandatory");
    }
})
$(document).on("change", ".visaIssuedPlace", function () {
    if ($(this).val().length < 1) {
        var visaIssuedPlaceId = $(this).attr("id");
        var numberArray = visaIssuedPlaceId.split("_");
        var visaIssuedPlaceIdNumber = numberArray[1];
        $("#VisaDetails_" + visaIssuedPlaceIdNumber + "__VisaType").val("");
        $("#VisaDetails_" + visaIssuedPlaceIdNumber + "__VisaExpiry").val("");
        $("#errVisaDetails_VisaType-" + visaIssuedPlaceIdNumber).text("");
        $("#errVisaDetails_VisaExpiry-" + visaIssuedPlaceIdNumber).text("");
    }
})
$(document).on("click", ".btnPISubmitSpc", function () {
    debugger;
    var isSave = $(this).attr("isSave");
    var isNumberValid = validEmergencyNumber();
    if (isSave == "true" && isNumberValid) {
        var formdata = new FormData($("#frmPIForm").get(0));
        $.ajax({
            url: "/PersonalInfo/Create",
            type: 'POST',
            cache: false,
            contentType: false,
            processData: false,
            //dataType: "json",
            data: formdata,
            crossDomain: true,
            success: function (success) {
                saveJustNow = true;//declared in initializeMenu.js
                $("#partialSaveModal").modal("show");

            },
            error: function (xhr, status) {
            }
        });
    } else {
        //var isFormValid = $("#frmPIForm").valid();
        //var isClientSideValid = validateForm();
        //var isNumberValid = validEmergencyNumber();
        //if (isFormValid == true && isClientSideValid == true && isNumberValid) {
        $("#frmPIForm").submit();
        //}
    }
});
$(document).on("keyup blur", "#txtEmergencyContact", function () {
    validEmergencyNumber();
})
function validEmergencyNumber() {
    debugger
    var isValid = true;
    var phone = $("#txtmobilenumber").val();
    var emergencyNumber = $("#txtEmergencyContact").val();
    if (phone == emergencyNumber) {
        if (emergencyNumber != "") {
            $("#errEmergency").css("color", "red");
            $("#errEmergency").text("The Mobile & Emergency contact Number cannot be the same");
        }
        isValid = false;
    }
    return isValid;
}
function validateDependentDetails() {
    var isValid = true;
    var SpouseName = $("#SpouseName").val().trim();
    var SpouseBirthDate = $("#SpouseBirthDate").val();
    var SpouseGender = $("#SpouseGender").val();
    var FirstChildName = $("#FirstChildName").val().trim();
    var FirstChildBirthDate = $("#FirstChildBirthDate").val();
    var FirstChildGender = $("#FirstChildGender").val();
    var SecondChildName = $("#SecondChildName").val().trim();
    var SecondChildGender = $("#SecondChildGender").val();
    var SecondChildBirthDate = $("#SecondChildBirthDate").val();
    if (SpouseName.length > 0) {
        if (SpouseBirthDate.length > 0) {
            $("#lblSpouseBirthDate").text("");
        } else {
            isValid = false;
            $("#lblSpouseBirthDate").css("color", "red");
            $("#lblSpouseBirthDate").text("Spouse's date of birth is mandatory");
        }
        if (SpouseGender.length > 0) {
            $("#lblSpouseGender").text("");
        } else {
            isValid = false;
            $("#lblSpouseGender").css("color", "red");
            $("#lblSpouseGender").text("Spouse gender is mandatory");
        }
    }
    if (SpouseGender.length > 0) {
        if (SpouseBirthDate.length > 0) {
            $("#lblSpouseBirthDate").text("");
        } else {
            isValid = false;
            $("#lblSpouseBirthDate").css("color", "red");
            $("#lblSpouseBirthDate").text("Spouse's date of birth is mandatory");
        }
        if (SpouseName.length > 0) {
            $("#lblSpouseName").text("");
        } else {
            isValid = false;
            $("#lblSpouseName").css("color", "red");
            $("#lblSpouseName").text("Spouse name is mandatory");
        }
    }
    if (SpouseBirthDate.length > 0) {
        if (SpouseGender.length > 0) {
            $("#lblSpouseGender").text("");
        } else {
            isValid = false;
            $("#lblSpouseGender").css("color", "red");
            $("#lblSpouseGender").text("Spouse's gender is mandatory");
        }
        if (SpouseName.length > 0) {
            $("#lblSpouseName").text("");
        } else {
            isValid = false;
            $("#lblSpouseName").css("color", "red");
            $("#lblSpouseName").text("Spouse name is mandatory");
        }
    }
    if (FirstChildName.length > 0) {
        if (FirstChildGender.length > 0) {
            $("#lblFirstChildGender").text("");
        } else {
            isValid = false;
            $("#lblFirstChildGender").css("color", "red");
            $("#lblFirstChildGender").text("Child 1 gender is mandatory");
        }
        if (FirstChildBirthDate.length > 0) {
            $("#lblFirstChildBirthDate").text("");
        } else {
            isValid = false;
            $("#lblFirstChildBirthDate").css("color", "red");
            $("#lblFirstChildBirthDate").text("Child 1 date of birth is mandatory");
        }
    }
    if (FirstChildGender.length > 0) {
        if (FirstChildName.length > 0) {
            $("#lblFirstChildName").text("");
        } else {
            isValid = false;
            $("#lblFirstChildName").css("color", "red");
            $("#lblFirstChildName").text("Child 1 name is mandatory");
        }
        if (FirstChildBirthDate.length > 0) {
            $("#lblFirstChildBirthDate").text("");
        } else {
            isValid = false;
            $("#lblFirstChildBirthDate").css("color", "red");
            $("#lblFirstChildBirthDate").text("Child 1 date of birth is mandatory");
        }
    }
    if (FirstChildBirthDate.length > 0) {
        if (FirstChildGender.length > 0) {
            $("#lblFirstChildGender").text("");
        } else {
            isValid = false;
            $("#lblFirstChildGender").css("color", "red");
            $("#lblFirstChildGender").text("Child 1 gender is mandatory");
        }
        if (FirstChildName.length > 0) {
            $("#lblFirstChildName").text("");
        } else {
            isValid = false;
            $("#lblFirstChildName").css("color", "red");
            $("#lblFirstChildName").text("Child 1 name is mandatory");
        }
    }
    if (SecondChildName.length > 0) {
        if (SecondChildGender.length > 0) {
            $("#lblSecondChildGender").text("");
        } else {
            isValid = false;
            $("#lblSecondChildGender").css("color", "red");
            $("#lblSecondChildGender").text("Child 2 gender is mandatory");
        }
        if (SecondChildBirthDate.length > 0) {
            $("#lblSecondChildBirthDate").text("");
        } else {
            isValid = false;
            $("#lblSecondChildBirthDate").css("color", "red");
            $("#lblSecondChildBirthDate").text("Child 2 date of birth is mandatory");
        }
    }
    if (SecondChildGender.length > 0) {
        if (SecondChildName.length > 0) {
            $("#lblSecondChildName").text("");
        } else {
            isValid = false;
            $("#lblSecondChildName").css("color", "red");
            $("#lblSecondChildName").text("Child 2 name is mandatory");
        }
        if (SecondChildBirthDate.length > 0) {
            $("#lblSecondChildBirthDate").text("");
        } else {
            isValid = false;
            $("#lblSecondChildBirthDate").css("color", "red");
            $("#lblSecondChildBirthDate").text("Child 2 date of birth is mandatory");
        }
    }
    if (SecondChildBirthDate.length > 0) {
        if (SecondChildGender.length > 0) {
            $("#lblSecondChildGender").text("");
        } else {
            isValid = false;
            $("#lblSecondChildGender").css("color", "red");
            $("#lblSecondChildGender").text("Child 2 gender is mandatory");
        }
        if (SecondChildName.length > 0) {
            $("#lblSecondChildName").text("");
        } else {
            isValid = false;
            $("#lblSecondChildName").css("color", "red");
            $("#lblSecondChildName").text("Child 2 name is mandatory");
        }
    }
    var IsSpaceValid = spaceValidationForNames();
    if (!IsSpaceValid) {
        isValid = false;
    }
    return isValid;
}
function spaceValidationForNames() {
    var isValid = true;
    var SpouseNameNoTrim = $("#SpouseName").val();
    var FirstChildNameNoTrim = $("#FirstChildName").val();
    var SecondChildNameNoTrim = $("#SecondChildName").val();
    if (SpouseNameNoTrim.length > 0) {
        if (!SpouseNameNoTrim.replace(/\s/g, '').length > 0) {
            isValid = false;
            $("#lblSpouseName").css("color", "red");
            $("#lblSpouseName").text("Spouse name is mandatory");
        }
    }
    if (FirstChildNameNoTrim.length > 0) {
        if (!FirstChildNameNoTrim.replace(/\s/g, '').length > 0) {
            isValid = false;
            $("#lblFirstChildName").css("color", "red");
            $("#lblFirstChildName").text("Child 1 gender is mandatory");
        }
    }
    if (SecondChildNameNoTrim.length > 0) {
        if (!SecondChildNameNoTrim.replace(/\s/g, '').length > 0) {
            isValid = false;
            $("#lblSecondChildName").css("color", "red");
            $("#lblSecondChildName").text("Child 2 gender is mandatory");
        }
    }
    return isValid;
}
function makeSpouceFieldRequired() {
    $("#reqSpouceDob").addClass("required");
    $("#reqSpouceGender").addClass("required");
    $("#reqSpouceName").addClass("required");
}
function makeChild1FieldRequired() {
    $("#reqChild1Name").addClass("required");
    $("#reqChild1Gender").addClass("required");
    $("#reqChild1Dob").addClass("required");
}
function makeChild2FieldRequired() {
    $("#reqChild2Name").addClass("required");
    $("#reqChild2Gender").addClass("required");
    $("#reqChild2Dob").addClass("required");
}
function removeSpouceFieldData() {
    $("#reqSpouceDob").removeClass("required");
    $("#reqSpouceGender").removeClass("required");
    $("#reqSpouceName").removeClass("required");
    $("#lblSpouseBirthDate").text("");
    $("#lblSpouseGender").text("");
    $("#lblSpouseName").text("");
    $("#SpouseBirthDate").val("");
    $("#SpouseGender").val("");
    $("#SpouseName").val("");
}
function removeChild1FieldData() {
    $("#reqChild1Name").removeClass("required");
    $("#reqChild1Gender").removeClass("required");
    $("#reqChild1Dob").removeClass("required");
    $("#lblFirstChildName").text("");
    $("#lblFirstChildGender").text("");
    $("#lblFirstChildBirthDate").text("");
    $("#FirstChildName").val("");
    $("#FirstChildGender").val("");
    $("#FirstChildBirthDate").val("");
}
function removeChild2FieldData() {
    $("#reqChild2Name").removeClass("required");
    $("#reqChild2Gender").removeClass("required");
    $("#reqChild2Dob").removeClass("required");
    $("#lblSecondChildName").text("");
    $("#lblSecondChildGender").text("");
    $("#lblSecondChildBirthDate").text("");
    $("#SecondChildName").val("");
    $("#SecondChildGender").val("");
    $("#SecondChildBirthDate").val("");
}
$(document).on("keyup", "#SpouseName", function () {
    if ($(this).val().length > 0) {
        makeSpouceFieldRequired();
    } else {
        removeSpouceFieldData();
    }
})
$(document).on("change", "#SpouseGender", function () {
    if ($(this).val().length > 0) {
        $("#lblSpouseGender").text("");
        makeSpouceFieldRequired();
    } else {
        removeSpouceFieldData();
    }
})
$(document).on("change", "#SpouseBirthDate", function () {
    if ($(this).val().length > 0) {
        makeSpouceFieldRequired();
    } else {
        removeSpouceFieldData();
    }
})
$(document).on("keyup", "#FirstChildName", function () {
    if ($(this).val().length > 0) {
        makeChild1FieldRequired();
    } else {
        removeChild1FieldData();
    }
})
$(document).on("change", "#FirstChildGender", function () {
    if ($(this).val().length > 0) {
        $("#lblFirstChildGender").text("");
        makeChild1FieldRequired();
    } else {
        removeChild1FieldData();
    }
})
$(document).on("change", "#FirstChildBirthDate", function () {
    if ($(this).val().length > 0) {
        makeChild1FieldRequired();
    } else {
        removeChild1FieldData();
    }
})
$(document).on("keyup", "#SecondChildName", function () {
    if ($(this).val().length > 0) {
        makeChild2FieldRequired();
    } else {
        removeChild2FieldData();
    }
})
$(document).on("change", "#SecondChildGender", function () {
    if ($(this).val().length > 0) {
        $("#lblSecondChildGender").text("");
        makeChild2FieldRequired();
    } else {
        removeChild2FieldData();
    }
})
$(document).on("change", "#SecondChildBirthDate", function () {
    if ($(this).val().length > 0) {
        makeChild2FieldRequired();
    } else {
        removeChild2FieldData();
    }
})
function IdentifierValidation() {
    debugger;
    var IdentifierNumberVal = $('#ddlIdentifierNumber').val();

    var IdentifierType = $('#ddlIdentifierType').val();

    var isValid = true;

    var pattern = '';

    var ErrText = "";

    if (IdentifierType == "Social Security Number (SSN) - USA") {


        pattern = /^(?!666|000|9\d{2})\d{3}-(?!00)\d{2}-(?!0{4})\d{4}$/;

        var ErrText = "Please Enter Valid SSN Number";

    } else if (IdentifierType == "Employer Identification Number (EIN) - USA") {

        pattern = /^\d{2}\-?\d{7}$/;

        var ErrText = "Please Enter Valid EIN Number";

    } else if (IdentifierType == "Social Insurance Number (SIN) - CANADA") {

        pattern = /^(\d{3}-\d{3}-\d{3})|(\d{9})$/;

        var ErrText = "Please Enter Valid SIN Number";

    } else if (IdentifierType == "Indivdual Taxpayer Identification Number (ITIN) - USA") {

        pattern = /^(9\d{2})([ \-]?)([7]\d|8[0-8])([ \-]?)(\d{4})$/;

        var ErrText = "Please Enter Valid ITIN Number";

    } else if (IdentifierType == "CURP") {

        pattern = /^([a-zA-Z0-9]){17}$/;

        var ErrText = "Please Enter Valid National Identifier Number";

    } else if (IdentifierType == "RFC") {

        pattern = /^([a-zA-Z0-9]){11}$/;

        var ErrText = "Please Enter Valid National Identifier Number";

    } else if (IdentifierType == "Instituto Nacional Electoral (INE)") {

        pattern = /^([a-zA-Z0-9]){18}$/;

        var ErrText = "Please Enter Valid National Identifier Number";

    }
    else if (IdentifierType == "Driver's License") {

        pattern = /^[a-zA-Z0-9-]+$/;

        var ErrText = "Please Enter Valid Identification Document Number";
    }
    else if (IdentifierType == "Passport") {

        pattern = /^[a-zA-Z0-9]+$/;

        var ErrText = "Please Enter Valid Identification Document Number";
    }
    else if (IdentifierType == "PR Card") {

        pattern = /^[a-zA-Z]{2}(?:\d{7}|\d{10})$/;

        var ErrText = "Please Enter Valid Identification Document Number";
    }
    else if (IdentifierType == "Id") {

        pattern = /^[a-zA-Z0-9]+$/;

        var ErrText = "Please Enter Valid Identification Document Number";
    }


    if (pattern != '' && IdentifierType != 'National Identifier – (Others)' && IdentifierType != '') {

        if (pattern.test(IdentifierNumberVal)) {

            $("#lblidentifierNumber").text("");

        }

        else {

            isValid = false;

            $("#lblidentifierNumber").css("color", "red");

            $("#lblidentifierNumber").text(ErrText);

        }

    }

    return isValid

}
$("input:file").change(function () {
    debugger
    $(this).next().text('');
    $("#frmValidationMsg").text("");
    if ($(this).hasClass("extensionchek")) {
        //$(this).next().text("");
        var files = $(this)[0].files;
        if (files.length > 0) {
            for (var i = 0; i < files.length; i++) {
                //var ext = $(this).val().split('.').pop().toLowerCase();
                var ext = files[i].name.split('.').pop().toLowerCase();
                if ($.inArray(ext, ['pdf', 'doc', 'docx', 'png', 'jpg', 'jpeg']) == -1) {
                    isRequiredFlag = false;
                    if (isRequiredFlag == false) {

                        $(this).next().text("Please upload valid file types");
                    }
                }
            }
        }

    }

})
    

//$(document).ready(function () {
//    debugger;
//    if ($("#SpouseName").val().length > 0 || $("#SpouseGender").val().length > 0 || $("#SpouseBirthDate").val().length > 0) {
//        makeSpouceFieldRequired();
//    }
//    if ($("#FirstChildName").val().length > 0 || $("#FirstChildGender").val().length > 0 || $("#FirstChildBirthDate").val().length > 0) {
//        makeChild1FieldRequired();
//    }
//    if ($("#SecondChildName").val().length > 0 || $("#SecondChildGender").val().length > 0 || $("#SecondChildBirthDate").val().length > 0) {
//        makeChild2FieldRequired();
//    }

//})