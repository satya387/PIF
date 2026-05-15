var AjaxCall = new function () {
    var url, params, response;
    var resultReturn;
    this.ReturnData = function () {
        return this.resultReturn;
    },
    this.init = function (url, params) {
        this.url = url;
        this.params = params;
    },
    this.getData = function () {
        var result = null;
        $.ajax({
            url: this.url,
            data: this.params,
            type: 'GET',
            cache: false,
            async: false,
            success: function (responseResult) {
                result = responseResult;
            },
            error: function (xhr, status) {
                alert('An error occurred while processing the request.');
                if (xhr.responseText != "") {
                    if (xhr.status == "403" && status == "error") {
                        return null;
                    }
                    if (xhr.status == "500" || xhr.status == "0") {
                        
                    }
                }
                return null;
            }
        });
        return result;
    };

    this.getDataAsync = function () {
        var result = null;
        $.ajax({
            url: this.url,
            data: this.params,
            type: 'GET',
            cache: false,
            async: true,
            success: function (responseResult) {
                result = responseResult;
            },
            error: function (xhr, status) {
                alert('An error occurred while processing the request.');
                if (xhr.responseText != "") {
                    if (xhr.status == "403" && status == "error") {
                        return null;
                    }
                    if (xhr.status == "500" || xhr.status == "0") {

                    }
                }
                return null;
            }
        });
        return result;
    };


    this.postData = function () {
        var result = null;
        $.ajax({
            url: this.url,
            data: this.params,
            type: 'POST',
            cache: false,
            async: false,
            success: function (responseResult) {
                result = responseResult;
            },
            complete: function (xhr, status) {

            },
            error: function (xhr, status) {
                if (xhr.responseText != "") {
                    if (xhr.status == "403" && status == "error") {
                        return null;
                    }
                    if (xhr.status == "500" || xhr.status == "0") {

                    } else {

                    }
                }
                return null;
            }
        });
        return result;
    };

    this.postJsonData = function () {
        var result = null;
        $.ajax({
            url: this.url,
            data: this.params,
            type: 'POST',
            cache: false,
            async: false,
            dataType: "json",
            traditional: true,
            contentType: 'application/json; charset=utf-8',
            success: function (responseResult) {                
                result = responseResult;                              
            },           
            error: function (xhr, status) {
                alert(status);
                if (xhr.responseText != "") {
                    if (xhr.status == "403" && status == "error") {
                        // window.location = getLoginUrl();

                        //return null;
                    }

                    if (xhr.status == "500" || xhr.status == "0") {
                        // $('#spanError')[0].innerHTML = "Unable to Connect to the Network, please try again after sometime";

                    } else {
                        if (typeof xhr.responseText == "string") {
                            if (xhr.responseText.indexOf("ViewId") > -1) {
                            }
                        } else {
                        
                        }
                    }
                }                
                return null;
            }
        });
        return result;
    };
    this.getDataWithOutBlock = function () {
        var result = null;
        $.ajax({
            url: this.url,
            data: this.params,
            type: 'GET',
            cache: false,
            async: true,
            success: function (responseResult) {
                return responseResult;
            },
            error: function (xhr, status) {
                if (xhr.responseText != "") {
                    if (xhr.status == "403" && status == "error") {
                        //window.location = getLoginUrl();
                        return null;
                    }
                    if (xhr.status == "500" || xhr.status == "0") {
                        //$('#spanError')[0].innerHTML = "Unable to Connect to the Network, please try again after sometime";
                    } else {
                        //$('#spanError')[0].innerHTML = xhr.responseText;
                    }
                    //$('#divError').show();
                    //$('#divError').focus();
                }
                //$.unblockUI();
                return null;
            }
        });
        //return result;
    };
    this.postDataWithForm = function () {
        var result = null;
        $.ajax({
            url: this.url,
            data: this.params,
            type: 'POST',
            cache: false,
            async: false,
            processData: false,
            contentType: false,
            success: function (responseResult) {
                result = responseResult;
            },
            complete: function (xhr, status) {

            },
            error: function (xhr, status) {
                if (xhr.responseText != "") {
                    if (xhr.status == "403" && status == "error") {
                        return null;
                    }
                    if (xhr.status == "500" || xhr.status == "0") {

                    } else {

                    }
                }
                return null;
            }
        });
        return result;
    };
}

