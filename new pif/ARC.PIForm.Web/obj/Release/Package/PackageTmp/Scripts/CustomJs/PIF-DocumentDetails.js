//var isRequiredFlag = true;
$(document).ready(function () {
    var pixelNotValidCount = 0;
    $("input:file").change(function () {
        debugger;
        $(this).next().text('');
        $("#frmValidationMsg").text("");
        if ($(this).hasClass("extensioncheck")) {
            //$(this).next().text("");
            var files = $(this)[0].files;
            if (files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    //var ext = $(this).val().split('.').pop().toLowerCase();
                    //var spcAttr = $(this).attr('specialAttr');
                    var fileName = files[i].name;
                    //var newfileName = files[i].name + '_' + spcAttr;
                    if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                        isRequiredFlag = false;
                        $(this).next().text("File name should not contain special character.");
                    }
                    var ext = files[i].name.split('.').pop().toLowerCase();
                    if ($.inArray(ext, ['pdf', 'doc', 'docx', 'png', 'jpg', 'jpeg']) == -1) {
                        isRequiredFlag = false;
                        if (isRequiredFlag == false) {

                            $(this).next().text("Please upload valid file types");
                            $("#btnNavPrevious").attr("disabled", true);
                        }
                    }
                }
                var newFileName = fileName.replace("")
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
                            var image = new Image();
                            image.src = e.target.result;
                            image.onload = function () {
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
                    } else {
                        currentObj.attr("isValid", true);
                    }
                }
            }

        }
        if ($(this).hasClass("PhotoPixel120")) {

            var currentObj = $(this);
            var minHeight = 120;
            var minWidth = 120;
            var files = $(this)[0].files;
            if (files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    //var height = files[i].naturalWidth;
                    var ext = files[i].name.split('.').pop().toLowerCase();
                    if ($.inArray(ext, ['pdf', 'doc', 'docx']) == -1) {

                        var reader = new FileReader();
                        reader.readAsDataURL(files[i]);
                        reader.onload = function (e) {
                            var image = new Image();
                            image.src = e.target.result;
                            image.onload = function () {
                                var height = this.naturalHeight;
                                var width = this.naturalWidth;
                                if (height < minHeight || width < minWidth) {
                                    currentObj.attr("isValid", false);
                                    currentObj.next().text("Please upload picture 120 X 120 pixels");
                                }
                                else {
                                    currentObj.attr("isValid", true);
                                }
                            }

                        }
                    } else {
                        currentObj.attr("isValid", false);
                    }
                }
            }

        }
    });

    $(document).on("click", ".documentsubmit", function () {
        debugger;
        var isRequiredFlag = true; var hasAtleastOneFile = false;
        pixelNotValidCount = 0;
        $("#SaveDocumnetDetails input").each(function () {

            if ($(this).hasClass("extensioncheck")) {
                //$(this).next().text("");
                var spId = $(this).attr("spid");
                console.log(spId);
                var files = $(this)[0].files;
                if (files.length > 0) {
                    hasAtleastOneFile = true;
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
                                $("#btnNavPrevious").attr("disabled", true);
                            }
                        }
                    }
                }

            }

            if ($(this).hasClass("extensionphotocheck")) {
                var files = $(this)[0].files;
                if (files.length > 0) {
                    hasAtleastOneFile = true;
                    for (var i = 0; i < files.length; i++) {
                        //var ext = $(this).val().split('.').pop().toLowerCase();
                        var fileName = files[i].name;
                        if (fileName.indexOf('&') >= 0 || fileName.indexOf('#') >= 0 || fileName.indexOf('%') >= 0 || fileName.indexOf('*') >= 0 || fileName.indexOf(':') >= 0 || fileName.indexOf('<') >= 0 || fileName.indexOf('>') >= 0 || fileName.indexOf('?') >= 0 || fileName.indexOf('/') >= 0 || fileName.indexOf('|') >= 0) {
                            isRequiredFlag = false;
                            $(this).next().text("File name should not contain special character");
                        }
                        var ext = files[i].name.split('.').pop().toLowerCase();
                        if ($.inArray(ext, ['png', 'jpg', 'jpeg']) == -1) {
                            isRequiredFlag = false;
                            if (isRequiredFlag == false) {
                                $(this).next().text("Please upload .jpeg or .jpg or .png files only");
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
            if ($(this).hasClass("PhotoPixel120")) {

                var pixelValid = $(this).attr('isValid');
                if (pixelValid == "false") {
                    pixelNotValidCount = pixelNotValidCount + 1;
                }
            }
        });
            if (isRequiredFlag && pixelNotValidCount == 0) {
                if ($("#SaveDocumnetDetails").valid()) {
                    $("html, body").animate({ scrollTop: 0 }, "slow");
                    $.showLoading({ "name": "circle-fade" });
                    $("#_loading").after("<div id='_loadingText'>Please wait ...</div>");
                    $("#btnNavNext").attr("disabled", true);
                    $("#SaveDocumnetDetails").submit();
                    saveJustNow = true;//declared in initializMenu.js
                }
            }


        $("#pif-menu li a").click(function () {
            debugger;
            var links = ['Educational Details', 'Previous Employment Details', 'References', 'review'];
            navLink = $(this).attr("nav-link");
            formId = $('form').attr('id');
            //Note:serialization doesnt consider disabled fields hence we are temporarily enabling and re-disabling the disabled input fields.
            var myform = $('#' + formId);
            // Find disabled inputs, and remove the "disabled" attribute
            var disabled = myform.find(':input:disabled').removeAttr('disabled');

            //var hidden = myform.find(':hidden'); // Select all hidden elements
            //hidden.show();                      // Show them

            // serialize the form
            newState = myform.serialize();
            // re-disabled the set of inputs that you previously enabled
            disabled.attr('disabled', 'disabled');

            //hidden.hide();                      // Hide them again

            if (saveJustNow === true) {
                oldState = newState;
            }

            var statechange = oldState != newState ? true : false;

            if ($.inArray($.trim($("#pif-menu li.active a").text()), links) !== -1 || ((pageFocus === false || saveJustNow === false) && statechange === false)) {
                window.location.href = navLink;
            } else {
                $("#navigation-modal").modal();
            }
            $("#btnNavPrevious").click(function () {
                $("#nagvigateUrl").val($("#pif-menu li.active").prev("li").find("a").attr("nav-link"));
            });
        });
    });

    $(document).on("click", ".fileitem", function () {
        $.ajax({
            url: '/DocumentDetails/DownloadFile/',
            type: 'GET',
            success: function (result) {
                var resultView = "success";
            },
        });
    });
});
function getWriteupsDetails(cadidateId) {
    debugger
    AjaxCall.init("/DocumentDetails/CreateWriteupForm", { candidateId: cadidateId });
    var data = AjaxCall.getData();
    $("#WriteUpForm-modal").html(data);
    $("#WriteUpForm-modal").modal();
}
$("#LOAValidate").on('change', function () {
    if ($("#LOAValidate").val() != "") {
        $("#LOAValidationMsg").text("");
    }

})
function employmentDocuments(CandidateEmploymentDetailsId) {
    debugger
    AjaxCall.init("/DocumentDetails/UploadEmploymentDocuments", { CandidateEmploymentDetailsId: CandidateEmploymentDetailsId });
    var data = AjaxCall.getData();
    $("#EmploymentDocuments-modal").html(data);
    $("#EmploymentDocuments-modal").modal();
}
$(function () {
    DocumentDetails();
});

$('.documentdetails').change(function () {
    DocumentDetails();
});


function DocumentDetails() {

    if ($('input[name=Infonavit]:checked').val() == 1) {
        $("#Info").show();
        $("#InfonavitFiles").show();
        $("#info").show();
        $("#Infonav").hide();
    } else {
        $("#InfonavitFiles").hide();
        $("#info").hide();
        $("#Info").hide();
        $("#Infonav").show();
    }


    if ($('input[name=VisaForm]:checked').val() == 1) {
        $("#Visa1").show();
        $("#vis").show();
        $("#viss").hide();
        $("#Vis").show();
    }
    else {
        $("#Visa1").hide();
        $("#viss").show();
        $("#vis").hide();
        $("#Vis").hide();
    }

    if ($('input[name=I94]:checked').val() == 1) {
        $("#I_94").show();
        $("#I99").show();
        $("#I9").hide();
        $("#i9").show();
    }
    else {
        $("#I_94").hide();
        $("#I99").hide();
        $("#I9").show();
        $("#i9").hide();
    }

    if ($('input[name=StateTax]:checked').val() == 1) {
        $("#tax").show();
        $("#state").show();
        $("#stat").hide();
        $("#State").show();
    }
    else {
        $("#tax").hide();
        $("#state").hide();
        $("#stat").show();
        $("#State").hide();
    }
    if ($('input[name=CandidateType]:checked').val() == 'Employee') {
        $("#divSSN1").show();
        $("#divSSN").show();
        $("#divvisa").show();
        $("#divvisa1").show();
        $("#divi9").show();
        $("#divi91").show();
        $("#divstate").show();
        $("#divstate1").show();
        $("#divw4").show();
        $("#divdirect").show();
        $("#divsign").show();
        $("#divemp").show();
        $("#IndCon").hide();
    }
    else if ($('input[name=CandidateType]:checked').val() == '1099')
    {
        $("#divSSN1").hide();
        $("#divSSN").hide();
        $("#divvisa").hide();
        $("#divvisa1").hide();
        $("#divi9").hide();
        $("#divi91").hide();
        $("#divstate").hide();
        $("#divstate1").hide();
        $("#divw4").hide();
        $("#divdirect").hide();
        $("#divsign").hide();
        $("#divemp").hide();
        $("#IndCon").show();
    }
    else
    {
        $("#divSSN1").hide();
        $("#divSSN").hide();
        $("#divvisa").hide();
        $("#divvisa1").hide();
        $("#divi9").hide();
        $("#divi91").hide();
        $("#divstate").hide();
        $("#divstate1").hide();
        $("#divw4").hide();
        $("#divdirect").hide();
        $("#divsign").hide();
        $("#divemp").hide();
        $("#IndCon").hide();
    }

    if ($('input[name=ssn]:checked').val() == 1) {
        $("#ssn2").show();
        $("#ssn35").show();
        $("#ssn3").hide();
        $("#Ssn").show();
        $("#Ssn45").show();
    }
    else {
        $("#ssn2").hide();
        $("#ssn35").hide();
        $("#ssn3").show();
        $("#Ssn").hide();
        $("#Ssn45").hide();
    }
}

