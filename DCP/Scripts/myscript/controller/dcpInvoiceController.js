(function () {

    'use strict';
    FormGeneratorApp.controller('dcpInvoiceController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.CustomerList = [];
        $scope.InvoiceData = [];

        $scope.showModalForEditInvoice = function (id) {
            adminService.postAsync('Invoice/GetSingleInvoiceItem', { id: id }).then(function (response) {

                var result = response.data;

                if (result.Status) {
                    result.Data.TicketDate = (result.Data.TicketDate != null) ? moment(result.Data.TicketDate).format("YYYY-MM-DD") : "--";
                    result.Data.Ticket_No = (result.Data.Ticket_No != null) ? result.Data.Ticket_No : "--";
                    $("#modalStatusSelector").val(result.Data.Status)
                    $scope.InvoiceItem = result.Data;
                    $("#EditInvoiceModal").modal("show");
                }

            })
        }

        $scope.CloseInvoiceUpdateModal = function () {
            $("#EditInvoiceModal").modal("hide");
            $scope.InvoiceItem = "";
            $scope.InvoiceMaster();
        }

        $scope.UpdateInvoiceStatus = function (id) {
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

        $scope.BindCustomerContracts = function () {
            var cust = $("#customer-selector option:selected").val();
            var fromDate = $("#from-date").val();
            var toDate = $("#to-date").val();

            $scope.InvoiceMaster((cust == '-1') ? null : cust, (fromDate == '') ? null : fromDate, (toDate == '') ? null : toDate);
        }


        $scope.GeneratePDF = function () {
            var selectedRows = $scope.tabulator.getSelectedData();
        }

        $scope.manageSelectAll = function () {

            var value = $("#selectAllInput").is(":checked");
            debugger;
            if (value) {
                $("#selectAllLabel").text("Unselect All")
                $("#selectAllLabel").removeClass("btn-primary")
                $("#selectAllLabel").addClass("btn-danger")
                $scope.tabulator.selectRow();

                /*$("input[id^=Inv_Item]").prop("checked", true);*/
            } else {
                $("#selectAllLabel").text("Select All")
                $("#selectAllLabel").addClass("btn-primary")
                $("#selectAllLabel").removeClass("btn-danger")
                $scope.tabulator.deselectRow();
                /*$("input[id^=Inv_Item]").prop("checked", false);*/
            }

        }



        $scope.InvoiceMaster = function (customer = null, fromDate = null, toDate = null) {
            var columns = [
                {
                    title: "Action", field: "Action", formatter: function (cell, formatter) {
                        return `<button onclick="angular.element(this).scope().showModalForEditInvoice(${cell.getData().InvoiceId})" class="btn btn-primary" style="color:white;">Edit</button>
                                <!--<input type="checkbox" class="custom-check" id="Inv_Item_${cell.getData().InvoiceId}"/>-->`
                    }
                },
                { title: 'Customer Name', field: 'Customer_Name', headerFilter: "input" },
                { title: 'Contract #', field: 'Contract_Ref', headerFilter: "input" },
                { title: 'Site Name', field: 'Site_Name', headerFilter: "input" },
                {
                    title: 'Ticket Date', field: 'TicketDate', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().TicketDate != null) ? moment(cell.getData().TicketDate).format("YYYY-MM-DD") : "--";
                    }
                },
                {
                    title: 'Ticket #', field: 'Ticket_No', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Ticket_No != null) ? cell.getData().Ticket_No : "--";
                    }
                },
                { title: 'Item Type', field: 'Item_Type', headerFilter: "input" },
                { title: 'Quantity', field: 'Quantity', headerFilter: "input" },
                { title: 'Item #', field: 'Item_name', headerFilter: "input" },
                { title: 'Pump Machine #', field: 'Pump_Number', headerFilter: "input" },
                { title: 'Item Description', field: '--', headerFilter: "input" },
                { title: 'Price', field: 'Pump_Number', headerFilter: "input" },
                { title: 'Discount', field: 'Discount', headerFilter: "input" },
                { title: 'Net', field: 'Pump_Number', headerFilter: "input" },
                {
                    title: 'Status', field: 'Status', headerFilter: "input", formatter: function (cell, formatter) {
                        return `<label style="color: ${(cell.getData().Status == "Cancelled") ? "#ff7373" : "black"};">${cell.getData().Status}</label>`
                    }
                }
            ];

            $timeout(function () {
                var options = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return cell.getValue();
                    },
                    dataTree: true,
                    groupBy: "Customer_Name",
                    groupStartOpen: function (value, count, data, group) {
                        //value - the value all members of this group share
                        //count - the number of rows in this group
                        //data - an array of all the row data objects in this group
                        //group - the group component for the group
                        return data[0].Customer_Id == getParameterByName("Customer_Id");
                    },
                    rowClick: function (e, row) {
                        //e - the click event object
                        //row - row component

                        row.toggleSelect(); //toggle row selected state on row click
                    },
                    groupHeader: function (value, count, data, group) {
                        //value - the value all members of this group share
                        //count - the number of rows in this group
                        //data - an array of all the row data objects in this group
                        //group - the group component for the group

                        if (!($scope.CustomerList.find(x => x.Id == data[0].Customer_Id))) {
                            $scope.CustomerList.push({
                                Id: data[0].Customer_Id,
                                Name: data[0].Customer_Name
                            })
                        }

                        return value + "<span style='color:#d00; margin-left:10px;'>(" + count + " item)</span>";
                    },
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
                $scope.tabulator = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.InvoiceMaster();




        $scope.CreateDispatchLog = function (TicketId, Type, TypeId, PreviousId, displayText) {

            //adminService.postAsync('Admin/CreateDispatchLog', { Ticket_Id: TicketId, Dispatch_Type: Type, Type_Id: TypeId, Previous_Id: PreviousId, Dispatch_Status: "Pending", Display_Name: displayText, Remove_After_drag: removeAfterDrop, Dispatch_Date: $scope.DispatchAllDate }).then(function (response) {

            //    var result = response.data;
            //    if (result.Status == true) {
            //        $scope.ChangeMaster();
            //        $scope.bindSiteCalendar();
            //        //$(`td[data-id=${TicketId}_${Type}]`).append(`<label class="badge" style="background-color:${$scope.lableColor[Object.keys($scope.lableColor).filter(x => x == "Temp_" + Type)]}">${displayText}</label>`);
            //    } else {
            //        alert(result.Message);
            //    }

            //})

        }

    });

    FormGeneratorApp.controller('dcpNewInvoiceController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.SelectedItemList = [];

        $scope.BindCustomerMaster = function () {

            adminService.postAsync('Invoice/GetAllCustomers', {}).then(function (response) {

                var result = response.data;

                if (result.Status) {
                    $scope.CustomerList = result.Data;
                }

            })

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
            debugger;
            if (Action == 'Add') {

                if (!($scope.SelectedItemList.find(x => x.Quotation_Item_Id == Item))) {
                    $scope.SelectedItemList.push({
                        Quotation_Item_Id: Item
                    });
                    $("#ItemAdd_" + Item).hide();
                    $("#ItemRemove_" + Item).show();
                }

            } else {

                $scope.SelectedItemList = $scope.SelectedItemList.filter(x => x.Quotation_Item_Id != Item);
                $("#ItemAdd_" + Item).show();
                $("#ItemRemove_" + Item).hide();
            }


            $(".item-counter").text($scope.SelectedItemList.length + " Items selected")
        }

        $scope.CreateInvoice = function () {

            if ($scope.SelectedItemList.length <= 0) {
                alert("Select atleast 1 Item.");
                return;
            }

            let Customer_Id = $("#ddlCustomerSelector option:selected").val();

            if (confirm("Are you sure about creating invoice with " + $scope.SelectedItemList.length + " items?")) {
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

                var columns = [
                    {
                        title: "Action", field: "Action", formatter: function (cell, formatter) {
                            return `<button class="btn btn-primary" onclick="angular.element(this).scope().UpdateContractItem('Add', ${cell.getData().Id})" id="ItemAdd_${cell.getData().Id}" style="color:white;">Select</button><button class="btn btn-primary" onclick="angular.element(this).scope().UpdateContractItem('Remove', ${cell.getData().Id})" id="ItemRemove_${cell.getData().Id}" style="color:white; display:none">Remove</button>`
                        }
                    },
                    { title: 'Item Type', field: 'Item_Type_TM' },
                    { title: 'Item Description', field: 'Item_description' },
                    { title: 'Day rate', field: 'Item_Day_Rate' },
                    { title: 'Month rate', field: 'Item_Month_Rate' },
                    { title: 'Discount', field: 'Discount' }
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
                    tabulator = initTabulator('form-records', options);

                }, 150);


            }

        }

        $scope.BindCustomerMaster();
    });
}(FormGeneratorApp));