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
                                        // Get the dropped label
                                        const droppedLabel = ui.draggable;
                                        droppedLabel.css({ 'left': '10px', 'top': '0px' });
                                        // Get the target cell where it was dropped
                                        const targetCell = $(this);
                                        // Move the label from its original cell to the target cell
                                        droppedLabel.appendTo(targetCell);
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

        }, 500);


        $scope.bindmachineCalendar = function (resources,resourceColumns,calendarId) {
            var defaultOptions = {
                schedulerLicenseKey: 'GPL-My-Project-Is-Open-Source',
                theme: true,
                themeSystem: 'jquery-ui',
                //  themeSystem:'bootstrap4',
                nowIndicator: true,
                slotDuration: '00:15:00',
                // defaultTimedEventDuration: defaultDuration,
                //aspectRatio: 1.5,
                defaultDate: new Date(),
                //lazyFetching: true,
                now: new Date(),
                navLinks: true, // can click day/week names to navigate views
                editable: true,
                eventLimit: 4, // allow "more" link when too many events            
                loading: function (bool) {
                    //var current_tab = $('#tabs .ui-tabs-panel:eq(' + $( "#tabs" ).tabs( "option", "active" ) + ')').attr('id');
                    if (bool) {
                        showLoader(".calendar .fc-view-container");
                    }
                    else {
                        $(".calendar .fc-view-container").unblock();
                    }
                    //$('#loading').toggle(bool);
                }
            };
            var resourceOptions = {
                selectable: true,
                selectHelper: true,
                droppable: true, // this allows things to be dropped onto the calendar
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
                events: [],
                resources: resources,
                resourceColumns: resourceColumns,
                height: 'auto', // will activate stickyHeaderDates automatically!
                allDaySlot: true,
                selectable: true
            };
            var calendarOptions = $.extend({}, defaultOptions, resourceOptions, myOptions);
            $('#' + calendarId).fullCalendar(calendarOptions);
        }

        $scope.getMachineResource = function () {

            $rootScope.$emit("ShowLoading");
            adminService.postAsync("Admin/GetAllMachineList", {}).then(function (response) {

                $rootScope.$emit("HideLoading");
                $scope.Allmachine = [];
                var result = response.data;
                if (result.Status) {
                    $scope.Allmachine = result.Data;
                    var resources = $scope.Allmachine.map(x => { return { "id": x.Id, "title": x.Pump_Number, "Pump_Number": x.Pump_Number } });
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
    });
}(FormGeneratorApp));