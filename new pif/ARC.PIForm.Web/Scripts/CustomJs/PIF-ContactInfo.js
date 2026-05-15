
$("input:file").change(function () {
    debugger
    $(this).next().text('');
    $("#frmValidationMsg").text("");
    if ($(this).hasClass("extensioncheck")) {
        //$(this).next().text("");
        var files = $(this)[0].files;
        if (files.length > 0) {
            for (var i = 0; i < files.length; i++) {
                //var ext = $(this).val().split('.').pop().toLowerCase();
                var fileName = files[i].name;
                if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                    isRequiredFlag = false;
                    $(this).next().text("File name should not contain special character.");
                }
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
    if ($(this).hasClass("extensionphotocheck")) {
        //$(this).next().text("");
        var files = $(this)[0].files;
        if (files.length > 0) {
            for (var i = 0; i < files.length; i++) {
                //var ext = $(this).val().split('.').pop().toLowerCase();
                var fileName = files[i].name;
                if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                    isRequiredFlag = false;
                    $(this).next().text("File name should not contain special character.");
                }
                var ext = files[i].name.split('.').pop().toLowerCase();
                if ($.inArray(ext, ['png', 'jpg', 'jpeg']) == -1) {
                    isRequiredFlag = false;
                    if (isRequiredFlag == false) {

                        $(this).next().text("Please upload valid file types");
                    }
                }
            }
        }
    }
    if ($(this).hasClass("PhotoPixelCheck")) {
        debugger
        var currentObj = $(this);
        var minHeight = 540;
        var minWidth = 360;
        var files = $(this)[0].files;
        if (files.length > 0) {
            for (var i = 0; i < files.length; i++) {
                //var height = files[i].naturalWidth;
                var ext = files[i].name.split('.').pop().toLowerCase();
                if ($.inArray(ext, ['pdf', 'doc', 'docx']) == -1) {

                    var reader = new FileReader();
                    reader.readAsDataURL(files[i]);
                    reader.onload = function (e) {
                        debugger;
                        var image = new Image();
                        image.src = e.target.result;
                        image.onload = function () {
                            debugger;
                            var height = this.naturalHeight;
                            var width = this.naturalWidth;
                            if (height < minHeight || width < minWidth) {
                                currentObj.attr("isValid", false);
                                currentObj.next().text("Please upload picture with greater than 360 X 540 pixels");
                            }
                            else if (files[0].size < 20000) {
                                currentObj.attr("isValid", false);
                                currentObj.next().text("Please upload picture with greater than 20KB");
                            }
                            else {
                                currentObj.attr("isValid", true);
                            }
                        }

                    }
                }
            }
        }

    }
});
$(document).on("click", ".btnContactSubmit", function () {
    var isRequiredFlag = true;
    pixelNotValidCount = 0;
    $("#frmContactInfo input").each(function () {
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
            var pixelValid = $(this).attr('isValid');
            if (pixelValid == "false") {
                pixelNotValidCount = pixelNotValidCount + 1;
            }
        }
    });
    var isSave = $(this).attr("isSave");
    //var isNumberValid = validEmergencyNumber();
    if (isSave == "true" && isRequiredFlag && pixelNotValidCount == 0) {
        if ($("#frmContactInfo").valid()) { 
        $.showLoading({ "name": "circle-fade" });
        $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
        var formdata = new FormData($("#frmContactInfo").get(0));
        $.ajax({
            url: "/ContactInfo/Create",
            type: 'POST',
            cache: false,
            contentType: false,
            processData: false,
            //dataType: "json",
            data: formdata,
            crossDomain: true,
            success: function (success) {
                $("#partialSaveModal").modal("show");
                $.hideLoading({ "name": "circle-fade" });
                saveJustNow = true;//declared in initializMenu.js
                $("#_loadingText").remove();
            },
            error: function (xhr, status) {
            }
            });
        }
    } else {
        debugger;
        var isFormValid = $("#frmContactInfo").valid();
        var isClientSideValid = validateForm();
        //var isNumberValid = validEmergencyNumber();
        if (isFormValid == true && isClientSideValid == true && isRequiredFlag && pixelNotValidCount == 0) {
            $("#btnNavNext").attr("disabled", true);
            saveJustNow = true;//declared in initializMenu.js
            $("#frmContactInfo").submit();
        }
    }
});


function validateForm() {
    var isValid = true;
    if ($.trim($("#txtCurrentAddress").val()) == "") {
        $("#txtCurrentAddress").next("span").addClass("field-validation-error");
        $("#txtCurrentAddress").next("span").text("Address is mandatory");
        isValid = false;
    }
    // for mega drive
    //if ($.trim($("#txtPermanentAddress").val()) == "") {
    //    $("#txtPermanentAddress").next("span").addClass("field-validation-error");
    //    $("#txtPermanentAddress").next("span").text("Address is mandatory");
    //    isValid = false;
    //}
    return isValid;
}
$(document).on("keyup blur", "#txtEmergency", function () {
    validEmergencyNumber();
})
function validEmergencyNumber() {
    debugger
    var isValid = true;
    var phone = $("#txtmobilenumber").val();
    var emergencyNumber = $("#txtEmergency").val();
    if (phone == emergencyNumber) {
        if (emergencyNumber != "") {
            $("#errEmergency").css("color", "red");
            $("#errEmergency").text("The Mobile & Emergency contact Number cannot be the same");
        }
        isValid = false;
    }
    return isValid;

}


$("#txtCurrentAddress").on("keyup", function () {
    if ($.trim($("#txtCurrentAddress").val()) == "") {
        $("#txtCurrentAddress").next("span").addClass("field-validation-error");
        $("#txtCurrentAddress").next("span").text("Address is mandatory");

    }
    else {
        $("#txtCurrentAddress").next("span").removeClass("field-validation-error");
        $("#txtCurrentAddress").next("span").text("");
    }
});

$(function () {
    ContactInfo();
});

$('.contactinfo').change(function () {
    ContactInfo();
});


function ContactInfo() {

    if ($('input[name=Shipment]:checked').val() == 1) {
        $("#Shipmen").hide();
        $("#Shipme").hide();
    } else if ($('input[name=Shipment]:checked').val() == 0) {
        $("#Shipmen").show();
        $("#Shipme").show();
    }
}
