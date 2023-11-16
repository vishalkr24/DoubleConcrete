(function () {

    'use strict';
    FormGeneratorApp.controller('ClaimTransactionController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.CustomerList = [];

        $scope.ExportToExcel = function () {
            debugger;
            var date = new Date();
            var fileName = "ClaimTransactionReport_" + moment(date).format("DD_MM_YYYY")
            $scope.tabulator.download("xlsx", fileName + ".xlsx", { sheetName: "Claim Transaction Report" });
        }

        $scope.UpdateClaimStatus = function (action, Id) {
            if (!confirm($scope.translation.Are_you_sure_to + " " + ((action == 1) ? $scope.translation.Approve : $scope.translation.Reject) + " " + $scope.translation.this_claim)) {
                return;
            }
            adminService.postAsync('Reports/UpdateClaimStatus', { Claim_Id: Id, Status: ((action == 1) ? "Approved" : "Rejected") }).then(function (response) {
                if (response.data.Status == true) {
                    $scope.ClaimTransaction();
                    let msg = "Claim " + ((action == 1) ? "approved" : "rejected") + " successfully!";
                    notifierService.notifyMessage('success', 'Success', msg);
                } else {
                    notifierService.notifyMessage('error', 'Error', "Claim not updated");
                }

            });
        }

        $scope.ClaimTransaction = function () {
            var columns = [
                {
                    title: $scope.translation.Action, field: '', formatter: function (cell, formatter) {
                        if (cell.getData().Claim_status == "Pending") {
                            return `<button type="button" class="btn btn-primary" onclick="angular.element(this).scope().UpdateClaimStatus(1, ${cell.getData().Id})">${$scope.translation.Approve}</button> <button type="button" class="btn btn-danger" onclick="angular.element(this).scope().UpdateClaimStatus(2, ${cell.getData().Id})">${$scope.translation.Reject}</button>`;
                        } else {
                            return "";
                        }
                    }, download: false
                },
                { title: $scope.translation.Staff + ' ' + $scope.translation.Name, field: 'English_Name', headerFilter: "input" },
                { title: $scope.translation.Staff + ' ID', field: 'Staff_Id', headerFilter: "input" },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref', headerFilter: "input" },
                {
                    title: $scope.translation.Ticket + ' #', field: 'Ticket_No', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Ticket_No != null) ? cell.getData().Ticket_No : "--";
                    }
                },
                { title: $scope.translation.Site_name, field: 'Site_Name', headerFilter: "input" },
                {
                    title: $scope.translation.Claim_Date, field: 'created_at', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().created_at != null) ? moment(cell.getData().created_at).format("YYYY-MM-DD") : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? moment(value).format("YYYY-MM-DD") : "--";
                    }
                },
                {
                    title: $scope.translation.Start_Point, field: 'Start_point', headerFilter: "input" },
                { title: $scope.translation.End_Point, field: 'End_point', headerFilter: "input" },
                { title: $scope.translation.Total_amount, field: 'Amount', headerFilter: "input" },
                {
                    title: $scope.translation.Receipt, field: 'Amount_recipt', formatter: function (cell, formatter) {
                        return (cell.getData().Amount_recipt != null && cell.getData().Amount_recipt != "") ? `<a class="btn btn-primary" style="color:white;" href="${cell.getData().Amount_recipt.replace("~", "..")}" download>Download</a>` : 'No receipt'
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return value.replace("~", "");
                    }
                },
                {
                    title: $scope.translation.Submit + ' ' + $scope.translation.Date, field: 'created_at', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().created_at != null) ? moment(cell.getData().created_at).format("YYYY-MM-DD") : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? moment(value).format("YYYY-MM-DD") : "--";
                    }
                },
                {
                    title: $scope.translation.Status, field: 'Claim_status', headerFilter: "input", formatter: function (cell, formatter) {
                        if (cell.getData().Claim_status == null || cell.getData().Claim_status == "") {
                            return "";
                        } else {
                            let trnslt = $scope.translation[cell.getData().Claim_status];

                            if (trnslt == undefined || trnslt == null || trnslt == "") {
                                return cell.getData().Claim_status;
                            } else {
                                return trnslt;
                            }
                        }
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        if (value == null || value == "") {
                            return "";
                        } else {
                            let trnslt = $scope.translation[value];

                            if (trnslt == undefined || trnslt == null || trnslt == "") {
                                return value;
                            } else {
                                return trnslt;
                            }
                        }
                    }
                }
            ];

            $timeout(function () {
                var options = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return (cell.getValue() == null) ? "" : cell.getValue();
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
                    ajaxURL: BASE_URL + "Reports/GetClaimTransactionReport/",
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
                $scope.tabulator = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.ClaimTransaction();
    });
    FormGeneratorApp.controller('GasRefillTransactionController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.CustomerList = [];

        $scope.ExportToExcel = function () {
            debugger;
            var date = new Date();
            var fileName = "GasRefillTransactionReport_" + moment(date).format("DD_MM_YYYY")
            $scope.tabulator.download("xlsx", fileName + ".xlsx", { sheetName: "Gas Refill Transaction Report" });
        }

        $scope.ClaimTransaction = function () {
            var columns = [
                {
                    title: $scope.translation.Pump_category, field: 'Pump_Type', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Pump_Type != null) ? cell.getData().Pump_Type : "--";
                    }
                },
                {
                    title: $scope.translation.Pump_number, field: 'Pump_Number', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Pump_Number != null) ? cell.getData().Pump_Number : "--";
                    }
                },
                {
                    title: $scope.translation.Gas_Refill + ' ' + $scope.translation.Date, field: 'Gais_refill_date', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Gais_refill_date != null) ? moment(cell.getData().Gais_refill_date).format("YYYY-MM-DD") : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? moment(value).format("YYYY-MM-DD") : "--";
                    }
                },

                {
                    title: $scope.translation.Oil_Quantity, field: 'Oil_Quantity', headerFilter: "input" },

                { title: $scope.translation.Oil_Car_Number, field: 'Oil_car_number', headerFilter: "input" },
                {
                    title: $scope.translation.Meter_Reading, field: 'Meter_reading', headerFilter: "input" },
                {
                    title: $scope.translation.Status, field: 'Status', headerFilter: "input", formatter: function (cell, formatter) {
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
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        if (value == null || value == "") {
                            return "";
                        } else {
                            let trnslt = $scope.translation[value];

                            if (trnslt == undefined || trnslt == null || trnslt == "") {
                                return value;
                            } else {
                                return trnslt;
                            }
                        }
                    }
                },
                {
                    title: $scope.translation.Ticket + ' #', field: 'Ticket_No', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Ticket_No != null) ? cell.getData().Ticket_No : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? value : "--";
                    }
                },
            ];

            $timeout(function () {
                var options = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return (cell.getValue() == null) ? "" : cell.getValue();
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
                    ajaxURL: BASE_URL + "Reports/GetGasRefillTransactionReport/",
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
                $scope.tabulator = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.ClaimTransaction();
    });
    FormGeneratorApp.controller('RepairTransactionController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.CustomerList = [];

        $scope.closeRepairModal = function () {
            $scope.RepairRecord = {};
            $("#RepairRecordModal").modal("hide");
        }

        $scope.ViewRepairRecord = function (RepairId) {

            adminService.postAsync('Reports/GetSingleReportDetails', { id: RepairId }).then(function (response) {

                var result = response.data;
                if (result.Status == true) {
                    result.Data.created_at = moment(result.Data.created_at).format("YYYY-MM-DD")
                    $scope.RepairRecord = result.Data;
                    var details = [];

                    (result.Data.Operator_Report_Details.includes(",")) ? details = result.Data.Operator_Report_Details.split(",") : details.push(result.Data.Operator_Report_Details);

                    $(".checkbox-tab input").removeAttr("checked");

                    for (var i = 0; i < details.length; i++) {
                        $("#checkbox_" + details[i].replace(" ", "_")).prop("checked", true);
                    }

                    $("#RepairRecordModal").modal("show");
                } else {
                    alert(result.Message);
                }

            })

        }

        $scope.ExportToExcel = function () {
            debugger;
            var date = new Date();
            var fileName = "RepairTransactionReport_" + moment(date).format("DD_MM_YYYY")
            $scope.tabulator.download("xlsx", fileName + ".xlsx", { sheetName: "Repair Transaction Report" });
        }

        $scope.ClaimTransaction = function () {
            var columns = [
                {
                    title: $scope.translation.Action, field: '', formatter: function (cell, formatter) {
                        return `<button class="btn btn-primary" onclick="angular.element(this).scope().ViewRepairRecord(${cell.getData().Id})">${$scope.translation.View}</button>`;
                    }, download: false
                },
                {
                    title: $scope.translation.Pump_category, field: 'Pump_Type', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Pump_Type != null) ? cell.getData().Pump_Type : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? value : "--";
                    }
                },
                {
                    title: $scope.translation.Pump_number, field: 'Pump_Number', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Pump_Number != null) ? cell.getData().Pump_Number : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? value : "--";
                    }
                },
                {
                    title: $scope.translation.Report_Date, field: 'created_at', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().created_at != null) ? moment(cell.getData().created_at).format("YYYY-MM-DD") : "--";
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return (value != null) ? moment(value).format("YYYY-MM-DD") : "--";
                    }
                },
                {
                    title: $scope.translation.Wait_day, field: 'Wait_Day'
                },
                { title: $scope.translation.Remarks, field: 'Operator_Report_Remarks' },
                {
                    title: $scope.translation.Reported_By, field: 'English_Name', headerFilter: "input" },
                {
                    title: $scope.translation.Status, field: 'Status', headerFilter: "input", formatter: function (cell, formatter) {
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
                    }
                },
                {
                    title: $scope.translation.Ticket + ' #', field: 'Ticket_No', headerFilter: "input", formatter: function (cell, formatter) {
                        return (cell.getData().Ticket_No != null) ? cell.getData().Ticket_No : "--";
                    }
                },
            ];

            $timeout(function () {
                var options = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return (cell.getValue() == null) ? "" : cell.getValue();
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
                    ajaxURL: BASE_URL + "Reports/GetRepairTransactionReport/",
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
                $scope.tabulator = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.ClaimTransaction();
    });

    FormGeneratorApp.controller('CustomReportsController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {
        
        $scope.closeRepairModal = function () {
            $scope.RepairRecord = {};
            $("#RepairRecordModal").modal("hide");
        }

        adminService.postAsync('Admin/GetAllContractList', {}).then(function (response) {
            $scope.ContractList = response.data.Data;
        })

        adminService.postAsync('Admin/GetAllTicketList', {}).then(function (response) {
            $scope.TicketList = response.data.Data;
        })

        $scope.UpdateReportType = function () {
            $scope.reportType = $("#report-selector option:selected").val();
            $("#ContractSelectionTab").hide();
            $("#TicketSelectionTab").hide();
            if ($("#report-selector option:selected").val() == "8") $("#ContractSelectionTab").show(); else
                if ($("#report-selector option:selected").val() == "7") $("#TicketSelectionTab").show();
            $scope.UpdateFromAndToTime();
        }

        $scope.UpdateFromAndToTime = function () {
            if ($scope.reportType == "7") {
                if ($("#Report_Ticket_Id option:selected").val() != "-1") {
                    $(".from-to-time").hide();
                } else {
                    $(".from-to-time").show();
                }
            } else if ($scope.reportType == "8") {
                if ($("#Report_Contract_Id option:selected").val() != "-1") {
                    $(".from-to-time").hide();
                } else {
                    $(".from-to-time").show();
                }
            }


        }

        function validateDates(fromDate, toDate) {
            if ((fromDate == "" || fromDate == null || fromDate == "null") && (toDate == "" || toDate == null || toDate == "null")) {
                swal({
                    icon: "warning",
                    title: "Warning",
                    text: $scope.translation.Please_choose_from_and_to_date
                });
                return false;
            } else if ((fromDate == "" || fromDate == null || fromDate == "null") || (toDate == "" || toDate == null || toDate == "null")) {
                if ((fromDate == "" || fromDate == null || fromDate == "null")) {
                    swal({
                        icon: "warning",
                        title: "Warning",
                        text: $scope.translation.please_choose_from_date
                    });
                } else {
                    swal({
                        icon: "warning",
                        title: "Warning",
                        text: $scope.translation.please_choose_to_date
                    });
                }
                return false;
            } else {

                fromDate = moment(fromDate).format("YYYY-MM-DD")
                toDate = moment(toDate).format("YYYY-MM-DD")

                var d1 = Date.parse(fromDate);
                var d2 = Date.parse(toDate);

                if (d2 < d1) {
                    swal({
                        icon: "warning",
                        title: "Warning",
                        text: $scope.translation.To_date_can_not_be_earlier_than_from_date
                    });
                    return false;
                }

            }

            return true;
        }

        $scope.GenerateReport = function () {

            var reportId = $("#report-selector option:selected").val();
            var fromDate = $("#from-date").val();
            var toDate = $("#to-date").val();
            var id = null;

            if (reportId == "-1") {
                swal({
                    icon: "warning",
                    title: "Warning",
                    text: $scope.translation.Please_select_a_report_type
                });
                return;
            }
            
            if ($scope.reportType == "7") {
                if ($("#Report_Ticket_Id option:selected").val() == "-1") {
                    if (!validateDates(fromDate, toDate)) {
                        return false;
                    }
                } else {
                    id = $("#Report_Ticket_Id option:selected").val();
                }
            } else if ($scope.reportType == "8") {
                if ($("#Report_Contract_Id option:selected").val() == "-1") {
                    if (!validateDates(fromDate, toDate)) {
                        return false;
                    }
                } else {
                    id = $("#Report_Contract_Id option:selected").val();
                }
            }

            $rootScope.$emit("ShowLoading");
            adminService.postAsync('Reports/GenerateReportInExcel', { ReportId: reportId, FromDate: fromDate, ToDate: toDate, Id: id }).then(function (response) {

                window.open(response.data, "_blank");
                $rootScope.$emit("HideLoading");
            })

        }

    });
}(FormGeneratorApp));