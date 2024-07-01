(function () {

    'use strict';
    FormGeneratorApp.controller('dcpInvoicePdfController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.InvoiceData = [];
        $scope.InvoiceNo = "";

        $scope.PdfMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Action, field: "Action", formatter: function (cell, formatter) {
                        return `<a target="_blank" href="${cell.getData().Pdf_Path.replace("~", "..")}" class="btn btn-primary" style="color:white;">PDF</a>`
                    }
                },
                { title: $scope.translation.Customer_Name, field: 'Customer_Name', headerFilter: "input" },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref', headerFilter: "input" },
                { title: $scope.translation.Site_name, field: 'Site_Name', headerFilter: "input" },
                {
                    title: $scope.translation.Invoice + ' #', field: 'Invoice_Number', headerFilter: "input"
                },
                { title: $scope.translation.Created_By, field: 'English_Name', headerFilter: "input" },
                {
                    title: $scope.translation.Created_At, field: 'created_at', headerFilter: "input", formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD");
                    }
                },
            ];

            $timeout(function () {
                var options = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return cell.getValue();
                    },
                    height: "530px",
                    layout: "fitDataFill",
                    responsiveLayout: false,
                    initialSort: [
                        { column: "created_at", dir: "desc" }
                    ],
                    selectable: true,
                    persistenceID: "persisrecords",
                    persistenceMode: true,
                    persistentLayout: true,
                    persistence: {
                        sort: false, //persist column sorting
                        filter: false, //persist filter sorting
                        columns: false, //persist columns
                    },
                    persistenceWriterFunc: function (id, type, data) {
                        localStorage.setItem(id + "-" + type, JSON.stringify(data));
                    },
                    persistenceReaderFunc: function (id, type) {
                        //id - tables persistence id
                        //type - type of data being persisted ("sort", "filter", "group", "page" or "columns")
                        var data = localStorage.getItem(id + "-" + type);
                        var dataParse = JSON.parse(data);
                        if (!DataService.isEmpty(data) && type == "columns") {
                            _.each(headers, function (item) {
                                var exists = _.findWhere(dataParse, {
                                    field: item.field
                                });
                                if (!DataService.isEmpty(exists)) {
                                    exists.visible = item.visible;
                                }
                            })
                        }
                        else if (type == "page") {
                            if (!DataService.isEmpty(data) && $scope.paginationSizeFormRecords != 0)
                                dataParse.paginationSize = $scope.paginationSizeFormRecords;
                        }
                        return data ? dataParse : false;
                    },
                    columns: columns,
                    footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                    dataLoaded: function (data) {
                        //data - all data loaded into the table                        
                        var count = 0;
                        if (data.length > 0)
                            count = data[0].total_records;
                        //$('#form-records .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                    },
                    /// pagination: "local",              
                    ajaxFiltering: true,
                    ajaxSorting: true,
                    ajaxLoader: true,
                    ajaxURL: BASE_URL + "Invoice/GetAllInvoicePdf/",
                    ajaxConfig: "POST", //ajax HTTP request type
                    ajaxContentType: "json",
                    ajaxParams: {}, //ajax parameters
                    ajaxProgressiveLoad: "scroll",
                    ajaxProgressiveLoadScrollMargin: 75,
                    ajaxRequesting: function (url, params) {

                        var called = true;
                        if (params.sorters.length == 0) {
                            params.sorters.push({ field: "created_at", dir: "desc" });
                        }
                        if (called)
                            $('#form-records2').block({ message: '<h4>Getting Form Records...</h4>' });
                        return called; //abort ajax request
                    },
                    ajaxResponse: function (url, params, response) {
                        //url - the URL of the request
                        //params - the parameters passed with the request
                        //response - the JSON object returned in the body of the response.
                        $('#form-records2').unblock();
                        $.unblockUI();
                        if (!DataService.isEmpty(response.data)) {

                            return response;
                        }
                        else {

                            return response;
                        }

                    },
                    paginationSize: $scope.paginationSizeFormRecords,

                };
                $scope.tabulator2 = initTabulator('form-records2', options);

            }, 150);
            $('.form-builder-loader2').hide();
        };

        $scope.PdfMaster();

        $scope.deleteInvoicePdf = function () {

            var selectedRows = $scope.tabulator2.getSelectedData();

            if (selectedRows.length == 0) {
                alert($scope.translation.Please_select_atleast_one_pdf);
                return;
            }

            var selectedIds = "";

            selectedRows.forEach(x => {
                selectedIds += "," + x.Id
            });

            if (selectedIds != "") {

                selectedIds = selectedIds.substring(1, selectedIds.length);

                if (confirm($scope.translation.Are_you_sure_you_want_to_delete + " " + selectedRows.length + " PDFs?")) {
                    adminService.postAsync('Invoice/DeleteInvoicePdfRows', { Ids: selectedIds }).then(function (response) {
                        notifierService.notifyMessage((response.data.Status) ? 'success' : 'error', (response.data.Status) ? 'Success' : 'Error', response.data.Message);
                        $scope.PdfMaster();
                    })
                }

            }
        }

    });

    FormGeneratorApp.controller('dcpInvoiceController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.InvoiceData = [];
        $scope.CustomerList = [];
        $scope.InvoiceNo = "";

        $scope.ExportToExcel = function () {
            debugger;
            var date = new Date();
            var fileName = "InvoiceMaster_" + moment(date).format("DD_MM_YYYY")
            $scope.newInvoiceTabulator.download("xlsx", fileName + ".xlsx", { sheetName: "Invoice Master Records" });
        }

        $scope.UpdateCustomers = true;

        $scope.showModalForEditInvoice = function (id, type, quotation, ticket) {
            adminService.postAsync('Invoice/GetSingleInvoiceItem', { id: id }).then(function (response) {

                var result = response.data;
                $scope.InvoiceItem = null;
                
                if (result.Status) {

                    if (result.Data.Invoice_Item_Type == 'Ticket') {
                        result.Data.TicketDate = (result.Data.TicketDate != null) ? moment(result.Data.TicketDate).format("YYYY-MM-DD") : "--";
                        result.Data.Ticket_No = (result.Data.Ticket_No != null) ? result.Data.Ticket_No : "--";
                        if (result.Data.Status == "System") {
                            $("#modalStatusSelector2").prop("disabled", true);
                            $("#modalStatusSelector2").val("Manual");
                        } else {
                            $("#modalStatusSelector2").prop("disabled", false);
                            $("#modalStatusSelector2").val(result.Data.Status);
                        }

                        //$("#modalStatusSelector").val(result.Data.Status)
                        //$scope.InvoiceItem = result.Data;
                        //$("#EditInvoiceModal").modal("show");
                    } else {
                        $("#modalStatusSelector2").prop("disabled", false);
                        $("#modalStatusSelector2").val(result.Data.Status);
                    }

                    (result.Data.Item_description == null) ? $("#txtItemDescription").val('') : $("#txtItemDescription").val(result.Data.Item_description)
                    $scope.InvoiceItem = result.Data;

                    $("#EditInvoiceModal2").modal("show");

                }

            });
        }

        $scope.CloseInvoiceUpdateModal = function () {
            $("#EditInvoiceModal").modal("hide");
            $scope.InvoiceItem = "";

        }

        $scope.CloseInvoiceUpdateModal2 = function () {
            $("#EditInvoiceModal2").modal("hide");
            $scope.InvoiceItem = "";

        }

        $scope.UpdateInvoiceStatus = function () {
            adminService.postAsync('Invoice/UpdateInvoiceStatus', { id: $scope.InvoiceItem.InvoiceId, Status: $("#modalStatusSelector option:selected").val() }).then(function (response) {

                var result = response.data;

                if (result.Status) {
                    $scope.InvoiceItem = result.Data;
                    notifierService.notifyMessage('success', 'Success', "Status Updated Successfully");
                    $("#EditInvoiceModal").modal("hide");
                    $scope.InvoiceItem = "";
                    $scope.InvoiceMaster();
                }

            })
        }

        $scope.UpdateInvoiceItem = function () {
            //        
            var finalData = {
                Id: $scope.InvoiceItem.InvoiceId,
                Invoice_Item_Quantity: $("#txtItemQuantity").val(),
                Invoice_Item_Price: $("#txtItemPrice").val(),
                Invoice_Item_Description: $("#txtItemDescription").val(),
                Quotation_Item_Id: $scope.InvoiceItem.Id,
                Invoice_Item_Rate_By: $scope.InvoiceItem.Invoice_Item_Rate_By
            }

            adminService.postAsync('Invoice/UpdateInvoiceItem', { model: finalData, Status: $("#modalStatusSelector2 option:selected").val(), ItemType: $scope.InvoiceItem.Invoice_Item_Type }).then(function (response) {

                var result = response.data;

                if (result.Status) {
                    $scope.InvoiceItem = result.Data;
                    notifierService.notifyMessage('success', 'Success', "Status Updated Successfully");
                    $("#EditInvoiceModal2").modal("hide");
                    $scope.InvoiceItem = "";
                    $scope.InvoiceMaster();
                }

            })
        }

        $scope.GenerateInvoiceNumber = function () {
            adminService.postAsync('Invoice/GenerateInvoiceNumber', {}).then(function (response) {
                $scope.InvoiceNo = response.data.Data;
            })
        }

        $scope.GenerateInvoiceNumber();

        $scope.BindCustomerContracts = function () {
            var cust = $("#customer-selector option:selected").val();
            var fromDate = $("#from-date").val();
            var toDate = $("#to-date").val();

            if ($("#combine-checkbox").is(":checked")) {
                $scope.InvoiceMaster((cust == '-1') ? null : cust, (fromDate == '') ? null : fromDate, (toDate == '') ? null : toDate, ["Item_name"]);
            } else {
                $scope.InvoiceMaster((cust == '-1') ? null : cust, (fromDate == '') ? null : fromDate, (toDate == '') ? null : toDate);
            }
        }

        $scope.DeleteManualRows = function () {
            debugger
            var selectedRows = $scope.newInvoiceTabulator.getSelectedData();

            if (selectedRows.length == 0) {
                alert($scope.translation.Please_select_atleast_one_manually_generated_invoice_item);
                return;
            }

            if (selectedRows.filter(x => x.Invoice_Item_Type == "Ticket").length > 0) {
                swal({
                    icon: "error",
                    title: "Warning",
                    text: $scope.translation.Only_Manually_generated_Invoice_items_can_be_deleted_Please_select_manually_generated_invoice_items_only
                })
                return;
            }

            var selectedIds = "";

            selectedRows.forEach(x => {
                selectedIds += "," + x.InvoiceId
            });

            if (selectedIds != "") {

                selectedIds = selectedIds.substring(1, selectedIds.length);

                if (confirm($scope.translation.Are_you_sure_you_want_to_delete + " " + selectedRows.length + " " + $scope.translation.items + "?")) {
                    adminService.postAsync('Invoice/DeleteInvoiceRows', { Ids: selectedIds }).then(function (response) {
                        notifierService.notifyMessage((response.data.Status) ? 'success' : 'error', (response.data.Status) ? 'Success' : 'Error', response.data.Message);
                        $scope.InvoiceMaster();
                    })
                }

            }


        }

        $scope.GeneratePDF = function () {

            var customer = $("#customer-selector option:selected").val();
            if (customer == "-1" || customer == "") {
                alert($scope.translation.Please_select_customer);
                return;
            }

            var selectedRows = $scope.newInvoiceTabulator.getSelectedData();
            if (selectedRows.length == 0) {
                alert($scope.translation.please_select_atleast_one_item_for_the_invoice);
                return;
            }

            var contracts = [];

            selectedRows.forEach(x => {
                if (contracts.length == 0) {
                    contracts.push(x.Contract_Id)
                } else {
                    if (contracts.filter(y => y == x.Contract_Id).length == 0) {
                        contracts.push(x.Contract_Id)
                    }
                }

            });

            if (contracts.length > 1) {
                alert($scope.translation.Please_select_items_from_one_contract);
                return;
            }

            var invoiceNumber = $scope.InvoiceNo.trim();
            if (invoiceNumber == "-1" || invoiceNumber == "") {
                alert($scope.translation.Please_enter_a_invoice_number);
                return;
            }

            if (confirm($scope.translation.you_are_about_to_create_a_invoice_with + " " + selectedRows.length + " " + $scope.translation.items_Are_you_sure_to_create_this_invoice + "?")) {
                $rootScope.$emit("ShowLoading");
                var ItemsList = [];

                selectedRows.forEach(x => {
                    ItemsList.push({
                        Invoice_Item_Id: x.InvoiceId,
                        Contract_Id: x.Contract_Id,
                        Original_Item_Id: x.Id,
                        Quantity: x.Quantity,
                        Discount: parseFloat(x.Discount),
                        Price: x.Item_Price,
                        Total: (parseFloat(x.Quantity) * parseFloat(x.Item_Price)) * ((100 - parseFloat(x.Discount)) / 100),
                        Item_Number: x.Item_name,
                        Item_Description: x.Item_description,
                        Ticket_Date: moment(x.TicketDate).format("DD/MM/YY")
                    })
                })

                var formdata = {
                    invoice: {
                        Invoice_Number: invoiceNumber,
                        Customer_Id: customer,
                        Contract_Id: selectedRows[0].Contract_Id
                    },
                    items: ItemsList
                }

                adminService.postAsync('Invoice/CreateNewInvoicePDf', { model: formdata }).then(function (response) {
                    if (response.data.Status) {
                        $rootScope.$emit("HideLoading");
                        notifierService.notifyMessage("success", "Success", "PDF Saved Successfully!")
                        $scope.GenerateInvoiceNumber();
                        window.open(response.data.Data.replace('~', ''), "_blank");
                        $scope.UpdateCustomers = true;
                        $scope.InvoiceMaster();
                    } else {
                        notifierService.notifyMessage("error", "Failed", response.data.Message);
                    }

                });
            }


        }


        $scope.manageSelectAll = function () {

            var value = $("#selectAllInput").is(":checked");
            //        
            if (value) {
                $("#selectAllLabel").text($scope.translation.Deselect_All)
                $("#selectAllLabel").removeClass("btn-primary")
                $("#selectAllLabel").addClass("btn-danger")
                $scope.newInvoiceTabulator.selectRow();
                $scope.newInvoiceTabulator.getSelectedData().forEach(x => {
                    $("#Item_" + x.InvoiceId).prop("checked", true)
                })
                /*$("input[id^=Inv_Item]").prop("checked", true);*/
            } else {
                $("#selectAllLabel").text($scope.translation.Select_All)
                $("#selectAllLabel").addClass("btn-primary")
                $("#selectAllLabel").removeClass("btn-danger")
                $scope.newInvoiceTabulator.getSelectedData().forEach(x => {
                    $("#Item_" + x.InvoiceId).prop("checked", false)
                })
                $scope.newInvoiceTabulator.deselectRow();

                /*$("input[id^=Inv_Item]").prop("checked", false);*/
            }

        }

        $scope.UpdateContractItem = function (Item) {

            if ($("#Item_" + Item).is(":checked")) {
                $scope.newInvoiceTabulator.selectRow($scope.newInvoiceTabulator.getRows().filter(row => row.getData().InvoiceId == Item))
            } else {
                $scope.newInvoiceTabulator.deselectRow($scope.newInvoiceTabulator.getRows().filter(row => row.getData().InvoiceId == Item))
            }
        }

        $scope.InvoiceMaster = function (customer = null, fromDate = null, toDate = null, groupBy = ["Customer_Name", "Contract_Ref"]) {

            var columns = [
                {
                    title: $scope.translation.Action, field: "Action", formatter: function (cell, formatter) {
                        return `<button onclick="angular.element(this).scope().showModalForEditInvoice(${cell.getData().InvoiceId})" class="btn btn-primary" style="color:white; padding: 8px 10px;">Edit</button>
                                <input type="checkbox" class="btn btn-primary" onclick="angular.element(this).scope().UpdateContractItem(${cell.getData().InvoiceId})" id="Item_${cell.getData().InvoiceId}"/>`
                    }, download: false
                },
                { title: $scope.translation.Customer_Name, field: 'Customer_Name' },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref' },
                { title: $scope.translation.Site_name, field: 'Site_Name' },
                {
                    title: $scope.translation.Ticket + ' ' + $scope.translation.Date, field: 'TicketDate',
                    formatter: function (cell, formatter) {
                        return (cell.getData().TicketDate != null) ? moment(cell.getData().TicketDate).format("YYYY-MM-DD") : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? moment(value).format("YYYY-MM-DD") : "--";
                    }

                },
                {
                    title: $scope.translation.Ticket + ' #', field: 'Ticket_No', formatter: function (cell, formatter) {
                        return (cell.getData().Ticket_No != null) ? `<a href="#/ticket/edit/208495/${cell.getData().formGroupKey}/${cell.getData().TicketId}">${cell.getData().Ticket_No}</a>` : "--";
                    }
                },
                { title: $scope.translation.Item_Type, field: 'Item_Type' },
                {
                    title: $scope.translation.Quantity + " (0.5hr)", field: 'Quantity', formatter: function (cell, formatter) {
                        return `<div style="text-align:right">${cell.getData().Quantity}</div>`;
                    }
                },
                { title: $scope.translation.Item + ' #', field: 'Item_name' },
                { title: $scope.translation.Pump_machine + ' #', field: 'Pump_Number' },
                { title: $scope.translation.Item_Description, field: 'Item_description' },
                {
                    title: $scope.translation.PRICE, field: 'Item_Price', formatter: function (cell, formatter) {
                        return `<div style="text-align:right">${cell.getData().Item_Price.toFixed(2)}</div>`;
                    }
                },
                {
                    title: $scope.translation.DISCOUNT + "%", field: 'Discount', editor: 'number', formatter: function (cell, formatter) {
                        return `<div style="text-align:right">${parseFloat(cell.getData().Discount).toFixed(2)}</div>`;
                    }
                },
                {
                    title: $scope.translation.Total, field: 'Total', formatter: function (cell, formatter) {
                        return `<div style="text-align:right">${cell.getData().Total.toFixed(2)}</div>`;
                    }
                },
                {
                    title: $scope.translation.Status, field: 'Status', formatter: function (cell, formatter) {
                        return `<label style="color: ${(cell.getData().Status == "Cancelled") ? "#ff7373" : "black"};">${$scope.translation[cell.getData().Status]}</label>`
                    }
                }
            ];

            setTimeout(function () {
                let customOptions = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return cell.getValue();
                    },
                    downloadConfig: {
                        columnHeaders: true, //do not include column headers in downloaded table
                        columnGroups: false, //do not include column groups in column headers for downloaded table
                        rowGroups: false, //do not include row groups in downloaded table
                        dataTree: true, //do not include data tree in downloaded table
                    },
                    downloadRowRange: "active",
                    groupBy: groupBy,
                    //groupStartOpen: function (value, count, data, group) {
                    //    if (group.getSubGroups().length > 0) {
                    //        return group.getSubGroups()[0].getRows()[0].getData().Customer_Id == getParameterByName("Customer_Id");
                    //    } else {
                    //        return false;
                    //    }
                    //},
                    groupStartOpen: true,
                    groupHeader: [
                        function (value, count, data, group) {

                            if (groupBy == "Item_name") {
                                return value + "<span style='color:#d00; margin-left:10px;'>(" + count + " Items)</span>";
                            }
                            var tempCount = "<span style='color:#3B5885; margin-left:10px;'>(" + group.getSubGroups().length + ((group.getSubGroups().length == 1) ? " Contract" : " Contracts") + ")</span>";
                            return value + tempCount;
                        },
                        function (value, count, data, group) { //generate header contents for color groups

                            return value + " " + ((data.length > 0) ? ("(" + data[0].Site_Name + ")") : "") + " <span style='color:#d00; margin-left:10px;'>(" + count + " Items)</span>";
                        },
                    ],
                    height: "530px",
                    layout: "fitDataFill",
                    responsiveLayout: false,
                    initialSort: [
                        { column: "created_at", dir: "desc" }
                    ],
                    persistenceID: "persisrecords",
                    persistenceMode: true,
                    persistentLayout: true,
                    persistence: {
                        sort: false, //persist column sorting
                        filter: false, //persist filter sorting
                        columns: false, //persist columns
                    },
                    persistenceWriterFunc: function (id, type, data) {
                        localStorage.setItem(id + "-" + type, JSON.stringify(data));
                    },
                    persistenceReaderFunc: function (id, type) {
                        //id - tables persistence id
                        //type - type of data being persisted ("sort", "filter", "group", "page" or "columns")
                        var data = localStorage.getItem(id + "-" + type);
                        var dataParse = JSON.parse(data);
                        if (!DataService.isEmpty(data) && type == "columns") {
                            _.each(headers, function (item) {
                                var exists = _.findWhere(dataParse, {
                                    field: item.field
                                });
                                if (!DataService.isEmpty(exists)) {
                                    exists.visible = item.visible;
                                }
                            })
                        }
                        else if (type == "page") {
                            if (!DataService.isEmpty(data) && $scope.paginationSizeFormRecords != 0)
                                dataParse.paginationSize = $scope.paginationSizeFormRecords;
                        }
                        return data ? dataParse : false;
                    },
                    columns: columns,
                    footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                    dataLoaded: function (data) {
                        //data - all data loaded into the table                        
                        var count = 0;
                        if (data.length > 0)
                            count = data[0].total_records;
                        //$('#form-records .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                    },
                    /// pagination: "local",              
                    ajaxFiltering: true,
                    ajaxSorting: true,
                    ajaxLoader: true,
                    ajaxURL: BASE_URL + "Invoice/GetAllInvoiceItems/",
                    ajaxConfig: "POST", //ajax HTTP request type
                    ajaxContentType: "json",
                    ajaxParams: {
                        customer: customer,
                        fromDate: fromDate,
                        toDate: toDate
                    }, //ajax parameters
                    ajaxProgressiveLoad: "scroll",
                    ajaxProgressiveLoadScrollMargin: 75,
                    ajaxRequesting: function (url, params) {

                        var called = true;
                        if (params.sorters.length == 0) {
                            params.sorters.push({ field: "created_at", dir: "desc" });
                        }
                        if (called)
                            $('#form-records').block({ message: '<h4>Getting Form Records...</h4>' });
                        return called; //abort ajax request
                    },
                    ajaxResponse: function (url, params, response) {
                        //url - the URL of the request
                        //params - the parameters passed with the request
                        //response - the JSON object returned in the body of the response.
                        $('#form-records').unblock();
                        $.unblockUI();
                        if (!DataService.isEmpty(response.data)) {

                            $scope.InvoiceData.push(response.data);

                            return response;
                        }
                        else {

                            return response;
                        }

                    },
                    paginationSize: $scope.paginationSizeFormRecords,

                };
                $scope.newInvoiceTabulator = initTabulator('form-records', customOptions);
                setTimeout(function () {
                    
                    if ($scope.UpdateCustomers) {
                        
                        $scope.CustomerList = [];
                        var groups = $scope.newInvoiceTabulator.getGroups();
                        var subGroups = [];
                        var rows = [];

                        groups.forEach(x => {
                            subGroups.push(x.getSubGroups())
                        })

                        subGroups.forEach(x => {
                            var temp = [];
                            x.forEach(y => {
                                temp.push(y.getRows());
                            })
                            rows.push(temp);
                        })

                        for (var i = 0; i < rows.length; i++) {
                            let x = rows[i];
                            for (var j = 0; j < x[0].length; j++) {
                                let y = x[0][j];
                                let data = y.getData();
                                if (!($scope.CustomerList.find(x => x.Id == data.Customer_Id))) {

                                    $scope.CustomerList.push({
                                        Id: data.Customer_Id,
                                        Name: data.Customer_Name
                                    })
                                }
                            }
                        }
                        
                        $("#customer-selector").empty();
                        $("#customer-selector").append(`<option value="-1">Select Customer</option>`);
                        console.log($scope.CustomerList);
                        var drpdOptions = "";
                        $scope.CustomerList.forEach(x => {
                            drpdOptions += `<option value="${x.Id}">${x.Name}</option>`
                        })
                        $("#customer-selector").append(drpdOptions);
                        $scope.UpdateCustomers = false;
                    }

                    $("#customer-selector").select2({
                        width: '100%'
                    });

                }, 1000);
            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.InvoiceMaster();
    });

    FormGeneratorApp.controller('dcpNewInvoiceController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.SelectedItemList = [];


        $scope.BindCustomerMaster = function () {

            adminService.postAsync('Invoice/GetAllCustomers', {}).then(function (response) {

                var result = response.data;

                if (result.Status) {
                    $scope.CustomerList = result.Data;
                    $("#ddlCustomerSelector").select2({
                        width: '100%'
                    });
                }

            });
        }

        $scope.BindContractMaster = function () {

            $scope.ContractList = [];
            $(".tabulator-section").empty();
            $(".tabulator-section").append(`<div id="form-records"></div>`);
            $scope.SelectedItemList = [];

            if ($("#ddlCustomerSelector option:selected").val() == '-1') {
                return;
            }

            adminService.postAsync('Invoice/GetAllContracts', { ClientId: $("#ddlCustomerSelector option:selected").val() }).then(function (response) {

                var result = response.data;

                if (result.Status) {
                    $scope.ContractList = result.Data;
                }

            })

        }

        $scope.UpdateContractItem = function (Action, Item) {
            //        
            if (Action == 'Add') {
                $scope.tabulatorNew.selectRow($scope.tabulatorNew.getRows().filter(row => row.getData().Id == Item))
                $(".item-counter").text(($scope.tabulatorNew.getSelectedData().length) + " Items selected")
                $("#ItemAdd_" + Item).hide();
                $("#ItemRemove_" + Item).show();

            } else {
                $scope.tabulatorNew.deselectRow($scope.tabulatorNew.getRows().filter(row => row.getData().Id == Item))
                $(".item-counter").text(($scope.tabulatorNew.getSelectedData().length) + " Items selected")
                $("#ItemAdd_" + Item).show();
                $("#ItemRemove_" + Item).hide();
            }



        }

        $scope.CreateInvoice = function () {

            //        
            var selectedData = $scope.tabulatorNew.getSelectedData();

            if (selectedData.length <= 0) {
                alert("Select atleast 1 Item.");
                return;
            } else {
                if (selectedData.find(x => x.Quantity == '' || x.Quantity < 1 || x.Quantity == null)) {
                    alert($scope.translation.enter_a_valid_quantity);
                    return;
                }
            }


            $scope.SelectedItemList = [];

            selectedData.forEach(x => {
                $scope.SelectedItemList.push({
                    Quotation_Item_Id: x.Id,
                    Invoice_Item_Quantity: x.Quantity,
                    Invoice_Item_Rate_By: x.Rate_By,
                    Invoice_Item_Description: x.Item_Description
                })
            })


            let Customer_Id = $("#ddlCustomerSelector option:selected").val();

            if (confirm($scope.translation.you_are_about_to_create_a_invoice_with + " " + $scope.SelectedItemList.length + " " + $scope.translation.items + "?")) {
                adminService.postAsync('Invoice/CreateInvoice', { model: $scope.SelectedItemList }).then(function (response) {

                    var result = response.data;

                    if (result.Status) {
                        window.location.href = "#/dcp/invoice?Customer_Id=" + Customer_Id;
                    }

                })
            }


        }

        $scope.BindContractItemsMaster = function () {

            $scope.ContractId = $("#ddlContractSelector option:selected").val();
            $scope.SelectedItemList = [];

            if ($scope.ContractId != "" && $scope.ContractId != null && $scope.ContractId != undefined) {

                var QuantityEditor = function (cell, onRendered, success, cancel, editorParams) {
                    //cell - the cell component for the editable cell
                    //onRendered - function to call when the editor has been rendered
                    //success - function to call to pass thesuccessfully updated value to Tabulator
                    //cancel - function to call to abort the edit and return to a normal cell
                    //editorParams - params object passed into the editorParams column definition property

                    var editor = document.createElement("input");

                    editor.setAttribute("type", "number");

                    //create and style input
                    editor.style.padding = "3px";
                    editor.style.width = "100%";
                    editor.style.boxSizing = "border-box";

                    //Set value of editor to the current value of the cell
                    editor.value = cell.getValue()

                    //set focus on the select box when the editor is selected (timeout allows for editor to be added to DOM)
                    onRendered(function () {
                        editor.focus();
                        editor.style.css = "100%";
                    });

                    //when the value has been set, trigger the cell to update
                    function successFunc() {

                        success(editor.value);
                    }

                    editor.addEventListener("change", successFunc);
                    editor.addEventListener("blur", successFunc);

                    //return the editor element
                    return editor;
                };

                var RateByEditor = function (cell, onRendered, success, cancel, editorParams) {
                    //cell - the cell component for the editable cell
                    //onRendered - function to call when the editor has been rendered
                    //success - function to call to pass thesuccessfully updated value to Tabulator
                    //cancel - function to call to abort the edit and return to a normal cell
                    //editorParams - params object passed into the editorParams column definition property

                    var editor = document.createElement("select");

                    editor.setAttribute("type", "number");
                    $(editor).append("<option selected>Month</option>");
                    $(editor).append("<option>Day</option>");
                    //create and style input
                    editor.style.padding = "3px";
                    editor.style.width = "100%";
                    editor.style.boxSizing = "border-box";

                    //Set value of editor to the current value of the cell
                    editor.value = cell.getValue()

                    //set focus on the select box when the editor is selected (timeout allows for editor to be added to DOM)
                    onRendered(function () {
                        editor.focus();
                        editor.style.css = "100%";
                    });

                    //when the value has been set, trigger the cell to update
                    function successFunc() {

                        success(editor.value);
                    }

                    editor.addEventListener("change", successFunc);
                    editor.addEventListener("blur", successFunc);

                    //return the editor element
                    return editor;
                };

                var columns = [
                    {
                        title: "Action", field: "Action", formatter: function (cell, formatter) {
                            return `<button class="btn btn-primary" onclick="angular.element(this).scope().UpdateContractItem('Add', ${cell.getData().Id})" id="ItemAdd_${cell.getData().Id}" style="color:white;">Select</button><button class="btn btn-primary" onclick="angular.element(this).scope().UpdateContractItem('Remove', ${cell.getData().Id})" id="ItemRemove_${cell.getData().Id}" style="color:white; display:none">Remove</button>`
                        }
                    },
                    { title: 'Item Type', field: 'Item_Type_TM' },
                    { title: 'Item Description', field: 'Item_Description' },
                    { title: 'Day rate', field: 'Item_Day_Rate' },
                    {
                        title: 'Month rate', field: 'Item_Month_Rate'
                    },
                    {
                        title: 'Item price By', field: 'Rate_By', editor: RateByEditor
                    },
                    { title: 'Discount', field: 'Discount' },
                    {
                        title: 'Quantity', field: 'Quantity', editor: QuantityEditor
                    }
                ];

                $timeout(function () {
                    var options = {
                        placeholder: "No Data.",
                        tooltips: function (cell) {
                            return cell.getValue();
                        },
                        //groupBy: "Ticket_No",
                        //groupStartOpen: false,
                        height: "530px",
                        layout: "fitDataFill",
                        responsiveLayout: false,
                        initialSort: [
                            { column: "created_at", dir: "desc" }
                        ],
                        persistenceID: "persisrecords",
                        persistenceMode: true,
                        persistentLayout: true,
                        persistence: {
                            sort: false, //persist column sorting
                            filter: false, //persist filter sorting
                            columns: false, //persist columns
                        },
                        persistenceWriterFunc: function (id, type, data) {
                            localStorage.setItem(id + "-" + type, JSON.stringify(data));
                        },
                        persistenceReaderFunc: function (id, type) {
                            //id - tables persistence id
                            //type - type of data being persisted ("sort", "filter", "group", "page" or "columns")
                            var data = localStorage.getItem(id + "-" + type);
                            var dataParse = JSON.parse(data);
                            if (!DataService.isEmpty(data) && type == "columns") {
                                _.each(headers, function (item) {
                                    var exists = _.findWhere(dataParse, {
                                        field: item.field
                                    });
                                    if (!DataService.isEmpty(exists)) {
                                        exists.visible = item.visible;
                                    }
                                })
                            }
                            else if (type == "page") {
                                if (!DataService.isEmpty(data) && $scope.paginationSizeFormRecords != 0)
                                    dataParse.paginationSize = $scope.paginationSizeFormRecords;
                            }
                            return data ? dataParse : false;
                        },
                        columns: columns,
                        footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                        dataLoaded: function (data) {
                            //data - all data loaded into the table                        
                            var count = 0;
                            if (data.length > 0)
                                count = data[0].total_records;
                            //$('#form-records .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                        },
                        /// pagination: "local",              
                        ajaxFiltering: true,
                        ajaxSorting: true,
                        ajaxLoader: true,
                        ajaxURL: BASE_URL + "Invoice/GetAllPipeDetailItems/",
                        ajaxConfig: "POST", //ajax HTTP request type
                        ajaxContentType: "json",
                        ajaxParams: {
                            ContractId: $("#ddlContractSelector option:selected").val()
                        }, //ajax parameters
                        ajaxProgressiveLoad: "scroll",
                        ajaxProgressiveLoadScrollMargin: 75,
                        ajaxRequesting: function (url, params) {

                            var called = true;
                            if (params.sorters.length == 0) {
                                params.sorters.push({ field: "created_at", dir: "desc" });
                            }
                            if (called)
                                $('#form-records').block({ message: '<h4>Getting Form Records...</h4>' });
                            return called; //abort ajax request
                        },
                        ajaxResponse: function (url, params, response) {
                            //url - the URL of the request
                            //params - the parameters passed with the request
                            //response - the JSON object returned in the body of the response.
                            $('#form-records').unblock();
                            $.unblockUI();
                            if (!DataService.isEmpty(response.data)) {
                                return response;
                            }
                            else {
                                return response;
                            }

                        },
                        paginationSize: $scope.paginationSizeFormRecords,

                    };
                    $scope.tabulatorNew = initTabulator('form-records', options);

                }, 150);


            }

        }

        $scope.BindCustomerMaster();

        setTimeout(function () {
            $('#ddlCustomerSelector').trigger('change');
        }, 1000);
    });
}(FormGeneratorApp));