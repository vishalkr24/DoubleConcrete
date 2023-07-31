(function () {
    'use strict';
    FormGeneratorApp.controller('dcpCalendarController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {


        $scope.TicketDetailsList = [];
        $scope.labelList = [];

        $scope.lableColor = {
            'Pump_Machine': '#BEDEFF',
            'Operator': '#95BADE',
            'Workers': '#e88f21',
            'Trailer':'green'
        }
        var myModal;
        setTimeout(function () {
           // $('.calendar1').fullCalendar();

            $("#calendar1").fullCalendar({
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
                    callback([]);
                    adminService.postAsync('Admin/GetCalendarTicketDetails', { startDate: startDate }).then(function (response) {

                        $rootScope.$emit("HideLoading");
                        $scope.TicketDetailsList = [];
                        var result = response.data;
                        if (result.Status) {
                            $scope.TicketDetailsList = result.Data;
                        } else {
                            notifierService.notifyMessage('error', 'failed', result.Message);
                        }


                        setTimeout(function () {

                            var classlist = ["pump-machine", "operator", "workres", "trailer"];
                            classlist.forEach(x => {
                                $("table#tableTicketDetails td.drop-"+x).droppable({
                                    accept: ".draggable-"+x, // Specify the draggable elements that are allowed to be dropped here
                                    tolerance: 'pointer',
                                    drop: function (event, ui) {

                                        myModal = new bootstrap.Modal(document.getElementById('dispacthModal'), {
                                            keyboard: false
                                        });
                                        myModal.toggle();

                                        // Get the dropped label
                                        const droppedLabel = ui.draggable;

                                        $scope.droppedId = droppedLabel.data('id');
                                        var droppedtext = droppedLabel.text();

                                        $scope.dragText = droppedtext;


                                        droppedLabel.css({ 'left': '10px', 'top': '0px' });
                                        // Get the target cell where it was dropped
                                        const targetCell = $(this);

                                        var ticket = targetCell.data('ticket');
                                        $scope.ticket = ticket;
                                        var ticketDetails = $scope.TicketDetailsList.find(x => x.Ticket_No == ticket);

                                        $scope.Sitename = ticketDetails.Site_Name;
                                        var dragType = targetCell.data('type');

                                        $scope.dragType = dragType;
                                        // Move the label from its original cell to the target cell
                                        //droppedLabel.appendTo(targetCell);

                                        
                                        $rootScope.safeApply();







                                    },
                                });

                            });
                            
                        }, 500);


                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });
                }, 
            });

            $('#date-filter').datetimepicker({ format: 'yyyy-mm-dd', assumeNearbyYear: true, autoclose: true, todayBtn: true, todayHighlight: true, minView: 2, viewMode: 'days', pickerPosition: 'bottom-left' })
                //.on('changeDate', function (e) { $('#customFormNew').formValidation('revalidateField', 'Start_Date'); });;


        }, 500);


        $scope.bindmachineCalendar = function (resources, resourceColumns, calendarId) {
            var defaultOptions = {
                schedulerLicenseKey: 'GPL-My-Project-Is-Open-Source',
                theme: true,
                themeSystem: 'jquery-ui',
                nowIndicator: true,
                slotDuration: {days:1},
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
                eventRender: function (event, element)
                {
                    element.append(`<div class='fc-content'><span class='fc-title'> ${event.title}</span></div>`);

                    element.attr('title', event.title);
                    element.attr('data-html', 'true');
                },
                eventAfterAllRender: function (event, element, view) {
                    //$.unblockUI();
                    $('.fc-timeline-event').tooltip({
                        content: function () {
                            return $(this).prop('title');
                        }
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


        

        $scope.Disptach = function () {

            if (!confirm('Are you sure dispatch this?')) {

                return;
            }


            var data = { type: $scope.dragType, id: $scope.droppedId, ticket: $scope.ticket };


            adminService.postAsync('Admin/updateDispatch', data).then(function (response) {

                var result = response.data;
                $scope.ChangeMaster();
                if (result.Status) {

                    $("#calendar1").fullCalendar('refetchEvents');

                    myModal.hide();

                    notifierService.notifyMessage('success', 'Dispatch', result.Message);

                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

            });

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
                    var events = result.Data.map(x => { return { "resourceId": x.resourceId, "title": x.title, "start": x.start,"end":x.end, "id": x.id } });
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
            adminService.postAsync("Admin/GetAllMachineList", {}).then(function (response) {

                $rootScope.$emit("HideLoading");
                $scope.Allmachine = [];
                var result = response.data;
                if (result.Status) {
                    $scope.Allmachine = result.Data;
                    var resources = $scope.Allmachine.map(x => { return { "id": x.Id.toString(), "title": x.Pump_Number, "Pump_Number": x.Pump_Number } });
                    let resourceColumns = [{ field: "Pump_Number", labelText: "Machine" }];
                    $scope.bindmachineCalendar(resources, resourceColumns,'calendar2');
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
            adminService.postAsync("Admin/GetStaffCalendarResourceList", {}).then(function (response) {

                $rootScope.$emit("HideLoading");
                $scope.AllStaff = [];
                var result = response.data;
                if (result.Status) {
                    $scope.AllStaff = result.Data;
                    var resources = $scope.AllStaff.map(x => { return { "id": x.Id, "title": x.English_Name + '(' + x.District_Name + ')', "English_Name": x.English_Name + ' (' + x.District_Name + ')' } });

                    let resourceColumns = [{ field: "English_Name", labelText: "Staff" }];
                    $scope.bindmachineCalendar(resources, resourceColumns,'calendar3');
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

                if (url != "") {
                    adminService.postAsync(url, { }).then(function (response) {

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
                            var classlist = ["pump-machine", "operator", "workres", "trailer"];

                            classlist.forEach(x => {
                                $(".draggable-"+x).draggable({
                                    revert: "invalid", // Snap back to original position if not dropped onto a valid droppable
                                    zIndex: 100,
                                });
                            });
                        }, 500);
                       


                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });
                }
            }
        }


        $scope.changeFilter = function () {

            if (!($scope.filterDate && $scope.filterDate != '')) {
                alert('field is required!');
                return;
            }

            var date = $scope.filterDate;

            if (!moment(date).isValid()) {
                alert('invalid date!');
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
        }

        $scope.applyFilter = function () {

            if ($scope.MasterForm && $scope.MasterForm != '') {

                if ($scope.MasterForm == '208494') {
                    if ($scope.searchText) {
                        $scope.filteredlabelList = $scope.labelList.filter(function (item) {
                            return item.Pump_Number.toLowerCase().includes($scope.searchText.toLowerCase());
                        });
                    } else {
                        $scope.filteredlabelList = $scope.labelList; // If searchText is empty, show all strings
                    }
                }

                if ($scope.MasterForm == '208484') {
                    if ($scope.searchText) {
                        $scope.filteredlabelList = $scope.labelList.filter(function (item) {
                            return item.English_Name.toLowerCase().includes($scope.searchText.toLowerCase()) ||
                                item.District_Name.toLowerCase().includes($scope.searchText.toLowerCase());
                        });
                    } else {
                        $scope.filteredlabelList = $scope.labelList; // If searchText is empty, show all strings
                    }
                }

            }
        };

    });
}(FormGeneratorApp));