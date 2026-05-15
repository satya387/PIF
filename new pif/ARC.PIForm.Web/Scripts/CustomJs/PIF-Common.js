
$(document).ready(function () {
    debugger
    loadDefaultScripts();
    showResponseMessage();
    loadDefaults();
    $(".datepicker").attr('readonly', 'readonly');   
    $(".datepicker").css("background-color", "#ffff")
    $(document).on("click", ".btn-submit", function () { window.scrollTo(0, 0); });
    $(document).on("click", ".accordion .panel-title", function () {
        var accordion = $(this).parent(".accordion");

        if (accordion.next().css('max-height') != '0px') {
            $(this).removeClass("active");
            accordion.next().css('max-height', '0px');
        } else {
            $(this).addClass("active");
            accordion.next().css('max-height', accordion.next().prop("scrollHeight"));
        }
    });

    $(document).on("keypress", ".datepicker", function () {
        return false;
    });

    $(document).on("change", ".datepicker", function () {
        $(this).next("span").text("");
    });

    $("#ddlMaritalStatus").change(function () {
        if (this.value === "Married") {
            $(".dependents").show();
        } else {
            $(".dependents").hide();
        }
    });


    $(document).on("change", "#chkCheckCurrentAddress", function () {
        if ($(this).is(":checked")) {
            $("#txtPermanentAddress").val($("#txtCurrentAddress").val());
            $("#txtPermanentLandmark").val($("#txtCurrentLandmark").val());
            $("#txtPermanentCity").val($("#txtCurrentCity").val());
            $("#txtPermanentSate").val($("#txtCurrentState").val());
            $("#txtPermanentCountry").val($("#txtCurrentCountry").val());
            $("#txtPermanentPincode").val($("#txtCurrentPincode").val());
            $("#txtPAStartDate").val($("#txtCAStartDate").val());
            $("#txtPAEndDate").val($("#txtCAEndDate").val());
            $("#txtPermanentSate").val($("#txtCurrentState").val());

            $("#txtPermanentAddress").attr("readonly", true);
            $("#txtPermanentLandmark").attr("readonly", true);
            $("#txtPermanentCity").attr("readonly", true);
            $("#txtPermanentSate").attr("readonly", true);
            $("#txtPermanentCountry").attr("readonly", true);
            $("#txtPermanentPincode").attr("readonly", true);
            $("#txtPAStartDate").attr("readonly", true);
            $("#txtPAEndDate").attr("readonly", true);
            $("#txtPAStartDate").removeClass('PAStartDate');
            $("#txtPAEndDate").removeClass('PAEndDate ');

        } else {
            $("#txtPermanentAddress").attr("readonly", false);
            $("#txtPermanentLandmark").attr("readonly", false);
            $("#txtPermanentCity").attr("readonly", false);
            $("#txtPermanentSate").attr("readonly", false);
            $("#txtPermanentCountry").attr("readonly", false);
            $("#txtPermanentPincode").attr("readonly", false);
            $("#txtPAStartDate").attr("readonly", false);
            $("#txtPAEndDate").attr("readonly", false);
            $("#txtPAStartDate").addClass('PAStartDate');
            $("#txtPAEndDate").addClass('PAEndDate ');
        }

        $("#txtPermanentAddress").next("span").text('');
        $("#txtPermanentLandmark").next("span").text('');
        $("#txtPermanentCity").next("span").text('');
        $("#txtPermanentSate").next("span").text('');
        $("#txtPermanentCountry").next("span").text('');
        $("#txtPermanentPincode").next("span").text('');
        $("#txtPAStartDate").next("span").text('');
        $("#txtPAEndDate").next("span").text('');

    });

    $(document).on("keyup", "#txtCurrentAddress", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentAddress").val($(this).val());
            $("#txtPermanentAddress").next("span").text('');
        }
    });

    $(document).on("keyup", "#txtCurrentLandmark", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentLandmark").val($(this).val());
            $("#txtPermanentLandmark").next("span").text('');
        }
    });

    $(document).on("keyup", "#txtCurrentCity", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentCity").val($(this).val());
            $("#txtPermanentCity").next("span").text('');
        }
    });

    $(document).on("keyup", "#txtCurrentState", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentSate").val($(this).val());
            $("#txtPermanentSate").next("span").text('');
        }
    });

    $(document).on("keyup", "#txtCurrentCountry", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentCountry").val($(this).val());
            $("#txtPermanentCountry").next("span").text('');
        }
    });

    $(document).on("keyup", "#txtCurrentPincode", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentPincode").val($(this).val());
            $("#txtPermanentPincode").next("span").text('');
        }
    });
    $('#txtCurrentState').change(function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPermanentSate").val($("#txtCurrentState").val());
        }
    });

    // BGVBGVBGVBGVBGVBGV
    debugger;
    if ($('.allPersonalDetails').length > 0 || $('.allContactInformation').length > 0) {
        
        if (!isBGV) {
            debugger
            //jquery does'nt validate readonly fields

            //In OnBoarding 
            //Step 1:
            //remove validation for Non-Basic Mandatory fields
            //$('.nonBasicMandatoryField').rules("remove","required");
            //$('.nonBasicMandatoryField').rules("remove","required");


            //Making fields readonly
            //Step 2:
            //section wise disabling
            SectionWiseDisable()
        }
        else {
            debugger
            //In BGV          

            //Step 1:
            //Disabling all Basic Mandatory fields
            makeItSeemDisabled('basicMandatoryField')

            //step 2:
            //Add * to nonbasic Mandatory fields
            $('.nonBasicMandatoryField').prev('label').addClass('required')

            //Step 3:
            //section wise disabling
            SectionWiseDisable()

        }
    }

    $('[data-toggle="tooltip"]').tooltip();

});





$(document).on("click", ".deleteOtherAddress", function () {
    $(this).parents(".otherAddress").remove(); // closest used to remove the respective 'tr' in which I have my controls   
    var rowCount = $('.otherAddress').length;
    if (rowCount == 0) {
        $('#otherAddress').hide();
    }
});



var dateFormat = "mm/dd/yy",
  from1 = $(".CAStartDate")
    .datepicker({
        defaultDate: "+1w",
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        onClose: function () {
        }
    })
    .on("change", function () {
        if ($("#chkCheckCurrentAddress").is(":checked")) {
            $("#txtPAStartDate").val($(this).val());
            $("#txtPAStartDate").next("span").text('');
        }
        var tempDate = new Date($(this).val());
        console.log(tempDate);
        tempDate = tempDate.setDate(tempDate.getDate() + 1);
        var toDate = new Date(tempDate);
        to1.datepicker("option", "minDate", toDate);
    }),
  to1 = $(".CAEndDate").datepicker({
      defaultDate: "+1w",
      changeMonth: true,
      changeYear: true,
      yearRange: "-80:+20",
      onClose: function () {
      }
  })
  .on("change", function () {
      if ($("#chkCheckCurrentAddress").is(":checked")) {
          $("#txtPAEndDate").val($(this).val());
          $("#txtPAEndDate").next("span").text('');
      }
      from1.datepicker("option", "maxDate", $(this).val());
  });



var dateFormat = "mm/dd/yy",
  from2 = $(".PAStartDate")
    .datepicker({
        defaultDate: "+1w",
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        onClose: function () {
        }
    })
    .on("change", function () {
        var tempDate = new Date($(this).val());
        console.log(tempDate);
        tempDate = tempDate.setDate(tempDate.getDate() + 1);
        var toDate = new Date(tempDate);
        to2.datepicker("option", "minDate", toDate);
    }),
  to2 = $(".PAEndDate").datepicker({
      defaultDate: "+1w",
      changeMonth: true,
      changeYear: true,
      yearRange: "-80:+20",
      onClose: function () {
      }
  })
  .on("change", function () {
      from2.datepicker("option", "maxDate", $(this).val());
  });

function loadOtherAddressDatePickers() {

    var dateFormat = "mm/dd/yy",
  from3 = $(".OAStartDate")
    .datepicker({
        defaultDate: "+1w",
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        onClose: function () {
        }
    })
    .on("change", function () {
        to3.datepicker("option", "minDate", $(this).val());
    }),
  to3 = $(".OAEndDate").datepicker({
      defaultDate: "+1w",
      changeMonth: true,
      changeYear: true,
      yearRange: "-80:+20",
      onClose: function () {
      }
  })
  .on("change", function () {
      from3.datepicker("option", "maxDate", $(this).val());
  });
}



$(document).on("click", "#btnAddMoreAddress", function () {
    var rowCount = $('.otherAddress').length;
    $('#otherAddress').show();
    if ($('#otherAddress').css('display') === 'none') {
        $('#otherAddress').show();
    } else {

        AjaxCall.init("/ContactInfo/AddOtherAddress", { "addressIndex": rowCount });
        var result = AjaxCall.getData();
        $("#otherAddress").append(result);

    }
    loadDefaultScripts();
});

$(document).ready(function () {
    $(document).on("click", ".classAddVisa", function () { //
        debugger
        AjaxCall.init('/Piform/GetCountryList');
        var countryList = AjaxCall.getData();
        var rowCount = $('.data-visadetails').length;
        var visadetails = '<tr class="data-visadetails" id="visa-' + rowCount + '">\
                            <td><input type="hidden" name="VisaDetails.Index" value="' + rowCount + '" />\
                                <select name="VisaDetails[' + rowCount + '].VisaIssuedToPlace" id = "VisaDetails_' + rowCount + '__VisaIssuedToPlace" class="form-control visaIssuedPlace" ></select>\
                                <span class="field-validation-valid" data-valmsg-for="VisaDetails[' + rowCount + '].VisaIssuedToPlace" data-valmsg-replace="true"></span>\
                                <span id="errVisaDetails_VisaIssuedToPlace-'+rowCount+'" style="color: red; padding-left: 2px;"></span>\
                            </td>\
                            <td>\
                                <input type="text" name="VisaDetails[' + rowCount + '].VisaType" id = "VisaDetails_' + rowCount + '__VisaType" class="form-control visaType" />\
                                <span class="field-validation-valid" data-valmsg-for="VisaDetails[' + rowCount + '].VisaType" data-valmsg-replace="true"></span>\
                                <span id="errVisaDetails_VisaType-' + rowCount + '" style="color: red; padding-left: 2px;"></span>\
                            </td>\
                            <td>\
                                <input type="text" name="VisaDetails[' + rowCount + '].VisaExpiry" id = "VisaDetails_' + rowCount + '__VisaExpiry" class="form-control forwarddatespicker  datepicker visaExpiry" />\
                                <span class="field-validation-valid" data-valmsg-for="VisaDetails[' + rowCount + '].VisaExpiry" data-valmsg-replace="true"></span>\
                                <span id="errVisaDetails_VisaExpiry-' + rowCount + '" style="color: red; padding-left: 2px;"></span>\
                            </td>\
                            <td>\
                                  <a href=" javascript:void(0)" class="classAddVisa action-btn" title="add visa details">\
                                        <i class="glyphicon glyphicon-plus"></i>\
                                    </a>\
                                    <a href="javascript:void(0)" class="deleteVisa action-btn" title="delete visa details" visaid="' + rowCount + '">\
                                            <i class="glyphicon glyphicon-remove" ></i>\
                                    </a>\
                            </td>\
                        </tr>';
        $('#visaTable').append(visadetails); // Adding these controls to Main table class 
        $("<option></option>").val("").html('Select').appendTo('#VisaDetails_' + rowCount + '__VisaIssuedToPlace');
        $.each(countryList, function (val, text) {
            $("<option></option>").val(text).html(text).appendTo('#VisaDetails_' + rowCount + '__VisaIssuedToPlace');
        });
        loadDefaultScripts();
    });
});

//var visaDetailsId;
//$(document).on("click", ".deleteVisa", function () {
//    $("#pif-delete-confirm").modal();
//    //visaDetailsId = $(this).attr("visadetailsid");
//});

//$(document).on("click", "#btnDeleteVisaDetails", function () {

//    $(".data-visadetails-" + visaDetailsId + "").remove();
//    $("#pif-delete-confirm").modal('toggle');
//    $('#pif-delete-success').modal();
//})

//$(document).on("click", "#btnDeleteVisaSuccess", function () {
//    $('pif-delete-success').modal();
//});

function loadDefaults() {
    if ($("#ddlMaritalStatus").val() === "Married") {
        $(".dependents").show();
    } else {
        $(".dependents").hide();
    }
}

function loadDefaultScripts() {
    $("input").attr('autocomplete', 'off');
    $("textarea").attr('autocomplete', 'off');
    $(".fulldatespicker").datepicker({
        changeMonth: true, changeYear: true, yearRange: "-80:+20",
        onClose: function () {
        }
    });
    $(".backwarddatespicker").datepicker({
        changeMonth: true, changeYear: true, maxDate: 0, yearRange: "-80:+20",
        onClose: function () {
        }
    });
    $(".forwarddatespicker").datepicker({
        changeMonth: true, changeYear: true, minDate: 0, yearRange: "-80:+20",
        onClose: function () {
        }
    });

    //$(".minimumage").datepicker({
    //    changeMonth: true, changeYear: true, maxDate: '-18yr', yearRange: "-80:-18",
    //    onClose: function () {
    //        $(this).focus();
    //    }
    //});

    //$(".weddingAnneversaryDate").datepicker({
    //    changeMonth: true, changeYear: true, maxDate: '-18yr', yearRange: "-80:-18",
    //    onClose: function () {
    //        $(this).focus();
    //    }
    //});

    $(".spouseDob").datepicker({
        changeMonth: true, changeYear: true, maxDate: '-18yr', yearRange: "-80:-18",
        onClose: function () {
        }
    });

    $(".motherDob").datepicker({
        changeMonth: true, changeYear: true, maxDate: '-30yr', yearRange: "-90:-30",
        onClose: function () {
        }
    });

    $(".fatheDob").datepicker({
        changeMonth: true, changeYear: true, maxDate: '-30yr', yearRange: "-100:-30",
        onClose: function () {
        }
    });
    var dateFormat = "mm/dd/yy",
     from = $(".minimumage")
       .datepicker({
           defaultDate: "+1w",
           changeMonth: true,
           changeYear: true,
           maxDate: '-18yr',
           yearRange: "-80:-18",
           onClose: function () {
           }
       })
       .on("change", function () {
           debugger
           to.datepicker("option", "minDate", $(this).val());
           //$(".motherDob").datepicker("option", "maxDate", $(this).val());
           //$(".fatheDob").datepicker("option", "maxDate", $(this).val());
           $(".motherDob").datepicker("option", "maxDate");
           $(".fatheDob").datepicker("option", "maxDate");
       }),
     to = $(".weddingAnneversaryDate").datepicker({
         defaultDate: "+1w",
         changeMonth: true,
         changeYear: true,
         maxDate: 0,
         yearRange: "-80:+0",
         onClose: function () {
         }
     })
     .on("change", function () {
         var yearDiff = Math.abs(new Date(Date.now() - new Date($(this).val()).getTime()).getUTCFullYear() - 1970);
         if (yearDiff >= 18) {
             from.datepicker("option", "maxDate", $(this).val());
         } else {
             from.datepicker("option", "maxDate", "-18yr");
         }
     });

    if ($(".weddingAnneversaryDate").val() != "" && $(".weddingAnneversaryDate").val()!=undefined) {
        var yearDiff = Math.abs(new Date(Date.now() - new Date($(".weddingAnneversaryDate").val()).getTime()).getUTCFullYear() - 1970);
        if (yearDiff >= 18) {
            $(".minimumage").datepicker("option", "maxDate", $(".weddingAnneversaryDate").val());
        } else {
            $(".minimumage").datepicker("option", "maxDate", "-18yr");
        }
    }
    if ($(".minimumage").val() != "") {
        $(".weddingAnneversaryDate").datepicker("option", "minDate", $(".minimumage").val());
    }

    loadOtherAddressDatePickers();

}

function showResponseMessage() {
    if ($("#hdnResponseMessage").val() !== '') {
        $("#popup-messge").text($("#hdnResponseMessage").val());
        $("#response-message-modal").modal();
    }
}

$(document).on("submit", "form", function () {
    $(this).find(":submit").prop("disabled", true);
});

//$(document).on("click", ".deleteOtherAddress", function () {
//    $("#otheraddress-delete-confirm").modal();
//    $("#btnDeleteotheraddress").attr("otheraddressid", $(this).attr("otheraddressid"));


//});

//$(document).on("click", "#btnDeleteotheraddress", function () {
//    $("#otheraddress-response-message-modal").modal();
//    $("#otheraddress-" + $(this).attr("otheraddressid")).remove(); // closest used to remove the respective 'tr' in which I have my controls   
//    var rowCount = $('.otherAddress').length;
//    if (rowCount == 0) {
//        $('#otherAddress').hide();
//    }
//});

$(document).on("click", ".deleteVisa", function () {
    //$(this).closest("tr").remove(); // closest used to remove the respective 'tr' in which I have my controls 
    $("#btnDeleteVisaDetails").attr("visaid", $(this).attr("visaid"));
    $("#visadetails-delete-confirm").modal();
});

$(document).on("click", "#btnDeleteVisaDetails", function () {
    $("#visa-" + $(this).attr("visaid")).remove();
    $("#visa-response-message-modal").modal();
});






