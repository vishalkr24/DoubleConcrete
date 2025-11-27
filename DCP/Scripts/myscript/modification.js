
$(document).ready(function () {
    localStorage.setItem("ContractPrintableQuotation", null);
})

$(document).on("change", "input[type=number]", function (e) {


    if (parseInt(this.value) < 0) {
        this.value = 0;
        console.log(this.value);

    } else {

    }
})


$(document).on("click", "#button_site_location_primary", function () {
    var a = window.location.href.split('/');
    var ticketId = a[a.length - 1];

    $.ajax({
        url: "/Admin/GetTicketOtherFormDetails",
        method: "POST",
        data: {
            id: ticketId
        },
        success: function (data) {
            console.log(data);
            var longitude = data.ticketMasterDetails.Longitude;
            var latitude = data.ticketMasterDetails.Latitude;

            var mapDivId = document.getElementById('MarkerMap_SiteLocation');

            var latlng = new google.maps.LatLng(latitude, longitude);

            var map = new google.maps.Map(mapDivId, {
                center: latlng,
                zoom: 12
            });

            var marker = new google.maps.Marker({
                map: map,
                position: latlng,
                draggable: false
            });

            $("#SiteMapModal").modal("show");
        }
    })

})

$(document).on("click", "#button_machine_location_primary", function () {
    var a = window.location.href.split('/');
    var ticketId = a[a.length - 1];

    $.ajax({
        url: "/Admin/GetTicketOtherFormDetails",
        method: "POST",
        data: {
            id: ticketId
        },
        success: function (data) {
            console.log(data);
            if (data.trailerMasterDetails == null || data.trailerMasterDetails == "") {
                alert(angular.element(document.getElementsByClassName("ng-binding")[0]).scope().translation.Trailer_driver_has_not_updated_machine_location_yet);
                return;
            }
            var longitude = data.trailerMasterDetails.Longitude;
            var latitude = data.trailerMasterDetails.Latitude;

            var mapDivId = document.getElementById('MarkerMap_MachineLocation');

            var latlng = new google.maps.LatLng(latitude, longitude);

            var map = new google.maps.Map(mapDivId, {
                center: latlng,
                zoom: 12
            });

            var marker = new google.maps.Marker({
                map: map,
                position: latlng,
                draggable: false
            });

            $("#MachineMapModal").modal("show");
        }
    })

})

function IsJsonString(str) {
    try {
        JSON.parse(str);
    } catch (e) {
        return false;
    }
    return true;
}

function removeColumns(formid, columns) {
    removeActionButtion(formid);

    if (formid == 208495) {
        var removeColumnName = ['Contract_No', 'Site_Address', 'Latitude', 'Longitude', 'Whole_Day'];
        columns = columns.filter(x => !removeColumnName.find(y => x.field == y));
    }

    var removeColumnsFormid = [2240, 2242, 2267, 208491, 208495, 208501, 208500];
    var removeColumnName = ['Edit'];
    var excludeColumAllTable = ['Move Row'];
    columns = columns.filter(x => !excludeColumAllTable.find(y => x.field == y))
    if (removeColumnsFormid.find(x => x == formid)) {
        return columns.filter(x => !removeColumnName.find(y => x.field == y))
    }



    return columns;
}

function customRemoveEditColumn(formid, columns) {
    removeActionButtion(formid);
    var removeColumnsFormid = [formid];
    var removeColumnName = ['Edit'];
    var excludeColumAllTable = ['Move Row'];
    columns = columns.filter(x => !excludeColumAllTable.find(y => x.field == y))
    if (removeColumnsFormid.find(x => x == formid)) {
        return columns.filter(x => !removeColumnName.find(y => x.field == y))
    }



    return columns;

}

function addNewColumns(formid, columns) {

    var langId = "1";
    if (localStorage.getItem("globalLang") != null) {
        langId = localStorage.getItem("globalLang");
    }


    formid = parseInt(formid);
    switch (formid) {
        case 208491: {
            columns = columns.filter(x => x.field != "Edit");
            columns.unshift({
                title: getStringFromMultiligualText("Edit|編輯|编辑", langId), formatter: function (cell, formatter) {
                    return `<a href='#/contract/edit/${formid}/${cell.getRow().getData().formGroupKey}/${cell.getRow().getData().Id}'><img src="fg-assets/images/settings.png" width="20"></a>`
                }, download: false, width: 100, field: "Edit", headerSort: false
            });
        }
            break;
        case 208501: {
            columns = columns.filter(x => x.field != "Edit");

            columns.unshift({
                title: getStringFromMultiligualText("Edit|編輯|编辑", langId), formatter: function (cell, formatter) {
                    return `<a href='#/itemtemplates/edit/${formid}/${cell.getRow().getData().formGroupKey}/${cell.getRow().getData().Id}'><img src="fg-assets/images/settings.png" width="20"></a>`
                }, download: false, width: 100, field: "Edit", headerSort: false
            });
        }
            break;
        case 208495: {
            columns = columns.filter(x => x.field != "Edit");

            columns.unshift({
                title: getStringFromMultiligualText("Pump category contract|報價單泵機類型", langId), formatter: function (cell, formatter) {
                    let a = cell.getRow().getData();
                    return cell.getRow().getData().Pump_Category_Contract
                }, download: false, width: 100, field: "Edit", headerSort: true
            });

            columns.unshift({
                title: getStringFromMultiligualText("Edit|編輯|编辑", langId), formatter: function (cell, formatter) {
                    return `<a href='#/ticket/edit/${formid}/${cell.getRow().getData().formGroupKey}/${cell.getRow().getData().Id}'><img src="fg-assets/images/settings.png" width="20"></a>`
                }, download: false, width: 100, field: "Edit", headerSort: false
            });


        }
            break;
    }


    return columns;

}

function removeActionButtion(formid) {

    var removeColumnsFormid = [2240, 2242, 2267];

    if (removeColumnsFormid.find(x => x == formid)) {
        $('a[data-action="entry"]').remove();
        $('a[data-action="delete"]').remove();
    }

}

$(document).on("change", "#ContractStatusSelector", function () {

    var StatusValue = $("#ContractStatusSelector option:selected").val();

    $("#Contract_Status").val(StatusValue);

})

function onChangeOperator(textbox) {
    var textvalue = $("#Part_time_pipe_fixer_name").val();
    if (textvalue != null) {
        if (textvalue.find(x => x == textbox.value)) {
            alert($("#Operator_Name option:selected").text() + " already exist in pipe fixer.");
            $("#Operator_Name").val(textbox.oldvalue);
        }
    }

}

//function onChangePipeFixer(textbox) {
//    debugger;
//    var oldval = textbox.oldvalue;
//    var textvalue = $(textbox).val();
//    var texttext = $(textbox).text();
//    if (textvalue != null) {
//        if (textvalue.find(x=> x == $("#Operator_Name option:selected").val())) {
//            alert("worker already exist in operator");
//            $("#Part_time_pipe_fixer_name").val(oldval);
//            document.getElementById("Part_time_pipe_fixer_name").value = oldval;
//            return;
//        }
//    }
//    document.getElementById("Part_time_pipe_fixer_name").oldvalue = $(textbox).val();
//}

function combineLatLong(lat, long, inputId) {
    $("#" + inputId).val(lat + "," + long);
    updateMap('MarkerMap_1686133678732', lat, long);
}

function updateMap(id, latitude, longitude) {
    if (latitude != '' && longitude != '') {

        let mapDivId = document.getElementById(id);
        let latlng = new google.maps.LatLng(latitude, longitude);
        let map = new google.maps.Map(mapDivId, {
            center: latlng,
            zoom: 12
        });

        let marker = new google.maps.Marker({
            map: map,
            position: latlng,
            draggable: true
        });
        google.maps.event.addListener(marker, 'dragend', function (evt) {
            var newcord = evt.latLng.lat().toFixed(3) + ',' + evt.latLng.lng().toFixed(3);
            document.getElementById('Latitude').value = evt.latLng.lat().toFixed(5);
            document.getElementById('Longitude').value = evt.latLng.lng().toFixed(5);
            $('#Latitude').trigger('input');
            $('#Longitude').trigger('input');
            document.getElementsByName(mapDivId)[0].value = evt.latLng.lat() + ',' + evt.latLng.lng();
        });
    }
}

function NewformEntryfunctionality(formid, isEdit, scope = null, role = null, compile = null) {

    var langId = "1";
    if (localStorage.getItem("globalLang") != null) {
        langId = localStorage.getItem("globalLang");
    }

    if (isEdit) {
        $('[id^="btnAddRecord_tabulator"]').addClass("ms-2");
        if ($('ul#pills-tab1 a').length > 0) {
            $('ul#pills-tab1 a').each(function (index, el) {
                let data_traget = $(el).attr("data-target");
                $(el).removeAttr("data-target");
                $(el).removeAttr("data-toggle");
                $(el).attr("data-bs-target", data_traget);
                $(el).attr("data-bs-toggle", "pill");


                $(el).text(getStringFromMultiligualText($(el).text(), langId));
            });
        }
    }

    if (formid == 208501) {
        if (isEdit) {
            let addRecordEle = $('#btnAddRecord_tabulator_Contact_Template_Items');
            addRecordEle.attr("data-bs-toggle", "modal");
            addRecordEle.attr("data-bs-target", "#tblItemListModal");
            addRecordEle.attr("onclick", "angular.element(this).scope().insertRecordsIntoOneManyCustom(208502,'Contact_Template_Items')");
        }
    }

    if (formid == 208512) {
        var value = $("#Status").val();
        if (value == "" || value == null || value == "null" || value == undefined) {
            $("#Status").val("In request");
        }

        //setTimeout(function () {
        //    $("#Status").prop("disabled", true);
        //}, 500);

        $("#Stone_Qty_Readonly").prop("disabled", true);

        $("#Operator_Report_Audio_File").prop("accept", ".mp3,audio/*")
    }

    if (formid == 208506) {
        $("#Operator_Name").attr("onfocus", "this.oldvalue = this.value;");

        $("#Operator_Name").attr("onchange", "onChangeOperator(this);this.oldvalue = this.value;");

        $("#Part_time_pipe_fixer_name").attr("disabled", true);

        //$(".border-Part_time_pipe_fixer_name").click(function () {
        //    $("#Part_time_pipe_fixer_name").focus();
        //})

        //$("#Part_time_pipe_fixer_name").focus(function () {
        //    this.oldvalue = $(this).val();
        //});

        //$("#Part_time_pipe_fixer_name").attr("onchange", "onChangePipeFixer(this);");

        $("#select_1691489461354").change(function () {
            var id = $(this).val();
            var data = {
                "action": 32,
                "formId": 208494,
                "filter": { "field": "f.Pump_Type", "type": "=", "value": id }
            };
            $('#Pump_number').empty();
            $("#Pump_number").append(`<option value="0">select</option>`);
            ReferenceDropDown.ContractList(data).then(function (response) {
                var result = response.data;
                console.log(result);
                if (Array.isArray(result) && result.length > 0) {
                    for (var i = 0; i < result.length; i++) {
                        $("#Pump_number").append(`<option value="${result[i].Id}">${result[i].Pump_Number}</option>`);
                    }

                }

            });

        });
        debugger;
        $("#pills-home-1-2").empty();

        $("#pills-home-1-2").append(`<iframe style="width: 100%; height: 800px;" src="/Template/Index2#/dcp/order-details/pipe-details/${scope.$resolve.$stateParams.Id}"></iframe>`);

        setTimeout(function () {
            if ($("input[name=Need_Pump_Machine]:checked").val() == "No" && $("input[name=Need_Operator]:checked").val() == "No" && $("input[name=Need_Trailer]:checked").val() == "No") {
                var usernameField = $("#Pump_category_contract");
                usernameField.removeAttr('required');

                $('#customFormNew').formValidation('updateStatus', usernameField, 'NOT_VALIDATED')
                    .formValidation('updateOption', usernameField, 'notEmpty', 'enabled', false);
            } else {

                var usernameField = $("#Pump_category_contract")

                $("#Pump_category_contract").attr("required", true)

                $('#customFormNew').formValidation('updateStatus', usernameField, 'NOT_VALIDATED')
                    .formValidation('updateOption', usernameField, 'notEmpty', 'enabled', true);

            }



        }, 1000)

        $(document).on("change", "input[name=Need_Pump_Machine]", function () {

            if ($("input[name=Need_Pump_Machine]:checked").val() == "No" && $("input[name=Need_Operator]:checked").val() == "No" && $("input[name=Need_Trailer]:checked").val() == "No") {
                $("#Pump_category_contract").attr("required", false);
                var formV = $('#customFormNew').data('formValidation');
                formV.enableFieldValidators('Pump_category_contract', false).revalidateField('Pump_category_contract');
            } else {
                $("#Pump_category_contract").attr("required", true);
                var formV = $('#customFormNew').data('formValidation');
                formV.addField("Pump_category_contract");
                formV.enableFieldValidators('Pump_category_contract', true).revalidateField('Pump_category_contract');
            }

            if ($("input[name=Need_Pump_Machine]:checked").val() == "No") {
                $(".border-Pump_category").hide()
                $(".border-Pump_number").hide()
                $("#Pump_category_contract").val("")
            } else {
                $(".border-Pump_category").show()
                $(".border-Pump_number").show()
            }

        })

        $(document).on("change", "input[name=Need_Operator]", function () {

            if ($("input[name=Need_Pump_Machine]:checked").val() == "No" && $("input[name=Need_Operator]:checked").val() == "No" && $("input[name=Need_Trailer]:checked").val() == "No") {
                var usernameField = $("#Pump_category_contract")
                usernameField.removeAttr('required');

                $('#customFormNew').formValidation('updateStatus', usernameField, 'NOT_VALIDATED')
                    .formValidation('updateOption', usernameField, 'notEmpty', 'enabled', false);

            } else {
                $("#Pump_category_contract").attr("required", true);
                var formV = $('#customFormNew').data('formValidation');
                formV.addField("Pump_category_contract");
                formV.enableFieldValidators('Pump_category_contract', true).revalidateField('Pump_category_contract');
            }

        })

        $(document).on("change", "input[name=Need_Trailer]", function () {

            if ($("input[name=Need_Pump_Machine]:checked").val() == "No" && $("input[name=Need_Operator]:checked").val() == "No" && $("input[name=Need_Trailer]:checked").val() == "No") {
                var usernameField = $("#Pump_category_contract")
                usernameField.removeAttr('required');

                $('#customFormNew').formValidation('updateStatus', usernameField, 'NOT_VALIDATED')
                    .formValidation('updateOption', usernameField, 'notEmpty', 'enabled', false);
            } else {
                $("#Pump_category_contract").attr("required", true);
                var formV = $('#customFormNew').data('formValidation');
                formV.addField("Pump_category_contract");
                formV.enableFieldValidators('Pump_category_contract', true).revalidateField('Pump_category_contract');
            }

        })

        if ($("input[name=Need_Pump_Machine]:checked").val() == "No") {
            $(".border-Pump_category").hide()
            $(".border-Pump_number").hide()
        } else {
            $(".border-Pump_category").show()
            $(".border-Pump_number").show()
        }


    }
    if (formid == 208484) {


        let classArray = ["border-English_Name",
            "border-Chinese_Name",
            "border-Email_Id",
            "border-Password_Hash",
            "border-Mobile_No",
            "border-Profile_Picture",
            "border-Address_District",
            "border-Full_Address",
            "border-Status",
            "border-ID_Number",
            "border-Remarks",
            "border-Speciality"]


        var UserRole = $("#txtCurrentRole").val();
        if (!UserRole.includes("Admin")) {
            $("#pills-tab1").hide();
            classArray.forEach(x => {
                $(document.getElementsByClassName(x)[0]).hide();
            })
        }

        //Client_Id
        $('form#customFormNew select#Role_Id').change(function () {

            var value = $(this).val();

            if (Array.isArray(value)) {

                if (value.includes('3')) {
                    $('.border-Client_Id').removeClass("hide");
                } else {
                    $('.border-Client_Id').addClass("hide");
                }
            } else {
                if (value == '3') {
                    $('.border-Client_Id').removeClass("hide");
                } else {
                    $('.border-Client_Id').addClass("hide");
                }
            }
        });


        //var UserRole = $("#txtCurrentRole").val();
        //console.log(UserRole, "UserRole");
        //if (UserRole.includes("Admin") == true) {

        //}
        //else {

        //    $('#Staff_Id').attr("readonly", true);
        //    $('#Staff_Id').attr("disabled", true);


        //    $("[id=Status]").hide();
        //    $("[for=Status]").hide();

        //    $("[id=Role_Id]").hide();
        //    $("[for=Role_Id]").hide();
        //    $("[data-id=Role_Id]").hide();
        //    $(".border-Role_Id").hide();
        //    $('#Role_Id').next(".select2-container").hide();



        //    $("[id=ID_Number]").hide();
        //    $("[for=ID_Number]").hide();


        //}


    }




    if (formid == 208519) {
        $('#Pump_number').empty();
        $("#Pump_number").append(`<option value="0">select</option>`);

        $("#Pump_category").change(function () {
            var id = $(this).val();
            var data = {
                "action": 32,
                "formId": 208494,
                "filter": { "field": "f.Pump_Type", "type": "=", "value": id }
            };
            $('#Pump_number').empty();
            $("#Pump_number").append(`<option value="0">select</option>`);
            ReferenceDropDown.ContractList(data).then(function (response) {
                var result = response.data;
                console.log(result);
                if (Array.isArray(result) && result.length > 0) {
                    for (var i = 0; i < result.length; i++) {
                        $("#Pump_number").append(`<option value="${result[i].Id}">${result[i].Pump_Number}</option>`);
                    }

                }

            });

        });
    }


    if (formid == 208526) {
        if (window.location.href.includes("cname=Machine_Id")) {
            $("#Machine_Id").val(getParameterByName("value"));
        }
    }

    if (formid == 208546) {
        if (window.location.href.includes("cname=Contract_Id")) {
            $("#Contract_Id").val(getParameterByName("value"));
            $("#Contract_Id").prop("disabled", false);
        }
    }


    if (formid == 208495) {

        if (!isEdit) {
            $("#Customer_Company").select2({
                width: '100%'
            });

            setTimeout(function () {
                $('#Customer_Company').trigger('change');
            }, 1000);
        }

        setTimeout(function () {

            var elem = $("#Latitude");
            var elem2 = $("#Longitude");

            elem.bind("propertychange change click keyup input paste", function (event) {
                updateMap('MarkerMap_1689057789245', this.value, $("#Longitude").val());
            });

            elem2.bind("propertychange change click keyup input paste", function (event) {
                updateMap('MarkerMap_1689057789245', $("#Latitude").val(), this.value);
            });

        }, 2000)

        setTimeout(function () {
            if ($('#Status').val() == "Deleted") {
                window.location.replace("/Home/Index#/form/records/208495");
            } else {

                if (!isEdit) {
                    $("#Status").val("Approved");
                }

            }
        }, 500)

        $('[data-bs-toggle="pill"]').click(function (e) {
            //e.preventDefault();
            ////        
            //var loadurl = BASE_URL+"Template/Index/"+ $(this).attr('href')
            var targ = $(this).attr('data-bs-target')
            //$.get(loadurl, function (data) {
            //    $(targ).html(data)
            //});
            $(targ).tab('show')



            var iframes = document.getElementById("frame-" + targ.replace("#", ""));
            resizeIFrameToFitContent(iframes);
        });

        $('#Ticket_No').attr("readonly", true);
        $('#Ticket_No').attr("disabled", true);

        //setTimeout(function () {
        //    angular.element(document.getElementById('Contract_No')).scope().BindContracts($("#Customer_Company option:selected").val());
        //}, 500)



        $("#Customer_Company").change(function () {
            var id = $(this).val();
            /* angular.element(document.getElementById('Contract_No')).scope().BindContracts(id);*/
            var data = {
                "action": 32,
                "formId": 208491,
                "filter": { "field": "f.Customer_Company", "type": "=", "value": id }
            };
            $('#Contract_No').empty();
            $("#Contract_No").append(`<option value="0">select</option>`);
            ReferenceDropDown.ContractList(data).then(function (response) {
                var result = response.data;

                if (Array.isArray(result) && result.length > 0) {
                    for (var i = 0; i < result.length; i++) {
                        $("#Contract_No").append(`<option value="${result[i].Id}">${result[i].Contract_Ref} (${result[i].Site_Name})</option>`);
                    }

                    //$("#Contract_No").val($stateParams.Id);
                }

            });

        });

        if (window.location.href.includes("cname=Contract_No")) {
            showLoader();
            setTimeout(function () {
                debugger;
                let contractNo = window.location.href.split("=")[2];

                $.ajax({
                    url: "Admin/GetSingleContract",
                    type: "POST",
                    data: {
                        ContractId: contractNo
                    },
                    success: function (data) {
                        $("#Customer_Company").val(data.Data.Customer_Company);
                        $("#Customer_Company").trigger("change");
                        setTimeout(function () {
                            $("#Contract_No").val(contractNo);
                            $("#Contract_No").trigger("change");
                            hideLoader();
                        }, 500)
                    },
                    error: function () {
                        hideLoader();
                    }
                })
            }, 1000)


        }

        $('#Contract_No').change(function () {

            var id = $(this).val();
            if (id && id != '' && id != '0') {
                $.ajax({
                    type: "POST",
                    url: BASE_URL + "FormAPI/GetFormRecordList",
                    contentType: "application/json",
                    data: JSON.stringify({
                        "action": 32,
                        "formId": 208491,
                        "filter": { "field": "f.Id", "type": "=", "value": id }
                    }),
                    datatype: "json",
                    success: function (response) {

                        if (Array.isArray(response?.data) && response.data.length > 0) {

                            var result = response.data[0];
                            var selectField = ['Customer_Company'];
                            var radioField = ['Cement_Mortar_Alternate', 'Towing', 'Whole_Day', 'Include_Oil'];
                            var latitude = "";
                            var longitude = "";

                            $.each(result, function (key, value) {
                                if (selectField.find(x => x == key)) {
                                    //$('#' + key).val(result[key + "_Id"]);
                                }
                                else if (radioField.find(x => x == key)) {
                                    if (value) {
                                        $('input:radio[name="' + key + '"]').filter('[value="' + value + '"]').attr('checked', true);
                                    } else {
                                        $('input:radio[name="' + key + '"]').removeAttr('checked');
                                    }
                                }
                                else {
                                    $('#' + key).val(value);

                                    if (key == "Latitude") {
                                        latitude = value;

                                    }

                                    if (key == "Longitude") {
                                        longitude = value;

                                    }

                                }
                            });

                            var mapDivId = document.getElementById('MarkerMap_1689057789245');

                            var latlng = new google.maps.LatLng(latitude, longitude);
                            var map = new google.maps.Map(mapDivId, {
                                center: latlng,
                                zoom: 12
                            });
                            var marker = new google.maps.Marker({
                                map: map,
                                position: latlng,
                                draggable: true
                            });

                            $("#Longitude").val(longitude)
                            $("#Latitude").val(latitude)

                            google.maps.event.addListener(marker, 'dragend', function (evt) {

                                var newcord = evt.latLng.lat().toFixed(3) + ',' + evt.latLng.lng().toFixed(3);

                                document.getElementById('Latitude').value = evt.latLng.lat().toFixed(5);
                                document.getElementById('Longitude').value = evt.latLng.lng().toFixed(5);
                                $('#Latitude').trigger('input');
                                $('#Longitude').trigger('input');

                                document.getElementsByName(mapDivId)[0].value = evt.latLng.lat() + ',' + evt.latLng.lng();

                            });

                        }


                    },
                    error: function (err) {
                        console.log('Bind operator dropdown error');
                    }
                });

            }

        });


        $('#button_SiteContactPerson').attr("type", "button");

        $('#button_SiteContactPerson').attr("onclick", "angular.element(this).scope().OpenSiteContactPersons()");

        $('#button_SiteContactPerson').attr("data-bs-toggle", "modal").attr("data-bs-target", "#tblSiteContactPerson");
    }




    if (formid == 208491) {

        $("#Customer_Company").select2({
            width: '100%'
        });

        setTimeout(function () {
            $('#Customer_Company').trigger('change');
        }, 1000);


        var elem = $("#Latitude");
        var elem2 = $("#Longitude");
        var elem3 = $("#Site_Lat_Long_Comb");

        elem.bind("propertychange change click keyup input paste", function (event) {
            combineLatLong(this.value, $("#Longitude").val(), "Site_Lat_Long_Comb")
            /*updateMap('MarkerMap_1686133678732', this.value, $("#Longitude").val());*/
        });

        elem2.bind("propertychange change click keyup input paste", function (event) {
            combineLatLong($("#Latitude").val(), this.value, "Site_Lat_Long_Comb")
            /*updateMap('MarkerMap_1686133678732', $("#Latitude").val(), this.value);*/
        });

        elem3.bind("propertychange change click keyup input paste", function (event) {

            let value = this.value;

            if (value.includes(',')) {
                let splitValue = value.split(',');
                $("#Latitude").val(splitValue[0])
                $("#Longitude").val(splitValue[1])
                updateMap('MarkerMap_1686133678732', splitValue[0], splitValue[1]);
            }

        });

        setTimeout(function () {
            combineLatLong($("#Latitude").val(), $("#Longitude").val(), "Site_Lat_Long_Comb")
        }, 1000);

        $("label[for=Tabulator_Contract_Quotation]").append(`<a id="btnAddItem_tabulator_Tabulator_Contract_Quotation" class="btn btn-primary pull-right mr-5 ms-2" onclick="angular.element(this).scope().insertRecordsIntoOneManyCustomForItem()" data-bs-toggle="modal" data-bs-target="#tblItemMasterModal">+ ${scope.translation.Item}</a>`);

        var label = document.querySelectorAll("label[for=Tabulator_Contract_Quotation]")[0].childNodes;

        document.querySelectorAll("label[for=Tabulator_Contract_Quotation]")[0].childNodes[0] = label[0];
        document.querySelectorAll("label[for=Tabulator_Contract_Quotation]")[0].childNodes[1] = label[1];
        document.querySelectorAll("label[for=Tabulator_Contract_Quotation]")[0].childNodes[2] = label[3];
        document.querySelectorAll("label[for=Tabulator_Contract_Quotation]")[0].childNodes[3] = label[2];

        let addRecordEle = $('#btnAddRecord_tabulator_Tabulator_Contract_Quotation');
        addRecordEle.text(`+ ${scope.translation.from_template}`);
        addRecordEle.attr("onclick", "angular.element(this).scope().insertRecordsIntoOneManyCustom()");
        addRecordEle.attr("data-bs-toggle", "modal");
        addRecordEle.attr("data-bs-target", "#tbltemplateModal");

        if ($("#IsEditChecker").val() == 'true') {
            //$("option[value=Approved]").prop("disabled", true);
            $("#ContractStatusSelector").append(`<option value="Submitted">${scope.translation.Submitted}</option>`);
            $("#ContractStatusSelector").append(`<option value="Draft">${scope.translation.Draft}</option>`);
            $("#ContractStatusSelector").append(`<option value="Completed">${scope.translation.Completed}</option>`);
            $("#ContractStatusSelector").append(`<option value="Cancelled">${scope.translation.Cancelled}</option>`);

            setTimeout(function () {
                if (document.getElementById("Contract_Status").value == "Approved") {
                    //document.getElementById("Contract_Status").value = "Wait for Sign";
                } else {
                    $("#ContractStatusSelector").val(document.getElementById("Contract_Status").value);
                }
            }, 800);

            //$("#button_save").prop("disabled", true)
        }
        else {
            $("#Contract_Status").val("Approved");
            /*$("#button_submit").prop("disabled", true)*/
        }

        var term_el = $('.border-Terms_Condition')[0];
        if (!isEdit) {
            $('#Contract_Ref').attr("readonly", true);
            $('#Contract_Ref').attr("disabled", true);
        }

        $("#Customer_Company").change(function () {
            var id = $(this).val();
            if (id && id != '' && id != '0') {
                $.ajax({
                    type: "POST",
                    url: BASE_URL + "FormAPI/GetFormRecordList",
                    contentType: "application/json",
                    data: JSON.stringify({
                        "action": 32,
                        "formId": 208493,
                        "filter": { "field": "f.Id", "type": "=", "value": id }
                    }),
                    datatype: "json",
                    success: function (response) {
                        if (response.data != null) {
                            if (response.data.length > 0) {
                                let addr = response.data[0].Office_Address;
                                $("#Site_Address").val(addr);
                            }
                        }

                    },
                    error: function (err) {

                    }
                });

            }

        });


        //Basic info
        $($('ul#pills-tab1 li')[0]).find("a").html(getStringFromMultiligualText("Basic info|基本資料", langId));
        var element = $('ul#pills-tab1 li')[2];
        let new_element = element.cloneNode(true);
        let new_element2 = element.cloneNode(true);
        let new_element3 = element.cloneNode(true);
        $(new_element).find("a").attr("id", "pills-home-tab-1-4");
        $(new_element).find("a").attr("data-bs-target", "#pills-home-1-4");
        $(new_element).find("a").html(getStringFromMultiligualText("Terms & Condition|條款及細則", langId));
        $('ul#pills-tab1').append(new_element);

        // photo / pdf upload section rendering
        $(new_element3).find("a").attr("id", "pills-home-tab-1-6");
        $(new_element3).find("a").attr("data-bs-target", "#pills-home-1-6");
        $(new_element3).find("a").html(`${scope.translation.Photo} / PDF`);
        $('ul#pills-tab1').append(new_element3);


        $(new_element2).find("a").attr("id", "pills-home-tab-1-5");
        $(new_element2).find("a").attr("data-bs-target", "#pills-home-1-5");
        $(new_element2).find("a").html(getStringFromMultiligualText("Materials|材料", langId));
        $('ul#pills-tab1').append(new_element2);


        const newTabContent = document.createElement("div");
        newTabContent.classList.add("tab-pane", "fade");
        newTabContent.id = "pills-home-1-4";

        const newTabContent2 = document.createElement("div");
        newTabContent2.classList.add("tab-pane", "fade");
        newTabContent2.id = "pills-home-1-5";

        const newTabContent3 = document.createElement("div");
        newTabContent3.classList.add("tab-pane", "fade");
        newTabContent3.id = "pills-home-1-6";

        var templateTab = document.getElementById("pills-home-tab-1-4");
        $(templateTab).click(function () {
            angular.element($("#Terms_Condition")).scope().BindContractEntryTermsConditions();
        });


        var clone_term_el = $(term_el).clone();
        clone_term_el.find("div[id^=mceu_]").remove();
        var cloneScript = clone_term_el.find("script").clone();
        clone_term_el.find("script").remove();
        clone_term_el.find("input[name='Terms_Condition']").remove();
        //console.log(cloneScript.text());
        term_el.remove();
        tinymce.remove();

        $('#pills-tabContent').append(newTabContent);
        $('#pills-tabContent').append(newTabContent2);
        $('#pills-tabContent').append(newTabContent3);
        $("#" + newTabContent.id).append(`<div class="form-group"><button type="button" data-bs-target="#tblTermsConditionModal" data-bs-toggle="modal" onclick="angular.element(this).scope().showTermsTemplist()" class="btn btn-outline-primary">Select from template</button></div>`);
        $("#" + newTabContent.id).append(clone_term_el);
        $("#" + newTabContent3.id).append(compile(`<div style="width: 100%"><ng-include src="'Templates/contract/Contract_Photo_Pdf.html?v=6'"></ng-include></div>`)(scope));

        if (!isEdit) {
            $('#Start_Time').val(moment("08:00", "HH:mm").format("HH:mm"));
            $('#End_Time').val(moment("18:00", "HH:mm").format("HH:mm"));
        }

        var s = document.createElement('script');
        s.type = 'text/javascript';
        var code = cloneScript.text();
        try {
            s.appendChild(document.createTextNode(code));
            document.body.appendChild(s);
        } catch (e) {
            s.text = code;
            document.body.appendChild(s);
        }

        $('div[id^=mceu_]').show();

        $('#button_Select_Contact_Person').attr("type", "button");

        $('#button_Select_Contact_Person').attr("onclick", "angular.element(this).scope().OpenContactPersons()");

        $('#button_Select_Contact_Person').attr("data-bs-toggle", "modal").attr("data-bs-target", "#tblContactPerson");

        //window["tabulators"]['formGeneratorTabulatorTabulator_Contract_Quotation'].groupBy = "Work_Item_Group";
        var SalesPersonList = [];
        if (!isEdit) {
            setTimeout(function () {
                ReferenceDropDown.GetAllSalesPerson().then(function (response) {

                    var result = response.Data;
                    SalesPersonList = result;
                    $('#Sales_Person').empty();
                    $('#Sales_Person').append('<option value="">Select Sales Person</option>');
                    result.forEach(x => {
                        $('#Sales_Person').append(`<option value="${x.Id}">${x.English_Name}</option>`);
                    });

                }, function (err) {

                });
            }, 700);

            $('#Sales_Person').change(function () {

                var id = $(this).val();

                if (id && id != '') {

                    var salesPerson = SalesPersonList.find(x => x.Id == id);
                    $('#Sales_Phone_Number').val(salesPerson.Mobile_No);
                } else {
                    $('#Sales_Phone_Number').val('');
                }
            });
        }






        $('input[name="Password_Option"]').change(function () {

            var pass_opt = $('input[name="Password_Option"]:checked').val();
            if (pass_opt.toLowerCase() == 'yes') {
                $('#Text_password').removeAttr("disabled");
            } else {
                $('#Text_password').attr('disabled', true).val('');
            }
        });
    }


    if (formid == 208506) {

        //if ($("input[name=Need_Operator]:checked").val() == "No") {
        //    $("#Operator_Name").prop("disabled", true);
        //    $("#Operator_Name").addClass("disabled");
        //} else {
        //    $("#Operator_Name").prop("disabled", false);
        //    $("#Operator_Name").removeClass("disabled");
        //}

        //if ($("input[name=Need_Trailer]:checked").val() == "No") {
        //    $("#Trailer_Id").prop("disabled", true);
        //    $("#Trailer_Id").addClass("disabled");
        //} else {
        //    $("#Trailer_Id").prop("disabled", false);
        //    $("#Trailer_Id").removeClass("disabled");
        //}
        setTimeout(function () {
            if ($("input[name=Need_Pump_Machine]:checked").val() == "No") {
                $(".border-Pump_category").hide()
                $(".border-Pump_number").hide()
            } else {
                $(".border-Pump_category").show()
                $(".border-Pump_number").show()
            }
        }, 1000);


        $(document).on("change", "input[name=Need_Pump_Machine]", function () {

        })

        $($('ul#pills-tab1 li')[0]).find("a").html(getStringFromMultiligualText("Ticket order details|基本資料", langId));
        console.log(scope);
        if (role != null) {
            if (role.includes("Sales")) {
                $(".border-Pump_number").hide();
                $(".border-Operator_name").hide();
                $(".border-Part_time_pipe_fixer_name").hide();
                $(".border-Trailer_driver").hide();
                $(".border-Trailer_Id").hide()
            }
        }

        var hiddenField = ["Pump_Type_Details", "From_floor", "To_floor", "Movement", "Line_Pump", "header_FloorPump", "header_SkyPump", "Extra_Pillar"];

        //hide category changes apply fields 
        $.each(hiddenField, function (i, v) {
            $('.border-' + v).hide();
        });

        //$(document).on("change", "input[name=Need_Operator]", function () {
        //    if ($("input[name=Need_Operator]:checked").val() == "No") {
        //        $("#Operator_Name").prop("disabled", true);
        //        $("#Operator_Name").addClass("disabled");
        //    } else {
        //        $("#Operator_Name").prop("disabled", false);
        //        $("#Operator_Name").removeClass("disabled");
        //    }
        //})

        //$(document).on("change", "input[name=Need_Trailer]", function () {
        //    if ($("input[name=Need_Trailer]:checked").val() == "No") {
        //        $("#Trailer_Id").prop("disabled", true);
        //        $("#Trailer_Id").addClass("disabled");
        //    } else {
        //        $("#Trailer_Id").prop("disabled", false);
        //        $("#Trailer_Id").removeClass("disabled");
        //    }
        //})







        $('#Pump_number').empty();
        $('#Pump_number').append('<option value="">Pump number</option>');

        $('#Operator_Name').empty();
        $('#Operator_Name').append('<option value="">Prefer Operator</option>');



        //pump category change 
        $('#Pump_category').change(function () {

            var id = $(this).val();
            var text = $('#Pump_category option:selected').text();
            $('#Pump_number').val();

            if (id && id != '') {
                $.ajax({
                    type: "POST",
                    url: BASE_URL + "Admin/GetMachineList?pumpType=" + id,
                    contentType: "application/json",
                    datatype: "json",
                    success: function (response) {
                        var result = response.Data;
                        //SalesPersonList = result;
                        $('#Pump_number').empty();
                        $('#Pump_number').append('<option value="">Pump number</option>');
                        result.forEach(x => {
                            $('#Pump_number').append(`<option value="${x.Id}">${x.Pump_Number}</option>`);
                        });


                        if (isEdit) {

                            var item = $('#Pump_category').data('reference');

                            $('#Pump_number').val(item);
                            $('#Pump_number').change();
                        }
                    },
                    error: function (err) {
                        console.log('Bind pump number dropdown error');
                    }
                });

            }

            text = (text.length > 2) ? text.substring(0, 3) : text;

            if (text.trim() == "座地泵") { // For floor pump
                $('.border-Pump_Type_Details').show();
                $('.border-Line_Pump').show();
                $('.border-header_FloorPump').show();
                $('.border-header_SkyPump').hide();
                $('.border-Extra_Pillar').hide();
                $('.border-Movement').show();
                $('.border-From_floor').hide();
                $('.border-To_floor').hide();
            }
            else if (text.trim() == "天秤泵") { // For sky pump
                $('.border-Pump_Type_Details').show();
                $('.border-Line_Pump').show();
                $('.border-header_SkyPump').show();
                $('.border-header_FloorPump').hide();

                $('.border-Extra_Pillar').show();
                $('.border-From_floor').show();
                $('.border-To_floor').show();
                $('.border-Movement').show();
            } else {
                $.each(hiddenField, function (i, v) {
                    $('.border-' + v).hide();
                });

            }

        });



        //$('#Pump_number').change(function () {
        //    var id = $(this).val();
        //    if (id && id != '' && id != '0') {
        //        // get all operators
        //        $.ajax({
        //            type: "POST",
        //            url: BASE_URL + "Admin/GetMachinePreperOperatorList?machineId="+id,
        //            contentType: "application/json",
        //            datatype: "json",
        //            success: function (response) {
        //                var result = response.Data;
        //                //SalesPersonList = result;
        //                $('#Operator_Name').empty();
        //                $('#Operator_Name').append('<option value="">Select Operator</option>');
        //                result.forEach(x => {
        //                    $('#Operator_Name').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
        //                });


        //                if (isEdit) {
        //                    var item = $('#Pump_category').data('reference-2');
        //                    $('#Operator_Name').val(item);
        //                }


        //            },
        //            error: function (err) {
        //                console.log('Bind operator dropdown error');
        //            }
        //        });
        //    }

        //})









        // bind part time users
        if (!isEdit) {
            ReferenceDropDown.PartTimeUsers().then(function (response) {
                var result = response.Data;
                $('#Part_time_pipe_fixer_name').empty();
                $('#Part_time_pipe_fixer_name').append('<option value="">Select Part Time</option>');
                result?.forEach(x => {
                    $('#Part_time_pipe_fixer_name').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
                });
                $('#Part_time_pipe_fixer_name').selectpicker({});
            });

            var ticketId = getParameterByName('value');
            ReferenceDropDown.PumpCategoryFromContract(ticketId).then(function (response) {
                var result = response.Data;
                $('#Pump_category_contract').empty();
                $('#Pump_category_contract').append(`<option value=''></option>`);
                result.forEach(x => {
                    $('#Pump_category_contract').append(`<option value="${x.Id}">${x.Item_Type} (${x.Item_number})</option>`);
                });
            });


            ReferenceDropDown.OperatorsUsers().then(function (response) {
                var result = response.Data;
                $('#Operator_Name').empty();
                $('#Operator_Name').append('<option value="">Select Operator</option>');
                result?.forEach(x => {
                    $('#Operator_Name').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
                });
            });


        }

        setTimeout(function () {
            let value = $('#Pump_category_contract option:selected').val();
            if (value != '' && value != null && value != undefined && value != "null") {
                $("input[name=Need_Operator][value=Yes]").prop("checked", true);

                $("input[name=Need_Trailer][value=Yes]").prop("checked", true);

            }
        }, 1000);

        $('#Pump_category_contract').on("change", function () {
            let value = this.value;

            if (value != '' && value != null && value != undefined && value != "null") {
                $("input[name=Need_Operator][value=Yes]").prop("checked", true);

                $("input[name=Need_Trailer][value=Yes]").prop("checked", true);

            }

        });

        //bind trailer driver
        $.ajax({
            type: "POST",
            url: BASE_URL + "Admin/GetAllTrailerDriver",
            contentType: "application/json",
            datatype: "json",
            success: function (response) {
                var result = response.Data;
                //SalesPersonList = result;
                $('#Trailer_driver').empty();
                $('#Trailer_driver').append('<option value="">Select</option>');
                result.forEach(x => {
                    $('#Trailer_driver').append(`<option value="${x.Id}">${x.English_Name}</option>`);
                });
            },
            error: function (err) {
                console.log('Bind pump number dropdown error');
            }
        });



        //
        if (isEdit) {
            let addRecordEle = $('#btnAddRecord_tabulator_PipeDetails_Tabulator');
            addRecordEle.attr("data-bs-toggle", "modal");
            addRecordEle.attr("data-bs-target", "#tbltemplateModal");
            addRecordEle.attr("onclick", "angular.element(this).scope().insertRecordsIntoOneManyCustom(208502,'Contact_Template_Items')");
        }







    }

    if (formid == 208494) {
        if (!isEdit) {
            ReferenceDropDown.OperatorsUsers().then(function (response) {
                var result = response.Data;
                $('#Prefer_Operator').empty();
                $('#Prefer_Operator').append('<option value="">Select Operator</option>');
                result?.forEach(x => {
                    $('#Prefer_Operator').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
                });
                $('#Prefer_Operator').selectpicker({});
            });
        }
    }

    if (formid == 208500) {
        $('.border-Contract_Id').hide();
        $('#Contract_Id').val(getParameterByName('refValue'));
    }

    if (formid == 208502) {
        $('.border-Quotation_Temp_Id').hide();
        $('#Quotation_Temp_Id').val(getParameterByName('refValue'));
    }


    if (formid == 208493) {
        $('#Customer_No').attr("readonly", true);
        $('#Customer_No').attr("disabled", true);
    }


    if (formid == 208504) {

        tinymce.remove();
        tinymce.init({
            selector: '#Terms_And_Condition_Temp', height: 300, menubar: 'file edit view format table tools', plugins: ['advlist autolink lists link image charmap print preview anchor textcolor', 'searchreplace visualblocks code fullscreen', 'insertdatetime media table contextmenu paste code help'], toolbar: 'undo redo |  styleselect | bold italic | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image | table | forecolor backcolor', relative_urls: false,
            remove_script_host: false,
            convert_urls: true,
            image_title: true,
            image_advtab: true,
            file_picker_types: 'image',
            media_alt_source: false,
            media_url_resolver: function (data, resolve) {
                if (data.url.indexOf('YOUR_SPECIAL_VIDEO_URL') === -1) {
                    var embedHtml = "<iframe src=' + data.url + ' width='400' height='400'class='uploadVideo'></iframe>";
                    resolve({ html: embedHtml });
                } else { resolve({ html: '' }); }
            },
            table_default_attributes: { border: 1, cellpadding: 4, },
            table_default_styles: { borderCollapse: 'collapse', borderStyle: 'solid', },
            file_picker_callback: function (cb, value, meta) {
                var input = document.createElement('input');
                input.setAttribute('type', 'file');
                if (meta.filetype == 'media') {
                    input.setAttribute('accept', 'video/*');
                }
                if (meta.filetype == 'image') { input.setAttribute('accept', 'image'); }
                input.onchange = function () {
                    var file = this.files[0]; var id = Math.round(Date.now() / 1000); var reader = new FileReader();
                    reader.onload = function () {
                        var base64 = reader.result.split(',')[1];
                        $.ajax({
                            url: BASE_URL + '/TinymceImgUpload.ashx',
                            type: 'POST',
                            data: { id: id, image64: base64, type: meta.filetype, folder: 'forms' },
                            success: function (data) {
                                data = $.parseJSON(data);
                                if (data.code == '1') {
                                    if (meta.filetype == 'image') {
                                        cb(data.url, { alt: '', title: id + '.jpg' });
                                    }
                                    if (meta.filetype == 'media') {
                                        cb(data.url, { source2: 'alt.ogg', poster: 'image.jpg' });
                                    }
                                } else {
                                    alert(data.msg);
                                }
                            },
                            error: function (error) { }
                        })
                    };
                    reader.readAsDataURL(file);
                }; input.click();
            }
        });


    }

    if (formid == 208484) {

        //$("#Role_Id").attr("onchange", "togglSpecialityeRoleBased(this)")
        //console.log(scope);
        //togglSpecialityeRoleBased($("#Role_Id"), scope.formDataInfo.Role_Id_Id);
        //$("#bs-select-1-1").remove();
    }

    if (formid == 208513) {

        //var a = window.location.href.split('/')
        //var value = a[a.length - 1];

        var value = getParameterByName("value", window.location.hash)

        $(".border-Trailer_Park_Address div").append(`<div class="mt-2"><button class="btn btn-primary" type="button" onclick="bindTrailerCurrentLocation(${value})" style="float:right">Location</button></div>`);
        bindTrailerCurrentLocation(value, true);
    }

    if (ticketOtherformlist.find(x => x == formid)) {
        var cname = getParameterByName('cname');
        var value = getParameterByName('value');
        var ele = $('#' + cname);
        ele.val(value);
        ele.attr("disabled", false);
        ele.find('option:not([value="' + value + '"])').attr("disabled", true);
    }

    if (childForms.find(x => x == formid)) {
        var cname = getParameterByName('cname');
        var value = getParameterByName('value');
        var ele = $('#' + cname);
        ele.val(value);
    }

    if (checkOnlyReadAccess(formid)) {
        makeReadOnly();
    }
}

function bindTrailerCurrentLocation(value, initialCall = false) {

    $.ajax({
        url: "/TrailerDriver/GetTicketDetails/" + value,
        method: "POST",
        success: function (response) {
            console.log(response);
            if (initialCall) {
                $("#Trailer_Start_Point").val(response.Data[0].OldLocation);
                $("#Trailer_End_Point").val(response.Data[0].Site_Address);
            } else {
                if (navigator.geolocation) {
                    // Call getCurrentPosition with success and failure callbacks
                    navigator.geolocation.getCurrentPosition(function (position) {
                        var mapDivId = document.getElementById('MarkerMap_16915020611424556');

                        var latlng = new google.maps.LatLng(position.coords.latitude, position.coords.longitude);
                        var map = new google.maps.Map(mapDivId, {
                            center: latlng,
                            zoom: 12
                        });
                        var marker = new google.maps.Marker({
                            map: map,
                            position: latlng,
                            draggable: true
                        });

                        $("#Longitude").val(position.coords.longitude)
                        $("#Latitude").val(position.coords.latitude)
                        $("#Trailer_Start_Point").val(response.Data[0].OldLocation);
                        $("#Trailer_End_Point").val(response.Data[0].Site_Address);

                        google.maps.event.addListener(marker, 'dragend', function (evt) {

                            var newcord = evt.latLng.lat().toFixed(3) + ',' + evt.latLng.lng().toFixed(3);

                            document.getElementById('Latitude').value = evt.latLng.lat().toFixed(5);
                            document.getElementById('Longitude').value = evt.latLng.lng().toFixed(5);
                            $('#Latitude').trigger('input');
                            $('#Longitude').trigger('input');

                            document.getElementsByName(mapDivId)[0].value = evt.latLng.lat() + ',' + evt.latLng.lng();

                        });
                    }, function (position) {
                        alert("Please turn on your location or allow location permission.")
                    });
                }
                else {
                    alert("Sorry, your browser does not support geolocation services.");
                }



            }

        }
    })


}


function initGeolocation() {

}

function bindLocationOnly(position) {
    console.log(position);


}

function fail() {
    alert();// Could not obtain location
}

var childForms = [208525, 208535];

function togglSpecialityeRoleBased(element, currentRole = null) {

    var roles = $(element).val();

    if (currentRole != null)
        roles = currentRole;

    if (roles.includes('4')) {
        $(".border-Speciality").show();
    } else {
        $(".border-Speciality").hide();
        $(".border-Speciality input").val("")
    }

}

function makeReadOnly() {

    $('#customFormNew input,select,textarea').each(function (i, v) {
        if ($(this).is('select')) {

            //let name = $(this).attr("name");
            //let value = $(this).find('option:selected').text();
            //let id = $(this).attr("id");

            //$(this).closest('div').append("<input type='text' class='form-control' readonly id='" + id + "_text' value='" + value + "' name='" + name + "_text' />");

            //$(this).hide();
            //$('[data-id="' + name + '"]').hide();



        }
        if ($(this).is('input [type="radio"]').length > 0) {
            $(this).prop('disabled', true);
        } else {
            if ($(this).attr("name") == "langId") {

            } else {
                $(this).prop('readonly', true);
                $(this).prop('disabled', true);
            }

        }
    });


    $('#customFormNew button, input[type=button], input[type=submit]').each(function (i, v) {
        $(this).addClass("disabled");
        $(this).attr("disabled", true);
        $(this).hide();
    });


}

var ticketOtherformlist = [208506, 208508, 208509, 208517, 208510, 208511, 208512, 208513, 208514, 208518, 208519, 208495, 208546];
function newListModify(formid, newList, isEdit) {

    if (ticketOtherformlist.find(x => x == formid)) {

        if (isEdit) {
            if (newList.findIndex(x => x.name == "Updated_User_Id") > -1) {
                var index = newList.findIndex(x => x.name == "Updated_User_Id");
                newList[index]["value"] = getCurrentUserId();
            } else {
                newList.push({ name: "Updated_User_Id", value: getCurrentUserId() });
            }
        } else {

            if (newList.findIndex(x => x.name == "Created_User_Id") > -1) {
                var index = newList.findIndex(x => x.name == "Created_User_Id");
                newList[index]["value"] = getCurrentUserId();
            } else {
                newList.push({ name: "Created_User_Id", value: getCurrentUserId() });
            }
        }
    }

    return newList;
}

function resizeIFrameToFitContent(iFrame) {
    //iFrame.width  = iFrame.contentWindow.document.body.scrollWidth;
    if (iFrame != null) {
        iFrame.height = iFrame?.contentWindow.document.body?.scrollHeight;
    }
}

function getParameterByName(name, url = window.location.href) {
    name = name.replace(/[\[\]]/g, '\\$&');
    var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, ' '));
}

function formGenerateDataAfterCall(formid, data) {

    if (formid == 208525) {
        data.MasterFormId = 208493;
    }

    return data;

}

function GetGeneratedFormDataUrl(formid, isEdit) {

    if (formid == 208491) {
        return "ContractFormEntry";
    }
    if (formid == 208495) {
        return "TicketFormEntry";
    }

    if (formid == 208493) {
        return "ClientFormEntry";
    }

    if (formid == 208530) {
        return "ClientEndorse";
    }

    if (formid == 208512) {
        return "SaveOperatorReport";
    }


    if (formid == 208517) {
        return "SaveClaimFormEntry";
    }




    return "GeneratedFormData";
}

function AfterSubmitSuccess(formid, isEdit, response, $state) {
    //if (ticketOtherformlist.find(x => x == formid)) {
    //    window.location.reload();
    //}

    if (formid == 208506) {
        if (!isEdit) {
            ticketId = $("#Ticket_Id").val();
            UpdateTicketStatus(ticketId, "In progress")
        }
    }

    var formids = [208491, 208501, 208495, 208506, 208508, 208512, 208517, 208530, 208518, 208513, 208519];

    if (formids.find(x => x == formid)) {

        if (isEdit) {
            location.reload();
        } else {
            if (formid == 208491) {
                $state.go("contractedit", { formId: formid, formGroupKey: response.formGroupKey, Id: response.Id, popup: "1" });
            } else if (formid == 208501) {
                $state.go("itemtemplatesedit", { formId: formid, formGroupKey: response.formGroupKey, Id: response.Id, popup: "1" });
            } else if (formid == 208495) {
                $state.go("ticketedit", { formId: formid, formGroupKey: response.formGroupKey, Id: response.Id, popup: "1" });
            }
            else if (formid == 208506) {
                $state.go("orderDetailsEdit", { formId: formid, formGroupKey: response.formGroupKey, Id: response.Id, popup: "1" });
            }
            else if (formid == 208508 || formid == 208512 || formid == 208517 || formid == 208530 || formid == 208518 || formid == 208513 || formid == 208519) {

                $state.go("editFormEntryData", { formId: formid, formGroupKey: response.formGroupKey, Id: response.Id, popup: "1" });
            }
            else {
                location.reload();
            }
        }

    } else {

        location.reload();
    }

}

function groupbyTabulator(formid, tabulatorId) {
    if (formid == "208491") {
        if (tabulatorId == "formGeneratorTabulatorTabulator_Contract_Quotation") {
            window["tabulators"][tabulatorId].setGroupBy("Template_Id");
        }
    }

}

function GetChildFormParams(formid, id) {

    if (formid == 208493) {
        return "&cname=Client_Id&value=" + id;
    }

    if (formid == 208491) {
        return "&cname=Contract_Id&value=" + id;
    }

    return undefined;
}

function EditDataModify(formid, tempEditData, isEdit) {
    if (formid == 208491) {
        var pass_opt = $('input[name="Password_Option"]:checked').val();
        if (pass_opt.toLowerCase() == 'yes') {
            $('#Text_password').removeAttr("disabled");
        } else {
            $('#Text_password').attr('disabled', true).val('');
        }

        var Sales_Person = tempEditData['Sales_Person_Id'];
        console.log(tempEditData);
        var SalesPersonList = [];
        $('#Sales_Person').empty();
        $('#Sales_Person').prop("disabled", true);
        $('#Sales_Person').append(`<option selected value="">Loading sales person...</option>`);
        setTimeout(function () {
            ReferenceDropDown.GetAllSalesPerson().then(function (response) {

                var result = response.Data;
                SalesPersonList = result;
                $('#Sales_Person').prop("disabled", false);
                $('#Sales_Person').empty();
                $('#Sales_Person').append('<option value="">Select Sales Person</option>');
                result.forEach(x => {
                    if (Sales_Person == x.Id) {
                        $('#Sales_Person').append(`<option selected value="${x.Id}">${x.English_Name}</option>`);
                    } else {
                        $('#Sales_Person').append(`<option value="${x.Id}">${x.English_Name}</option>`);
                    }

                });

            }, function (err) {
            });
        }, 800);


        $('#Sales_Person').change(function () {

            var id = $(this).val();

            if (id && id != '') {

                var salesPerson = SalesPersonList.find(x => x.Id == id);
                $('#Sales_Phone_Number').val(salesPerson.Mobile_No);
            } else {
                $('#Sales_Phone_Number').val('');
            }
        });

    }


    if (formid == 208506) {
        $('#Pump_category').trigger("change");
        var Pump_number = tempEditData['Pump_number'];
        var Operator_Name = tempEditData['Operator_Name'];
        var Part_time_pipe_fixer_name = tempEditData['Part_time_pipe_fixer_name'];

        var Ticket_Id = tempEditData['Ticket_Id_Id'];
        var Pump_category_contract = tempEditData['Pump_category_contract'];

        $('#Pump_category').attr('data-reference', Pump_number);
        $('#Pump_category').attr('data-reference-2', Operator_Name);



        ReferenceDropDown.PartTimeUsers().then(function (response) {
            var result = response.Data;
            $('#Part_time_pipe_fixer_name').empty();
            $('#Part_time_pipe_fixer_name').append('<option value="">Select Part Time</option>');
            result?.forEach(x => {
                $('#Part_time_pipe_fixer_name').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
            });
            $('#Part_time_pipe_fixer_name').selectpicker({});

            if (Array.isArray(Part_time_pipe_fixer_name)) {

                $('#Part_time_pipe_fixer_name').val(item2);

                $('#Part_time_pipe_fixer_name').selectpicker('refresh');

            } else if (Part_time_pipe_fixer_name && Part_time_pipe_fixer_name.split(',').length > 0) {

                var item2 = [];
                Part_time_pipe_fixer_name.split(',').forEach(x => item2.push(x));

                $('#Part_time_pipe_fixer_name').val(item2);

                $('#Part_time_pipe_fixer_name').selectpicker('refresh');
            } else {
                if (isNumeric(Part_time_pipe_fixer_name)) {

                    var item2 = [Part_time_pipe_fixer_name];
                    $('#Part_time_pipe_fixer_name').val(item2);

                    $('#Part_time_pipe_fixer_name').selectpicker('refresh');
                }
            }


        });

        ReferenceDropDown.PumpCategoryFromContract(Ticket_Id).then(function (response) {
            var result = response.Data;

            $('#Pump_category_contract').empty();
            $('#Pump_category_contract').append(`<option value=''></option>`);
            result.forEach(x => {
                $('#Pump_category_contract').append(`<option value="${x.Id}">${x.Item_Type} (${x.Item_number})</option>`);
            });
            $('#Pump_category_contract').val(Pump_category_contract);

        });


        ReferenceDropDown.OperatorsUsers().then(function (response) {
            var result = response.Data;
            $('#Operator_Name').empty();
            $('#Operator_Name').append('<option value="">Select Operator</option>');
            result?.forEach(x => {
                $('#Operator_Name').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
            });
            $('#Operator_Name').val(Operator_Name);
        });


    }

    if (formid == 208494) {
        var Prefer_Operator = tempEditData['Prefer_Operator'];
        ReferenceDropDown.OperatorsUsers().then(function (response) {
            var result = response.Data;
            $('#Prefer_Operator').empty();
            $('#Prefer_Operator').append('<option value="">Select Operator</option>');
            result?.forEach(x => {
                $('#Prefer_Operator').append(`<option value="${x.Id}">${x.English_Name}  (${x.District_Name})</option>`);
            });
            $('#Prefer_Operator').selectpicker({});

            if (Array.isArray(Prefer_Operator)) {

                $('#Prefer_Operator').val(item2);

                $('#Prefer_Operator').selectpicker('refresh');

            } else if (Prefer_Operator && Prefer_Operator.split(',').length > 0) {

                var item2 = [];
                Prefer_Operator.split(',').forEach(x => item2.push(x));

                $('#Prefer_Operator').val(item2);

                $('#Prefer_Operator').selectpicker('refresh');
            } else {
                if (isNumeric(Prefer_Operator)) {

                    var item2 = [Prefer_Operator];
                    $('#Prefer_Operator').val(item2);

                    $('#Prefer_Operator').selectpicker('refresh');
                }
            }


        });
    }

    if (formid == 208495) {


        var id = tempEditData['Customer_Company_Id'];
        var contract_no = tempEditData['Contract_No_Id'];
        /* angular.element(document.getElementById('Contract_No')).scope().BindContracts(id);*/
        var data = {
            "action": 32,
            "formId": 208491,
            "filter": { "field": "f.Customer_Company", "type": "=", "value": id }
        };
        $('#Contract_No').empty();
        $("#Contract_No").append(`<option value="0">select</option>`);
        ReferenceDropDown.ContractList(data).then(function (response) {
            var result = response.data;

            if (Array.isArray(result) && result.length > 0) {
                for (var i = 0; i < result.length; i++) {
                    if (result[i].Id == contract_no) {
                        $("#Contract_No").append(`<option selected value="${result[i].Id}">${result[i].Contract_Ref} (${result[i].Site_Name})</option>`);
                    } else {
                        $("#Contract_No").append(`<option value="${result[i].Id}">${result[i].Contract_Ref} (${result[i].Site_Name})</option>`);
                    }
                }

                $("#Contract_No").prop("disabled", true);
                $("#Customer_Company").prop("disabled", true);

            }

        });



    }

    if (formid == 208484) {
        if (isEdit && $('form#customFormNew select#Role_Id').length > 0) {
            var value = $('form#customFormNew select#Role_Id').val();

            if (Array.isArray(value)) {

                if (value.includes('3')) {
                    $('.border-Client_Id').removeClass("hide");
                } else {
                    $('.border-Client_Id').addClass("hide");
                }
            } else {
                if (value == '3') {
                    $('.border-Client_Id').removeClass("hide");
                } else {
                    $('.border-Client_Id').addClass("hide");
                }
            }

        }
    }

}

$(document).ready(function () {
    // Your code here
});

function isNumeric(str) {
    if (typeof str != "string") return false // we only process strings!  
    return !isNaN(str) && // use type coercion to parse the _entirety_ of the string (`parseFloat` alone does not do this)...
        !isNaN(parseFloat(str)) // ...and ensure strings of whitespace fail
}

var ReferenceDropDown = {

    PartTimeUsers: function () {
        return new Promise(function (resolve, reject) {
            $.ajax({
                type: "POST",
                url: BASE_URL + "Admin/GetAllPartTimeUsers",
                contentType: "application/json",
                datatype: "json",
                success: function (data) {
                    resolve(data);
                }
            });
        });

    },
    OperatorsUsers: function () {
        return new Promise(function (resolve, reject) {
            $.ajax({
                type: "POST",
                url: BASE_URL + "Admin/GetAllOperators",
                contentType: "application/json",
                datatype: "json",
                success: function (data) {
                    resolve(data);
                }
            });
        });

    },

    ContractList: function (data) {
        return new Promise(function (resolve, reject) {
            $.ajax({
                type: "POST",
                url: BASE_URL + "FormAPI/GetFormRecordList",
                contentType: "application/json",
                datatype: "json",
                data: JSON.stringify(data),
                success: function (data) {
                    resolve(data);
                }
            });
        });

    },
    PumpCategoryFromContract: function (id) {
        return new Promise(function (resolve, reject) {
            $.ajax({
                type: "POST",
                url: BASE_URL + "Admin/GetPumpCategoryFromContract/" + id,
                contentType: "application/json",
                datatype: "json",
                success: function (data) {
                    resolve(data);
                }
            });
        });

    },
    GetAllSalesPerson: function () {
        return new Promise(function (resolve, reject) {

            $.ajax({
                type: "POST",
                url: BASE_URL + "Admin/GetAllSalesPerson",
                contentType: "application/json",
                datatype: "json",
                success: function (response) {
                    resolve(response);
                },
                error: function (err) {
                    reject(err);
                }
            });

        });
    }

};

function UpdateTicketStatus(ticketId, status) {
    var data = null;
    $.ajax({
        url: "/Admin/UpdateTicketStatus",
        method: "POST",
        async: false,
        data: {
            TicketId: ticketId,
            Status: status
        },
        success: function (response) {
            data = response;
        },
        error: function () {
            data = null
        }
    })
    return data;
}

function OnetoManyTabulatorHeader($scope, formid, columns, tabularId) {

    if (formid == 208506) {

        var data = getAccessibilityData();

        if (data.result.Data[0] != undefined) {
            if (data.result.Data[0].Role_Id == '2') {
                if (columns.find(x => x.field == "Quantity")) {

                    var index = columns.findIndex(x => x.field == "Quantity");
                    var col = columns[index];
                    col.editor = "number";
                    columns[index] = col;
                }
            }

        }
        columns = columns.filter(x => x.field != 'editRow');

    }

    if (tabularId == "formGeneratorTabulatorPipeDetails_Tabulator") {


        var addAccess = checkAccess(formid, "Add");
        var delAccess = checkAccess(formid, "Delete");


        if (columns.find(x => x.field == "Pipe_Rate_By")) {

            var index = columns.findIndex(x => x.field == "Pipe_Rate_By");
            var col = columns[index];
            col.formatter = function (cell, formatter) {

                var langId = "1";
                if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                    langId = localStorage.getItem("globalLangForm");
                }
                else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    langId = localStorage.getItem("globalLang");
                }
                else {
                    langId = "1";
                }

                let text = (cell.getData().Pipe_Rate_By == 'Fixed pipe') ? "Fixed_Pipe" : cell.getData().Pipe_Rate_By;
                let multi_text = $scope.translation[text];
                return multi_text;
            };
            columns[index] = col;
        }

        if (!addAccess) {
            $("#btnAddRecord_tabulator_PipeDetails_Tabulator").hide();
        }

        if (!delAccess) {
            $(".delete-tabulator-row-hard").hide();
        }

    }

    if (tabularId == "formGeneratorTabulatorTabulator_Contract_Quotation") {

        columns.unshift(
            {
                title: '<input type="checkbox" class="select-all-row" aria-label="select all rows" />',
                field: 'IsSelected',
                formatter: function (cell, formatterParams, onRendered) {
                    return '<input type="checkbox" class="select-row" aria-label="select this row" />';
                },
                width: 100,
                headerSort: false,
                headerFilter: false,
                cssClass: 'text-center',
                frozen: true,
                tooltips: false,
                resizable: false,
                cellClick: function (e, cell) {
                    var element = cell.getElement();
                    var chkbox = element.querySelector('.select-row');
                    if (cell.getData().IsSelected) {
                        cell.getRow().deselect();
                        document.querySelector('.select-all-row').checked = false;
                    } else {
                        cell.getRow().select();
                        if (cell.getColumn().getTable().getSelectedRows().length === cell.getColumn().getTable().getDataCount()) {
                            document.querySelector('.select-all-row').checked = true;
                        }
                    }
                    chkbox.checked = !cell.getData().IsSelected;
                    cell.getData().IsSelected = !cell.getData().IsSelected;

                    var a = [];
                    cell.getColumn().getTable().getSelectedRows().forEach(x => a.push({
                        Id: x.getData().Id,
                        Item_Number: (parseInt(x.getPosition(true)) + 1)
                    }));
                    localStorage.setItem("ContractPrintableQuotation", JSON.stringify(a));
                },
                headerClick: function (e, column) {
                    if (column.getTable().getSelectedRows().length !== column.getTable().getDataCount()) {
                        document.querySelectorAll('.select-row,.select-all-row').forEach(cb => cb.checked = true);
                        column.getTable().selectRow();
                    } else {
                        document.querySelectorAll('.select-row,.select-all-row').forEach(cb => cb.checked = false);
                        column.getTable().deselectRow();
                    }
                    column.getCells().forEach(cell => cell.getData().IsSelected = !cell.getData().IsSelected);

                    var a = [];
                    column.getTable().getSelectedRows().forEach(x => a.push({
                        Id: x.getData().Id,
                        Item_Number: (parseInt(x.getPosition(true)) + 1)
                    }));
                    localStorage.setItem("ContractPrintableQuotation", JSON.stringify(a));

                }
            });

        var editinputcolumns = ['Item_Number', 'Item_Description', 'Is_Pump_Machine', 'Description_2', 'Item_Photo', 'Item_Unit', 'Item_Size', 'Item_Brand', 'Item_Standard', 'Item_Remarks'];
        var editnumbercolumns = ['Price', 'Discount', 'Discount', 'Item_Day_Rate', 'Item_Month_Rate', 'Item_Unit_Rate'];

        editinputcolumns.forEach(col => {

            if (columns.find(x => x.field == col)) {

                var index = columns.findIndex(x => x.field == col);
                var col = columns[index];
                col.editor = "input";
                columns[index] = col;
            }

        });

        editnumbercolumns.forEach(col => {

            if (columns.find(x => x.field == col)) {

                var index = columns.findIndex(x => x.field == col);
                var col = columns[index];
                col.editor = "number";
                columns[index] = col;
            }

        });


        var index = columns.findIndex(x => x.field == "Template_Id");
        var col = columns[index];
        col.formatter = function (cell, formatter) {
            if (cell.getData().Template_Id == null || cell.getData().Template_Id == "null" || cell.getData().Template_Id == "-1") {
                var temp_options = "<option value='-1'>Select template</option>";
                var raw_options = [];

                cell.getTable().getRows().forEach(x => {
                    if (raw_options.length > 0) {
                        if (raw_options.find(y => y.Template_Id_Id == x.getData().Template_Id_Id) == null && (x.getData().Template_Id != null && x.getData().Template_Id != "null" && x.getData().Template_Id != "-1")) {
                            raw_options.push(x.getData());
                        }
                    } else {
                        if (x.getData().Template_Id != null && x.getData().Template_Id != "null" && x.getData().Template_Id != "-1") {
                            raw_options.push(x.getData());
                        }
                    }

                });

                raw_options.forEach(x => {
                    temp_options += `<option value="${x.Template_Id_Id}">${x.Template_Id}</option>`;
                })

                return `<select class="form-control" onchange="angular.element(this).scope().UpdateQuotationItemTemplate('${cell.getData().Id}', this)">${temp_options}</select>`;
            } else {
                return cell.getData().Template_Id
            }

        }

        columns[index] = col;

        var removeColumnName = ['editRow'];
        columns = columns.filter(x => !removeColumnName.find(y => x.field && x.field == y));

    }


    return columns;

}

function FormRecordsCustomCellFormatter($scope, formid, columns) {
    if (columns.find(x => x.field == "Status")) {

        var index = columns.findIndex(x => x.field == "Status");
        var col = columns[index];
        col.formatter = function (cell, formatter) {
            if (cell.getData().Status == null || cell.getData().Status == "") {
                return "";
            } else {
                let trnslt = $scope.translation[cell.getData().Status];

                if (trnslt == undefined || trnslt == null || trnslt == "") {
                    return cell.getData().Status;
                } else {
                    return trnslt;
                }

            }
        };
        columns[index] = col;
    }

    if (columns.find(x => x.field == "Contract_Status")) {

        var index = columns.findIndex(x => x.field == "Contract_Status");
        var col = columns[index];
        col.formatter = function (cell, formatter) {
            if (cell.getData().Contract_Status == null || cell.getData().Contract_Status == "") {
                return "";
            } else {
                let trnslt = $scope.translation[cell.getData().Contract_Status];

                if (trnslt == undefined || trnslt == null || trnslt == "") {
                    return cell.getData().Contract_Status;
                } else {
                    return trnslt;
                }

            }
        };
        columns[index] = col;
    }
}