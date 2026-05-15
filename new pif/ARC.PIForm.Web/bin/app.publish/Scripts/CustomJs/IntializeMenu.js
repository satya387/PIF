debugger;
var navLink = "";
var pageFocus = false;
var formId = $('form').attr('id');

//handling some exceptions/cleaning some data before form serialization.
if ($('form[action="/PersonalInfo/Create"]').length > 0) {
    if ($("#ddlHighestQualification").val() != "Others") {
        $("#txtOtherQualification").val("");
        $("#errOtherQualification").text("");
    } 
}

var oldState = $('#' + formId).serialize();
var newState = $('#' + formId).serialize();
var saveJustNow = false;

var defaultSettings = function () {
    var setMenu = function () {
    };

    return {
        setMenu: setMenu
    }
};

$(document).ready(function () {
    window.history.forward();

    // detecting page changes - start
    //$(document).on("keyup", "input", function () {
    //    pageFocus = true;
    //});

    //$(document).on("focus", "input", function () {
    //    pageFocus = true;
    //});

    //$(document).on("change", "select", function () {
    //    pageFocus = true;
    //});

    //$(document).on("keyup", "textarea", function () {
    //    pageFocus = true;
    //});

    //$(document).on("click", ".action-btn", function () {
    //    pageFocus = true;
    //});

    //$(document).on("click", "#btnAddMoreAddress", function () {
    //    pageFocus = true;
    //});

    //$(document).on("change", ".rbAdditionDetails", function () {
    //    pageFocus = true;
    //});

    $(document).on("change", "input:file", function () {
        pageFocus = true;
        saveJustNow = false;
    });

    // detecting page changes - end

    $("#pif-menu li a").click(function () {
        debugger;
        var links = ['Educational Details', 'Previous Employment Details', 'References', 'review'];
        navLink = $(this).attr("nav-link");
        formId = $('form').attr('id');
        //Note:serialization doesnt consider disabled fields hence we are temporarily enabling and re-disabling the disabled input fields.
        var myform = $('#'+formId);
        // Find disabled inputs, and remove the "disabled" attribute
        var disabled = myform.find(':input:disabled').removeAttr('disabled');

        //var hidden = myform.find(':hidden'); // Select all hidden elements
        //hidden.show();                      // Show them

        // serialize the form
        newState = myform.serialize();
        // re-disabled the set of inputs that you previously enabled
        disabled.attr('disabled', 'disabled');

        //hidden.hide();                      // Hide them again

        if (saveJustNow===true) {
            oldState = newState;
        }
        
        var statechange = oldState != newState ? true : false;

        if ($.inArray($.trim($("#pif-menu li.active a").text()), links) !== -1 || ((pageFocus === false||saveJustNow === true) && statechange === false)) {
            window.location.href = navLink;
        } else {
            $("#navigation-modal").modal();
        }
    });

    $("#btnNavNext").click(function () {
        $("#nagvigateUrl").val($("#pif-menu li.active").next("li").find("a").attr("nav-link"));
    });
    $("#btnNavPrevious").click(function () {
        $("#nagvigateUrl").val($("#pif-menu li.active").prev("li").find("a").attr("nav-link"));
    });

    $.ajax({

        url: '/Home/GetMenu',
        type: 'GET',
        success: function (result) {
            buildMenu(result);
        },
        error: function (error) {
            $(that).remove();
            DisplayError(error.statusText);
        }
    });

    buildMenu = function (result) {
        if (!result.DisplayEmploymentTab) {
            $('#prvEmpMsgId').text("");
        }
        else {
            if ($('#prvEmpMsgId').length > 0) {
                if (result.AccountId === 8) {
                    $('#prvEmpMsgId').text(result.NoOfEmployment + " " + "years");
                } else {
                    $('#prvEmpMsgId').text(result.NoOfEmployment + " " + "employer");
                }
            }
        }

        if (!result.DisplayReferenceTab) {
            debugger;
            $('#spanPrvRefId').text('');
            //$('#linkReference').remove();
        }
        else {
            if ($('#spanPrvRefId').length > 0) {
                $('#spanPrvRefId').text(result.NoOfReference);
            }
        }

        if (!result.DisplayAddressButton) {
            $('#btnAddMoreAddress').remove();
        } else {
            if ($('#spanAddressNumberOfYears').length > 0) {
                if ($('.otherAddress').length > 0) {
                    $('#otherAddress').show();
                }
                $('#spanAddressNumberOfYears').text(result.NumberOfAddresses);
            }
        }

    };


});

function navigatetoURL() {
    window.location.href = navLink;
}

