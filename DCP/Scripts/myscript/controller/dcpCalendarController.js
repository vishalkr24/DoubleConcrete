(function () {


    'use strict';
    FormGeneratorApp.controller('dcpCalendarController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.onMachineDrag = function (elem) {
            $(elem.children[1]).hide();
        }

        $.ajax({
            url: "/Accessibility/GetAccessibilityData",
            method: "POST",
            async: false,
            success: function (data) {
                if (data.result.Status) {
                    console.log(data.result.Data)
                    $scope.permissions = data.result.Data;
                    if ($scope.permissions != null) {
                        if ($scope.permissions.length > 0) {
                            var calendarPermit = $scope.permissions.find(x => x.Page_Id == "27");
                            if (calendarPermit != null) {
                                if (calendarPermit.Permissions.includes("Add")) {
                                    $scope.AddPermit = true;
                                } else {
                                    $scope.AddPermit = false;
                                }

                                if (calendarPermit.Permissions.includes("Update")) {
                                    $scope.UpdatePermit = true;
                                } else {
                                    $scope.UpdatePermit = false;
                                }

                                if (calendarPermit.Permissions.includes("Delete")) {
                                    $scope.DeletePermit = true;
                                } else {
                                    $scope.DeletePermit = false;
                                }

                                if (calendarPermit.Permissions.includes("Read")) {
                                    $scope.ReadPermit = true;
                                } else {
                                    $scope.ReadPermit = false;
                                }

                            } else {
                                window.location.href = "/Home/Index#/home";
                            }
                        }
                    }
                }
            },
            error: function (ex) {

            }
        })

        $scope.TicketDetailsList = [];
        $scope.labelList = [];

        $scope.lableColor = {
            'Pump_Machine': '#BEDEFF',
            'Operator': '#95BADE',
            'Workers': '#e88f21',
            'Trailer': 'green',
            'Duplicate': '#df4a67'
        }

        $scope.updateMachineStatus = function (ele) {
            var id = ele.attributes["select-machine-id"].nodeValue;
            var status = ele.value;

            adminService.postAsync("Admin/UpdateMachineStatus", { MachineId: id, Status: status }).then(function (response) {

                if (response.data.Status) {
                    notifierService.notifyMessage("success", "Success", response.data.Message)
                    $scope.ChangeMaster();
                    $scope.bindSiteCalendar();
                }

            })
        }

        $(document).on("mouseenter", ".draggable-pump-machine", function (ev) {
            var machineId = this.attributes["data-id"].nodeValue;
            $("span[data-id=machine_span_" + machineId + "]").show();
        });

        $(document).on("mouseleave", ".draggable-pump-machine", function (ev) {
            var machineId = this.attributes["data-id"].nodeValue;
            $("span[data-id=machine_span_" + machineId + "]").hide();
        });

        if ($scope.AddPermit == false) {
            //$("#CalendarMasterForm #MasterSelectorCol").hide();
            $("#CalendarMasterForm #MasterSelectorButtonCol").hide();
            $("#CalendarMasterForm #MasterSelectorCheckCol").hide();
        } else {
            //$("#CalendarMasterForm #MasterSelectorCol").show();
            $("#CalendarMasterForm #MasterSelectorButtonCol").show();
            $("#CalendarMasterForm #MasterSelectorCheckCol").show();
        }

        if ($scope.UpdatePermit == false) {
            $("#CalendarMasterForm #MasterDispatchButton").hide();
        } else {
            $("#CalendarMasterForm #MasterDispatchButton").show();
        }

        var myModal;
        setTimeout(function () {
            $scope.bindSiteCalendar();
        }, 500);

        $scope.initializeTabulator = function () {

            var columns = [
                {
                    title: "", field: "", formatter: function (cell, formatter) {
                        if ($scope.UpdatePermit && cell.getData().rowDispatch) {
                            return `<div><button class="btn btn-primary" onclick="angular.element(this).scope().DispatchAll('${cell.getData().Id}')">${$scope.translation.Dispatch}</button></div>`;
                        } else {
                            return `<div><button class="btn btn-primary" disabled>${$scope.translation.Dispatch}</button></div>`;
                        }
                    }, headerSort: false
                },
                {
                    title: $scope.translation.Ticket + "#", field: 'Ticket_No', formatter: function (cell, formatter) {
                        return `<div><a style="cursor:pointer;" href="#/ticket/edit/${cell.getData().formID}/${cell.getData().formGroupKey}/${cell.getData().Id}">${cell.getData().Ticket_No}</a></div>`;
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Customer_Name + ' #', field: 'Customer_Name', formatter: function (cell, formatter) {
                        return `<div>${cell.getData().Customer_Name}</div>`;
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Site_name, field: 'Site_Name', formatter: function (cell, formatter) {
                        return `<div>${cell.getData().Site_Name}</div>`;
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Site_Location, field: 'Site_Address', formatter: function (cell, formatter) {
                        return `<div>${cell.getData().Site_Address}</div>`;
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Pump_category, field: 'Pump_Type', formatter: function (cell, formatter) {
                        return `<div>${cell.getData().Pump_Type ?? ""}</div>`;
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Pump_machine, field: 'Pump_Number', formatter: function (cell, formatter) {

                        let finalString = "";

                        if (cell.getData().Pump_Number_Id != null && cell.getData().Pump_Number_Id != '' && cell.getData().Need_Pump_Machine == 'Yes') {
                            finalString = `<label class="badge" data-toggle="tooltip" title="${cell.getData().Pump_Type}, ${cell.getData().Pump_Prefered_Operator ?? ""}" style="background-color: ${$scope.lableColor.Pump_Machine};">${cell.getData().Pump_Number}</label>`;
                        }

                        if (cell.getData().PumpPendingDispatch != null && cell.getData().PumpPendingDispatch.length > 0) {
                            cell.getData().PumpPendingDispatch.forEach(x => {
                                finalString += `<label class="badge badge-placeholder" onclick="angular.element(this).scope().dispatchItem('${cell.getData().Ticket_No}', '${x.Type_Id}', 'pump-machine')">${x.Display_Name}</label>`;
                            })
                        }

                        if ((cell.getData().Pump_Number_Id == null || cell.getData().Pump_Number_Id == '') && cell.getData().Need_Pump_Machine == 'Yes') {
                            finalString += `<label class="badge" style="background: rgb(190, 222, 255, 0.55); margin-right: 0.5rem;">_ _ _ _</label>`;
                        }

                        return `<div id="${cell.getData().Id}_pump-machine" data-id="" data-ticket="${cell.getData().Ticket_No}" data-type="pump-machine" class="${((cell.getData().Need_Pump_Machine == "Yes") ? "drop-pump-machine" : "no-pump-machine")}">
                                    ${finalString}
                                </div>`;
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Operator, field: 'OP_Name_En', formatter: function (cell, formatter) {

                        let finalString = "";

                        if (cell.getData().OP_Id && cell.getData().OP_Id != '' && cell.getData().Need_Operator == 'Yes') {
                            finalString += `<label class="badge" data-toggle="tooltip" title="${cell.getData().Speciality}" style="background-color: ${(cell.getData().Duplicate_Operator.includes(cell.getData().OP_Id)) ? $scope.lableColor.Duplicate : $scope.lableColor.Operator}">
                                                ${cell.getData().OP_Name_En}-${cell.getData().OP_Name_Chi} (${cell.getData().OP_Dist_Name})
                                                <span onclick="angular.element(this).scope().removeWorker('${cell.getData().OP_Id}', 1, ${cell.getData().Id}, 1)" class="badge-cross"><i class="bi bi-x-circle"></i></span>
                                            </label>`;
                        }

                        if (cell.getData().OperatorPendingDispatch != null && cell.getData().OperatorPendingDispatch.length > 0) {
                            cell.getData().OperatorPendingDispatch.forEach(x => {
                                finalString += `<label class="badge badge-placeholder" style="background-color: ${(x.IsDuplicate) ? $scope.lableColor.Duplicate : "unset"}" onclick="angular.element(this).scope().dispatchItem('${cell.getData().Ticket_No}', '${x.Type_Id}', 'operator')">${x.Display_Name}</label>`;
                            })
                        }

                        if ((cell.getData().OP_Id == null || cell.getData().OP_Id == '') && cell.getData().Need_Operator == 'Yes') {
                            finalString += `<label class="badge" style="background: rgb(149, 186, 222, 0.55); margin-left: 0.5rem;">_ _ _ _</label>`;
                        }

                        return `<div id="${cell.getData().Id}_operator" data-id="" data-ticket="${cell.getData().Ticket_No}" data-type="operator" class="${((cell.getData().Need_Operator == "Yes") ? "drop-operator" : "no-operator")}" style="min-height: 55px;">
                                    ${finalString}
                                </div>`;
                    }, headerFilter: "input", headerFilterFunc: CustomOperatorSearch
                },
                {
                    title: $scope.translation.Worker, field: 'part_time_users_list', formatter: function (cell, formatter) {

                        let finalString = "";

                        if (cell.getData().part_time_users_list != null && cell.getData().part_time_users_list.length > 0) {
                            for (var i = 0; i < cell.getData().part_time_users_list.length; i++) {
                                finalString += `<label class="badge me-1" style="background-color: ${(cell.getData().Duplicate_Pipe_Fixer.includes(cell.getData().part_time_users_Id_list[i])) ? $scope.lableColor.Duplicate : $scope.lableColor.Workers}">${cell.getData().part_time_users_list[i]} <span onclick="angular.element(this).scope().removeWorker('${cell.getData().part_time_users_Id_list[i]}', 1, ${cell.getData().Id}, 2)" class="badge-cross"><i class="bi bi-x-circle"></i></span></label>`;
                            }
                        }

                        if (cell.getData().WorkersPendingDispatch != null && cell.getData().WorkersPendingDispatch.length > 0) {
                            cell.getData().WorkersPendingDispatch.forEach(x => {
                                finalString += `<label class="badge badge-placeholder" style="background-color: ${(x.IsDuplicate) ? $scope.lableColor.Duplicate : "unset"}" onclick="angular.element(this).scope().dispatchItem('${cell.getData().Ticket_No}', '${x.Type_Id}', 'workres')">${x.Display_Name}}</label>`;
                            });
                        }

                        if (cell.getData().emptyWorkerLabels != null) {
                            if (cell.getData().emptyWorkerLabels.length >= 4) {
                                for (var i = 0; i < cell.getData().emptyWorkerLabels.length; i++) {
                                    if (i == 0) {
                                        finalString += `<div ng-repeat="_ in item.emptyWorkerLabels" style="display:flex">`;
                                    } else if (i % 4 == 0) {
                                        finalString += `</div>`;
                                        finalString += `<div ng-repeat="_ in item.emptyWorkerLabels" style="display:flex">`;
                                    }

                                    finalString += `<label class="badge" style="background: rgb(232, 143, 33, 0.55); margin-top: 0.5rem; margin-right: 0.5rem; flex: 0 0 auto; width: 23%;">_ _ _ _</label>`;

                                    if (i == cell.getData().emptyWorkerLabels.length - 1) {
                                        finalString += `</div>`;
                                    }
                                }
                            } else {
                                cell.getData().emptyWorkerLabels.forEach(x => {
                                    finalString += `<label class="badge" style="background: rgb(232, 143, 33, 0.55); margin-top: 0.5rem; margin-right: 0.5rem;">_ _ _ _</label>`;
                                });
                            }
                        }

                        return `<div id="${cell.getData().Id}_workres" data-id="" data-ticket="${cell.getData().Ticket_No}" data-type="workres" class="drop-workres" data-toggle="tooltip" style="min-height: 55px;">
                                    ${finalString}
                                </div>`;
                    }, headerSort: false, headerFilter: "input", headerFilterFunc: CustomWorkerSearch
                },
                {
                    title: $scope.translation.Trailer, field: 'TD_Name_En', formatter: function (cell, formatter) {

                        let finalString = "";

                        if (cell.getData().TD_Id && cell.getData().TD_Id != '' && cell.getData().Need_Trailer == 'Yes') {
                            finalString += `<label class="badge" style="background-color: ${(cell.getData().Duplicate_Trailer.includes(cell.getData().TD_Id)) ? $scope.lableColor.Duplicate : $scope.lableColor.Trailer}">
                                                ${cell.getData().TD_Name_En}}-${cell.getData().TD_Name_Chi} (${cell.getData().TD_Dist_Name})
                                                <span onclick="angular.element(this).scope().removeWorker('${cell.getData().TD_Id}', 1, '${cell.getData().Id}', 3)" class="badge-cross"><i class="bi bi-x-circle"></i></span>
                                            </label>`;
                        }

                        if (cell.getData().TrailerPendingDispatch != null && cell.getData().TrailerPendingDispatch.length > 0) {
                            cell.getData().TrailerPendingDispatch.forEach(x => {
                                finalString += `<label class="badge badge-placeholder" style="background-color: ${(x.IsDuplicate) ? $scope.lableColor.Duplicate : "unset"}" onclick="angular.element(this).scope().dispatchItem('${cell.getData().Ticket_No}', '${x.Type_Id}', 'trailer')">${x.Display_Name}</label>`;
                            })
                        }

                        if ((cell.getData().TD_Id == null || cell.getData().TD_Id == '') && cell.getData().Need_Trailer == 'Yes') {
                            finalString += `<label class="badge" style="background: rgb(0, 128, 0, 0.55); margin-left: 0.5rem;">_ _ _ _</label>`;
                        }

                        return `<div id="${cell.getData().Id}_trailer" data-id="" data-ticket="${cell.getData().Ticket_No}" data-type="trailer" class="${(cell.getData().Need_Trailer == 'Yes') ? 'drop-trailer' : 'no-trailer'}" style="min-height: 55px;">
                                    ${finalString}
                                </div>`;
                    }, headerFilter: "input", headerFilterFunc: CustomTrailerSearch
                },

            ];

            let customOptions = {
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
                persistenceID: "persisrecords",
                persistenceMode: true,
                persistentLayout: true,
                persistence: {
                    sort: false, //persist column sorting
                    filter: false, //persist filter sorting
                    columns: false, //persist columns
                },
                selectableRows: false,
                movableRows: false,
                columns: columns,
                footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                data: $scope.TicketDetailsList,
                dataLoaded: function (data) {
                    //data - all data loaded into the table                        
                    var count = 0;
                    if (data.length > 0)
                        count = data[0].total_records;
                    //$('#form-records .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                },
                /// pagination: "local",              
                ajaxFiltering: false,
                ajaxSorting: false,
                ajaxLoader: false,

                paginationSize: $scope.paginationSizeFormRecords,

            };
            $scope.newInvoiceTabulator = initTabulator('calendar-tabulator', customOptions);
        }

        function CustomOperatorSearch(headerValue, rowValue, rowData, filterParams) {
            let OP_Name_En = rowData.OP_Name_En.toLowerCase();
            let OP_Name_Chi = rowData.OP_Name_Chi.toLowerCase();
            let OP_Dist_Name = rowData.OP_Dist_Name.toLowerCase();
            let searchableString = `${OP_Name_En}-${OP_Name_Chi} (${OP_Dist_Name})`;
            return searchableString.includes(headerValue.toLowerCase());
        }

        function CustomWorkerSearch(headerValue, rowValue, rowData, filterParams) {
            debugger;
            let found = false;
            rowData.part_time_users_list.forEach(x => {
                let searchableString = x;
                if (searchableString.includes(headerValue.toLowerCase())) {
                    found = true;
                }
            });

            return found;
        }

        function CustomTrailerSearch(headerValue, rowValue, rowData, filterParams) {
            let TD_Name_En = rowData.TD_Name_En.toLowerCase();
            let TD_Name_Chi = rowData.TD_Name_Chi.toLowerCase();
            let TD_Dist_Name = rowData.TD_Dist_Name.toLowerCase();
            let searchableString = `${TD_Name_En}}-${TD_Name_Chi} (${TD_Dist_Name})`;
            return searchableString.includes(headerValue.toLowerCase());
        }

        $scope.bindSiteCalendar = function () {

            var datetime = $('#calendar1').fullCalendar('getView').start;
            var currentDate = "";

            if (datetime == undefined) {
                datetime = new Date();
                currentDate = moment(datetime, "YYYY-MM-DD").format("YYYY-MM-DD");
            } else {
                currentDate = moment(datetime._d, "YYYY-MM-DD").format("YYYY-MM-DD");
            }

            console.log(currentDate);
            $("#calendar1").fullCalendar('destroy');
            $("#calendar1").fullCalendar({
                defaultDate: currentDate,
                header: {
                    left: "prev,next today",
                    center: "title",
                    right: "",
                },
                defaultView: "basicDay",
                editable: false,
                eventLimit: true,
                events: function (start, end, timezone, callback) {
                    $rootScope.$emit("ShowLoading");
                    var startDate = moment(start._d, "YYYY-MM-DD").format("YYYY-MM-DD");
                    $scope.resourceDateFilterValue = startDate;
                    $scope.DispatchAllDate = startDate;
                    callback([]);
                    adminService.postAsync('Admin/GetCalendarTicketDetails', { startDate: startDate }).then(function (response) {

                        $rootScope.$emit("HideLoading");
                        $scope.TicketDetailsList = [];
                        var result = response.data;
                        if (result.Status) {

                            // get pending status dispatch log

                            $.ajax({
                                url: "/Admin/GetDispatchLog",
                                async: false,
                                method: "POST",
                                data: {
                                    startDate: startDate
                                },
                                success: function (response) {

                                    response.Data.forEach(x => {
                                        if (response.Data.find(y => y.Type_Id == x.Type_Id && y.Id != x.Id) || (result.Data.find(y => y.OP_Id == x.Type_Id || y.TD_Id == x.Type_Id || y.Part_time_pipe_fixer_name.includes(x.Type_Id)))) {
                                            x.IsDuplicate = true;
                                        } else {
                                            x.IsDuplicate = false;
                                        }
                                    });

                                    for (var i = 0; i < result.Data.length; i++) {
                                        result.Data[i].PumpPendingDispatch = [];
                                        result.Data[i].OperatorPendingDispatch = [];
                                        result.Data[i].TrailerPendingDispatch = [];
                                        result.Data[i].WorkersPendingDispatch = [];

                                        result.Data[i].rowDispatch = false;
                                        for (var j = 0; j < response.Data.length; j++) {
                                            if (parseInt(result.Data[i].Id) == parseInt(response.Data[j].Ticket_Id)) {
                                                if (response.Data[j].Dispatch_Type == "pump-machine") {
                                                    result.Data[i].PumpPendingDispatch.push(response.Data[j]);
                                                } else if (response.Data[j].Dispatch_Type == "operator") {
                                                    result.Data[i].OperatorPendingDispatch.push(response.Data[j]);
                                                } else if (response.Data[j].Dispatch_Type == "trailer") {
                                                    result.Data[i].TrailerPendingDispatch.push(response.Data[j]);
                                                } else {
                                                    result.Data[i].WorkersPendingDispatch.push(response.Data[j]);
                                                }
                                            }
                                        }

                                        if (result.Data[i].PumpPendingDispatch.length > 0 || result.Data[i].OperatorPendingDispatch.length > 0 || result.Data[i].TrailerPendingDispatch.length > 0 || result.Data[i].WorkersPendingDispatch.length > 0) {
                                            result.Data[i].rowDispatch = true;
                                        }

                                        result.Data[i].emptyWorkerLabels = [];

                                        //var emptyCount = parseInt(result.Data[i].Number_of_part_time) - (result.Data[i].part_time_users_list.length + result.Data[i].WorkersPendingDispatch.length);
                                        var emptyCount = parseInt(result.Data[i].Number_of_part_time) - (result.Data[i].part_time_users_list.length);

                                        for (var k = 0; k < emptyCount; k++) {
                                            result.Data[i].emptyWorkerLabels.push({ id: k });
                                        }

                                    }

                                    $scope.TicketDetailsList = result.Data;

                                    $scope.initializeTabulator();

                                    setTimeout(function () {
                                        var classlist = ["pump-machine", "operator", "workres", "trailer"];
                                        classlist.forEach(x => {
                                            $("div#calendar-tabulator div.drop-" + x).droppable({
                                                accept: ($scope.AddPermit) ? ((x == "pump-machine") ? ".draggable-pump-machine" : ".draggable-staff") : "no-element", // Specify the draggable elements that are allowed to be dropped here
                                                tolerance: 'pointer',
                                                drop: function (event, ui) {
                                                    $rootScope.$emit("ShowLoading");
                                                    var createDispatchPrompt = true;

                                                    const droppedLabel = ui.draggable
                                                    const targetCell = $(this);

                                                    var ticket = targetCell.data('ticket');
                                                    $scope.ticket = ticket;
                                                    var ticketDetails = $scope.TicketDetailsList.find(x => x.Ticket_No == ticket);

                                                    var dragType = targetCell.data('type');

                                                    if (dragType == "workres") {
                                                        if (ticketDetails.Number_of_part_time != null && ticketDetails.Number_of_part_time != "") {
                                                            if (parseInt(ticketDetails.Number_of_part_time) <= ticketDetails.part_time_users_list.length) {
                                                                notifierService.notifyMessage("error", "Limit Reached", "Can't add more than " + ticketDetails.Number_of_part_time + " workers.")
                                                                createDispatchPrompt = false;
                                                            }
                                                        }
                                                    }

                                                    var dragAlreadyExist = false;
                                                    if (dragType == "operator" || dragType == "workres") {
                                                        if (dragType == "operator") {
                                                            if (ticketDetails.part_time_users_Id_list.length > 0) {
                                                                if (ticketDetails.part_time_users_Id_list.find(x => x == droppedLabel.data('id')) != null) {
                                                                    createDispatchPrompt = false;
                                                                    dragAlreadyExist = true;
                                                                } else {
                                                                    if (ticketDetails.WorkersPendingDispatch != null) {
                                                                        if (ticketDetails.WorkersPendingDispatch.find(x => x.Type_Id == droppedLabel.data('id')) != null) {
                                                                            createDispatchPrompt = false;
                                                                            dragAlreadyExist = true;
                                                                        }
                                                                    }

                                                                }
                                                            }

                                                        }

                                                        if (dragType == "workres") {
                                                            if (ticketDetails.OP_Id == droppedLabel.data('id')) {
                                                                createDispatchPrompt = false;
                                                                dragAlreadyExist = true;
                                                            } else {
                                                                if (ticketDetails.OperatorPendingDispatch != null) {
                                                                    if (ticketDetails.OperatorPendingDispatch.find(x => x.Type_Id == droppedLabel.data('id')) != null) {
                                                                        createDispatchPrompt = false;
                                                                        dragAlreadyExist = true;
                                                                    }
                                                                }

                                                            }
                                                        }
                                                    }



                                                    if (createDispatchPrompt) {

                                                        var previous_data_id = "";
                                                        if (dragType == "pump-machine") {

                                                            if (ticketDetails.Pump_Number_Id == droppedLabel.data('id')) {
                                                                createDispatchPrompt = false;
                                                            } else {
                                                                previous_data_id = ticketDetails.Pump_Number_Id
                                                            }

                                                        } else if (dragType == "operator") {

                                                            if (ticketDetails.OP_Id == droppedLabel.data('id')) {
                                                                createDispatchPrompt = false;
                                                            } else {
                                                                previous_data_id = ticketDetails.OP_Id
                                                            }

                                                        } else if (dragType == "trailer") {

                                                            if (ticketDetails.TD_Id == droppedLabel.data('id')) {
                                                                createDispatchPrompt = false;
                                                            } else {
                                                                previous_data_id = ticketDetails.TD_Id
                                                            }

                                                        } else if (dragType == "workres") {

                                                            if (ticketDetails.Part_time_pipe_fixer_name != null) {
                                                                if (ticketDetails.Part_time_pipe_fixer_name.includes(',')) {

                                                                    var partTimeSplit = ticketDetails.Part_time_pipe_fixer_name.split(',');
                                                                    if (partTimeSplit.find(x => x == droppedLabel.data('id'))) {
                                                                        createDispatchPrompt = false;
                                                                    } else {
                                                                        previous_data_id = ticketDetails.Part_time_pipe_fixer_name;
                                                                    }

                                                                } else {
                                                                    if (ticketDetails.Part_time_pipe_fixer_name == droppedLabel.data('id')) {
                                                                        createDispatchPrompt = false;
                                                                    } else {
                                                                        previous_data_id = ticketDetails.Part_time_pipe_fixer_name;
                                                                    }
                                                                }
                                                            }

                                                        }

                                                        if (createDispatchPrompt)
                                                            $scope.CreateDispatchLog(ticketDetails.Id, dragType, droppedLabel.data('id'), previous_data_id, ((dragType == 'pump-machine') ? $(droppedLabel.children()[0]).text() : droppedLabel.text()));
                                                        else
                                                            alert(dragType + " " + $scope.translation.already_exist);
                                                        $rootScope.$emit("HideLoading");
                                                    } else {
                                                        if (dragAlreadyExist) {
                                                            alert(((dragType == 'operator') ? "Staff" : dragType) + " " + $scope.already_exist_in + " " + ((dragType == 'operator') ? "workers" : "operator"));
                                                            $rootScope.$emit("HideLoading");
                                                        }
                                                    }


                                                    $rootScope.safeApply();
                                                    $rootScope.$emit("HideLoading");
                                                },
                                            });

                                        });

                                        $('[data-toggle="tooltip"]').tooltip({ placement: "top" });

                                    }, 500)

                                },
                                error: function (error) {

                                }
                            })


                        } else {
                            notifierService.notifyMessage('error', 'failed', result.Message);
                        }

                        $scope.ChangeMaster();

                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });
                },
            });

            $('#date-filter').datetimepicker({ format: 'yyyy-mm-dd', assumeNearbyYear: true, autoclose: true, todayBtn: true, todayHighlight: true, minView: 2, viewMode: 'days', pickerPosition: 'bottom-left' })
            //.on('changeDate', function (e) { $('#customFormNew').formValidation('revalidateField', 'Start_Date'); });;
        }
        $scope.resourceDateFilterValue = null;
        $scope.viewType = 1;
        $scope.bindmachineCalendar = function (resources, resourceColumns, calendarId) {
            var defaultOptions = {
                schedulerLicenseKey: 'GPL-My-Project-Is-Open-Source',
                theme: true,
                themeSystem: 'jquery-ui',
                nowIndicator: true,
                slotDuration: { days: 1 },
                defaultDate: new Date(),
                now: new Date(),
                navLinks: true, // can click day/week names to navigate views
                editable: false,
                eventLimit: 4, // allow "more" link when too many events            
                loading: function (bool) {

                    //if (bool) {
                    //    showLoader(".calendar .fc-view-container");
                    //}
                    //else {
                    //    $(".calendar .fc-view-container").unblock();
                    //}

                },
                eventRender: function (event, element) {
                    element.append(`<div class='fc-content'><span class='fc-title'> ${event.title}</span></div>`);

                    element.attr('title', event.title);
                    element.attr('data-html', 'true');
                },
                eventAfterAllRender: function (event, element, view) {
                    //$.unblockUI();
                    $('.fc-timeline-event').tooltip({
                        content: function () {
                            return $(this).prop('title');
                        },
                        placement: "top"
                    });
                }
            };
            var resourceOptions = {
                selectable: false,
                selectHelper: false,
                droppable: false, // this allows things to be dropped onto the calendar
            };
            var myOptions = {
                //defaultDate: '2017-12-07',
                scrollTime: '00:00', // undo default 6am scrollTime
                header: {
                    left: 'myCustomButton prev,next today',
                    center: 'title',
                    right: 'timelineDay,timelineMonth'
                },
                defaultView: 'timelineMonth',
                views: {
                    timelineThreeDays: {
                        type: 'timeline',
                        duration: { days: 3 }
                    },
                    timelineMonth: { buttonText: 'month' },
                    timelineWeek: { buttonText: 'week' },
                    timelineDay: { buttonText: 'day' },
                },

                resourceAreaWidth: '25%',
                dayMaxEventRows: true, // for all non-TimeGrid views
                views: {
                    timeGrid: {
                        dayMaxEventRows: 2 // adjust to 6 only for timeGridWeek/timeGridDay
                    }
                },
                events: calendarId == "calendar2" ? perMachineView : perStaffView,
                resources: resources,
                resourceColumns: resourceColumns,
                height: 'auto', // will activate stickyHeaderDates automatically!
                allDaySlot: false,
                selectable: false
            };
            var calendarOptions = $.extend({}, defaultOptions, resourceOptions, myOptions);
            $('#' + calendarId).fullCalendar(calendarOptions);
        }



        // Actions require udpate permission
        $scope.CreateDispatchLog = function (TicketId, Type, TypeId, PreviousId, displayText) {
            if (!$scope.UpdatePermit) {
                alert("No Permit");
                return;
            }

            var removeAfterDrop = (document.getElementById("autoSizingCheck").checked) ? "Yes" : "No"

            adminService.postAsync('Admin/CreateDispatchLog', { Ticket_Id: TicketId, Dispatch_Type: Type, Type_Id: TypeId, Previous_Id: PreviousId, Dispatch_Status: "Pending", Display_Name: displayText, Remove_After_drag: removeAfterDrop, Dispatch_Date: $scope.DispatchAllDate }).then(function (response) {

                var result = response.data;
                if (result.Status == true) {
                    $scope.ChangeMaster();
                    $scope.bindSiteCalendar();
                    //$(`td[data-id=${TicketId}_${Type}]`).append(`<label class="badge" style="background-color:${$scope.lableColor[Object.keys($scope.lableColor).filter(x => x == "Temp_" + Type)]}">${displayText}</label>`);
                } else {
                    alert(result.Message);
                }

            })

        }

        $scope.DispatchAll = function (ticketId = null) {
            if (!$scope.UpdatePermit) {
                alert("No Permit");
                return;
            }

            if (confirm($scope.translation.are_you_sure_you_want_to_dispatch + " " + ((ticketId == null) ? ($scope.translation.selected_date + "?") : ($scope.translation.this_row + "")))) {
                if (ticketId == null) {
                    // for dispatch all
                    adminService.postAsync("Admin/DispatchAll", { startDate: $scope.DispatchAllDate }).then(function (response) {

                        if (response.data.Status) {
                            notifierService.notifyMessage("success", "Success", response.data.Message)
                            $scope.ChangeMaster();
                            $scope.bindSiteCalendar();
                        }

                    })
                } else {
                    // for single row dispatch
                    adminService.postAsync("Admin/DispatchAll", { ticket: ticketId }).then(function (response) {

                        if (response.data.Status) {
                            notifierService.notifyMessage("success", "Success", response.data.Message)
                            $scope.ChangeMaster();
                            $scope.bindSiteCalendar();
                        }

                    })
                }
            }

        }

        $scope.dispatchItem = function (ticketNo, id, type) {
            if (!$scope.UpdatePermit) {
                alert("No Permit");
                return;
            }

            var ticket = $scope.TicketDetailsList.find(x => x.Ticket_No == ticketNo);
            $scope.dragType = type;
            $scope.droppedId = id;
            $scope.ticket = ticketNo;
            $scope.Sitename = ticket.Site_Name;
            if (type == "pump-machine") {
                $scope.dragText = ticket.PumpPendingDispatch.find(x => x.Type_Id == id).Display_Name;
            } else if (type == "operator") {

                $scope.existingOperatorsList = [];
                if (ticket.OP_Id != "" && ticket.OP_Id != null) {
                    $scope.existingOperatorsList.push({
                        id: ticket.OP_Id,
                        name: `${ticket.OP_Name_En}-${ticket.OP_Name_Chi} (${ticket.OP_Dist_Name})`,
                        ticket: ticket.Id
                    });
                }


                $scope.pendingOperatorsList = [];
                $scope.pendingOperatorsList.push({
                    id: $scope.droppedId,
                    name: ticket.OperatorPendingDispatch.find(x => x.Type_Id == id).Display_Name,
                    ticket: ticket.Id
                });
                /*$scope.dragText = ticket.OperatorPendingDispatch.find(x => x.Type_Id == id).Display_Name;*/
            } else if (type == "trailer") {


                $scope.existingTrailersList = [];
                if (ticket.TD_Id != "" && ticket.TD_Id != null) {
                    $scope.existingTrailersList.push({
                        id: ticket.TD_Id,
                        name: `${ticket.TD_Name_En}-${ticket.TD_Name_Chi} (${ticket.TD_Dist_Name})`,
                        ticket: ticket.Id
                    });
                }


                $scope.pendingTrailersList = [];
                $scope.pendingTrailersList.push({
                    id: $scope.droppedId,
                    name: ticket.TrailerPendingDispatch.find(x => x.Type_Id == id).Display_Name,
                    ticket: ticket.Id
                });


                /*$scope.dragText = ticket.TrailerPendingDispatch.find(x => x.Type_Id == id).Display_Name;*/
            } else if (type == "workres") {

                $scope.existingWorkersList = [];
                for (var i = 0; i < ticket.part_time_users_list.length; i++) {
                    $scope.existingWorkersList.push({
                        id: ticket.part_time_users_Id_list[i],
                        name: ticket.part_time_users_list[i],
                        ticket: ticket.Id
                    });
                }

                $scope.dragText = "";
                $scope.droppedId = "";
                $scope.pendingWorkersList = [];
                for (var i = 0; i < ticket.WorkersPendingDispatch.length; i++) {

                    if (i == ticket.WorkersPendingDispatch.length - 1) {
                        $scope.droppedId += ticket.WorkersPendingDispatch[i].Type_Id;
                    } else {
                        $scope.droppedId += ticket.WorkersPendingDispatch[i].Type_Id + ",";
                    }


                    $scope.pendingWorkersList.push({
                        id: ticket.WorkersPendingDispatch[i].Type_Id,
                        name: ticket.WorkersPendingDispatch[i].Display_Name,
                        ticket: ticket.Id
                    });

                }
            }

            $scope.myModal = new bootstrap.Modal(document.getElementById('dispacthModal'), {
                keyboard: false
            });
            $scope.myModal.toggle();
            //$scope.Disptach();
        }

        $scope.Disptach = function () {

            if (!$scope.UpdatePermit) {
                alert("No Permit");
                return;
            }


            if (!confirm($scope.translation.are_you_sure_you_want_to_dispatch)) {

                return;
            }

            var data = { type: $scope.dragType, id: $scope.droppedId, ticket: $scope.ticket };

            adminService.postAsync('Admin/updateDispatch', data).then(function (response) {

                var result = response.data;
                $scope.ChangeMaster();
                if (result.Status) {

                    $("#calendar1").fullCalendar('refetchEvents');

                    $scope.myModal.hide();

                    notifierService.notifyMessage('success', 'Dispatch', result.Message);

                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

            });

        }


        // actions require delete permission
        $scope.removeWorker = function (Item_Id, type, ticket, master) { // type 1 for existing worker, 2 for new worker
            // master : 1 for operator, 2 for worker, 3 for trailer

            if (!$scope.DeletePermit) {
                alert("No Permit");
                return;
            }


            if (!confirm($scope.translation.You_are_about_to_remove_this + " " + ((type == 1) ? $scope.translation.existing : $scope.translation.temporary) + " " + ((master == 1) ? "Operator" : (master == 2) ? "Worker" : "Trailer"))) {
                return;
            }
            if (type == 1) {
                adminService.postAsync("Admin/RemoveFromCalendarMasters", { Type_Id: Item_Id, Ticket_Id: ticket, Dispatch_Type: master }).then(function (response) {

                    if (response.data.Status) {
                        if (master == 2) {
                            $("#existing_worker_badge_" + Item_Id).remove();
                            notifierService.notifyMessage('success', 'Worker Removed', "removed successfully");
                        } else if (master == 1) {
                            $("#existing_operator_badge_" + Item_Id).remove();
                            notifierService.notifyMessage('success', 'Operator Removed', "removed successfully");
                        } else {
                            $("#existing_trailer_badge_" + Item_Id).remove();
                            notifierService.notifyMessage('success', 'Trailer Removed', "removed successfully");
                        }

                        $scope.bindSiteCalendar();
                        $scope.ChangeMaster();
                    }
                })
            } else {
                adminService.postAsync("Admin/RemoveFromDispatchLog", { Type_Id: Item_Id, Ticket_Id: ticket, Dispatch_Type: master }).then(function (response) {

                    if (response.data.Status) {

                        if (master == 2) {
                            $("#new_worker_badge_" + Item_Id).remove();
                            if ($scope.droppedId.includes(',')) {

                                var splitData = $scope.droppedId.split(',');
                                var temp = [];
                                for (var i = 0; i < splitData.length; i++) {
                                    if (splitData[i] != Item_Id) {
                                        temp.push(splitData[i]);
                                    }
                                }

                                $scope.droppedId = "";
                                for (var i = 0; i < temp.length; i++) {
                                    if (i == temp.length - 1)
                                        $scope.droppedId += temp;
                                    else
                                        $scope.droppedId += temp + ",";
                                }

                            } else {
                                if ($scope.droppedId == Item_Id) {
                                    $scope.droppedId = "";
                                }
                            }

                            if ($scope.droppedId == "" || $scope.droppedId == null) {

                                $scope.myModal.toggle();
                                /*$("#dispacthModal").modal("close");*/
                            }

                            notifierService.notifyMessage('success', 'Worker Removed', "removed successfully");
                        } else if (master == 1) {

                            $("#new_operator_badge_" + Item_Id).remove();
                            notifierService.notifyMessage('success', 'Operator Removed', "removed successfully");
                            $scope.myModal.toggle();
                        } else {

                            $("#new_trailer_badge_" + Item_Id).remove();
                            notifierService.notifyMessage('success', 'Trailer Removed', "removed successfully");
                            $scope.myModal.toggle();
                        }

                        $scope.bindSiteCalendar();
                        $scope.ChangeMaster();
                    }

                })
            }

        }




        function perMachineView(start, end, timezone, callback) {
            $rootScope.$emit("ShowLoading");

            var startDate = moment(start._d, "YYYY-MM-DD").format("YYYY-MM-DD");
            var endDate = moment(end._d, "YYYY-MM-DD").format("YYYY-MM-DD");
            callback([]);
            adminService.postAsync('Admin/GetCalendarPerMachineView', { startDate: startDate, endDate: endDate }).then(function (response) {

                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (result.Status) {
                    result.Data.forEach(x => {
                        x.start = moment(x.start).format('YYYY-MM-DDTHH:mm:ss');
                        x.end = moment(x.start).format('YYYY-MM-DDTHH:mm:ss');
                    });
                    var events = result.Data.map(x => { return { "resourceId": x.resourceId, "title": x.title, "start": x.start, "end": x.end, "id": x.id } });
                    $('#calendar2').fullCalendar('removeEvents');
                    $('#calendar2').fullCalendar('addEventSource', events);
                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        function perStaffView(start, end, timezone, callback) {
            $rootScope.$emit("ShowLoading");

            var startDate = moment(start._d, "YYYY-MM-DD").format("YYYY-MM-DD");
            var endDate = moment(end._d, "YYYY-MM-DD").format("YYYY-MM-DD");
            callback([]);
            adminService.postAsync('Admin/GetCalendarPerStaffView', { startDate: startDate, endDate: endDate }).then(function (response) {

                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (result.Status) {
                    $('#calendar3').fullCalendar('removeEvents');
                    $('#calendar3').fullCalendar('addEventSource', result.Data);
                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        $scope.getMachineResource = function () {

            $rootScope.$emit("ShowLoading");

            $scope.resourceDateFilterValue = null;
            $scope.viewType = 2;

            adminService.postAsync("Admin/GetAllMachineList", {}).then(function (response) {

                $rootScope.$emit("HideLoading");
                $scope.Allmachine = [];
                var result = response.data;
                if (result.Status) {
                    $scope.Allmachine = result.Data;
                    var resources = $scope.Allmachine.map(x => { return { "id": x.Id.toString(), "title": x.Pump_Number, "Pump_Number": x.Pump_Number } });
                    let resourceColumns = [{ field: "Pump_Number", labelText: "Machine" }];
                    $scope.bindmachineCalendar(resources, resourceColumns, 'calendar2');
                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        $scope.getStaffResource = function () {

            $rootScope.$emit("ShowLoading");

            $scope.resourceDateFilterValue = null;
            $scope.viewType = 3;

            adminService.postAsync("Admin/GetStaffCalendarResourceList", {}).then(function (response) {

                $rootScope.$emit("HideLoading");
                $scope.AllStaff = [];
                var result = response.data;
                if (result.Status) {
                    $scope.AllStaff = result.Data;
                    var resources = $scope.AllStaff.map(x => { return { "id": x.Id, "title": x.English_Name + '(' + x.District_Name + ')', "English_Name": x.English_Name + ' (' + x.District_Name + ')' } });

                    let resourceColumns = [{ field: "English_Name", labelText: "Staff" }];

                    $scope.bindmachineCalendar(resources, resourceColumns, 'calendar3');
                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }



            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        $scope.ChangeMaster = function () {

            if ($scope.MasterForm && $scope.MasterForm != '') {
                var id = $scope.MasterForm;

                var url = "";

                if (id == "208494") {
                    url = "Admin/GetAllMachineList";
                }

                if (id == "208484") {
                    url = "Admin/GetCalendarStaffList";
                }

                var currentStartDate = ($scope.viewType = 1) ? $scope.resourceDateFilterValue : null;

                if (url != "") {
                    adminService.postAsync(url, { startDate: currentStartDate }).then(function (response) {

                        $rootScope.$emit("HideLoading");
                        $scope.labelList = [];
                        var result = response.data;
                        if (result.Status) {
                            $scope.labelList = result.Data;
                        } else {
                            notifierService.notifyMessage('error', 'failed', result.Message);
                        }
                        $scope.labelList.forEach(x => {
                            if (x.Role_Type == 'Operator') {
                                x.colorCode = $scope.lableColor.Operator;
                                x.class = "draggable-operator";
                            }
                            else if (x.Role_Type == 'Part_time') {
                                x.colorCode = $scope.lableColor.Workers;
                                x.class = "draggable-workres";
                            }
                            else if (x.Role_Type == 'Trailer_driver') {
                                x.colorCode = $scope.lableColor.Trailer;
                                x.class = "draggable-trailer";
                            } else {
                                x.colorCode = $scope.lableColor.Pump_Machine;
                                x.class = "draggable-pump-machine";
                            }
                        });

                        $scope.filteredlabelList = $scope.labelList;


                        setTimeout(function () {
                            $scope.applyFilter();
                        }, 500);



                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });
                }
            }
        }



        $scope.ConfigDraggable = function () {

            var classlist = ["pump-machine", "operator", "workres", "trailer"];

            classlist.forEach(x => {

                if (document.getElementById("autoSizingCheck").checked) {
                    $(".draggable-" + x).draggable({
                        revert: "invalid",
                        zIndex: 100,
                        scroll: false,
                        appendTo: 'body',
                        containment: 'window',
                        start: function () {
                            $(this).removeClass("active")
                            $(this).addClass("inactive")
                        },
                        stop: function () {
                            $(this).removeClass("inactive")
                            $(this).addClass("active")
                        }
                    });
                } else {
                    $(".draggable-" + x).draggable({
                        revert: "invalid",
                        helper: "clone",
                        scroll: false,
                        zIndex: 100,
                        appendTo: 'body',
                        containment: 'window',
                        start: function () {

                            $(this).removeClass("active")
                            $(this).addClass("inactive")
                        },
                        stop: function () {
                            $(this).removeClass("inactive")
                            $(this).addClass("active")
                        }
                    });

                }


            });

            $('[data-toggle="tooltip"]').tooltip({ placement: "top" });
        }

        $scope.changeFilter = function () {

            if (!($scope.filterDate && $scope.filterDate != '')) {
                alert($scope.translation.field_is_required);
                return;
            }

            var date = $scope.filterDate;

            if (!moment(date).isValid()) {
                alert($scope.translation.invalid_date);
                return;
            }

            date = moment(date, "YYYY-MM-DD").format("YYYY-MM-DD");

            let activeTabId = $('.nav-link.active')[0].id;

            if (activeTabId == 'nav-site-tab') {
                $('#calendar1').fullCalendar('gotoDate', date);
            } else if (activeTabId == 'nav-machine-tab') {
                $('#calendar2').fullCalendar('gotoDate', date);
            } else if (activeTabId == 'nav-staff-tab') {
                $('#calendar3').fullCalendar('gotoDate', date);
            }

            setTimeout(function () {
                $scope.applyFilter();
            }, 500);
        }

        $scope.applyFilter = function () {

            if ($scope.MasterForm && $scope.MasterForm != '') {

                if ($scope.MasterForm == '208494') {
                    debugger;
                    if ($scope.searchText) {
                        $scope.filteredlabelList = $scope.labelList.filter(function (item) {
                            //return item.Pump_Type.toLowerCase().substring(0, 3).includes($scope.searchText.toLowerCase()) || item.Pump_Number.toLowerCase().substring(0, 3).includes($scope.searchText.toLowerCase());
                            return item.Pump_Type.toLowerCase().substring(0, 3).includes($scope.searchText.toLowerCase());
                        });
                    } else {
                        $scope.filteredlabelList = $scope.labelList; // If searchText is empty, show all strings
                    }
                    setTimeout(function () {
                        $scope.ConfigDraggable();
                    }, 500);
                }

                if ($scope.MasterForm == '208484') {
                    if ($scope.searchText) {
                        $scope.filteredlabelList = $scope.labelList.filter(function (item) {
                            return item.Chinese_Name.toLowerCase().includes($scope.searchText.toLowerCase()) ||
                                item.District_Name.toLowerCase().includes($scope.searchText.toLowerCase());
                        });
                    } else {
                        $scope.filteredlabelList = $scope.labelList; // If searchText is empty, show all strings
                    }
                    setTimeout(function () {
                        $scope.ConfigDraggable();
                    }, 500);
                }
                $rootScope.safeApply();
            }


        };

    }).filter('chunk', function () {
        return function (input, size) {
            var newArr = [];
            for (var i = 0; i < input.length; i += size) {
                newArr.push(input.slice(i, i + size));
            }
            return newArr;
        };
    });
}(FormGeneratorApp));