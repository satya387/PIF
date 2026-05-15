$(function () {
    AdditionalDetails();
});

$('.rbAdditionDetails').change(function () {
    AdditionalDetails();
});

$(document).on("change", '#TravelAbroadDuration', function () {
    $(this).next(".field-validation-error").text('');
});


$('input:radio[name="TravelAbroad"]').change(function () {
    $("#TravelAbroadDetails").next(".field-validation-error").text("");
    $("#TravelAbroadDuration").next(".field-validation-error").text("");
});

function AdditionalDetails() {
    if ($('input[name=VisaDenial]:checked').val() == 1) {
        $("#VisaDenialDetails").prop("disabled", false);
    } else {
        $("#VisaDenialDetails").prop("disabled", true);
        $("#VisaDenialDetails").next("span").text("");
    }

    if ($('input[name=OverseasAssignment]:checked').val() == 1) {
        $("#OverseasAssignmentDetails").prop("disabled", false);
    } else {
        $("#OverseasAssignmentDetails").prop("disabled", true);
        $("#OverseasAssignmentDetails").next("span").text("");
    }

    if ($('input[name=EmidsFriendsRelatives]:checked').val() == 1) {
        $("#EmidsFriendsRelativesDetails").prop("disabled", false);
    } else {
        $("#EmidsFriendsRelativesDetails").prop("disabled", true);
        $("#EmidsFriendsRelativesDetails").next("span").text("");
    }

    if ($('input[name=Prosecution]:checked').val() == 1) {
        $("#ProsecutionDetails").prop("disabled", false);
    } else {
        $("#ProsecutionDetails").prop("disabled", true);
        $("#ProsecutionDetails").next("span").text("");
    }

    if ($('input[name=Illness]:checked').val() == 1) {
        $("#IllnessDetails").prop("disabled", false);
    } else {
        $("#IllnessDetails").prop("disabled", true);
        $("#IllnessDetails").next("span").text("");
    }

    if ($('input[name=TravelAbroad]:checked').val() == 0) {
        $("#TravelAbroadDetails").prop("disabled", false);
    } else {
        $("#TravelAbroadDetails").prop("disabled", true);
        $("#TravelAbroadDetails").next("span").text("");
    }

    if ($('input[name=TravelAbroad]:checked').val() == 1) {
        $("#TravelAbroadDetails").hide();
        $("#TravelAbroadDuration").show();
    } else {
        $("#TravelAbroadDetails").show();
        $("#TravelAbroadDuration").hide();
    }


}
