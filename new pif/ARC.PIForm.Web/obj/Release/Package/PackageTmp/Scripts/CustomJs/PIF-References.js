function getReferencesDetails(referenceId) {
    AjaxCall.init("/References/CreateReferences", { 'referenceId': referenceId });
    var data = AjaxCall.getData();
    $("#references-modal").html(data);
    $("#references-modal").modal();
    loadDefaultScripts();
}

function showDeleteReferencesConfirmPopup(referenceId) {
    $("#references-delete-confirm").modal();
    $("#btnDeleteReferences").attr("referenceid", referenceId);
}

$(document).on("click", "#btnDeleteReferences", function () {
    deleteReferencesDetails($(this).attr("referenceid"))
});

function deleteReferencesDetails(referenceId) {
    AjaxCall.init("/References/DeleteReferences", { 'referenceId': referenceId });
    var data = AjaxCall.getData();
    window.location.href = "/References/Create";
}

$(document).on("keyup", "#reference1", function () {
    $("#reference2").val($(this).val());
});
$(document).on("keyup", "#reference2", function () {
    $("#reference3").val($(this).val());
});

var dateFormat="MM/dd/yyyy"
durationOfAssociaetionManagerFrom = $(".durationOfAssociationManagerFromDate")
    .datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        maxDate: "+0d",
        onClose: function () {
        }
    })
.on("change", function () {
    debugger;
    durationOfAssociaetionManagerTo.datepicker("option", "maxDate", $(this).val());
})

var dateFormat = "MM/dd/yyyy"
durationOfAssociaetionManagerTo = $(".durationOfAssociationManagerToDate")
    .datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        onClose: function () {
        }
    })
.on("change", function () {
    durationOfAssociaetionManagerFrom.datepicker("option", "maxDate", $(this).val());
})

var dateFormat = "MM/dd/yyyy"
durationOfAssociaetionEmployeeFrom = $(".durationOfAssociationEmployeeFromDate")
    .datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        maxDate: "+0d",
        onClose: function () {
        }
    })
.on("change", function () {
    durationOfAssociaetionEmployeeTo.datepicker("option", "maxDate", $(this).val());
})

var dateFormat = "MM/dd/yyyy"
durationOfAssociaetionEmployeeTo = $(".durationOfAssociationEmployeeToDate")
    .datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: "-80:+20",
        onClose: function () {
        }
    })
.on("change", function () {
    durationOfAssociaetionEmployeeFrom.datepicker("option", "maxDate", $(this).val());
})
$(document).on("click", "#referenceOrg", function () {
    validateOrgDdl();
})
$(document).on("click", "#validateOrgName", function () {
    validateOrgDdl();
})

function validateOrgDdl() {
    if ($('#referenceOrg > option').length < 2) {
        $("#errMsgReference").show();
        $("#errMsgReference").fadeOut(7000);
    } else {
        $("#errMsgReference").hide();
    }
}
$(document).ready(function () {
    $(".datepicker").attr('readonly', 'readonly');
    $(".datepicker").css("background-color", "#ffff")
})


//$(document).on("keyup blur", "#Reference1_AlternateNumber, #Reference2_AlternateNumber", function () {
//    debugger;   
//    validAlternateNumber($(this).attr('id'));
//})

//function validAlternateNumber(id) {
//    debugger
//    var isValid = true;
//    var phone = $("#" + id.replace("AlternateNumber", "Mobile")).val();
//    var alternateNumber = $("#"+id).val();
//    if (phone == alternateNumber) {
//        if (alternateNumber != "") {
//            $("#err"+id).css("color", "red");
//            $("#err"+id).text("The Mobile & Alternate contact Number cannot be the same");
//        }
//        isValid = false;
//    }
//    return isValid;
//}