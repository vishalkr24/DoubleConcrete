var FormGeneratorApp = angular.module('FormGeneratorApp', ["ui.router", "facebook", "ngCookies", "ngBootbox", "ngResource", 'toaster', 'ngAnimate', 'ngSanitize', 'ui.bootstrap', 'ui.router.state', 'ncy-angular-breadcrumb', 'angular-select2', 'angular.filter', 'angularPayments']);

FormGeneratorApp.run(function ($rootScope, $templateCache, notifierService, $q, $ngBootbox, $timeout, $location, toaster, $filter, $transitions, $state, $breadcrumb, mainService, signalR) {
    $rootScope.isPreviewPage = false;
    $rootScope.isStateLoading = false;
    $rootScope.isLoginPage = false;
    $rootScope.isOtherPage = true;
    signalR.url(mainService.baseUrl + "signalr");
    signalR.setHubName("chatHub");
    $rootScope.ConnectionStarted = false;
    signalR.start().done(function () { $rootScope.ConnectionStarted = true; });
    var canceller = $q.defer();



    $rootScope.$on("ShowLoading", function (event, message, progress) {
        $rootScope.IND_loading = true;
        $rootScope.IND_loadingMessage = message;
        $rootScope.IND_loadingProgress = progress;
    });
    $rootScope.$on('HideLoading', function (error) {
        $rootScope.IND_loading = false;
        //if (error != undefined) {
        //    $.unblockUI();
        //    notifierService.notifyMessage('error', 'Services', error.Message);
        //}
    });
    $rootScope.isActive = function (stateName) {
        return $state.includes(stateName);
    }
    $rootScope.getLastStepLabel = function () {
        return 'Angular-Breadcrumb';
    }
    $rootScope.isRecordPage = false;
    $rootScope.formrecordPage = false;
    $rootScope.isHomePage = false;
    $transitions.onStart({}, function (transition) {
        $.unblockUI();
        // $('#paypalcheckoutjs').remove();
        $rootScope.tostate = transition.to().name;
        $rootScope.fromstate = transition.from().name;
        $rootScope.absUrl = $location.absUrl();
        var isTransitionLogout = localStorage.getItem("fromLogout");
        var userData = localStorage.getItem("detail");
        //console.log(transition.to());
        if (transition.to().name == "Home") {
            if (angular.isDefined(userData) && userData != null) {
            }
            else {
                if (isTransitionLogout !== null && typeof isTransitionLogout !== undefined) {
                    localStorage.setItem("absURL", "");
                    localStorage.setItem("fromLogout", "");
                    $state.go('Home');
                }
                else
                    localStorage.setItem("absURL", $location.absUrl());
                $timeout(function () {
                    $state.go('login');
                    canceller.resolve("cancelled");
                }, 100);
                return false;
            }
        }
        else {
            localStorage.setItem("fromLogout", "")
            if (transition.to().name == "login" || transition.to().name == "register" || transition.to().name == "resetPassword") { }
            else {
                if (isTransitionLogout !== null && typeof isTransitionLogout !== undefined && isTransitionLogout !== "") {
                    localStorage.setItem("absURL", "");
                    if (transition.to().name != "logout")
                        $state.go('Home');
                    else
                        $timeout(function () {
                            $state.go('login');
                            canceller.resolve("cancelled");
                        }, 100);
                }
                else
                    localStorage.setItem("absURL", $location.absUrl());
            }
        }
        if (transition.to().name != "logout" && transition.to().name != "login" && transition.to().name != "register") {
            $timeout(function () {
                $rootScope.IND_loading = true;
                if (angular.isDefined(userData) && userData != null) {
                    $("ul > li > ul").removeClass("show")
                    $("ul > li").removeClass("show")
                    $rootScope.isLoginPage = true;
                    if (transition.to().name == "login" || transition.to().name == "register") {
                        $state.go('Home');
                        $rootScope.IND_loading = false;
                    }
                    else if (transition.to().name == "ppPaymentProcess") {
                        $rootScope.isHomePage = false;
                    }
                    else if ((transition.from().name == "saveFormEntryData" || transition.from().name == "editFormEntryData")
                        && (transition.to().name != "saveFormEntryData" && transition.from().name == "saveFormEntryData") && $rootScope.isEntryNotAllow != true) {
                        if (confirm('You have unsaved changed, are you sure to leave?')) {
                            localStorage.removeItem("formGroupKey");
                            return true;
                        } else {
                            $rootScope.IND_loading = false;
                            return false;
                        }
                    }
                    else {
                        $rootScope.isPreviewPage = false;
                        setTimeout(function () {
                            $("#navBarLogin").css("display", "flex");
                            $("#navBarLogin2").css("display", "none");
                        }, 150);
                    }
                    if (transition.from().name == "CalenderRecords") {
                        $("body .popover").popover('hide');
                    }
                    if (transition.to().name == "Home") {
                        $rootScope.isHomePage = true;
                        $(".sidebar-strip").css("display", "none");
                    } else {
                        $rootScope.isHomePage = false;
                    }
                    $rootScope.currentRoute = transition.to().name;
                    if (transition.to().name == "CalenderRecords" || transition.to().name == "DemoCalenderRecords" || transition.to().name == "queueRecords" || transition.to().name == "userHistory" || transition.to().name == "newUser" || transition.to().name == "queueHistory") {
                        $rootScope.isHomePage = false;
                        $rootScope.isOtherPage = true;
                        $rootScope.isRecordPage = true;
                        $timeout(function () {
                            $(".sidebar-strip").css("display", "flex");
                        }, 150);
                    } else {
                        $rootScope.isRecordPage = false;
                        $rootScope.isOtherPage = true;
                        $rootScope.isCalenderPage = false;
                        if (transition.to().name == "userScreen") {
                            $rootScope.isDisplayScreen = true;
                            $timeout(function () {
                                $(".sidebar-strip").css("display", "none");
                            }, 150);
                        } else {
                            $timeout(function () {
                                $(".sidebar-strip").css("display", "none");
                            }, 150);
                        }
                    }

                    var param = {};
                    param.action = 4;
                    $rootScope.userDetail = mainService.loginDetails();
                    param.userId = $rootScope.userDetail.Id;
                    var globalFormSettings = {};
                    var globalLanguageSettings = {};
                    globalFormSettings.value = "tabulator_site.min.css";
                    mainService.manageGlobalSettings("ManageGlobalSettings", param)
                        .then(function (response) {
                            if (response.data != null && angular.isDefined(response.data)) {
                                if (response.data.length > 0) {
                                    var temp = response.data;
                                    globalFormSettings = _.findWhere(temp, { type: "tabulator" });
                                    globalLanguageSettings = _.findWhere(temp, { type: "language" });
                                    if (localStorage.getItem("tabulatortheme") == null) {
                                        localStorage.setItem("tabulatortheme", globalFormSettings.value);
                                        loadcssjsfile("assets/tabulator/css/" + globalFormSettings.value, "css", "tabulatortheme");
                                    } else {
                                        if (localStorage.getItem("tabulatortheme") != null) {
                                            loadcssjsfile("assets/tabulator/css/" + globalFormSettings.value, "css", "tabulatortheme");
                                        }
                                    }
                                    if (localStorage.getItem("globalLang") == null) {
                                        localStorage.setItem("globalLang", globalLanguageSettings.value);
                                    } else {
                                        if (localStorage.getItem("globalLang") != null && globalLanguageSettings.value != localStorage.getItem("globalLang")) {
                                            localStorage.setItem("globalLang", globalLanguageSettings.value);
                                        }
                                    }
                                }
                                else {
                                    localStorage.setItem("tabulatortheme", globalFormSettings.value);
                                    loadcssjsfile("assets/tabulator/css/" + globalFormSettings.value, "css", "tabulatortheme");
                                }
                            }
                        }, function (err) {
                            console.log("some error occured." + err);
                        });

                }
                else {
                    if (transition.to().name != "forgotpassword" && transition.to().name != "login" && transition.to().name != "register" && transition.to().name != "resetPassword") {

                        var qrString = $location.search();
                        if ((transition.to().name == "records" && angular.isDefined(qrString.check)) || (transition.to().name == "saveFormEntryData" && angular.isDefined(qrString.check))) {
                            // let the page load for further validations
                        }
                        else {
                            if (transition.to().name != "publicqueue" && transition.to().name != "publicqueuelist" && !(transition.to().url.contains("embed"))) {
                                $timeout(function () {
                                    $state.go('login');
                                    canceller.resolve("cancelled");
                                }, 100);
                                return true;
                            }
                        }

                    }
                    else {
                        $timeout(function () {
                            $rootScope.safeApply();
                        }, 350);
                        return true;
                    }
                    $rootScope.IND_loading = false;
                }
                if (transition.from().name != "userChat") {
                }
                $ngBootbox.hideAll();
            }, 150);
        }
        else {
            if (transition.to().name != "logout") {
                if (angular.isDefined(userData) && userData != null) {
                    $state.go('Home');
                    return false;
                }
            }
        }
    });
    $transitions.onSuccess({}, function (transition) {
        $timeout(function () {
            if ($('.dropdown.bootstrap-select.show').length > 0) {
                $('.dropdown.bootstrap-select.show').remove();
            }
            if ($('.tooltip.show').length > 0) {
                $('.tooltip.show').remove();
            }
            $.unblockUI();
            Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
            Waves.attach('.flat-buttons', ['waves-button']);
            Waves.init();
            if (transition.to().name == "previewForm") {
                $rootScope.isPreviewPage = true;
            }
            if (transition.to().name == "login" || transition.to().name == "forgotpassword" || transition.to().name == "register") {
                $rootScope.isLoginPage = false;
                $("#navBarLogin2").css("display", "flex");
            }
            if (transition.to().name == "CalenderRecords" || transition.to().name == "DemoCalenderRecords" || transition.to().name == "queueRecords") {
                $rootScope.isHomePage = false;
                $rootScope.isOtherPage = true;
                $rootScope.isRecordPage = true;
                $rootScope.isCalenderPage = true;
                $timeout(function () {
                    $(".sidebar-strip").css("display", "flex");
                }, 150);
            }
            else {
                if (transition.to().name != "CalenderRecords") {
                    $.cookie("calendar-activeView", 2, { expires: 365, path: '/' });
                }
            }
            if (transition.to().name == "records" || transition.to().name == "kanban" || transition.to().name == "formEdit" || transition.to().name == "queueTopicEdit" || transition.to().name == "queueEdit") {
                $rootScope.formrecordPage = true;
            }
            $rootScope.IND_loading = false;

            if (transition.to().name != "userappforms")
                $(".colorpicker").remove();

        }, 150);
        if (transition.to().name == "records") {
        }
        if (transition.to().name == "chat") {
            var check = localStorage.getItem("chatload");
            setTimeout(function () {
                if (check == "true") {
                    localStorage.setItem("isReloadcomp", '1');
                    localStorage.removeItem("chatload");
                    location.reload();
                }
            }, 100)
        }
        if (transition.to().name == "chatroom") {
            var check = localStorage.getItem("chatroomload");
            setTimeout(function () {
                if (check == "true") {
                    localStorage.setItem("isRoomReloadcomp", '1');
                    localStorage.removeItem("chatroomload");
                    location.reload();
                }
            }, 100)
        }
        setTimeout(function () {
            jQuery.curCSS = function (element, prop, val) {
                return jQuery(element).css(prop, val);
            };
            $('.showTooltip').bstooltip();
        }, 500);
    });
    $rootScope.HandleError = function (error, message) {
        $rootScope.$emit('HideLoading');
        if (error != undefined && error.statusText != undefined && error.statusText.length > 0) {
            message = error.statusText;
        }
        toaster.pop('error', "Error", message);
    };
    $rootScope.ToCustomDateTime = function (date) {
        var dateTime = new Date(date);
        dateTime = moment(dateTime).format("YYYY-MM-DD HH:mm");
        return dateTime;
    }
    $rootScope.ToJsonDate = function (date) {
        if (date != null) {
            var date1 = new Date();
            date = new Date(date);
            return '\/Date(' + moment((date.getMonth() + 1) + "-" + date.getDate() + "-" + date.getFullYear() + " +0000", "MM-DD-YYYY Z").valueOf() + ')\/';
        }
    };
    $rootScope.ToJsonDate2 = function (date, format) {
        return moment(date).format(format);
    };
    $rootScope.ToTimeFormat = function (date) {
        if (date != null) {
            var tokens = date.split(/[A-Z]+/);
            var hours = tokens[1];
            if (hours.length == 1) {
                hours = "0" + hours;
            } else if (hours.length == 0) {
                hours = "00";
            }
            var minutes = tokens[2];
            if (minutes.length == 1) {
                minutes = "0" + minutes;
            } else if (minutes.length == 0) {
                minutes = "00";
            }
            return hours + ":" + minutes;
        }
    };
    $rootScope.ToTimeFormatSeconds = function (date) {
        if (date != null) {
            var tokens = date.split(/[A-Z]+/);
            var hours = tokens[1];
            if (hours.length == 1) {
                hours = "0" + hours;
            } else if (hours.length == 0) {
                hours = "00";
            }
            var minutes = tokens[2];
            if (minutes.length == 1) {
                minutes = "0" + minutes;
            } else if (minutes.length == 0) {
                minutes = "00";
            }
            var hoursSe = parseInt(hours) * 60 * 60;
            var minutesSe = parseInt(minutes) * 60;
            return hoursSe + minutesSe;
        }
    };
    $rootScope.safeApply = function (fn) {
        var phase = this.$root.$$phase;
        if (phase == '$apply' || phase == '$digest') {
            if (fn && (typeof (fn) === 'function')) {
                fn();
            }
        } else {
            this.$apply(fn);
        }
    };
});

FormGeneratorApp.controller('IndexController', function ($scope, $http, $timeout, $state, DataService, Facebook, $ngBootbox, $location, $window, $rootScope, mainService, CookiesPersistenceService, notifierService, signalR, translationService) {
    var breadCrumb;
    //Functions
    if (localStorage.getItem("globalLang") == null || localStorage.getItem("globalLang") =="") {
        localStorage.setItem('globalLang', '2');
    }
    if (localStorage.getItem("globalLangForm") == null || localStorage.getItem("globalLang") == "") {
        localStorage.setItem('globalLangForm', '2');
    }

    $scope.setSpecialAccess = function (userDetails) {
        if (!jQuery.isEmptyObject(userDetails) && userDetails !== null && typeof userDetails !== undefined && userDetails !== "") {
            $scope.specialAccess.showQueue = false;
            $scope.specialAccess.showCalender = false;
            $scope.specialAccess.showCreateWithExcel = false;
            var accessData = userDetails.specialAccess;
            if (typeof accessData !== undefined && accessData !== null && accessData !== "") {
                var _accessArr = accessData.split(',');
                if (_accessArr.length > 0) {
                    angular.forEach(_accessArr, function (value, key) {
                        if (value == "Queue")
                            $scope.specialAccess.showQueue = true;
                        if (value == "Calender")
                            $scope.specialAccess.showCalender = true;
                        if (value == "CreateWithExcel")
                            $scope.specialAccess.showCreateWithExcel = true;
                    });
                }
            }
            else {
            }
        }
    };
    $scope.$on("loadSpecialAccess", function (event, data) {
        $scope.specialAccess = {};
        $scope.setSpecialAccess(mainService.loginDetails());
    });
    $scope.$on("loginuser", function (event, data) {
        if (data != null) {
            loadText(data);
        }
    });
    function loadText(data) {
        $timeout(function () {
            if (data != null) {
                if (!DataService.isEmpty(data.name)) {
                    var usernm = data.name.charAt(0);
                    $('#profileletter').text(usernm.toUpperCase());
                    $rootScope.safeApply();
                }
            }
        }, 400);
    }
    $scope.addFormQueueFunc = function (type) {
        var title = "";
        if (type == 1) {
            title = "Add New Form"
            $scope.currentFormType = 0;
        }
        else if (type == 2) {
            title = "Add New Queue"
            $scope.currentFormType = 2;
        }
        else {
            title = "Add New Calender"
            $scope.currentFormType = 1;
        }
        var dialog = $ngBootbox.customDialog({
            templateUrl: 'advanceQuickAddForms.html',
            scope: $scope,
            size: "large"
        });
    };
    $scope.init = function () {
        $rootScope.isPreviewPage = true;
        $scope.loginParam = {};
        $scope.resetParam = {};
        $scope.activatedServicesPlan = {};
        $scope.servicesPlanList = [];
        $scope.currentUrl = mainService.getCurrentEndPointUrl();
        window["ASSET_URL"] = $scope.currentUrl;
        window["bannerUploadUrl"] = $scope.currentUrl + "/uploadFile";
        window["bannerDeleteUrl"] = $scope.currentUrl + "/DeleteFile";
        if (localStorage.getItem("pservice") != null) {
            $scope.servicesPlanList = JSON.parse(localStorage.getItem("pservice"));
            $scope.servicesPlanList = $scope.servicesPlanList.split(',');
        }
        $rootScope.userDetail = mainService.loginDetails();
        $scope.specialAccess = {};
        $scope.setSpecialAccess(mainService.loginDetails());
        loadText(mainService.loginDetails());
        $scope.getLanguage();
        /*Theme List*/
        $scope.themeList = [
            {
                itemId: 1,
                datacolor: "Blue",
                datatheme: "style3.css"
            },
            {
                itemId: 2,
                datacolor: "dark",
                datatheme: "style2.css"
            },
            {
                itemId: 3,
                datacolor: "default",
                datatheme: "style.css"
            },
            {
                itemId: 4,
                datacolor: "default",
                datatheme: "style.css"
            }
        ];
        loadTheme();
        $scope.allFormsList = [];
        signalR.setHubName("chatHub");
        $.connection.hub.logging = true;
        $.connection.hub.start();
        $.connection.hub.start().done(function () { });
        $scope.isShowHeader = true;
        $scope.importFormSettings = { language: 1 };
        $scope.SetLanguage();
        $scope.ApplyMultilingualText();
    };
    $scope.$on("showHeaderLogo", function (event) {
        $scope.isShowHeader = false;
    });

    $scope.$on("loadSideBar", function (event, applicationId, type, staticlinks) {
        $scope.allFormsList = [];
        if (type == 3) {
            var temp = localStorage.getItem("menuqueueapplicationId");
            if (!DataService.isEmpty(temp)) {
                temp = JSON.parse(temp);
                $scope.getAllFormsFromApplication(temp.applicationId, temp.type, temp.list);
            }
        } else {
            $scope.getAllFormsFromApplication(applicationId, type, staticlinks);
        }

    });
    $scope.getAllFormsFromApplication = function (applicationId, type, staticlinks) {
        $scope.allFormsList = [];
        var paramForms = {};
        paramForms.action = 21;
        paramForms.applicationId = applicationId;
        if (!DataService.isEmpty(staticlinks)) {
            if (staticlinks.length > 0)
                paramForms.staticList = staticlinks;
        }
        mainService.getFormList("GetFormList", paramForms)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        var allFormsList = response.data;
                        $scope.allFormsList = allFormsList;
                        $scope.$broadcast("getFormList", $scope.allFormsList);
                        if (type == 3) {
                            var allFormsListTemp = _.where($scope.allFormsList, { "currentFormType": 2 });
                            allFormsListTemp = _.uniq(allFormsListTemp, "topicId");
                            var temp2 = _.filter($scope.allFormsList, function (item) { return item.currentFormType != 2; });
                            _.each(allFormsListTemp, function (item) { temp2.push(item) });
                            $scope.allFormsList = temp2;
                            if (!DataService.isEmpty(paramForms.staticList)) {
                                _.each(paramForms.staticList, function (item) {
                                    $scope.allFormsList.push(item);
                                });
                            }
                        }
                        else if (type == 1) {
                        }
                        setTimeout(function () {
                            jQuery.curCSS = function (element, prop, val) {
                                return jQuery(element).css(prop, val);
                            };
                            $('.showTooltip').bstooltip();
                            $rootScope.isHomePage = false;
                            $rootScope.isOtherPage = true;
                            $rootScope.isRecordPage = true;
                            $rootScope.safeApply();
                        }, 500);
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    };
    $scope.getCSSClass = function (data) {
        var cssClass = "fa fa-graduation-cap fa-1x";
        if (data.currentFormType == 2 && !data.isUserMaster && !data.isUserScreen)
            cssClass = "fa fa-ticket fa-1x";
        else if (data.currentFormType == 2 && data.isUserScreen)
            cssClass = "fa fa-television fa-1x";
        else if (data.title.contains('Staff'))
            cssClass = "fa fa-graduation-cap fa-1x";

        else if (data.title.contains('Course'))
            cssClass = "fa fa-ticket fa-1x";

        else if (data.title.contains('Location'))
            cssClass = "fa fa-building fa-1x";

        else if (data.title.contains('Student') || data.title.contains('User'))
            cssClass = "fa fa-users fa-1x";
        else
            cssClass = "fa fa-list";
        $rootScope.cssClass = cssClass;
        return cssClass;
    }
    $scope.getActiveClass = function (type) {

        var activeClass = "";
        var currentRoute = $rootScope.currentRoute;
        if (!DataService.isEmpty(currentRoute) && typeof currentRoute != undefined) {
            if (type == "Home") {
                if (currentRoute == type || currentRoute == "home" || currentRoute == "userChat" || currentRoute == "cform" || currentRoute == "calendar" || currentRoute == "queues")
                    activeClass = "active";
            }
            if (type == "login") {
                if (currentRoute == type || currentRoute == "login")
                    activeClass = "active";
            }
            else if (type == "Forms") {
                if (currentRoute == "personal" || currentRoute == "private" || currentRoute == "subscribed" || currentRoute == "public")
                    activeClass = "active";
            }
            else if (type == "createaform") {
                if (currentRoute == "createaform")
                    activeClass = "active";
            }
            else if (type == "Groups") {
                if (currentRoute == "groupcreate" || currentRoute == "grouplist" || currentRoute == "assign_form" || currentRoute == "createSubGroup" || currentRoute == "updateGroup")
                    activeClass = "active";
            }
            else if (type == "contactlist") {
                if (currentRoute == "contactlist" || currentRoute == "createcontact")
                    activeClass = "active";
            }
            else if (type == "application") {
                if (currentRoute == "application" || currentRoute == "editApplication" || currentRoute == "createApplication" || currentRoute == "applicationRoles")
                    activeClass = "active";
            }
            else if (type == "marketplace") {
                if (currentRoute == "marketplace")
                    activeClass = "active";
            }
            else if (type == "userMenu") {
                if (currentRoute == "userprofile" || currentRoute == "forms" || currentRoute == "plan" || currentRoute == "orderHistory" || currentRoute == "global" || currentRoute == "form" || currentRoute == "records"
                    || currentRoute == "summary" || currentRoute == "formEdit" || currentRoute == "filterCriteria" || currentRoute == "recordaccessrights" || currentRoute == "formroles" || currentRoute == "formTopicEdit" || currentRoute == "quickedit" || currentRoute == "CalenderRecords" || currentRoute == "queueRecords"
                    || currentRoute == "userHistory")
                    activeClass = "active";
            }
            else if (type == "Approvals") {
                if (currentRoute == "tasklist" || currentRoute == "approvalhistory" || currentRoute == "approvalconfig")
                    activeClass = "active";
            }
            else if (type == "chatroom") {
                activeClass = "";
            }
            return activeClass;
        };
    }
    $scope.selectTheme = function (theme) {
         
        if (!DataService.isEmpty(theme)) {
            window.localStorage.setItem('data-theme', JSON.stringify(theme));
            loadTheme();
        }
    };
    function loadTheme() {
         
        var temp = {};
        var localStoragetheme = window.localStorage.getItem('data-theme');
        if (!DataService.isEmpty(localStoragetheme)) {
            temp = JSON.parse(localStoragetheme);
        } else {
            temp = $scope.themeList[3];
            window.localStorage.setItem('data-theme', JSON.stringify(temp));
        }
        loadcssjsfile("newAssets/css/" + temp.datatheme, "css", "datatheme");
        let dataTheme = $(document).find('head').children('#datatheme');
        setTimeout(() => { dataTheme.length != 1 ? dataTheme.eq(0).remove() : null }, 500);
    }
    $scope.checkService = function (serviceId) {
        return (_.filter($scope.servicesPlanList, function (item) { return item == serviceId })).length > 0;
    };
    $scope.$on("loadServicePlan", function (event, item) {
        if (angular.isDefined(item)) {
            $scope.activatedServicesPlan = item;
            if (!DataService.isEmpty($scope.activatedServicesPlan.planSequence)) {
                $scope.servicesPlanList = $scope.activatedServicesPlan.planSequence;
                localStorage.setItem("pservice", JSON.stringify($scope.servicesPlanList))
                $scope.servicesPlanList = $scope.servicesPlanList.split(',');
            }
        }
    });
    $scope.showTooltipHelpModelPopUp = function (type) {
        if (type == 1)//application
        {
            $scope.toolTipHeading = "Folder Help";
            $scope.toolTipBody = "<p>This is the demo content for the Folder help test</p>";
        }
        else if (type == 2)//Personal 
        {
            $scope.toolTipHeading = "Personal Help!";
            $scope.toolTipBody = "<p>All Forms, when created the Form type of the Form will default as Personal Form. Personal Form can only be viewed and action by the form owner.</p>" +
                "<p> However, a user can publish the form to Private Group which the Form will be shared and used by a member of the Group.Only SuperUser and Administrator of the Group and added a user to the Group</p>" +
                "<p>A user can also publish the Form to Public Group where all geligulu user can subscribe the Form and automatically join the Group</p>";
        }
        else if (type == 3)//Private 
        {
            $scope.toolTipHeading = "Private Help!";
            $scope.toolTipBody = "<p>This is the content for the private form</p>";
        }
        else if (type == 4)//Public Subscribed
        {
            $scope.toolTipHeading = "Public Help!";
            $scope.toolTipBody = "<p>This is the content for the public form</p>";
        }
        else if (type == 5)//Group
        {
            $scope.toolTipHeading = "Group Help!";
            $scope.toolTipBody = "<p>This is the content for the Group tabulator</p>";
        }
        else if (type == 6)//Contact
        {
            $scope.toolTipHeading = "Contact Form";
            $scope.toolTipBody = "<p>This is the content for the contact form</p>";
        }
        else if (type == 7)//Market
        {
            $scope.toolTipHeading = "Market Place";
            $scope.toolTipBody = "<p>This is the content for the market place</p>";
        }
        else if (type == 8)//Profile Help!
        {
            $scope.toolTipHeading = "Profile Help!";
            $scope.toolTipBody = "<p>This is the content for the Profile page.</p>";
        }
        else if (type == 9)// User Form Help!!
        {
            $scope.toolTipHeading = " User Form Help!";
            $scope.toolTipBody = "<p>This is the content for the user form.</p>";
        }
        else if (type == 10)        //Global Settings Help!
        {
            $scope.toolTipHeading = " Global Settings Help!";
            $scope.toolTipBody = "<p>This is the content for the Global settings page.</p>";
        }
        else if (type == 11)        //Chat Summary!
        {
            $scope.toolTipHeading = " Chat Summary!";
            $scope.toolTipBody = "<p>This is the content for the Chat Summary page.</p>";
        }
        else if (type == 12)        //approval record for action!
        {
            $scope.toolTipHeading = "Approval Record!";
            $scope.toolTipBody = "<p>Please perform approval action on record below</p>";
        }
        else if (type == 13)        //approval history!
        {
            $scope.toolTipHeading = "Approval!";
            $scope.toolTipBody = "<p>Track of approval history cycle</p>";
        }
        else if (type == 14)        //approval history!
        {
            $scope.toolTipHeading = "Tasklist!";
            $scope.toolTipBody = "<p>List of pending records</p>";
        }
        else if (type == 15)// User Queue Help!!
        {
            $scope.toolTipHeading = " User Queue Help!";
            $scope.toolTipBody = "<p>This is the content for the user queue.</p>";
        }
        else if (type == 16)// User Form Help!!
        {
            $scope.toolTipHeading = " Calendar Help!";
            $scope.toolTipBody = "<p>This is the content for the Calendar.</p>";
        }
    };
    $scope.$on('logOutEvent', function (data) {
        $scope.logout();
    });
    $scope.logout = function () {
        hideLoader();
        $rootScope.isLoginPage = false;
        var LanguageId = "1";

        
        if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null')
        {
            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null')
            {
                LanguageId = localStorage.getItem("globalLangForm");
            }
            else {
                LanguageId = localStorage.getItem("globalLang");
                }
            }
        




        console.log('logout');
        CookiesPersistenceService.clearCookieData("MyQueue_100");
        localStorage.clear();
        localStorage.setItem("globalLang", LanguageId);
        localStorage.setItem("globalLangForm", LanguageId);
        signOut();
        setTimeout(function () {
            $state.go('login');
        }, 150);
    };
    function signOut() {
        localStorage.setItem("absURL", "");
        localStorage.setItem("fromLogout", "True")
        if (angular.isDefined(gapi.auth2))
            var auth2 = gapi.auth2.getAuthInstance();
        if (!DataService.isEmpty(auth2)) {
            auth2.signOut().then(function () {
                // Some UI update
            });
        }
        fbLogoutUser();
    }
    function fbLogoutUser() {
        if (angular.isDefined(Facebook))
            Facebook.logout(function () {
                $scope.$apply(function () {
                    $scope.user = {};
                    $scope.logged = false;
                });
            });
    }
    $scope.advancedformFunc = function (type, fname) {
        //type 1 create default from templates
        //type 3 =from scratch
        //2: with existing form templates
        var title = "";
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

        $scope.fname = fname;
        if (type == 1) {
            title = getStringFromMultiligualText("Advanced Form|高級表格|高级表格", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
            var dialog = $ngBootbox.customDialog({
                templateUrl: 'advanceQuickAddForms.html',
                // title: title,
                scope: $scope, size: "large"
                //  buttons: $scope.customDialogButtons
            });
        }
        else if (type == 2) {
            title = getStringFromMultiligualText("Advanced Form|高級表格|高级表格", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
            var dialog = $ngBootbox.customDialog({
                templateUrl: 'advanceAddExistingForms.html',
                // title: title,
                scope: $scope,
                size: "large"
                //  buttons: $scope.customDialogButtons
            });
        }
        else if (type == 3) {
            title = getStringFromMultiligualText("Advanced Form|高級表格|高级表格", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
            var dialog = $ngBootbox.customDialog({
                templateUrl: 'advanceQuickAddForms.html',
                // title: title,
                scope: $scope,
                size: "large"
                //  buttons: $scope.customDialogButtons
            });
        }
    };
    $scope.createMenu = function (type) {
        var title = "";

        var title = "";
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


        if (type == 1) {
            title = getStringFromMultiligualText("Create Menu|創建菜單|创建菜单", langId);
            // $scope.currentFormType = 0;
        }
        var dialog = $ngBootbox.customDialog({
            templateUrl: 'createMenu.html',
            scope: $scope,
            size: "large"
        });
    };
    $scope.createaform = function (type) {
        var title = "";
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


        if (type == 1) {
            title = getStringFromMultiligualText("Create a new form|創建新表單|创建新表单", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
        }
        var dialog = $ngBootbox.customDialog({
            templateUrl: 'createaForm.html',
            // title: title,
            scope: $scope,
            size: "large"
            //  buttons: $scope.customDialogButtons 
        });
    };
    $scope.createaformoption = function (type) {
        var title = "";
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

        $scope.type = type;
        //type 1 create default from templates
        //type 3 =from scratch
        //2: with existing form templates
        if (type == 1) {
            title = getStringFromMultiligualText("Choose/View template form|選擇/查看模板表單|选择/查看模板表单", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
            $state.go("templateform");
        }
        if (type == 2) {            
            title = getStringFromMultiligualText("Create a form using existing form|使用現有表單創建表單|使用现有表单创建表单", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
            var dialog = $ngBootbox.customDialog({
                templateUrl: 'withExistingForms.html',
                // title: title,
                scope: $scope,
                size: "large"
            });
        }
        if (type == 3) {
            title = getStringFromMultiligualText("Enter the form name|輸入表格名稱|输入表格名称", langId);
            $scope.currentFormType = 0;
            $scope.currentFormTitle = title;
            var dialog = $ngBootbox.customDialog({
                templateUrl: 'createaformscratch.html',
                // title: title,
                scope: $scope,
                size: "large"
            });
        }
    };
    /*Tabulator Configurator Settings Common Function*/
    $scope.cellFormatterBackgroundColorCustom = function (cell, tabulatorConfiguratorSettings) {
        if (!DataService.isEmpty(tabulatorConfiguratorSettings)) {
            /*heading height */
            if (!DataService.isEmpty(tabulatorConfiguratorSettings.headingHeight)) {
                if (tabulatorConfiguratorSettings.headingHeight > 0) {
                    cell.getColumn().getElement().style.height = (72) + tabulatorConfiguratorSettings.headingHeight + "px";
                }
            }
            var tabuSettings = tabulatorConfiguratorSettings.configSettings;
            if (!DataService.isEmpty(tabuSettings)) {
                var list = JSON.parse(tabuSettings);
                if (!DataService.isEmpty(list)) {
                    var exists = _.findWhere(list, { field: cell.getColumn().getField() });
                    if (!DataService.isEmpty(exists)) {
                        cell.getElement().style.backgroundColor = exists.backgroundColor;
                        cell.getElement().style.color = exists.forecolor;
                    }
                    else {
                        if (cell.getColumn().getDefinition().rowEdit) {
                            var exists = _.findWhere(list, { rowEdit: cell.getColumn().getDefinition().rowEdit });
                            cell.getElement().style.backgroundColor = exists.backgroundColor;
                            cell.getElement().style.color = exists.forecolor;
                        }
                        else if (cell.getColumn().getDefinition().rowHandle) {
                            var exists = _.findWhere(list, { rowHandle: cell.getColumn().getDefinition().rowHandle });
                            cell.getElement().style.backgroundColor = exists.backgroundColor;
                            cell.getElement().style.color = exists.forecolor;
                        }
                    }
                }
            }
        }
    };
    $scope.generateEmbedUrl = function (currentFormId, currentFormType) {
        var $scopeVar = angular.element($("main .card.card-default")).scope();
        $scope.embedUrl = "";
        if (currentFormType == 1) {
            $scope.embedUrl = mainService.getBaseUrl() + "Home/url/#/embed/form/saveEvent/" + currentFormId;
            var formList = "";
            var formlistIds = [];
            var list = [];
            if ($scopeVar.formDetailsDataInfo.calenderSettingsList.length > 0) {
                var temp = _.filter($scopeVar.formDetailsDataInfo.calenderSettingsList, function (item) {
                    return item.resourceForm != 0 && !DataService.isEmpty(item.resourceForm)
                });

                _.each(temp, function (item) {
                    list.push(item.resourceForm);
                    formlistIds.push(0);
                });
                formList = list.join(',');
                formlistIds = formlistIds.join(',');
            }
            $scope.embedUrl += "?popup=1&customForms=" + formList + "&customFormIds=" + formlistIds + "";
            //$state.go("saveFormEventData", {
            //    "formId": $scope.currentFormId, "popup": 1, "customForms": formList, "customFormIds": formlistIds
            //});
        }
        else
            $scope.embedUrl = mainService.getBaseUrl() + "Home/url/#/embed/form/saveEntry/" + currentFormId;
        //console.log($scope.embedUrl);
        var dialog = $ngBootbox.customDialog({
            templateUrl: 'copyEmbedUrl.html',
            title: "Embed Url",
            scope: $scope,
            size: "large"
        });

    };
    $scope.showHeader = function () {
        $scope.isShowHeader = !$scope.isShowHeader;
    };

    $scope.selectFormLanguage = function (languageId) {
        if (localStorage.getItem("globalLang") == null) {
            localStorage.setItem("globalLang", languageId);
            localStorage.setItem("globalLangForm", languageId);
            window.location.reload();
        } else {
            if (localStorage.getItem("globalLang") != null && languageId != localStorage.getItem("globalLang") || languageId != localStorage.getItem("globalLangForm")) {
                localStorage.setItem("globalLang", languageId);
                localStorage.setItem("globalLangForm", languageId);
                window.location.reload();
            }
        }
    };

    $scope.SetLanguage = function () {
        if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
            if (localStorage.getItem("globalLang") == null) {
                localStorage.setItem("globalLang", $scope.importFormSettings.language);
            } else {
                if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                        $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                    } else {
                        $scope.importFormSettings.language = localStorage.getItem("globalLang");
                    }
                }
            }
        } else {

            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
            }
            else {
                $scope.importFormSettings.language = 1;
            }

        }
    };

    $scope.getLanguage = function () {
         
        var param = {};
        param.action = 5;
        param.formId = $scope.currentFormId;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        $rootScope.$emit("ShowLoading");
        mainService.ManageLanguages("ManageLanguages", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    // if ( response.data > 0) {
                    //console.log(response.data, "ldata");
                    $scope.languageList = null;
                    $scope.languageList = response.data;
                    $rootScope.$emit("HideLoading");
                    //}
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };

    $scope.ApplyMultilingualText = function () {        
        var langId = '1';
        if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
            langId = localStorage.getItem("globalLangForm");
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }

        }
        else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }
        }
        else {
            $scope.selectedLanguage = 'en';
        }


        translationService.getTranslation($scope, $scope.selectedLanguage);
        //$scope.ApplyMultilingualText();
    };



    $scope.init();
});
FormGeneratorApp.controller('forgetController', function ($scope, $http, $timeout, $state, DataService, Facebook, $ngBootbox, $location, $window, $rootScope, mainService, CookiesPersistenceService, notifierService, translationService) {

    var breadCrumb;
    $scope.init = function () {
        $scope.loginParam = {};
        $scope.resetParam = {};
        $scope.activatedServicesPlan = {};
        $scope.servicesPlanList = [];
        $scope.currentUrl = mainService.getCurrentEndPointUrl();
        window["ASSET_URL"] = $scope.currentUrl;
        window["bannerUploadUrl"] = $scope.currentUrl + "/uploadFile";
        window["bannerDeleteUrl"] = $scope.currentUrl + "/DeleteFile";
        if (localStorage.getItem("pservice") != null) {
            $scope.servicesPlanList = JSON.parse(localStorage.getItem("pservice"));
            $scope.servicesPlanList = $scope.servicesPlanList.split(',');
        }
        $rootScope.userDetail = mainService.loginDetails();
        $scope.importFormSettings = { language: 1 };

        $scope.getLanguage();         
        $scope.ApplyMultilingualText();

        $timeout(function () {
            var form = document.getElementById('forgotForm');
            if (!DataService.isEmpty(form))
                form.addEventListener('submit', function (event) {
                    if (form.checkValidity() === false) {
                        event.preventDefault();
                        event.stopPropagation();
                    }
                    else {
                        $scope.submitForgotForm();
                    }
                    form.classList.add('was-validated');
                }, false);
        }, 180);
    };
    $scope.submitForgotForm = function () {
        var param = {};
        param.action = 8;
        param.recieverId = $scope.loginParam.email;
        param.reqType = "SendLink";
        $rootScope.$emit("ShowLoading");
        mainService.manageForgetPassword("forgetPassword", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $rootScope.$emit("HideLoading");
                    var message = response.data.message;
                    notifierService.notifySweetAlertMessage('success', 'Reset Password Link', message);
                }
            }, function (err) {
                $rootScope.$emit("ShowLoading");
                notifierService.notifySweetAlertMessage('error', 'Failed', "");
            });
    };
    $scope.submitResetPassword = function () {
        var QueryString = $location.search();
        var data = QueryString.data;
        var param = {};
        param.hass = data;
        param.name = QueryString.name;
        param.newPassword = $scope.resetParam.confirmPassword;
        param.action = 9;
        param.reqType = "resetPassword";
        mainService.manageForgetPassword("forgetPassword", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var message = response.data.message;
                    notifierService.notifySweetAlertMessage('success', 'Message', message);
                    $state.go("login", { reload: true, inherit: false });
                }
            }, function (err) {
                console.log("some error occured." + err);
                notifierService.notifySweetAlertMessage('error', 'Message', message);
            });
    };


    $scope.getLanguage = function () {
        var param = {};
        param.action = 5;
        param.formId = $scope.currentFormId;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        $rootScope.$emit("ShowLoading");
        mainService.ManageLanguages("ManageLanguages", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    // if ( response.data > 0) {
                    console.log(response.data, "ldata");
                    $scope.languageList = response.data;
                    $rootScope.$emit("HideLoading");
                    //}
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };

    $scope.ApplyMultilingualText = function () {
         
        var langId = '1';
        if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
            langId = localStorage.getItem("globalLangForm");
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }

        }
        else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }
        }
        else {
            $scope.selectedLanguage = 'en';
        }


        translationService.getTranslation($scope, $scope.selectedLanguage);
        //$scope.ApplyMultilingualText();
    };



    if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
        if (localStorage.getItem("globalLang") == null) {
            localStorage.setItem("globalLang", $scope.importFormSettings.language);
        } else {
            if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                    $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                } else {
                    $scope.importFormSettings.language = localStorage.getItem("globalLang");
                }
            }
        }
    } else {

        if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
            $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
        }
        else {
            $scope.importFormSettings.language = 1;
        }

    }

    $scope.init();
});
FormGeneratorApp.controller('logoutController', function ($scope, $http, $state, $location, DataService, $timeout, $rootScope, $window, mainService, notifierService) {
    $scope.init = function () {
        $scope.$emit('logOutEvent');
    };
    $scope.init();
});
FormGeneratorApp.controller('tabulatorConfigurationsController', function ($scope, $http, $timeout, $state, DataService, Facebook, $ngBootbox, $location, $window, $rootScope, mainService, CookiesPersistenceService, notifierService, translationService) {
    var tabulator = '';
    var optionColorPicker = function (cell, onRendered, success) {
        var editor, type = '', options = '';
        editor = $('<input class="form-control colorpicker-element" placeholder="pick color" type="text" value="' + cell.getValue() + '">');
        editor.css({
            "padding": "6px",
            "width": "100%",
            "box-sizing": "border-box"
        });
        if (typeof cell.getValue() !== "undefined")
            editor.val(cell.getValue());
        else
            editor.val("");
        editor.colorpicker();
        onRendered(function () {
            editor.focus();
        });
        editor.on("change blur", function (e) {
            $('.colorpicker.colorpicker-visible').remove();
            success(editor.val());
        });
        return editor[0];
    };

    $scope.init = function () {

        $scope.importFormSettings = { language: 1 };
        $scope.getLanguage();
        $scope.ApplyMultilingualText();
        $scope.getLanguage = function () {
            var param = {};
            param.action = 5;
            param.formId = $scope.currentFormId;
            param.created_by = $scope.userDetail.Id;
            param.update_by = $scope.userDetail.Id;
            $rootScope.$emit("ShowLoading");
            mainService.ManageLanguages("ManageLanguages", param)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        // if ( response.data > 0) {
                        console.log(response.data, "ldata");
                        $scope.languageList = response.data;
                        $rootScope.$emit("HideLoading");
                        //}
                    }
                    $rootScope.$emit("HideLoading");
                }, function (err) {
                    $rootScope.$emit("HideLoading");
                    console.log("some error occured." + err);
                });
        };

        $scope.ApplyMultilingualText = function () {
           
            var langId = '1';
            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                langId = localStorage.getItem("globalLangForm");
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }

            }
            else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }
            }
            else {
                $scope.selectedLanguage = 'en';
            }


            translationService.getTranslation($scope, $scope.selectedLanguage);
            
        };


        var langId = "1";
        if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
            if (localStorage.getItem("globalLang") == null) {
                localStorage.setItem("globalLang", $scope.importFormSettings.language);
            } else {
                if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                        $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                         langId = localStorage.getItem("globalLangForm");
                    } else {
                        $scope.importFormSettings.language = localStorage.getItem("globalLang");
                        langId = localStorage.getItem("globalLang");
                    }
                }
            }
        } else {

            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                langId = localStorage.getItem("globalLangForm");
            }
            else {
                $scope.importFormSettings.language = 1;               
            }

        }




        $scope.tabulatorConfig = {};
        $scope.tabulatorConfig.saveText = getStringFromMultiligualText("Save|節省|节省", langId);
        $scope.tabulatorList = [];
        $scope.groupingListTemp = [];
        $scope.groupingList = [];
        var customheaders = [
            { field: getStringFromMultiligualText("row Handle|行句柄|行句柄", langId), rowHandle: true, formatter: "handle", headerSort: false, frozen: true, width: 35, minWidth: 30 },
            { title: getStringFromMultiligualText("Field ID|字段編號|字段编号", langId), field: "field", headerSort: false, visible: false },
            { title: getStringFromMultiligualText("Field Name|字段名稱|字段名称", langId), field: "title", headerSort: false, editor: true },
            { title: getStringFromMultiligualText("Heading Tooltip|標題工具提示|标题工具提示", langId), field: "headerTooltip", editor: true, headerSort: false, visible: true, value: true },
            { title: getStringFromMultiligualText("Column Pixel|列像素|列像素", langId), field: "width", headerSort: false, editor: true, validator: ["min:1", "numeric"] },
            { title: getStringFromMultiligualText("Display Column|顯示列|显示列", langId), field: "visible", editor: true, headerSort: false, formatter: "tick" },
            { title: getStringFromMultiligualText("Foreground Color|前景色|前景色", langId), field: "forecolor", editor: optionColorPicker, headerSort: false, value: true },
            { title: getStringFromMultiligualText("Background Color|背景顏色|背景颜色", langId), field: "backgroundColor", editor: optionColorPicker, headerSort: false, value: true },
            { title: getStringFromMultiligualText("Dropdown Values|下拉值|下拉值", langId), field: "dropdownValue", editor: true, headerSort: false, value: true }
        ];
        tabulator = initTabulator("tabulatorConfigSection", {
            // selectable: true,
            selectable: 1,
            movableRows: true,
            placeholder: getStringFromMultiligualText("No records|沒有記錄|没有记录", langId)+ "....",
            height: "500px",
            layout: "fitDataFill",
            persistentLayout: true,
            persistenceID: "tabulatorConfig",
            persistenceMode: true,
            persistence: {
                sort: true, //persist column sorting
                filter: true, //persist filter sorting
                page: true, //persist page
                columns: true, //persist columns
            },
            columns: customheaders,
            cellEdited: function (cell) {
                //This callback is called any time a cell is edited
                var input = []; var json = {}; var columnName = cell.getColumn().getField();
            }
        });
        $scope.tabuDetails = {};
        $scope.formDatafields = {};
    };
    $scope.$on("updateTabulatorId", function (event, data, tabuDetails, formDatafields) {
        $scope.init();
        $scope.tabulatorLayoutId = data;
        var param = {};
        param.action = 5;
        param.TabulatorID = $scope.tabulatorLayoutId;
        $scope.manageTabulator(param);
        $scope.tabuDetails = tabuDetails;
        $scope.formDatafields = formDatafields;
        $timeout(function () {
            filterTabu(tabuDetails, formDatafields, 1);
        }, 250);
    });
    function filterTabu(tabuDetails, formDatafields, type) {
        var list = [];
        var getColumnLayout = [];
        if (!DataService.isEmpty(tabuDetails) && type == 1)
            getColumnLayout = tabuDetails.getColumnLayout();
        else if (type == 2) {
            var list = JSON.parse(tabuDetails.configSettings);
            getColumnLayout = list;
        }
        var rowHandle = false;
        getColumnLayout = _.uniq(getColumnLayout, "field");
        _.each(getColumnLayout, function (item) {
            var exists = {};
            if (DataService.isEmpty(item.field) && item.rowHandle == true)
                exists = _.findWhere(formDatafields, { rowHandle: item.rowHandle });
            else if (DataService.isEmpty(item.field) && item.rowEdit == true)
                exists = _.findWhere(formDatafields, { rowEdit: item.rowEdit });
            else
                exists = _.findWhere(formDatafields, { field: item.field });
            if (item.visible != false) {
                var temp = {};
                temp = item;
                if (!DataService.isEmpty(exists)) {
                    temp.title = exists.title;
                    temp.type = exists.type;
                    temp.types = exists.types;
                    temp.subtype = exists.subtype;
                    temp.headerSort = exists.headerSort;
                    temp.hozAlign = exists.hozAlign;
                    temp.align = exists.align;
                    temp.headerFilter = exists.headerFilter;
                }
                temp.label = item.title;
                temp.foregroundcolor = item.forecolor;
                temp.background_color = item.backgroundColor;
                temp.values = item.dropdownValue;
                temp.name = temp.field;
                temp.visible = true;
                if (!DataService.isEmpty(item.field) && item.field != "parentActions" && item.field != "rowHandle" && item.field != "subItems") {
                    if (!item.field.contains("rowHandle"))
                        $scope.groupingListTemp.push(temp);
                }

                if (!DataService.isEmpty(item.headerTooltip)) {
                    temp.hozAlign = "center";
                    temp.headerTooltip = item.headerTooltip;
                }
                else {
                    if (!DataService.isEmpty(exists))
                        temp.headerTooltip = exists.headerTooltip;
                }
                if (DataService.isEmpty(temp.background_color)) {
                    if (!DataService.isEmpty(exists)) {
                        temp.backgroundColor = exists.backgroundColor;
                        temp.forecolor = exists.forecolor;
                        temp.values = exists.dropdownValue;
                    }
                }
                list.push(temp);
            }
            else {
                if (!DataService.isEmpty(exists)) {
                    //item.title = exists.title;
                    list.push(item);
                }
                else if (DataService.isEmpty(exists)) {
                    if (!DataService.isEmpty(item.field)) {
                        list.push(item);
                    }
                }
            }
        });
        if ($scope.groupingListTemp.length > 0) {
            $scope.groupingList = angular.copy($scope.groupingListTemp);
        }
        tabulator.setData(list);
    }
    $scope.saveConfig = function () {

        if (!DataService.isEmpty($scope.tabulatorConfig.Id)) {
            $scope.tabulatorConfig.action = 2;
        } else {
            $scope.tabulatorConfig.action = 1;
        }
        $scope.tabulatorConfig.tabulatorID = $scope.tabulatorLayoutId;
        $scope.tabulatorConfig.userID = $scope.userDetail.Id;
        $scope.tabulatorConfig.configSettings = tabulator.getData();

        if (DataService.isEmpty($scope.tabulatorConfig.recordsPerPage) || $scope.tabulatorConfig.recordsPerPage == 0) {
            $scope.tabulatorConfig.recordsPerPage = 10;
        }
        if (!DataService.isEmpty($scope.tabulatorConfig.configSettings)) {
            _.each($scope.tabulatorConfig.configSettings, function (item, key) {
                item.frozen = false;
                if (DataService.isEmpty(item.visible))
                    item.visible = false;
                if ($scope.tabulatorConfig.frozenColumn > 0) {
                    if (key < $scope.tabulatorConfig.frozenColumn) {
                        item.frozen = true;
                        item.align = "left";
                    } else {
                        item.frozen = false;
                    }
                }
            });
            $scope.tabulatorConfig.configSettings = JSON.stringify($scope.tabulatorConfig.configSettings);
        }
        $scope.manageTabulator($scope.tabulatorConfig);
    };
    var dialogChild = '';
    $scope.openListConfig = function () {
        $scope.$emit("updateTabulatorIdChild", $scope.tabulatorLayoutId);
        dialogChild = $ngBootbox.customDialog({
            templateUrl: 'tabulatorConfigurationsListModelPopup.html',
            scope: $scope,
            title: 'Tabulator Config List',
            size: "large",
            show: true,
            backdrop: false,
            closeButton: false,
            animate: true,
            className: 'modal2Xlarge',
            buttons: {
                warning: {
                    label: "Cancel",
                    className: "btn-warning",
                    callback: function () {
                        setTimeout(function () {
                            $('body').addClass("modal-open");
                        }, 750);
                    }
                }
            }
        });
    };

    $scope.$on("editTabulatorConfigSettings", function (event, data, type) {
        if (type == 2) {
            var temp = data;
            $scope.tabulatorConfig = temp;
            $scope.tabulatorConfig.type = "Edit Setting";
            $scope.tabulatorConfig.saveText = "Update";
            $timeout(function () {
                filterTabu($scope.tabulatorConfig, $scope.formDatafields, 2);
            }, 180);
        } else if (type == 3) {
            var temp = $scope.tabulatorList[0];
            if (temp.Id == $scope.tabulatorConfig.Id) {
                $scope.clearForNewConfig();
            }
        }
        else if (type == 6) {
            $scope.tabulatorConfig = data;
            $scope.tabulatorConfig.type = "Edit Setting";
            $scope.tabulatorConfig.saveText = "Update";
            $timeout(function () {
                filterTabu($scope.tabulatorConfig, $scope.formDatafields, 2);
            }, 180);
        }
    });


    function reload() {
        localStorage.removeItem("tabulator-persisrecords-columns");
        localStorage.removeItem("tabulator-" + $scope.tabulatorConfig.tabulatorID + "-columns");
        $timeout(function () {
            location.reload();
        }, 500);
    }

    $scope.$on("resetPersistence", function (event, data) {
        reload();
    });

    $scope.manageTabulator = function (param) {

        mainService.manageTabulatorConfig("manageTabulatorConfig", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.tabulatorList = response.data;
                    if (param.action == 1 || param.action == 2) {
                        notifierService.notifyMessage('success', 'Tabulator Config', response.data[0].message);
                        var temp = $scope.tabulatorList[0];
                        $scope.tabulatorConfig = temp;
                        $scope.tabulatorConfig.type = "Edit Setting";
                        $scope.tabulatorConfig.saveText = "Update";
                        reload();
                    }
                    else {
                        if ($scope.tabulatorList.length > 0) {
                            var temp = $scope.tabulatorList[0];
                            $scope.tabulatorConfig = temp;
                            $scope.tabulatorConfig.type = "Edit Setting";
                            $scope.tabulatorConfig.saveText = "Update";
                        } else {
                            $scope.tabulatorConfig = {};
                            $scope.tabulatorConfig.tabulatorID = $scope.tabulatorLayoutId;
                            $scope.tabulatorConfig.userID = $scope.userDetail.Id;
                            $scope.tabulatorConfig.recordsPerPage = 20;
                            $scope.tabulatorConfig.frozenColumn = 0;
                            $scope.tabulatorConfig.headingHeight = 0;
                            $scope.tabulatorConfig.type = "New Setting";
                            $scope.tabulatorConfig.saveText = "Save as New";
                        }
                    }

                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    }
    $scope.closeConfig = function () {
        $ngBootbox.hideAll();
    };
    $scope.resetConfig = function () {
        $ngBootbox.hideAll();
        reload();
    };
    $scope.clearForNewConfig = function () {
        $scope.tabulatorConfig = {};
        $scope.tabulatorConfig.saveText = "Save as New";
        $scope.tabulatorConfig.recordsPerPage = 0;
        $scope.tabulatorConfig.frozenColumn = 0;
        $scope.tabulatorConfig.headingHeight = 0;
        filterTabu($scope.tabuDetails, $scope.formDatafields, 1);
    }
});
FormGeneratorApp.controller('tabulatorConfigurationsListController', function ($scope, $http, $timeout, $state, DataService, Facebook, $ngBootbox, $location, $window, $rootScope, mainService, CookiesPersistenceService, notifierService, translationService) {
    var tabulator = '';
    var actionIcon = function (cell, formatterParams) { //plain text value
        var cellData = cell.getData();
        var controls = "<form class='actions'><input type='hidden' id='rowId' value='" + cellData.Id + "' />";
        controls += "<button class='btn icon-btn btn-primary' type='button'  value='7'><i class='fa fa-wrench' aria-hidden='true'></i></button>  <button class='btn btn-xs btn-primary icon-btn' type='button' value='5' ><i class='fa fa-clock-o' aria-hidden='true'></i></button>"
        controls += "</form>";
        return controls;
    };
    $scope.$on("updateTabulatorIdChild", function (event, data) {
        $scope.tabulatorLayoutId = data;
    });
    var arrowUpdateStatus = function (cell, formatterParams) {
        var cellData = cell.getData();
        var controls = "<form class='actionlist'><input type='hidden' id='rowId' value='" + cellData.Id + "' />";
        if (cellData.isActive)
            controls += "<button class='btn btn-xs btn-primary' type='button' name='unapply'  value='0' > Applied</button > "
        else
            controls += "<button class='btn btn-xs btn-primary' type='button' name='apply'  value='0' > Apply</button > "
        controls += "<button class='btn btn-xs btn-warning' type='button' name='edit'  value='1' > Edit</button > "
        controls += "<button class='btn btn-xs btn-danger' type='button' name='delete'  value='2' > Delete</button > "
        controls += "</form>";
        return controls;
    };

    $scope.init = function () {
        $scope.importFormSettings = { language: 1 };

        $scope.getLanguage();        
        $scope.ApplyMultilingualText();
        $scope.getLanguage = function () {
            var param = {};
            param.action = 5;
            param.formId = $scope.currentFormId;
            param.created_by = $scope.userDetail.Id;
            param.update_by = $scope.userDetail.Id;
            $rootScope.$emit("ShowLoading");
            mainService.ManageLanguages("ManageLanguages", param)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        // if ( response.data > 0) {
                        console.log(response.data, "ldata");
                        $scope.languageList = response.data;
                        $rootScope.$emit("HideLoading");
                        //}
                    }
                    $rootScope.$emit("HideLoading");
                }, function (err) {
                    $rootScope.$emit("HideLoading");
                    console.log("some error occured." + err);
                });
        };

        $scope.ApplyMultilingualText = function () {
         
            var langId = '1';
            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                langId = localStorage.getItem("globalLangForm");
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }

            }
            else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }
            }
            else {
                $scope.selectedLanguage = 'en';
            }


            translationService.getTranslation($scope, $scope.selectedLanguage);
            //$scope.ApplyMultilingualText();
        };



        if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
            if (localStorage.getItem("globalLang") == null) {
                localStorage.setItem("globalLang", $scope.importFormSettings.language);
            } else {
                if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                        $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                    } else {
                        $scope.importFormSettings.language = localStorage.getItem("globalLang");
                    }
                }
            }
        } else {

            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
            }
            else {
                $scope.importFormSettings.language = 1;
            }

        }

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

        $scope.tabulatorConfigList = [];
        var customheaders = [
            { title: getStringFromMultiligualText("Action|行動|行动", langId), formatter: arrowUpdateStatus, headerSort: false, align: "center", width: 200 },
            { title: getStringFromMultiligualText("Config Name|配置名稱|配置名称", langId), field: "configName", headerSort: false },
            { title: getStringFromMultiligualText("Page Size|頁面大小|页面大小", langId), field: "recordsPerPage", headerSort: false },
            { title: getStringFromMultiligualText("Heading Height|航向高度|航向高度", langId), field: "headingHeight", headerSort: false },
            { title: getStringFromMultiligualText("Frozen Columns|凍結列|冻结列", langId), field: "frozenColumn", headerSort: false },
            { title: getStringFromMultiligualText("Group|團體|团体", langId), field: "groupBy", headerSort: false }
        ];
        $timeout(function () {
            tabulator = initTabulator("tabulatorConfigListSection", {
                // selectable: true,
                selectable: false,
                movableRows: false,
                height: "251px",
                placeholder: "No records...",
                layout: 'fitColumns',
                persistenceID: "tabulatorConfigList",
                persistenceMode: true,
                persistence: {
                    sort: true, //persist column sorting
                    filter: true, //persist filter sorting
                    page: true, //persist page
                    columns: true, //persist columns
                },
                columns: customheaders,
            });
            var param = {};
            param.action = 4;
            $scope.manageTabulator(param);
        }, 450);
    };
    function bindButtonsOnTabulator() {
        $timeout(function () {
            $('form.actionlist button[type="button"]').on('click', function (event) {
                event.preventDefault();
                console.log($(this).closest("form.actionlist").find("input[type='hidden']"))
                var $button = $(this);
                var rowId = $(this).closest("form.actionlist").find("input[type='hidden']").val();
                var param = {};
                param.Id = rowId;
                param.tabulatorID = $scope.tabulatorLayoutId;
                var $form = $button.parent('form.actionlist');
                var type = $button.attr('value');
                var buttonname = $button.attr('name');
                var formData = encodeURI($button.attr('name')) + '=' + encodeURI($button.attr('value'));
                if (type == "0") {
                    param.action = 6;
                    $scope.manageTabulator(param);
                }
                else if (type == "1") {
                    if ($(".modal2Xlarge").length > 1) {
                        $(".modal2Xlarge")[1].remove();
                        if (!DataService.isEmpty(param.Id)) {
                            var item = _.findWhere($scope.tabulatorConfigList, { Id: parseInt(param.Id) });
                            if (!DataService.isEmpty(item)) {
                                $scope.$emit("editTabulatorConfigSettings", item, 2);
                            }
                        }
                    }
                }
                else if (type == "2") {
                    $ngBootbox.confirm('Are you sure you want to delete?')
                        .then(function () {
                            swal({
                                title: "Are you sure to delete?",
                                text: "You won't be able to revert this!",
                                type: 'warning',
                                showCancelButton: true,
                                confirmButtonColor: '#3085d6',
                                cancelButtonColor: '#d33',
                                confirmButtonText: 'Yes, delete it!'
                            }).then((result) => {
                                if (result.value) {
                                    param.action = 3;
                                    $scope.manageTabulator(param);
                                }
                            }
                            );
                        }, function () {
                            console.log('Confirm dismissed!');
                        });
                }
            });
        }, 150);
    };
    $scope.manageTabulator = function (paramTemp) {
        var param = {};
        param = paramTemp;
        param.tabulatorID = $scope.tabulatorLayoutId;
        param.userID = $scope.userDetail.Id;
        mainService.manageTabulatorConfig("manageTabulatorConfig", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    console.log(response.data);
                    if (response.data.length > 0) {
                        if (param.action == 5 || param.action == 3 || param.action == 6) {
                            notifierService.notifyMessage('success', 'Tabulator Config', response.data[0].message);
                            if (param.action == 3) {
                                var item = _.findWhere($scope.tabulatorConfigList, { Id: response.data[0].Id });
                                if (!DataService.isEmpty(item)) {
                                    var indx = _.indexOf($scope.tabulatorConfigList, item);
                                    if (indx != -1) {
                                        $scope.tabulatorConfigList[indx].Id = response.data[0].Id;
                                        $scope.$emit("editTabulatorConfigSettings", $scope.tabulatorConfigList[indx], 3);
                                        $scope.tabulatorConfigList.splice(indx, 1);
                                        tabulator.setData($scope.tabulatorConfigList);
                                        if ($scope.tabulatorConfigList.length < 1) {
                                            $ngBootbox.hideAll();
                                            $scope.$emit("resetPersistence");
                                            $timeout(function () {
                                                location.reload();
                                            }, 150)
                                        }
                                    }
                                }
                            }
                            else if (param.action == 6) {
                                var item = _.findWhere($scope.tabulatorConfigList, { Id: response.data[0].Id });
                                if (!DataService.isEmpty(item)) {
                                    var indx = _.indexOf($scope.tabulatorConfigList, item);
                                    if (indx != -1) {
                                        _.each($scope.tabulatorConfigList, function (item) { item.isActive = false; });
                                        $scope.tabulatorConfigList[indx].isActive = true;
                                        tabulator.setData($scope.tabulatorConfigList);
                                        $scope.$emit("editTabulatorConfigSettings", $scope.tabulatorConfigList[indx], 6); $ngBootbox.hideAll();
                                        $scope.$emit("resetPersistence");
                                        $timeout(function () {
                                            location.reload();
                                        }, 150)
                                    }
                                }
                            }
                        }
                        else {
                            $scope.tabulatorConfigList = angular.copy(response.data);
                            tabulator.setData($scope.tabulatorConfigList);
                        }
                        bindButtonsOnTabulator();
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    }
    $scope.init();
});
FormGeneratorApp.controller('MainDashboardController', function ($scope, $http, $timeout, $state, DataService, Facebook, $ngBootbox, $location, $window, $rootScope, mainService, CookiesPersistenceService, notifierService) {
    /*Bind All Home / Dashboard Tabulator*/
    var tabulator = "", tabulatorCalender = "", tabulatorQueue = "";
    //Create Form Type
    var formTypes = ['', 'Personal', 'Private', 'Public', 'Open'];//0,
    var formStatus = ['', 'Draft', 'Active', 'Inactive', 'Template'];
    var formTypeEditor = function (cell, onRendered, success, cancel) {
        var editor1 = $("<select>");
        editor1.append($('<option>').attr({
            'value': ''
        }).append('')
        );
        $.each(formTypes, function (value, text) {
            editor1.append($('<option>').attr({
                'value': parseInt(value)
            }).append(text)
            );
        });
        editor1.css({ "padding": "3px", "width": "100%", "box-sizing": "border-box" });
        //Set value of editor to the current value of the cell
        editor1.val(editor1.find('option:contains(' + cell.getValue() + ')').val());
        onRendered(function () {
            editor1.focus();
            editor1.css("height", "100%");
        });
        //when the value has been set, trigger the cell to update
        editor1.on("change blur", function (e) {
            setDropdownHeaderFilter(cell.getField(), editor1.val());
            success(editor1.find('option:selected').text());
        });
        //return the editor element
        return editor1[0];
    };
    var formTypeText = function (cell, formatterParams, onRendered) {
        return "<span class='badge " + $scope.applyBadgeClass(cell.getValue()) + "'>" + cell.getValue() + "</span>";
    };
    var formStatusId = ['Draft', 'Active', 'Inactive', 'Template'];
    //Create Form Type
    var formStatusEditor = function (cell, onRendered, success, cancel) {
        var editor2 = $("<select>");
        editor2.append($('<option>').attr({
            'value': ''
        }).append('')
        );
        $.each(formStatusId, function (value, text) {
            editor2.append($('<option>').attr({
                'value': parseInt(value + 1)
            }).append(text)
            );
        });
        editor2.css({ "padding": "3px", "width": "100%", "box-sizing": "border-box" });
        //Set value of editor to the current value of the cell
        editor2.val(editor2.find('option:contains(' + cell.getValue() + ')').val());
        onRendered(function () {
            editor2.focus();
            editor2.css("height", "100%");
        });
        //when the value has been set, trigger the cell to update
        editor2.on("change blur", function (e) {
            setDropdownHeaderFilter(cell.getField(), editor2.val());
            success(editor2.find('option:selected').text());
        });
        //return the editor element
        return editor2[0];
    };
    var formStatusText = function (cell, formatterParams, onRendered) {
        return "<span class='badge " + $scope.applyBadgeClass(cell.getValue()) + "'>" + cell.getValue() + "</span>";
    };
    var groupNameEditor = function (cell, onRendered, success) {
        var editor3 = $("<select id='dllGroup'><option value=''> </option><option value='ABC and RST' id='16'>ABC and RST</option><option value='ccccccc' id='105'>ccccccc</option><option value='d' id='106'>d</option><option value='GitHub Group' id='78'>GitHub Group</option><option value='Group A -1' id='5'>Group A -1</option><option value='Group A -2 ' id='7'>Group A -2 </option><option value='Group B' id='2'>Group B</option><option value='group five' id='73'>group five</option><option value='Group One' id='25'>Group One</option><option value='SAM' id='3'>SAM</option><option value='SAM 3' id='8'>SAM 3</option><option value='SAM-1' id='4'>SAM-1</option><option value='Single Group' id='9'>Single Group</option></select>");
        editor3.css({ "padding": "6px", "width": "100%", "box-sizing": "border-box" });
        //Set value of editor to the current value of the cell
        editor3.val((cell.getValue()) ? cell.getValue().trim() : '');
        //set focus on the select box when the editor is selected (timeout allows for editor to be added to DOM)
        onRendered(function () { editor3.focus(); });
        //when the value has been set, trigger the cell to update
        editor3.on("change blur", function (e) {
            $scope.dllGroup = $('#dllGroup option:selected').attr('id');
            success(editor3.val());
        });
        //return the editor element
        return editor3[0];
    };
    var actionIcon = function (cell, formatterParams) {
        return '<img src="assets/images/settings.png" width="20">';
    };
    var formLink = function (cell, formatterParams, onRendered) { //plain text value
        return "<a href='" + mainService.getBaseUrl() + "#/form/records/" + cell.getRow().getData().formId + "'>" + cell.getRow().getData().title + "  </a>" +
            "<a href='" + mainService.getBaseUrl() + "#/chat/" + cell.getRow().getData().formId + "/form_chat' title='Start Form Chat'>" +
            "<i class='fa fa-commenting fa-lg'></i></a> ";
    };
    var datetimeFormatter = function (cell) {
        var _date = cell.getRow().getData().lastActivityDate;
        var returnDate = "";
        if (_date == null || (typeof _date === 'undefined')) { returnDate = ''; }
        else
            returnDate = $rootScope.ToCustomDateTime(_date);
        return returnDate;
    };
    var itemName = tabulator + 'Actions';
    var actionObj = JSON.parse(localStorage.getItem(itemName));
    if (actionObj && actionObj['responsive']) {
        $(window).resize(function () {
            tabulator.redraw();
        });
    };
    var itemName1 = tabulatorCalender + 'Actions';
    var actionObj1 = JSON.parse(localStorage.getItem(itemName1));
    if (actionObj1 && actionObj1['responsive']) {
        $(window).resize(function () {
            tabulatorCalender.redraw();
        });
    };
    var itemName2 = tabulatorQueue + 'Actions';
    var actionObj2 = JSON.parse(localStorage.getItem(itemName2));
    if (actionObj2 && actionObj2['responsive']) {
        $(window).resize(function () {
            tabulatorQueue.redraw();
        });
    };
    $scope.init = function () {
        $('header nav ul.navbar-nav > li.nav-item').each(function (e) {
            $(this).removeClass('active')
        });
        $timeout(function () {
            $('header nav ul.navbar-nav > li.nav-item').each(function (e) {
                $(this).removeClass('active')
            });
            $('header nav ul.navbar-nav > li.nav-item').click(function (e) {
                $(this).closest('li').siblings().removeClass('active')
                $(this).closest('li').addClass('active');
            });
            $('.owl-carousel').owlCarousel({
                loop: true,
                margin: 10,
                items: 4,
                autoplay: true,
                autoplayTimeout: 2000,
                autoplayHoverPause: true,
                responsiveClass: true,
                dots: false,
                nav: true,
                responsive: {
                    0: {
                        items: 1

                    },
                    600: {
                        items: 3

                    },
                    1000: {
                        items: 4,

                        margin: 20
                    }
                }
            });
            /*Bind Home page All tabulator*/
            var printIcon = function (cell, formatterParams) { //plain text value
                return "<svg version='1.1' id='Capa_1' xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' x='0px' y='0px' viewBox='0 0 383.947 383.947' style='enable-background:new 0 0 383.947 383.947;' xml:space='preserve'><g><polygon points='0,303.947 0,383.947 80,383.947 316.053,147.893 236.053,67.893'/><path d='M377.707,56.053L327.893,6.24c-8.32-8.32-21.867-8.32-30.187,0l-39.04,39.04l80,80l39.04-39.04C386.027,77.92,386.027,64.373,377.707,56.053z'/></g></svg>";
            };
            if ($("section.sidebar-strip").length) {
                $("section.sidebar-strip").children('.side-nav').mCustomScrollbar();
            }

        }, 500);
        var webActions = '<div class="pull-right text-right rightbtn">\n\
                            <a href="/" class="btn btn-default pull-left redirectMenuPage" title="Home"><i class="fa fa-home"></i></a>\n\
                            <a href="#/chat/summary" class="btn btn-primary pull-left chatSummary" title="Chat"><i class="fa fa-comments"></i ></a >\n\  \n\ </div > ';
        $(".panel-heading").append(webActions);
        $scope.tabulatorHeaders = [];
        $scope.filterFieldsList = [];
        $scope.tabulatorConfig = {};
        $scope.currentUrl = mainService.getCurrentEndPointUrl();
        $scope.filterTypeActive = 2;
        $scope.userDetail = mainService.loginDetails();
        $scope.actionType = 27;
        $scope.changeTab(1);
        tabulator = "", tabulatorCalender = "", tabulatorQueue = "";
    };

    $scope.onGroupByChange = function (data) {

        if ($scope.actionType == 27) {
            tabulatorCalender = "";
            $scope.changeTab(1);
        }
        else {
            tabulatorQueue = "";
            $scope.changeTab(2);
        }
    };

    $scope.applyBadgeClass = function (text) {
        var result = "";
        if (!DataService.isEmpty(text)) {
            switch (text) {
                case "Active":
                    result = "badge-danger";
                    break;
                case "Draft":
                    result = "badge-warning";
                    break;
                case "Inactive":
                    result = "badge-default";
                    break;
                case "Open":
                    result = "badge-success";
                    break;
                case "Public":
                    result = "badge-teal";
                    break;
                case "Private":
                    result = "badge-primary";
                    break;
                case "Personal":
                    result = "badge-darkPrimary";
                    break;
                default:
                    result = "badge-success";
                    break;
            }
        }
        return result;
    };
    $scope.onUpdateForm = function (rowData) {
        var param = {};
        param = angular.copy(rowData);
        param.action = 11;
        param.formTypeText = (_.indexOf(formTypes, param.formTypeText) - 1);
        param.statusText = (_.indexOf(formStatus, param.statusText));
        if (!DataService.isEmpty($scope.dllGroup))
            param.groupid = $scope.dllGroup;
        param.created_by = $scope.userDetail.Id;
        param.updated_by = $scope.userDetail.Id;
        mainService.getFormList("GetFormList", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        notifierService.notifyMessage('success', 'Folder', response.data[0].Message);
                        $scope.dllGroup = "";
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    };
    $scope.changeTab = function (type) {
        $scope.tabulatorHeaders = [];
        $scope.tabulatorHeaders = [ //set column definitions for imported table data
            {
                title: "Action", field: "parentActions", frozen: true, formatter: actionIcon, width: 110, headerSort: false, align: "center", cellClick: function (e, cell) {
                    var rowData = cell.getRow().getData();
                    var topicId = rowData.topicId;
                    var formId = rowData.formId;
                    var applicationId = rowData.applicationId;
                    var appRole = typeof rowData.appRole !== 'undefined' ? rowData.appRole : 3;

                    var formName = removeHtmlFromString(rowData.title),
                        topicName = rowData.topicTitle,
                        isAccessible = rowData.isAccessible;

                    var formEditUrl = "#/form/edit/" + formId;
                    var formDeleteUrl = "/subforms/delete/" + formId;
                    var formFilterUrl = "/subforms/filter-criteria/" + formId;
                    var formRoleUrl = "/user-forms/roles/" + formId;

                    var formSummaryUrl = "/summary/" + formId;
                    var formClearUrl = "/clear_records/" + formId;
                    var formEntryUrl = "/savedata/" + formId;
                    var formRecordUrl = "/form/records/" + formId;
                    $scope.formOptionDetails = rowData;
                    $scope.formOptionDetails.pathType = $state.current.name;
                    $scope.formOptionDetails.isAllFormCustomDialog = true;
                    var tempTitle = $scope.formOptionDetails.title + ' ( ' + $scope.formOptionDetails.topicTitle + ' ) ';
                    var dialog = $ngBootbox.customDialog({
                        templateUrl: 'allFormCustomDialog.html',
                        title: tempTitle,
                        scope: $scope,
                        size: "large"

                    });
                    if (appRole == 3) {
                        var actions = '<div class="panel-blue">' +
                            '<div class="row">' +
                            '<div class="col-sm-12">' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled href="' + formEntryUrl + '"><i class="fa fa-plus" aria-hidden="true"></i> Entry</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-list-ol" aria-hidden="true"></i> Records</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-th-list" aria-hidden="true"></i> Summary</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-gray   " disabled title="Copy Form"><i class="fa fa-copy"></i> Copy Form</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-gray   " disabled title="Copy Folder"><i class="fa fa-copy"></i> Copy Folder</a>' +
                            '<div class="form-group custom-checkbox more_setup-wrap mt-15 mb-10"><input type="checkbox" class="show-more-settings" id="more_setup" name="more_setup">&nbsp;<label for="more_setup">Administrator Settings</label></div>' +
                            '<div class="form-group">' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled href="' + formEditUrl + '"><i class="fa fa-edit" aria-hidden="true"></i> Edit Form</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-filter" aria-hidden="true"></i> Filter Criteria</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-user-tag" aria-hidden="true"></i> Form Roles</a>&nbsp;&nbsp;' +
                            '<button class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-eraser" aria-hidden="true"></i> Clear Records</button>&nbsp;&nbsp;' +
                            '<button class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-trash" aria-hidden="true"></i> Delete Form</button></div>' +
                            '<div class="form-group custom-checkbox advance_setup-wrap mt-15 mb-10"><input type="checkbox" class="show-advance-settings" id="advance_setup" name="advance_setup">&nbsp;<label for="advance_setup">Advance Settings</label></div>' +
                            '<div class="form-group">' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled><i class="fa fa-edit" aria-hidden="true"></i> Edit Topic</a>&nbsp;&nbsp;' +
                            '<button class="float-buttons wv-btn wv-gray   " disabled title="Delete Menu"><i class="fa fa-trash" aria-hidden="true"></i> Delete Topic</button>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled title="Quick Edit"><i class="fa fa-pen"></i> Quick Edit Form</a>&nbsp;&nbsp;' +
                            '<br/><a href="" class="float-buttons wv-btn wv-gray   " disabled title="Export to JSON"><i class="fa fa-download"></i> Export to JSON</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled title="Export to Excel (Full)"><i class="fa fa-download"></i> Export to Excel (Full)</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled title="Export to Excel (Basic)"><i class="fa fa-download"></i> Export to Excel (Basic)</a>&nbsp;&nbsp;' +
                            '</div></div></div></div></div>';
                    } else {
                        var actions = '<div class="panel-blue text-center">' +
                            '<div class="row">' +
                            '<div class="col-sm-12">' +
                            '<a class="float-buttons wv-btn wv-success btn-md entry-button" ><i class="fa fa-plus" aria-hidden="true"></i> Entry</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-info btn-md" ><i class="fa fa-list-ol" aria-hidden="true"></i> Records</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-second btn-md"><i class="fa fa-th-list" aria-hidden="true"></i> Summary</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-first" title="Copy Form"><i class="fa fa-copy"></i> Copy Form</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-first" title="Copy Folder"><i class="fa fa-copy"></i> Copy Folder</a>' +
                            '<a href="" class="float-buttons wv-btn wv-warning" title="Export to Form"><i class="fa fa-download"></i> Export to Form</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-warning" title="Export to Excel (Full)"><i class="fa fa-download"></i> Export to Excel (Full)</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-warning" title="Export to Excel (Basic)"><i class="fa fa-download"></i> Export to Excel (Basic)</a>&nbsp;&nbsp;' +
                            '</div></div></div>';
                    }

                    $("div.form-group.more_setup-wrap", '.panel-blue').nextUntil("div.form-group.advance_setup-wrap").hide();
                    $("div.form-group.advance_setup-wrap", '.panel-blue').nextAll("div.form-group").hide();
                }
            },
            {
                title: "Form Name", headerFilter: true, headerFilterPlaceholder: " ", field: "title", formatter: formLink, variableHeight: true, cellClick: function (e, cell) {

                    $timeout(function () {
                        $rootScope.$emit("ShowLoading");
                        var rowData = cell.getRow().getData();
                        var formId = cell.getRow().getData().formId;
                        var topicId = cell.getRow().getData().topicId;

                        if ($state.current.name != "userChat") {
                            if (rowData.currentFormType == 0)
                                $state.go('records', { formId: formId });
                            else if (rowData.currentFormType == 1)
                                $state.go('CalenderRecords', { formId: formId });
                            else
                                $state.go('queueRecords', { topicId: topicId });
                            $timeout(function () {
                                window.location.reload();
                            }, 250);
                        }
                        else {
                            $timeout(function () {
                                window.location.reload();
                            }, 250);
                        }
                    }, 450);

                }
            },
            { title: "Form Tags", headerFilter: true, field: "formTag", editor: true, headerFilterPlaceholder: " " },
            { title: "Form Type", field: "formTypeText", formatter: formTypeText, editor: formTypeEditor, headerFilter: "select", headerFilterParams: { values: formTypes } },
            { title: "Form Status", field: "statusText", formatter: formStatusText, editor: formStatusEditor, headerFilter: "select", headerFilterParams: { values: formStatus } },
            { title: "Group Name", field: "groupName", editor: groupNameEditor, sorter: "string", sorterParams: { alignEmptyValues: "bottom" }, headerFilter: "select", headerFilterParams: { values: true } },

            { title: "Folder Name", field: "applicationTitle", headerFilter: true, headerFilterPlaceholder: " " },
            { title: "Folder Tag", field: "applicationTag", headerFilter: true, editor: true, headerFilterPlaceholder: " " },
            { title: "Last Activity", field: "lastActivityDate", headerFilter: true, headerFilterPlaceholder: " ", formatter: datetimeFormatter, sorter: "datetime", sorterParams: { format: "YYYY/MM/DD HH:mm", alignEmptyValues: "bottom" } },
            { title: "Form Creator Name", field: "creatorName", visible: false },

            { title: "Topic Name", field: "topicTitle", visible: false, headerFilterPlaceholder: " ", visible: false },
            { title: "Group Name", field: "groupName2", editor: groupNameEditor, headerFilter: "input", visible: false, headerFilterPlaceholder: " " },
            { title: "Form Id", field: "formId", headerFilter: true, align: 'right', headerFilterPlaceholder: " ", visible: false },




            { title: "Number of Records", field: "total_records", headerFilter: false, sorter: "number", visible: false },
            { title: "Created By", headerFilterPlaceholder: " ", field: "createdBy", headerFilter: true, visible: false },
            { title: "Folder Id", field: "applicationID", visible: false },
            { title: "Topic Id", field: "topicId", visible: false },
            { title: "Form Slug", field: "slug", visible: false },
            { title: "creator_by", field: "created_by", visible: false }
        ];
        $timeout(function () {
            if (type == 1) {
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabOne;
                $scope.actionType = 27;

            } else {
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabTwo;
                $scope.actionType = 28;
            }
            $timeout(function () {

                if ($("#example-table" + type).length) {
                    if (tabulatorCalender == "" || tabulatorQueue == "")
                        temp = initTabulator('example-table' + type, {
                            groupBy: !DataService.isEmpty($scope.tabulatorConfig.groupBy) ? $scope.tabulatorConfig.groupBy : null,
                            height: "550px",
                            layout: "fitDataFill",
                            placeholder: "No form found...",
                            responsiveLayout: (actionObj ? actionObj['responsive'] : false),
                            persistentLayout: true,
                            persistenceID: "AllForms" + type,
                            persistenceMode: true,
                            persistence: {
                                sort: true, //persist column sorting
                                filter: true, //persist filter sorting
                                page: true, //persist page
                                columns: true, //persist columns
                            },
                            initialSort: [
                                { column: "lastActivityDate", dir: "desc" }
                            ],
                            footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                            dataLoaded: function (data) {
                                //data - all data loaded into the table                        
                                var count = 0;
                                if (data.length > 0)
                                    count = data[0].totalRecords;
                                $('#example-table' + type + ' .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                            },
                            initialSort: [
                                { column: "lastActivityDate", dir: "desc" }
                            ],
                            footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                            dataLoaded: function (data) {
                                //data - all data loaded into the table                        
                                var count = 0;
                                if (data.length > 0)
                                    count = data[0].totalRecords;
                                $('#example-table' + type + ' .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                            },
                            columns: $scope.tabulatorHeaders,
                            rowClick: function (e, row) {
                                //e - the click event object
                                //row - row component                           
                                $('.form-actions').removeClass('disabled hidden');
                                var role = row.getData().userRole;
                                $scope.formOptionDetails = row.getData();
                                if (role != 1) {
                                    $('.group-actions').removeClass('disabled hidden');
                                } else {
                                    $('.group-actions').addClass('disabled hidden');
                                }
                            },
                            cellEdited: function (cell) {

                                var input = [];
                                var json = {};
                                var where, columnName = cell.getColumn().getField();
                                if (columnName == "formTypeText") {
                                    //if (columnName == "formType") {
                                    //var formType = parseInt(formTypeId.indexOf(cell.getValue()));
                                    var formType = $scope.ddlFormType;
                                    if (formType == undefined) {
                                        cell.restoreOldValue();
                                        alert("User role can't be blank.");
                                        return false;
                                    }
                                    json['formType'] = (formType != undefined ? formType : '');
                                    where = { 'formId': cell.getRow().getData().formId };
                                } if (columnName == "formStatus") {
                                    var formStatus = parseInt(formStatusId.indexOf(cell.getValue()) + 1);
                                    if (formStatus == undefined) {
                                        cell.restoreOldValue();
                                        alert("User role can't be blank.");
                                        return false;
                                    }
                                    json['status'] = (formStatus != undefined ? formStatus : '');
                                    where = { 'formId': cell.getRow().getData().formId };
                                } if (columnName == "groupName") {
                                    json['groupID'] = (typeof (dllGroup) === 'undefined') ? 0 : dllGroup;
                                    json['status'] = (typeof (cell.getRow().getData().statusText) === 'undefined') ? 0 : cell.getRow().getData().statusText;
                                    json['formType'] = (typeof (cell.getRow().getData().formType) === 'undefined') ? 0 : cell.getRow().getData().formType;
                                    where = { 'formId': cell.getRow().getData().formId };
                                }
                                if (columnName == "formTag" && cell.getRow().getData().created_by == "1") {
                                    var txt = cell.getValue();
                                    json['field'] = 'substr_check';
                                    json[columnName] = cell.getValue();
                                    var where = { 'formId': cell.getRow().getData().formId, 'app_id': cell.getRow().getData().applicationID };
                                }
                                if (columnName == "formTag" && cell.getRow().getData().created_by != $scope.userDetail.Id) {
                                    alert("You don't have permission to change this field value!");

                                    return false;
                                }
                                input['data'] = { 'table': 'form', 'update': json, 'where': where };
                                var param = {};
                                param = cell.getRow().getData();
                                $scope.onUpdateForm(param);
                            },
                            ajaxFiltering: true,
                            ajaxSorting: true,
                            ajaxLoader: true,
                            pagination: "remote",
                            paginationSize: 30,
                            ajaxConfig: "POST",
                            ajaxContentType: "json",
                            ajaxURL: $scope.currentUrl + "/GetFormList",
                            ajaxParams: { action: $scope.actionType, created_by: $scope.userDetail.Id },
                            ajaxRequesting: function (url, params) {
                                var called = true;
                                var temp = _.filter(params.filters, function (fltr) {
                                    return typeof fltr.value == "object"
                                });
                                if (!DataService.isEmpty(temp)) {
                                    if (typeof temp[0].value == "object")
                                        called = false;
                                }
                                return called; //abort ajax request
                            },
                            ajaxResponse: function (url, params, response) {
                                return response; //return the tableData property of a response json object
                            },
                        });

                    $scope.filterFieldsList = [];
                    _.each($scope.tabulatorHeaders, function (item) {
                        if (item.field != "rowHandle" && item.field != "subItems" && item.field != "parentActions") {
                            if (item.visible == false) { }
                            else
                                $scope.filterFieldsList.push(item);
                        }
                    });
                }
                if (type == 1 && temp != "") {
                    tabulatorCalender = temp;
                }
                else if (type == 2 && temp != "") {
                    tabulatorQueue = temp;
                }
            }, 150);
        }, 120);
    };
    $scope.init();
});
FormGeneratorApp.controller('loginController', function ($scope, Facebook, notifierService, $rootScope, $http, $location, $window, $state, DataService, mainService, $timeout, CookiesPersistenceService, translationService) {
    $scope.init = function () {
        //class active for app start page ny sr078        
        $scope.select = function (item) {
            $scope.selected = item;
        };
        $scope.isActive = function (item) {
            return $scope.selected === item;
        };
        $scope.QRlogout = {};
        $scope.loginParam = {};
        $scope.checkIfRemembered();
        $("#navBarLogin").css("display", "none");
        $("#navBarLogin2").css("display", "flex");
        $timeout(function () {
            var form = document.getElementById('loginForm');
            if (!DataService.isEmpty(form))
                form.addEventListener('submit', function (event) {
                    if (form.checkValidity() === false) {
                        event.preventDefault();
                        event.stopPropagation();
                    }
                    else {
                        $scope.submitLogin();
                    }
                    form.classList.add('was-validated');
                }, false);
            window.fbAsyncInit = function () {
                FB.init({
                    appId: "652884638798019",
                    cookie: true, // enable cookies to allow the server to access the session
                    xfbml: true, // parse social plugins on this page
                    version: 'v2.8' // use graph api version 2.8
                });
            };
            (function (d, s, id) {
                var js, fjs = d.getElementsByTagName(s)[0];
                if (d.getElementById(id))
                    return;
                js = d.createElement(s);
                js.id = id;
                js.src = 'https://connect.facebook.net/en_GB/sdk.js#xfbml=1&version=v2.12&appId=652884638798019&autoLogAppEvents=1';
                fjs.parentNode.insertBefore(js, fjs);
            }(document, 'script', 'facebook-jssdk'));


        }, 180);

        $scope.importFormSettings = { language: 1 };

        $scope.getLanguage();
        //Deisy 06102020  
        $scope.ApplyMultilingualText();

        $scope.getLanguage = function () {
            var param = {};
            param.action = 5;
            param.formId = $scope.currentFormId;
            param.created_by = $scope.userDetail.Id;
            param.update_by = $scope.userDetail.Id;
            $rootScope.$emit("ShowLoading");
            mainService.ManageLanguages("ManageLanguages", param)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        // if ( response.data > 0) {
                        console.log(response.data, "ldata");
                        $scope.languageList = response.data;
                        $rootScope.$emit("HideLoading");
                        //}
                    }
                    $rootScope.$emit("HideLoading");
                }, function (err) {
                    $rootScope.$emit("HideLoading");
                    console.log("some error occured." + err);
                });
        };

        $scope.ApplyMultilingualText = function () {
             
            var langId = '1';
            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                langId = localStorage.getItem("globalLangForm");
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }

            }
            else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }
            }
            else {
                $scope.selectedLanguage = 'en';
            }


            translationService.getTranslation($scope, $scope.selectedLanguage);
            //$scope.ApplyMultilingualText();
        };



        if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
            if (localStorage.getItem("globalLang") == null) {
                localStorage.setItem("globalLang", $scope.importFormSettings.language);
            } else {
                if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                        $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                    } else {
                        $scope.importFormSettings.language = localStorage.getItem("globalLang");
                    }
                }
            }
        } else {

            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
            }
            else {
                $scope.importFormSettings.language = 1;
            }

        }


    };
    onLoad();
    $scope.renderButton = function () {
        gapi.signin2.render('my-signin2', {
            'scope': 'profile email',
            'width': 152,
            'height': 28,
            'longtitle': true,
            'theme': 'light',
            'onsuccess': onSuccess,
            'onfailure': onFailure
        });
    }
    function onLoad() {
        if (!DataService.isEmpty(gapi))
            gapi.load('auth2', function () {
                gapi.auth2.init();
            });
    }
    function onSuccess(googleUser) {
        var profile = googleUser.getBasicProfile();
        var arr = {};
        arr['id'] = profile.getId();
        arr['name'] = profile.getName();
        arr['imageUrl'] = profile.getImageUrl();
        arr['email'] = profile.getEmail();
        var param = {};
        param.name = arr.name;
        param.email = arr.email;
        param.GPlus_id = arr.id;
        param.action = 2;
        if (arr.id.length) {
            manageLogin(param);
        }
    }
    function onFailure(error) {
        console.log(error);
    }
    window.onFailure = onFailure;
    window.onSuccess = onSuccess;
    $rootScope.safeApply();
    $scope.checkIfRemembered = function () {
        var data = CookiesPersistenceService.getCookieData("rememberData");
        if (angular.isDefined(data)) {
            var parshedData = JSON.parse(data);
            setTimeout(function () {
                $scope.loginParam.username = parshedData.username;
                $scope.loginParam.password = parshedData.password;
                $("#rememberLogin").prop("checked", true);
            }, 1000);
        }
        else {
            setTimeout(function () {
                $('input[name ="email"]').val = "";
                $('input[name ="password"]').val = "";
                $("#rememberLogin").prop("checked", false);
            }, 1000);
        }
    }
    $scope.SetRememberMe = function () {
        var rememberMe = $scope.loginParam.isRememberPassword;
        if (angular.isDefined(rememberMe)) {
            var passwordToRemember = $scope.loginParam.password;
            var idToRemember = $scope.loginParam.username;
            var data = {};
            data.username = idToRemember;
            data.password = passwordToRemember;
            CookiesPersistenceService.setCookieWithExpiry("rememberData", JSON.stringify(data));
        }
    }
    $scope.checkLoginState = function () {
        $scope.IntentLogin();
    };

    // Define user empty data :/
    $scope.user = {};

    // Defining user logged status
    $scope.logged = false;
    $scope.checkQRlogout = function () {
        var tempId = $.cookie("tempUserId");
        if (angular.isDefined(tempId) && tempId !== null) {
            $scope.QRlogout.anonymous = true;
            $scope.QRlogout.tempUserId = tempId;
        }
        else {
            $scope.QRlogout.anonymous = false;
            $scope.QRlogout.tempUserId = '';

        }
    }
    // And some fancy flags to display messages upon user status change
    $scope.byebye = false;
    $scope.salutation = false;
    /**
     * Watch for Facebook to be ready.
     * There's also the event that could be used
     */
    $scope.$watch(
        function () {
            return Facebook.isReady();
        },
        function (newVal) {
            if (newVal)
                $scope.facebookReady = true;
        }
    );
    var userIsConnected = false;
    Facebook.getLoginStatus(function (response) {
        if (response.status == 'connected') {
            userIsConnected = true;
        }
    });
    /**
     * IntentLogin
     */
    $scope.IntentLogin = function () {
        if (!userIsConnected) {
            $scope.login();
        }
    };
    /**
     * Login
     */
    $scope.login = function () {
        Facebook.login(function (response) {
            if (response.status == 'connected') {
                $scope.logged = true;
                $scope.me();
            }

        });
    };
    /**
     * me 
     */
    $scope.me = function () {
        $rootScope.$emit("ShowLoading");
        Facebook.api('/me?fields=name,email,gender', function (response) {
            if (response) {
                var param = {};
                param.name = response.name;
                param.email = response.email;
                param.FB_id = response.id;
                param.action = 2;
                if (response.id.length) {
                    manageLogin(param);
                }
                $rootScope.$emit("HideLoading");
            }
        });
    };
    /**
     * Taking approach of Events :D
     */
    $scope.$on('Facebook:statusChange', function (ev, data) {
        console.log('Status: ', data);
        if (data.status == 'connected') {
            $scope.$apply(function () {
            });
        } else {
            $scope.$apply(function () {
                // Dismiss byebye message after two seconds
                $timeout(function () {
                }, 2000)
            });
        }
    });

    function testAPI() {
        FB.api('/me?fields=name,email,gender', function (response) {
            if (response) {
                var param = {};
                param.name = response.name;
                param.email = response.email;
                param.GPlus_id = response.id;
                param.action = 2;
                if (response.id.length) {
                    $.ajax({
                        url: "http://localhost:55106/api/FormAPI/Login",
                        data: param,
                        method: "POST",
                        success: function (data) {
                            if (data) {
                                localStorage.setItem("detail", JSON.stringify(data));
                                window.location.reload();
                            }
                        }
                    });
                }
            }
        });
    }
    $scope.submitLogin = function () {
        var param = {};
        if (DataService.isEmpty($scope.loginParam.username)) {
            notifierService.notifyMessage('error', 'Login', 'Fill required fields');
            return;
        }
        if (DataService.isEmpty($scope.loginParam.password)) {
            notifierService.notifyMessage('error', 'Login', 'Fill required fields');
            return;
        }
        param = $scope.loginParam;
        param.name = $scope.loginParam.username;
        param.email = $scope.loginParam.username;
        param.phoneNumber = $scope.loginParam.username;
        param.action = 1;
        manageLogin(param);
    };
    function manageLogin(param) {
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
        $rootScope.$emit("ShowLoading");
        mainService.manageLogin("Login", param)
            .then(function (response) {

                if (response.data != null && angular.isDefined(response.data)) {
                    var data = response.data;
                    if (data.res == 1) {
                        notifierService.notifyMessage('success', getStringFromMultiligualText("Login|登錄|登录", langId), getStringFromMultiligualText(data.Message, langId));
                        $rootScope.isLoginPage = true;
                        $rootScope.isPreviewPage = false;                                                           
                        $scope.SetRememberMe();
                        localStorage.setItem("detail", JSON.stringify(data));
                        $scope.$emit("loadServicePlan", data);
                        $scope.$emit("loadSpecialAccess", data);
                        $scope.$emit("loginuser", data);
                        // Logged in, redirect to home             
                        var currAbsURL = localStorage.getItem("absURL");
                        //console.log(currAbsURL, 'currAbsURL');
                        if (typeof currAbsURL !== undefined && currAbsURL !== null && currAbsURL !== "") {
                            window.location.href = currAbsURL;
                            localStorage.setItem("absURL", "")
                        }
                        else
                            $state.go("Home");
                        $rootScope.safeApply();
                        var transition_toname = $rootScope.currentRoute;
                        if (transition_toname == "CalenderRecords" || transition_toname == "DemoCalenderRecords" || transition_toname == "queueRecords" || transition_toname == "userHistory" || transition_toname == "newUser" || transition_toname == "queueHistory") {
                            $timeout(function () {
                                $("#navBarLogin").css("display", "flex");
                                $(".sidebar-strip").css("display", "flex");
                                if ($("section.sidebar-strip:visible").length) {
                                    $("section.sidebar-strip").children('.side-nav').mCustomScrollbar();
                                }
                            }, 600);
                        }
                        else {
                            if (transition_toname == "userScreen") {
                                $rootScope.isDisplayScreen = true;
                                $timeout(function () {
                                    $(".sidebar-strip").css("display", "none");
                                }, 150);
                            }
                            else {
                                $timeout(function () {
                                    $(".sidebar-strip").css("display", "none");
                                }, 150);
                            }
                        }
                    } else {
                        notifierService.notifyMessage('error', getStringFromMultiligualText("Login|登錄|登录", langId), getStringFromMultiligualText(data.Message, langId));
                    }
                    setTimeout(function () {
                        jQuery.curCSS = function (element, prop, val) {
                            return jQuery(element).css(prop, val);
                        };
                        $('.showTooltip').bstooltip();
                    }, 250);
                    setTimeout(function () {
                        jQuery.curCSS = function (element, prop, val) {
                            return jQuery(element).css(prop, val);
                        };
                        $('.showTooltip').attr('data-original-title', $scope.userDetail.name);
                    }, 500);
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                if (!DataService.isEmpty(err.data))
                    notifierService.notifyMessage('error', getStringFromMultiligualText("Login|登錄|登录", langId) + err.statusText, err.data.ExceptionMessage + " " + err.data.Message);
                console.log("some error occured." + err);
            });

    }
    $scope.init();
    $scope.checkQRlogout();

});
FormGeneratorApp.controller('registerController', function ($scope, $http, $state, $location, DataService, $timeout, $rootScope, $window, mainService, notifierService, translationService) {
    var services = ["", " Personal", " Private", " Public", " Groups", " Contacts", " Applications", " Market Place", " Chat", " Forms", " Menu Config", " Global Settings", " Create and Edit Menu", " Add Form"];
    var domains = ["", "GeliWeb", "Geligulu"];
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

    $scope.init = function () {
        window["capcha"] = false;
        $scope.userDetail = mainService.loginDetails();
        var uidParam = (new Date().getTime()).toString(36);
        $scope.formData = {};
        $scope.uid = uidParam;
        $scope.formData.uid = uidParam;
        $scope.formData.name = '';
        $scope.formData.newPassword = '';
        $scope.currentUrl = mainService.getCurrentEndPointUrl();
        $scope.defaultPlanDetails = {};
        $scope.defaultPlanDetailsTemp = {};
        $scope.importFormSettings = { language: 1 };
        $scope.getLanguage();       
        $scope.ApplyMultilingualText();

        $("#password").val('');
        $("#name").val('');
        $scope.fullNamePattern = /^[A-Za-z`~!@%^&*,<>\/?;':"\|{}()=_+ -]+$/;
        $scope.namePattern = /^[0-9a-zA-Z`~!@%^&*,<>\/?;':"\|{}()=_+ -]+$/;
        $timeout(function () {
            $("#password").val('');
            $("#name").val('');
            $("#email").val('');
        }, 1000);
        $timeout(function () {
            angular.element('#fullName').trigger('focus');
            var userForm = $('#user_reg');
            userForm
                .formValidation({
                    framework: 'bootstrap',
                    icon: {
                        valid: 'fa fa-check',
                        invalid: 'fa fa-times',
                        validating: 'fa fa-sync fa-pulse'
                    },
                    fields: {

                        fullName: {
                            validators: {
                                regexp: {
                                    regexp: /^[A-Za-z`~!@%^&*,<>\/?;':"\|{}()=_+ -]+$/,
                                    message: '<br> ' + getStringFromMultiligualText("The Full Name must be non-empty strings and can\'t contain|全名必須是非空字符串並且不能包含|全名必须是非空字符串并且不能包含", langId) + '".", "#", "$", "[", or "]" <br>'
                                    
                                }
                            }
                        },
                        name: {
                            validators: {
                                regexp: {
                                    regexp: /^[0-9a-zA-Z`~!@%^&*,<>\/?;':"\|{}()=_+ -]+$/,
                                    message: '<br> ' + getStringFromMultiligualText("The Full Name must be non-empty strings and can\'t contain|全名必須是非空字符串並且不能包含|全名必须是非空字符串并且不能包含", langId) + ' ".", "#", "$", "[", or "]" <br>'
                                   
                                },
                                remote: {
                                    url: $scope.currentUrl + "/dataValidator",
                                    // Send { username: 'its value', email: 'its value' } to the back-end
                                    data: function (validator, $field, value) {
                                        return {
                                            action: 6,
                                            checkType: "username",
                                            name: validator.getFieldElements('name').val()
                                        };
                                    },
                                    delay: 2000,
                                    message: + getStringFromMultiligualText("This username already exists | 用戶名已存在 | 用户名已存在", langId)  ,
                                    type: 'POST'
                                }
                            }
                        },
                        email: {
                            threshold: 5,
                            validators: {
                                remote: {
                                    url: $scope.currentUrl + "/dataValidator",
                                    // Send { username: 'its value', email: 'its value' } to the back-end
                                    data: function (validator, $field, value) {
                                        return {
                                            action: 6,
                                            checkType: "email",
                                            email: validator.getFieldElements('email').val()
                                        };
                                    },
                                    delay: 2000,
                                    message: getStringFromMultiligualText("This email already exists | 此電子郵件已存在 | 此电子邮件已存在", langId),
                                    type: 'POST'
                                }
                            }
                        },
                        user_phone: {
                            threshold: 3,
                            validators: {
                                remote: {
                                    url: $scope.currentUrl + "/dataValidator",
                                    // Send { username: 'its value', email: 'its value' } to the back-end
                                    data: function (validator, $field, value) {
                                        return {
                                            action: 6,
                                            checkType: "phone",
                                            phoneNumber: validator.getFieldElements('user_phone').val()
                                        };
                                    },
                                    delay: 2000,
                                    message: getStringFromMultiligualText("This phone number already exists | 此電話號碼已存在 | 此电话号码已存在", langId),
                                    type: 'POST'
                                }
                            }
                        },
                        password: {
                            validators: {
                                regexp: {
                                    regexp: /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,15}$/,
                                    message: getStringFromMultiligualText("The password should contain atleast one digit one special character & one capital letter | 密碼應至少包含一位數字、一個特殊字符和一個大寫字母 | 密码应至少包含一位数字、一个特殊字符和一个大写字母", langId)
                                },
                                identical: {
                                    field: 'password_confirmation',
                                    message: '  <br>' + getStringFromMultiligualText("The password and its confirm are not the same | 密碼和確認不一樣 | 密码和确认不一样", langId)+' <br>'
                                }
                            }
                        },
                        password_confirmation: {
                            validators: {
                                identical: {
                                    field: 'password',
                                    message: getStringFromMultiligualText("The password and its confirm are not the same | 密碼和確認不一樣 | 密码和确认不一样", langId)+' <br>'
                                }
                            }
                        }
                    }
                })
                // Revalidate the number when changing the country
                .on('click', '.country-list', function () {
                    $('#user_reg').formValidation('revalidateField', 'user_phone');
                })
                // Called when a field is invalid
                .on('err.field.fv', function (e, data) {
                    // data.element --> The field element
                    if (data.fv.getSubmitButton()) {
                        data.fv.disableSubmitButtons(false);
                    }
                })
                // Called when a field is valid
                .on('success.field.fv', function (e, data) {
                    // data.fv      --> The FormValidation instance
                    // data.element --> The field element
                    if (data.fv.getSubmitButton()) {
                        data.fv.disableSubmitButtons(false);
                    }
                })
                // Called when a form is valid
                .on('success.form.fv', function (e, data) {
                    // data.fv      --> The FormValidation instance
                    // data.element --> The field element          
                    $scope.moveToNextTab(1);
                });
            $("input[name=name]").keypress(function (e) {
                var keyCode = e.which;

                if (keyCode == 64 || keyCode == 33 || keyCode == 32) {
                    return false;
                }
            });
            $("input[name=fullName]").keypress(function (e) {
                var regex = new RegExp(/^[A-Za-z`~!@%^&*,<>\/?;':"\|{}()=_+ -]+$/);
                var strigChar = String.fromCharCode(!e.charCode ? e.which : e.charCode);
                if (regex.test(strigChar)) {
                    return true;
                }
                return false
            });
            var input = document.querySelector("#phoneNumber");
            intlTelInput(input, {
                hiddenInput: "phoneNumber",
                initialCountry: "auto",
                utilsScript: "assets/js/utils.js",
                preferredCountries: ['hk', 'cn', 'in']
            });
        }, 500);
    };
    $scope.parseArr = function (idsArr, arrType) {
        var returnString = "";
        var searchInArr = [];
        if (arrType == "domain")
            searchInArr = domains;
        else
            searchInArr = services;
        angular.forEach(idsArr, function (value, key) {
            if (value != "") {
                if (returnString == "") {
                    returnString = searchInArr[value];
                }
                else
                    returnString += "," + searchInArr[value];
            }
        });
        return returnString;
    }
    $scope.loadPlans = function () {
        $rootScope.$emit("ShowLoading");
        var param = {};
        param.action = 4; // action for planList.
        param.getCurrentPlan = true;// set true form getting user's current plan's info as well.
        mainService.managePlans("ManagePlans", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var data = response.data;
                    if (data.length > 0) {
                        $scope.defaultPlanDetails = _.findWhere(data, { defaultPlan: true });
                        $scope.defaultPlanDetailsTemp = angular.copy(_.findWhere(data, { defaultPlan: true }));
                        angular.forEach($scope.defaultPlanDetails, function (value, key) {
                            var dataRow = value;
                            if (key == "domaintype") {
                                var domainTypeArr = dataRow.split(',');
                                dataRow = $scope.parseArr(domainTypeArr, "domain");
                                $scope.defaultPlanDetails[key] = dataRow;
                            }
                            else if (key == "servicetype") {
                                var servicetypeArr = dataRow.split(',');
                                dataRow = $scope.parseArr(servicetypeArr, "service");
                                $scope.defaultPlanDetails[key] = dataRow;
                            }
                            else {
                                value = dataRow;
                            }
                        });
                    }
                }
                $timeout(function () {
                    $rootScope.$emit("HideLoading");
                }, 250);
                $rootScope.safeApply();
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
        $rootScope.$emit("HideLoading");
    };
    $scope.goToLogin = function () {
        localStorage.setItem("absURL", "")
        $state.go('login');
    };
    $scope.checkExisting = function (type) {
        var param1 = {};
        param1.action = 6;
        param1.checkType = type;
        var message = '';
        if (type == "phone") {
            message = "phone number"
            param1.phoneNumber = $scope.formData.phoneNumber;
        }
        else if (type == "email") {
            message = "email"
            param1.email = $scope.formData.email;
        }
        else if (type == "username") {
            message = "username"
            param1.name = $scope.formData.name;
        }
        mainService.manageProfile("profile", param1)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var data = response.data;
                    if (data.res == 1) {
                    } else {
                        notifierService.notifyMessage('error', 'existing detail', message + " already exists");
                    }
                }
                else {
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    }

    $scope.onSubmit = function () {
        $rootScope.$emit("ShowLoading");
        var param = {};
        var dataParam = $("#user_reg").serializeArray();
        _.each(dataParam, function (item) {
            param[item.name] = item.value;
        });
        param.action = 5;
        param.uid = $scope.uid;
        if (param.phoneNumber.length > 0) { }
        else
            param.phoneNumber = param.user_phone;
        if (!DataService.isEmpty($scope.defaultPlanDetailsTemp)) {
            param.planID = $scope.defaultPlanDetailsTemp.Id;
            param.planSequence = $scope.defaultPlanDetailsTemp.servicetype;
        }
        mainService.manageProfile("profile", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var data = response.data;
                    if (data.res == 1) {
                        notifierService.notifySweetAlertMessage('success', 'Register', data.Message);
                        $timeout(function () {
                            var $tabs = $('#registerAuth .stepwizard-row .stepwizard-step');
                            $tabs.eq(2).find('a').removeClass('wv-second disabled').addClass('wv-success');
                            $tabs.eq(3).find('a').removeClass('disabled').addClass('wv-success');
                            $tabs.eq(4).find('a').trigger('click');
                            $('#registerAuth').find('#step-3').hide();
                            $('#registerAuth').find('#step-4').show();
                            $rootScope.$emit("HideLoading");
                        }, 250);

                    } else {
                        notifierService.notifySweetAlertMessage('error', 'failed', data.Message);
                        $rootScope.$emit("HideLoading");
                    }
                }
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.setParams = function (objectParam) {
        objectParam.uid = $scope.formData.uid;
        $scope.formData = objectParam;
    };

    $scope.moveToNextTab = function (TabIndex) {
        $rootScope.$emit("ShowLoading");
        $timeout(function () {
            var newInd = TabIndex + 1;
            var $tabs = $('#registerAuth .stepwizard-row .stepwizard-step');
            var ttlTabs = $tabs.length;
            var $tabsContainers = $('#registerAuth');
            if (TabIndex == 1) {
                var isCapchaVerified = window["capcha"];
                if (!isCapchaVerified) {
                    notifierService.notifySweetAlertMessage('error', '', 'capcha is not verified');
                    $rootScope.$emit("HideLoading");
                    return;
                } else {
                    $timeout(function () {
                        $tabs.eq(0).find('a').removeClass('wv-second disabled').addClass('wv-success');
                        $tabs.eq(1).find('a').removeClass('disabled').addClass('wv-success');
                        $tabs.eq(2).find('a').trigger('click');
                        $('#registerAuth').find('#step-1').hide();
                        $('#registerAuth').find('#step-3').show();
                        $rootScope.$emit("HideLoading");
                    }, 250);
                    $scope.loadPlans();
                }
            }
            else if (TabIndex == 2) {
                $timeout(function () {
                    $tabs.eq(1).find('a').removeClass('wv-second disabled').addClass('wv-success');
                    $tabs.eq(2).find('a').removeClass('disabled').addClass('wv-success');
                    $tabs.eq(3).find('a').trigger('click');
                    $('#registerAuth').find('#step-3').hide();
                    $('#registerAuth').find('#step-4').show();
                    $rootScope.$emit("HideLoading");
                }, 150);

            }
            else if (TabIndex == 3) {
                $timeout(function () {
                    // call submit event.              
                    $rootScope.$emit("HideLoading");
                    $scope.onSubmit();
                }, 150);
            }
        }, 250);
    };
    $scope.getLanguage = function () {
        var param = {};
        param.action = 5;
        param.formId = $scope.currentFormId;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        $rootScope.$emit("ShowLoading");
        mainService.ManageLanguages("ManageLanguages", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    // if ( response.data > 0) {
                    console.log(response.data, "ldata");
                    $scope.languageList = response.data;
                    $rootScope.$emit("HideLoading");
                    //}
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };

    $scope.ApplyMultilingualText = function () {
         
        var langId = '1';
        if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
            langId = localStorage.getItem("globalLangForm");
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }

        }
        else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }
        }
        else {
            $scope.selectedLanguage = 'en';
        }


        translationService.getTranslation($scope, $scope.selectedLanguage);
        //$scope.ApplyMultilingualText();
    };



    if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
        if (localStorage.getItem("globalLang") == null) {
            localStorage.setItem("globalLang", $scope.importFormSettings.language);
        } else {
            if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                    $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                } else {
                    $scope.importFormSettings.language = localStorage.getItem("globalLang");
                }
            }
        }
    } else {

        if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
            $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
        }
        else {
            $scope.importFormSettings.language = 1;
        }

    }
    $scope.init();
});
FormGeneratorApp.controller('packeryDashboardController', function ($scope, $http, $timeout, $state, DataService, Facebook, $ngBootbox, $location, $window, $rootScope, mainService, CookiesPersistenceService, notifierService, $filter, translationService) {
    /*Bind All Home / Dashboard Tabulator*/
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
    var tabulator = "", tabulatorCalender = "", tabulatorQueue = "";
    var $grid;
    $scope.userDetails = mainService.loginDetails();
    //Create Form Type
    var formTypes = ['Personal', 'Private', 'Public', 'Open'];//0,
    var formStatus = ['Draft', 'Active', 'Inactive', 'Template'];

    //var formTypes = [getStringFromMultiligualText("Personal|個人的|个人的", langId), getStringFromMultiligualText("Private|私人的|私人的", langId), getStringFromMultiligualText("Public|民眾|上市", langId), getStringFromMultiligualText("Open|打開|打开", langId)];
    //var formStatus = [getStringFromMultiligualText("Draft|草稿|草稿", langId), getStringFromMultiligualText("Active|積極的|积极的", langId), getStringFromMultiligualText("Inactive|無效|无效", langId), getStringFromMultiligualText("Template|模板|模板", langId)];


    var formTypeEditor = function (cell, onRendered, success, cancel) {
        var role = cell.getRow().getData().roleName;
        var currentType = cell.getRow().getData().formTypeText;
        var groupName = cell.getRow().getData().groupName;
        if (role == "Super User" || role == "Admin") {
            var editor1 = $("<select>");
            $.each(formTypes, function (value, text) {
                editor1.append($('<option>').attr({
                    'value': parseInt(value)
                }).append(text)
                );
            });

            editor1.css({ "padding": "3px", "width": "100%", "box-sizing": "border-box" });
            //Set value of editor to the current value of the cell
            editor1.val(editor1.find('option:contains(' + cell.getValue() + ')').val());
            onRendered(function () {
                editor1.focus();
                editor1.css("height", "100%");
            });
            //when the value has been set, trigger the cell to update
            editor1.on("change", function (e) {

                if (editor1.val() == "1" && (groupName == null || groupName == "")) {
                    //alert("Without assigning any group form type can not be private !");
                    /*notifierService.notifyMessage('error', '', "Without assigning any group form type can not be private !");*/
                    //$rootScope.$emit("HideLoading");                 

                    alert("Without assigning any group form type can not be private !");
                    success(currentType);
                    return false;


                }
                else {
                    $scope.ddlFormType = editor1.val();
                    setDropdownHeaderFilter(cell.getField(), editor1.val());
                    success(editor1.find('option:selected').text());
                }

            });



            //editor1.on("change blur", function (e) {
            //    setDropdownHeaderFilter(cell.getField(), editor1.val());
            //    success(editor1.find('option:selected').text());
            //});
            //return the editor element
            return editor1[0];
        }
        else {
            return;
        }

    };
    var formTypeText = function (cell, formatterParams, onRendered) {
        return "<span class='badge " + $scope.applyBadgeClass(cell.getValue()) + "'>" + cell.getValue() + "</span>";
    };
    var formStatusId = ['Draft', 'Active', 'Inactive', 'Template'];
    //Create Form Type
    var formStatusEditor = function (cell, onRendered, success, cancel) {
        var role = cell.getRow().getData().roleName;
        if (role == "Super User" || role == "Admin") {
            var editor2 = $("<select>");

            $.each(formStatusId, function (value, text) {
                editor2.append($('<option>').attr({
                    'value': parseInt(value + 1)
                }).append(text)
                );
            });
            editor2.css({ "padding": "3px", "width": "100%", "box-sizing": "border-box" });
            //Set value of editor to the current value of the cell
            editor2.val(editor2.find('option:contains(' + cell.getValue() + ')').val());
            onRendered(function () {
                editor2.focus();
                editor2.css("height", "100%");
            });
            //when the value has been set, trigger the cell to update
            editor2.on("change blur", function (e) {
                setDropdownHeaderFilter(cell.getField(), editor2.val());
                success(editor2.find('option:selected').text());
            });
            //return the editor element
            return editor2[0];
        }
        else {
            return;
        }

    };
    var formStatusText = function (cell, formatterParams, onRendered) {
        return "<span class='badge " + $scope.applyBadgeClass(cell.getValue()) + "'>" + cell.getValue() + "</span>";
    };

    var formTagEditor = function (cell, onRendered, success, cancel) {
        var role = cell.getRow().getData().roleName;
        if (role == "Super User" || role == "Admin") {

        }
        else {
            return;
        }

    };
    var formTagText = function (cell, formatterParams, onRendered) {
        return "<span>" + cell.getValue() + "</span>";
    };
    var groupNameEditor = function (cell, onRendered, success) {
        var fstatus = cell.getRow().getData().status;
        var fType = cell.getRow().getData().formType;
        var role = cell.getRow().getData().roleName;
        if (role == "Super User" || role == "Admin") {
            var dropdown = "<select id='dllGroup'>"
            var options = "<option value='' id='0'>--Select--</option>"
            angular.forEach($scope.groups, function (item) {
                options = options + `<option value='${item.groupName}' id='${item.groupId}'>${item.groupName}</option>`;

            });
            var editor3 = $(dropdown + options + "</select>");
            editor3.css({ "padding": "6px", "width": "100%", "box-sizing": "border-box" });
            //Set value of editor to the current value of the cell
            editor3.val((cell.getValue()) ? cell.getValue().trim() : '');
            //set focus on the select box when the editor is selected (timeout allows for editor to be added to DOM)
            onRendered(function () { editor3.focus(); });
            //when the value has been set, trigger the cell to update
            editor3.on("change blur", function (e) {
                $scope.fstatus = fstatus;
                $scope.dllGroup = $('#dllGroup option:selected').attr('id');
                success(editor3.val());
            });
            //return the editor element
            return editor3[0];
        }
        else {
            return;
        }

    };
    var actionIcon = function (cell, formatterParams) {
        return '<img src="assets/images/settings.png" width="20">';
    };
    var formLink = function (cell, formatterParams, onRendered) {
        var formDescription = "";
        formDescription = cell.getRow().getData().formDescription;

        var AlloWChatUser = cell.getRow().getData().allowChat;
        /*var LoginDtlRole = JSON.parse(localStorage.getItem("detail")).role;*/
        var UserGroupRole = cell.getRow().getData().userRole;

        if (!DataService.isEmpty(UserGroupRole) && UserGroupRole != null && !DataService.isEmpty(AlloWChatUser) && AlloWChatUser != null) {


            if (!DataService.isEmpty(cell.getRow().getData().groupid) && AlloWChatUser.includes(UserGroupRole)) {

                if (!DataService.isEmpty(formDescription))
                    return "<a title='" + formDescription + "' class='showTooltip'>" + cell.getRow().getData().title + "  </a><a href='" + mainService.getBaseUrl() + "#/chatroom/form_chat/" + cell.getRow().getData().formId + "' class='showTooltip' title='Start Form Chat'> <i class='fa fa-commenting fa-lg'></i></a>";//+ //(" + cell.getRow().getData().topicTitle + ")
                //"<a href='" + mainService.getBaseUrl() + "#/chatroom/form_chat/" + cell.getRow().getData().formId + "' class='showTooltip' title='Start Form Chat'>" +
                //"          <i class='fa fa-commenting fa-lg'></i></a> ";

                else

                    return "<a title=' '>" + cell.getRow().getData().title + " </a> <a href='" + mainService.getBaseUrl() + "#/chatroom/form_chat/" + cell.getRow().getData().formId + "' class='showTooltip' title='Start Form Chat'><i class='fa fa-commenting fa-lg'></i></a>";// + // (" + cell.getRow().getData().topicTitle + ")
                //"<a href='" + mainService.getBaseUrl() + "#/chatroom/form_chat/" + cell.getRow().getData().formId + "' class='showTooltip' title='Start Form Chat'>" +
                //"<i class='fa fa-commenting fa-lg'></i></a> ";

            }
            else {
                if (!DataService.isEmpty(formDescription))
                    return "<a title='" + formDescription + "' class='showTooltip'>   " + cell.getRow().getData().title + "</a>"; //(" + cell.getRow().getData().topicTitle + ")
                else
                    return "<a title=' '>" + cell.getRow().getData().title + "</a>"; // (" + cell.getRow().getData().topicTitle + ") 
            }
        }
        else {
            if (!DataService.isEmpty(formDescription))
                return "<a title='" + formDescription + "' class='showTooltip'>   " + cell.getRow().getData().title + "</a>"; //(" + cell.getRow().getData().topicTitle + ")
            else
                return "<a title=' '>" + cell.getRow().getData().title + "</a>"; // (" + cell.getRow().getData().topicTitle + ") 
        }
    };
    var folderLink = function (cell, formatterParams, onRendered) {
        if ($scope.Viewtype == 3) {
            return "<a href=" + mainService.getBaseUrl() + "#/userappforms/" + cell.getRow().getData().applicationId + ">" + cell.getRow().getData().applicationTitle + " </a>";
        }
        else if ($scope.Viewtype == 4) {
            return "<a href=" + mainService.getBaseUrl() + "#/marketplace/" + cell.getRow().getData().applicationId + ">" + cell.getRow().getData().applicationTitle + " </a>";

        }
        else {
            return "<a>" + cell.getRow().getData().applicationTitle + " </a>";

        }
        //return
        //"<a href='" + mainService.getBaseUrl() + "#/userappforms/" + cell.getRow().getData().applicationID + "' title=''>" +
        //    cell.getRow().getData().applicationTitle + "applicationTitle</a>";
    };
    var datetimeFormatter = function (cell) {
        var _date = cell.getRow().getData().lastActivityDate;
        var returnDate = "";
        if (_date == null || (typeof _date === 'undefined')) { returnDate = ''; }
        else
            returnDate = $rootScope.ToCustomDateTime(_date);
        return returnDate;
    };
    var itemName = tabulator + 'Actions';
    var actionObj = JSON.parse(localStorage.getItem(itemName));
    if (actionObj && actionObj['responsive']) {
        $(window).resize(function () {
            tabulator.redraw();
        });
    };
    var itemName1 = tabulatorCalender + 'Actions';
    var actionObj1 = JSON.parse(localStorage.getItem(itemName1));
    if (actionObj1 && actionObj1['responsive']) {
        $(window).resize(function () {
            tabulatorCalender.redraw();
        });
    };
    var itemName2 = tabulatorQueue + 'Actions';
    var actionObj2 = JSON.parse(localStorage.getItem(itemName2));
    if (actionObj2 && actionObj2['responsive']) {
        $(window).resize(function () {
            tabulatorQueue.redraw();
        });
    };
    //loadPackeryScalton();
    $scope.init = function () {       
        $scope.applicationList = {};
        $scope.MapplicationList = {};
        $scope.foldertag = "";
        $scope.personalformtag = {};
        $scope.otherformtag = {};
        $scope.marketplacefoldertag = {};
        $scope.publicformtag = {};
        $scope.pvtformtag = {};
        $('header nav ul.navbar-nav > li.nav-item').each(function (e) {
            $(this).removeClass('active')
        });
        $timeout(function () {
            $('header nav ul.navbar-nav > li.nav-item').each(function (e) {
                $(this).removeClass('active')
            });
            $('header nav ul.navbar-nav > li.nav-item').click(function (e) {
                $(this).closest('li').siblings().removeClass('active')
                $(this).closest('li').addClass('active');
            });
            $('.owl-carousel').owlCarousel({
                loop: true,
                margin: 10,
                items: 4,
                autoplay: true,
                autoplayTimeout: 2000,
                autoplayHoverPause: true,
                responsiveClass: true,
                dots: false,
                nav: true,
                responsive: {
                    0: {
                        items: 1

                    },
                    600: {
                        items: 3

                    },
                    1000: {
                        items: 4,

                        margin: 20
                    }
                }
            });
            /*Bind Home page All tabulator*/
            var printIcon = function (cell, formatterParams) { //plain text value
                return "<svg version='1.1' id='Capa_1' xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' x='0px' y='0px' viewBox='0 0 383.947 383.947' style='enable-background:new 0 0 383.947 383.947;' xml:space='preserve'><g><polygon points='0,303.947 0,383.947 80,383.947 316.053,147.893 236.053,67.893'/><path d='M377.707,56.053L327.893,6.24c-8.32-8.32-21.867-8.32-30.187,0l-39.04,39.04l80,80l39.04-39.04C386.027,77.92,386.027,64.373,377.707,56.053z'/></g></svg>";
            };
            if ($("section.sidebar-strip").length) {
                $("section.sidebar-strip").children('.side-nav').mCustomScrollbar();
            }

        }, 500);
        var webActions = '<div class="pull-right text-right rightbtn">\n\
                            <a href="/" class="btn btn-default pull-left redirectMenuPage" title="Home"><i class="fa fa-home"></i></a>\n\
                            <a href="#/chat/summary" class="btn btn-primary pull-left chatSummary" title="Chat"><i class="fa fa-comments"></i ></a >\n\  \n\ </div > ';
        $(".panel-heading").append(webActions);
        $scope.tabulatorHeaders = [];
        $scope.filterFieldsList = [];
        $scope.tabulatorConfig = {};
        $scope.currentUrl = mainService.getCurrentEndPointUrl();
        $scope.filterTypeActive = 2;
        $scope.userDetail = mainService.loginDetails();
        $scope.actionType = 27;

        $scope.ManageTags(1);

        tabulator = "", folderSection = "", tabulatorQueue = "";
        $scope.tabname = "";
        if (localStorage.getItem("ActiveTab") != null) {
            $scope.tabname = localStorage.getItem("ActiveTab");
            loadTab($scope.tabname);
        }
        $scope.Bindgroup();
        $scope.dashboardSearchTextData = "";
        $scope.tempApplicationList = [];
        //$scope.changeTab(1);
        //loadPackery();
        $scope.importFormSettings = { language: 1 };
        $scope.SetLanguage();
        $scope.ApplyMultilingualText();

    };
    $scope.searchDashboard = function (data) {
        if (!DataService.isEmpty(data)) {
            $scope.applicationList = _.filter($scope.tempApplicationList, function (item) {
                var result = false;
                if (!DataService.isEmpty(item.applicationTag) && !DataService.isEmpty(item.applicationTitle)) {
                    if (item.applicationTitle.toString().toLowerCase().contains(data.toLowerCase()))
                        result = true;
                    else if (item.applicationTag.toString().toLowerCase().contains(data.toLowerCase()))
                        result = true;
                } else if (!DataService.isEmpty(item.applicationTitle)) {
                    if (item.applicationTitle.toString().toLowerCase().contains(data.toLowerCase()))
                        result = true;
                    if (!DataService.isEmpty(item.applicationTag))
                        if (item.applicationTag.toString().toLowerCase().contains(data.toLowerCase()))
                            result = true;
                }
                else if (!DataService.isEmpty(item.applicationTag)) {
                    if (item.applicationTag.toString().toLowerCase().contains(data.toLowerCase()))
                        result = true;
                    if (!DataService.isEmpty(item.applicationTitle))
                        if (item.applicationTitle.toString().toLowerCase().contains(data.toLowerCase()))
                            result = true;
                }
                return result;
            });
            //console.log($scope.applicationList)
            loadPackery();
        }
    };


    $scope.searchDashboardReset = function () {
        $scope.dashboardSearchTextData = "";
        $scope.applicationList = angular.copy($scope.tempApplicationList);

        loadPackery();

    };

    $scope.Bindgroup = function () {
        var param = {}
        param.action = 16;
        param.created_by = $scope.userDetail.Id;
        mainService.manageGroups("ManageGroups", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.groups = response.data;
                    //console.log(response.data, 'group');
                }
                $rootScope.$emit("HideLoading");

            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    }

    var colorCounter = 0;

    $scope.customColor = function (folder, index) {
        var result = "";
        var classnm = ['', 'grid-item--width2', 'grid-item--height2', 'grid-item--width3', 'grid-item--height3'];
        if (!DataService.isEmpty(folder.applicationGridColor)) {
            result = folder.applicationGridColor;
        }
        else {
            result = "#27eacb";
            var i = (index + colorCounter) % classnm.length;
            if (i == 1)
                result = "#ad8efc";
            else if (i == 2)
                result = "#fe8484";
            else if (i == 3)
                result = "#038cbf";
            else if (i == 4)
                result = "#7e3d9a";
            colorCounter++;
        }
        return result;
    };

    function colorMe() {

        var count = 0;
        _.each($scope.applicationList, function (item, key) {
            item.customColor = $scope.customColor(item, key);
        });
        //$(".grid-item").each(function () {
        //    var index = $("body").find(".grid-item").index(this);
        //    var i = (index + count) % classnm.length;
        //    $(this).addClass(classnm[i]);
        //});
        //count++;
        setTimeout(function () {
            jQuery.curCSS = function (element, prop, val) {
                return jQuery(element).css(prop, val);
            };
            $('.showTooltip').bstooltip();
        }, 250);
        $rootScope.$emit("HideLoading");
    };
    function loadPackery() {
        //$rootScope.$emit("ShowLoading");
        $timeout(function () {
            //console.log($scope.applicationList, 'Apllication Data')
            //if ($('.grid').children('.grid-item').eq(0).is('.ui-draggable')) {
            if ($grid != undefined) {
                $('.grid').packery('destroy');
            }
            localStorage.setItem('dragPositions', '');
          /*  localStorage.setItem('dragPositions', '');*/

            $grid = $('.grid').packery({
                itemSelector: '.grid-item',
                gutter: 10,
                columnWidth: 200,
                initLayout: false // disable initial layout
                //percentPosition: true
            });
            Packery.prototype.getShiftPositions = function (attrName) {
                //console.log(attrName,'attrName')
                attrName = attrName || 'data-item-id';
                var _this = this;
                return this.items.map(function (item) {
                    return {
                        attr: item.element.getAttribute(attrName),
                        x: (item.rect.x != 0) ? (item.rect.x / _this.packer.width) : 0
                    }
                });
            };

            Packery.prototype.initShiftLayout = function (positions, attr) {
                if (!positions) {
                    // if no initial positions, run packery layout
                    this.layout();
                    $('.favicon-loader-overlay.active').removeClass('active');
                    return;
                }
                // parse string to JSON
                if (typeof positions == 'string') {
                    try {
                        positions = JSON.parse(positions);
                        // console.log(positions, 'JSON parse')
                        $('.favicon-loader-overlay.active').removeClass('active');
                    } catch (error) {
                        console.error('JSON parse error: ' + error);
                        this.layout();
                        return;
                    }
                }

                attr = attr || 'data-item-id'; // default to id attribute
                this._resetLayout();
                // set item order and horizontal position from saved positions
                if (!DataService.isEmpty(positions))
                    this.items = positions.map(function (itemPosition) {
                        var selector = '[' + attr + '="' + itemPosition.attr + '"]'
                        var itemElem = this.element.querySelector(selector);
                        var item = this.getItem(itemElem);
                        if (!DataService.isEmpty(item))
                            if (!DataService.isEmpty(item.rect))
                                item.rect.x = itemPosition.x * this.packer.width;
                        return item;
                    }, this);
                this.shiftLayout();
                //this.layout();
            };

            $(".grid-item")
                .draggable({
                    stop: function (event, ui) {
                        $(event.originalEvent.target).one('click', function (e) { e.stopImmediatePropagation(); });
                    },
                    start: function (event, ui) {
                        $(event.originalEvent.target).one('click', function (e) { e.stopImmediatePropagation(); });
                    },
                    drag: function (event, ui) {
                        $(event.originalEvent.target).one('click', function (e) { e.stopImmediatePropagation(); });
                    }
                })
            if (!DataService.isEmpty($grid))
                $grid.on('click touchstart', '.grid-item', function (event) {
                    // change size of item by toggling large class
                    var $item = $(event.currentTarget);

                    // console.log(event.target, 'click')

                    if (event.target.className == "fa fa-eye fa-lg text-darkPrimary") {

                        $item.siblings().find('.fl').addClass('hide');
                        $item.siblings().find('.fl').removeClass('show');
                        $item.siblings().removeClass('grid-item--large');

                        $(event.currentTarget).toggleClass('grid-item--large');
                        if ($item.hasClass('grid-item--large')) {
                            $item.find('.fl').removeClass('hide');
                            $item.find('.fl').addClass('show');
                        }
                        else {
                            $item.find('.fl').removeClass('show');
                            $item.find('.fl').addClass('hide');
                        }
                        $grid.packery('layout');
                    }
                    else {
                        if (event.type === "click" || event.type === 'touchstart') {
                            //alert();
                            if ($item.attr('data-item-currentFormType') == "0")
                                window.location.href = '#/userappforms/' + $item.attr('data-item-id');
                            else {
                                var formid = $item.attr('data-item-currentFormTypeFormId');
                                window.location.href = '#/form/calender/' + formid;
                            }
                        }
                    }
                    event.stopImmediatePropagation();
                });
            var initPositions = localStorage.getItem('dragPositions');
            // init layout with saved positions
            if (!DataService.isEmpty($grid))
                $grid.packery('initShiftLayout', initPositions, 'data-item-id');

            // make all grid-items draggable
            if (!DataService.isEmpty($grid))
                $grid.find('.grid-item').each(function (i, gridItem) {
                    var draggie = new Draggabilly(gridItem);

                    // bind drag events to Packery
                    $grid.packery('bindDraggabillyEvents', draggie);
                });
            if (!DataService.isEmpty($grid))
                $grid.on('dragItemPositioned', function (e) {
                    // save drag positions
                    var positions = $grid.packery('getShiftPositions', 'data-item-id');
                    localStorage.setItem('dragPositions', JSON.stringify(positions));
                });
            colorMe();
            //$rootScope.$emit("HideLoading");
            $('.PocketrySkalton').empty();
        }, 100);
    };

    //function loadPackeryScalton() {
    //    var scaltonPocketry = '<div class="mainDiv PocketrySkalton"><div class="divItem"><div class="rightDiv"><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div><div class=divItem><div class=rightDiv><div class="skeleton skeletonHeading"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div><div class="skeleton skeletonText"></div></div><div class=leftDiv><div class="skeleton skeletonButton"></div><div class="skeleton skeletonButton"></div></div></div>';
    //    $('.packery').append(scaltonPocketry);
    //};


    function MloadPackery() {
        setTimeout(function () {
            $('.mgrid').packery('destroy');
            var $grid = $('.mgrid').packery({
                itemSelector: '.grid-item',
                gutter: 10,
                columnWidth: 200,
                initLayout: false // disable initial layout

                //percentPosition: true
            });
            Packery.prototype.getShiftPositions = function (attrName) {
                //console.log(attrName,'attrName')
                attrName = attrName || 'data-item-id';
                var _this = this;
                return this.items.map(function (item) {
                    return {
                        attr: item.element.getAttribute(attrName),
                        x: (item.rect.x != 0) ? (item.rect.x / _this.packer.width) : 0
                    }
                });
            };

            Packery.prototype.initShiftLayout = function (positions, attr) {
                if (!positions) {
                    // if no initial positions, run packery layout
                    this.layout();
                    $('.favicon-loader-overlay.active').removeClass('active');
                    return;
                }
                // parse string to JSON
                if (typeof positions == 'string') {
                    try {
                        positions = JSON.parse(positions);
                        // console.log(positions, 'JSON parse')
                        $('.favicon-loader-overlay.active').removeClass('active');
                    } catch (error) {
                        console.error('JSON parse error: ' + error);
                        this.layout();
                        return;
                    }
                }

                attr = attr || 'data-item-id'; // default to id attribute
                this._resetLayout();
                // set item order and horizontal position from saved positions
                this.items = positions.map(function (itemPosition) {
                    var selector = '[' + attr + '="' + itemPosition.attr + '"]'
                    var itemElem = this.element.querySelector(selector);
                    var item = this.getItem(itemElem);
                    item.rect.x = itemPosition.x * this.packer.width;
                    return item;
                }, this);
                this.shiftLayout();
                //this.layout();
            };
            $(".grid-item")
                .draggable({
                    stop: function (event, ui) {
                        $(event.originalEvent.target).one('click', function (e) { e.stopImmediatePropagation(); });
                    },
                    start: function (event, ui) {
                        $(event.originalEvent.target).one('click', function (e) { e.stopImmediatePropagation(); });
                    },
                    drag: function (event, ui) {
                        $(event.originalEvent.target).one('click', function (e) { e.stopImmediatePropagation(); });
                    }
                })
            $grid.on('click touchstart', '.grid-item', function (event) {
                event.stopPropagation();
                // change size of item by toggling large class
                var $item = $(event.currentTarget);
                if (event.target.className == "fa fa-eye fa-lg text-darkPrimary") {

                    $item.siblings().find('.fl').addClass('hide');
                    $item.siblings().find('.fl').removeClass('show');
                    $item.siblings().removeClass('grid-item--large');

                    $(event.currentTarget).toggleClass('grid-item--large');
                    if ($item.hasClass('grid-item--large')) {
                        $item.find('.fl').removeClass('hide');
                        $item.find('.fl').addClass('show');
                    }
                    else {
                        $item.find('.fl').removeClass('show');
                        $item.find('.fl').addClass('hide');
                    }
                    $grid.packery('layout');
                    event.stopImmediatePropagation();
                }
                else {
                    if (event.type === "click" || event.type === 'touchstart') {
                        //alert();
                        window.location.href = '#/marketplace/' + $item.attr('data-item-id');
                    }
                }
            });
            var initPositions = localStorage.getItem('dragPositions');
            // init layout with saved positions
            $grid.packery('initShiftLayout', initPositions, 'data-item-id');

            // make all grid-items draggable
            $grid.find('.grid-item').each(function (i, gridItem) {
                var draggie = new Draggabilly(gridItem);

                // bind drag events to Packery
                $grid.packery('bindDraggabillyEvents', draggie);
            });
            $grid.on('dragItemPositioned', function (e) {
                // save drag positions

                var positions = $grid.packery('getShiftPositions', 'data-item-id');
                console.log(e, $grid, positions, 'drag')
                localStorage.setItem('dragPositions', JSON.stringify(positions));
            });
            colorMe();

        }, 10000);
    };
    $scope.activetab = function () {
        tb_nm = "Folders_Grid";
        $scope.tabname = tb_nm;
        $scope.persist_tag = DataService.isEmpty(localStorage.getItem('tag')) ? "" : localStorage.getItem('tag');
        $scope.persist_tab = 0;
        if (localStorage.getItem("ActiveTab") != null) {
            tb_nm = localStorage.getItem("ActiveTab");
            $scope.tabname = tb_nm;
            if (tb_nm == "Folders_List") {
                $scope.changeListTab(3, $scope.persist_tag, $scope.tabname);
                $scope.persist_tab = 3;
            }
            else if (tb_nm == "Folders_Grid") {
                $scope.getApplications($scope.persist_tag, $scope.tabname);
            }
            else if (tb_nm == "Personal") {
                $scope.changeTab(2, $scope.persist_tag);
                $scope.persist_tab = 2;
            }
            else if (tb_nm == "Shared") {
                $scope.changeTab(1, $scope.persist_tag);
                $scope.persist_tab = 1;
            }
            else if (tb_nm == "Public") {
                $scope.changeTab(5, $scope.persist_tag);
                $scope.persist_tab = 5;
            }
            else if (tb_nm == "MP_List") {
                $scope.changeListTab(4, $scope.persist_tag, tb_nm);
                $scope.persist_tab = 4;
            }
            else if (tb_nm == "MP_Grid") {
                $scope.getMarketplace($scope.persist_tag, tb_nm);
            }

        }
        else {
            $scope.getApplications($scope.persist_tag, "Folders_Grid");
        }
    };
    $scope.folderSection = function (foldertag) {
        if (localStorage.getItem("ActiveTab") == "Folders_List") {
            $scope.changeListTab(3, foldertag, 'Folders_List');
        }
        else {
            $scope.getApplications(foldertag, "Folders_Grid");
        }
    }
    $scope.getApplications = function (foldertag, typeName) {
        $rootScope.$emit("ShowLoading");
        var param = {};
        param.action = 19;
        param.page = 1;
        param.size = 10;
        $scope.Selectedfoldertag = foldertag;
        localStorage.setItem('ActiveTab', "Folders_Grid");

        if (foldertag == "" || foldertag == undefined || foldertag == "ALL") {
            foldertag = "ALL";
        }
        else if (foldertag == "NO TAG") {
            foldertag = "";
        }
        localStorage.setItem('tag', foldertag);
        param.applicationTag = foldertag.trim();
        param.created_by = $scope.userDetail.Id;
        if (!DataService.isEmpty(typeName)) {
            $scope.tabname = typeName;
            localStorage.setItem('ActiveTab', $scope.tabname);
            loadTab($scope.tabname);
        }

        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {

                        $scope.applicationList = response.data.filter(x => x.totalforms > 0);
                        $scope.tempApplicationList = angular.copy($scope.applicationList);
                        loadPackery();

                    }
                }
                if (localStorage.getItem("ActiveTab") != null) {
                    $scope.tabname = localStorage.getItem("ActiveTab");
                    if ($('.tab-pane.fade.show.active').length == 0)
                        loadTab($scope.tabname);
                }
                //$rootScope.$emit("HideLoading");
            });
    };
    $scope.getMarketplace = function (foldertag, typeName) {
        $rootScope.$emit("ShowLoading");
        if (DataService.isEmpty(typeName) || typeName == undefined) {
            typeName = "MP_Grid"
        }
        var param = {};
        param.action = 17;
        param.page = 1;
        param.size = 10;

        localStorage.setItem('MgridView', 1);
        localStorage.setItem('ActiveTab', "MP_Grid");
        if (foldertag == "" || foldertag == undefined || foldertag == "ALL") {
            foldertag = "ALL";
        }
        if (foldertag == "NO TAG") {
            foldertag = "";
        }
        $scope.MSelectedfoldertag = foldertag;
        localStorage.setItem('tag', foldertag);
        param.applicationTag = foldertag.trim();
        param.userId = $scope.userDetail.Id;
        //console.log(param); 
        if (!DataService.isEmpty(typeName)) {
            $scope.tabname = typeName;
            localStorage.setItem('ActiveTab', $scope.tabname);
            loadTab($scope.tabname);
        }

        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {

                    if (response.data.length > 0) {
                        $scope.MapplicationList = response.data;
                        MloadPackery();
                    }

                }
                $rootScope.$emit("HideLoading");
            });
    };
    $scope.onGroupByChange = function (data) {

        if ($scope.actionType == 27) {
            localStorage.setItem("TabTwo", data.groupByTabTwo);
            tabulatorCalender = "";
            $scope.changeTab(1, "ALL");
        }
        else if ($scope.actionType == 28) {

            localStorage.setItem("TabOne", data.groupByTabOne);
            tabulatorQueue = "";
            $scope.changeTab(2, "ALL");
        }

        else if ($scope.actionType == 20) {
            localStorage.setItem("TabThree", data.groupByTabThree);
            tabulatorQueue = "";
            $scope.changeListTab(3, "ALL");
        }
        else if ($scope.actionType == 21) {

            localStorage.setItem("TabFour", data.groupByTabFour);
            tabulatorQueue = "";
            $scope.changeListTab(4, "ALL");
        }
        else if ($scope.actionType == 32) {

            localStorage.setItem("TabFive", data.groupByTabFive);
            tabulatorQueue = "";
            $scope.changeTab(5, "ALL");
        }
    };
    $scope.ManageTags = function (action) {
        var param = {};
        param.action = action;
        param.created_by = $scope.userDetail.Id;
        $rootScope.$emit("ShowLoading");
        mainService.manageTags("ManageTags", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    //$scope.folderTags = response.data;
                    $scope.folderTags = $filter('orderBy')(response.data, false);
                    $scope.folderTags.unshift("ALL", "NO TAG");
                    $scope.Selectedfoldertag = "ALL";
                    //$scope.getApplications("All");
                }
                $timeout(function () {
                    $scope.ManageTagsPersonal();
                }, 200);
                $rootScope.$emit("HideLoading");
            });
    };
    $scope.ManageTagsPersonal = function () {
        var param = {};
        param.action = 2;
        param.created_by = $scope.userDetail.Id;
        mainService.manageTags("ManageTags", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.personalformtag = $filter('orderBy')(response.data, false);
                    $scope.personalformtag.unshift("ALL", "NO TAG");
                    //$scope.getApplications(tag);
                }
                $timeout(function () {
                    $scope.ManageTagsPrivate();
                }, 200);
            });
    };
    $scope.ManageTagsPrivate = function () {
        var param = {};
        param.action = 5;
        param.created_by = $scope.userDetail.Id;
        mainService.manageTags("ManageTags", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.pvtformtag = $filter('orderBy')(response.data, false);
                    $scope.pvtformtag.unshift("ALL", "NO TAG");
                }
                $timeout(function () {
                    $scope.ManageTagsPublic();
                }, 200);
            });
    };
    $scope.ManageTagsPublic = function () {
        var param = {};
        param.action = 6;
        param.created_by = $scope.userDetail.Id;
        mainService.manageTags("ManageTags", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.publicformtag = $filter('orderBy')(response.data, false);
                    $scope.publicformtag.unshift("ALL", "NO TAG");
                }
                $timeout(function () {
                    $scope.ManageTagsMarketPlace();
                }, 200);
            });
    };
    //$scope.ManageTagsOther = function () {
    //    var param = {};
    //    param.action = 3;
    //    param.created_by = $scope.userDetail.Id;
    //    mainService.manageTags("ManageTags", param)
    //        .then(function (response) {
    //            if (response.data != null && angular.isDefined(response.data)) {
    //                $scope.otherformtag = $filter('orderBy')(response.data, false);
    //                $scope.otherformtag.unshift("ALL", "NO TAG");
    //                var tag = $scope.otherformtag[0].foldertags;
    //            }
    //            $timeout(function () {
    //                $scope.ManageTagsMarketPlace();
    //            }, 200);
    //        });
    //};
    $scope.ManageTagsMarketPlace = function () {
        var param = {};
        param.action = 4;
        param.created_by = $scope.userDetail.Id;
        mainService.manageTags("ManageTags", param)
            .then(function (response) {

                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.marketplacefoldertag = $filter('orderBy')(response.data, false);
                    $scope.marketplacefoldertag.unshift("ALL", "NO TAG");
                    //$('#packerySidebar').find('.nav-link:not(.dropdown-toggle)').on('click', function () {
                    //    $(this).closest('.dropdown-menu.show').removeClass('show')
                    //})
                }

            });
        //$('#packerySidebar').find('.nav-link:not(.dropdown-toggle)').on('click', function () {
        //    $(this).closest('.dropdown-menu.show').removeClass('show')
        //})
        $scope.activetab();
        $rootScope.$emit("HideLoading");
    };
    $scope.applyBadgeClass = function (text) {
        var result = "";
        if (!DataService.isEmpty(text)) {
            switch (text) {
                case "Active":
                    result = "badge-danger";
                    break;
                case "Draft":
                    result = "badge-warning";
                    break;
                case "Inactive":
                    result = "badge-default";
                    break;
                case "Open":
                    result = "badge-success";
                    break;
                case "Public":
                    result = "badge-teal";
                    break;
                case "Private":
                    result = "badge-primary";
                    break;
                case "Personal":
                    result = "badge-darkPrimary";
                    break;
                default:
                    result = "badge-success";
                    break;

            }
        }
        return result;
    };
    $scope.OpenDetails = function (appId) {
        console.log('hi click')
    };
    $scope.onUpdateForm = function (rowData) {
        var param = {};
        param = angular.copy(rowData);
        param.action = 11;
        param.formTypeText = (_.indexOf(formTypes, param.formTypeText) - 1);
        param.statusText = (_.indexOf(formStatus, param.statusText));
        if (!DataService.isEmpty($scope.dllGroup)) {
            param.groupid = $scope.dllGroup;
        }
        param.created_by = $scope.userDetail.Id;
        param.updated_by = $scope.userDetail.Id;
        mainService.getFormList("GetFormList", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        if (param.formType == "0" && param.groupid > 0) {
                            notifierService.notifyMessage('success', 'Folder', response.data[0].Message + "\nThe form type is changed to private, when a group is related to this form");
                        }
                        else {
                            notifierService.notifyMessage('success', 'Folder', response.data[0].Message);
                        }

                        $scope.dllGroup = "";
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    };
    $scope.changeTab = function (type, tag) {
        var details = JSON.parse(localStorage.getItem("detail"));
        localStorage.clear();
        localStorage.setItem("detail", JSON.stringify(details));
        var formTag = "";

        if (localStorage.getItem("tab") != null) {
            $scope.persist_tab = localStorage.getItem("tab");
        }
        if (type == 1) {
            localStorage.setItem('ActiveTab', "Shared");
            $scope.planVisible = true;
        }
        else if (type == 2) {
            localStorage.setItem('ActiveTab', "Personal");
            $scope.planVisible = true;
        }
        else if (type == 5) {
            localStorage.setItem('ActiveTab', "Public");
            $scope.planVisible = false;
        }
        if (tag == "" || tag == undefined || tag == "ALL") {
            formTag = "ALL";
        }
        if (tag == "NO TAG") {
            formTag = "";
        }
        else {
            formTag = tag;
        }
        localStorage.setItem('tag', formTag);
        localStorage.setItem('tab', type);
        $scope.formTag = formTag;
        $scope.tabulatorHeaders = [];
        $scope.tabulatorHeaders = [ //set column definitions for imported table data

            {title: getStringFromMultiligualText("Action|行動|行动", langId) , field: "parentActions", frozen: true, formatter: actionIcon, width: 110, headerSort: false, align: "center", cellClick: function (e, cell) {
                    var rowData = cell.getRow().getData();
                    var topicId = rowData.topicId;
                    var formId = rowData.formId;
                    var applicationId = rowData.applicationId;
                    var appRole = typeof rowData.appRole !== 'undefined' ? rowData.appRole : 3;
                    var formName = removeHtmlFromString(rowData.title),
                        topicName = rowData.topicTitle,
                        isAccessible = rowData.isAccessible;
                    var formEditUrl = "#/form/edit/" + formId;
                    var formDeleteUrl = "/subforms/delete/" + formId;
                    var formFilterUrl = "/subforms/filter-criteria/" + formId;
                    var formRoleUrl = "/user-forms/roles/" + formId;
                    var formSummaryUrl = "/summary/" + formId;
                    var formClearUrl = "/clear_records/" + formId;
                    var formEntryUrl = "/savedata/" + formId;
                    var formRecordUrl = "/form/records/" + formId;
                    $scope.formOptionDetails = rowData;
                    $scope.formOptionDetails.pathType = $state.current.name;
                    $scope.formOptionDetails.isAllFormCustomDialog = true;
                    var tempTitle = $scope.formOptionDetails.title + ' ( ' + $scope.formOptionDetails.topicTitle + ' ) ';
                    var dialog = $ngBootbox.customDialog({
                        templateUrl: 'allFormCustomDialog.html',
                        title: tempTitle,
                        scope: $scope,
                        size: "large"
                    });
                    if (appRole == 3) {
                        var actions = '<div class="panel-blue">' +
                            '<div class="row">' +
                            '<div class="col-sm-12">' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled href="' + formEntryUrl + '"><i class="fa fa-plus" aria-hidden="true"></i> Entry</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-list-ol" aria-hidden="true"></i> Records</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-th-list" aria-hidden="true"></i> Summary</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-gray   " disabled title="Copy Form"><i class="fa fa-copy"></i> Copy Form</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-gray   " disabled title="Copy Folder"><i class="fa fa-copy"></i> Copy Folder</a>' +
                            '<div class="form-group custom-checkbox more_setup-wrap mt-15 mb-10"><input type="checkbox" class="show-more-settings" id="more_setup" name="more_setup">&nbsp;<label for="more_setup">Administrator Settings</label></div>' +
                            '<div class="form-group">' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled href="' + formEditUrl + '"><i class="fa fa-edit" aria-hidden="true"></i> Edit Form</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-filter" aria-hidden="true"></i> Filter Criteria</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-user-tag" aria-hidden="true"></i> Form Roles</a>&nbsp;&nbsp;' +
                            '<button class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-eraser" aria-hidden="true"></i> Clear Records</button>&nbsp;&nbsp;' +
                            '<button class="float-buttons wv-btn wv-gray   " disabled ><i class="fa fa-trash" aria-hidden="true"></i> Delete Form</button></div>' +
                            '<div class="form-group custom-checkbox advance_setup-wrap mt-15 mb-10"><input type="checkbox" class="show-advance-settings" id="advance_setup" name="advance_setup">&nbsp;<label for="advance_setup">Advance Settings</label></div>' +
                            '<div class="form-group">' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled><i class="fa fa-edit" aria-hidden="true"></i> Edit Topic</a>&nbsp;&nbsp;' +
                            '<button class="float-buttons wv-btn wv-gray   " disabled title="Delete Menu"><i class="fa fa-trash" aria-hidden="true"></i> Delete Topic</button>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled title="Quick Edit"><i class="fa fa-pen"></i> Quick Edit Form</a>&nbsp;&nbsp;' +
                            '<br/><a href="" class="float-buttons wv-btn wv-gray   " disabled title="Export to JSON"><i class="fa fa-download"></i> Export to JSON</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled title="Export to Excel (Full)"><i class="fa fa-download"></i> Export to Excel (Full)</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-gray   " disabled title="Export to Excel (Basic)"><i class="fa fa-download"></i> Export to Excel (Basic)</a>&nbsp;&nbsp;' +
                            '</div></div></div></div></div>';
                    }
                    else {
                        var actions = '<div class="panel-blue text-center">' +
                            '<div class="row">' +
                            '<div class="col-sm-12">' +
                            '<a class="float-buttons wv-btn wv-success btn-md entry-button" ><i class="fa fa-plus" aria-hidden="true"></i> Entry</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-info btn-md" ><i class="fa fa-list-ol" aria-hidden="true"></i> Records</a>&nbsp;&nbsp;' +
                            '<a class="float-buttons wv-btn wv-second btn-md"><i class="fa fa-th-list" aria-hidden="true"></i> Summary</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-first" title="Copy Form"><i class="fa fa-copy"></i> Copy Form</a>&nbsp;&nbsp;' +
                            '<a href="javascript:;"  class="float-buttons wv-btn wv-first" title="Copy Folder"><i class="fa fa-copy"></i> Copy Folder</a>' +
                            '<a href="" class="float-buttons wv-btn wv-warning" title="Export to Form"><i class="fa fa-download"></i> Export to Form</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-warning" title="Export to Excel (Full)"><i class="fa fa-download"></i> Export to Excel (Full)</a>&nbsp;&nbsp;' +
                            '<a href="" class="float-buttons wv-btn wv-warning" title="Export to Excel (Basic)"><i class="fa fa-download"></i> Export to Excel (Basic)</a>&nbsp;&nbsp;' +
                            '</div></div></div>';
                    }
                    $("div.form-group.more_setup-wrap", '.panel-blue').nextUntil("div.form-group.advance_setup-wrap").hide();
                    $("div.form-group.advance_setup-wrap", '.panel-blue').nextAll("div.form-group").hide();
                }
            },
            { title: getStringFromMultiligualText("Role|角色|角色", langId), field: "roleName", formatter: "textarea", width: 180, headerFilter: false },
            { title: getStringFromMultiligualText("Topic Name|主題名稱|主题名称", langId), field: "topicTitle", headerFilter: true, width: 120, sorter: "string", frozen: false },
            {
                title: getStringFromMultiligualText("Form Name|表單名稱|表单名称", langId), headerFilter: true, width: 160, field: "title", formatter: formLink, tooltip: false, variableHeight: true, cellClick: function (e, cell) {
                    $timeout(function () {
                        $rootScope.$emit("ShowLoading");
                        var rowData = cell.getRow().getData();
                        var formId = cell.getRow().getData().formId;
                        var topicId = cell.getRow().getData().topicId;
                        if ($state.current.name != "userChat") {
                            if (rowData.currentFormType == 0)
                                $state.go('records', { formId: formId });
                            else if (rowData.currentFormType == 1)
                                $state.go('CalenderRecords', { formId: formId });
                            else
                                $state.go('queueRecords', { topicId: topicId });
                            $timeout(function () {
                                window.location.reload();
                            }, 250);
                        }
                        else {
                            $timeout(function () {
                                window.location.reload();
                            }, 250);
                        }
                    }, 450);

                }
            },

            { title: getStringFromMultiligualText("Form Tags|表單標籤|表单标签", langId), headerFilter: true, field: "formTag", editor: true, width: 150 },
            { title: getStringFromMultiligualText("Type|類型|类型", langId), field: "formTypeText", formatter: formTypeText, width: 120, editor: formTypeEditor, headerFilter: "select", headerFilterParams: { values: formTypes } },
            { title: getStringFromMultiligualText("Status|地位|地位", langId), field: "statusText", formatter: formStatusText, width: 120, editor: formStatusEditor, headerFilter: "select", headerFilterParams: { values: formStatus } },
            { title: getStringFromMultiligualText("Max Records|最大記錄|最大记录", langId), field: "max_records", width: 200, visible: true, headerFilter: true, sorter: "number", frozen: false },
            { title: getStringFromMultiligualText("Number of Records|記錄數|记录数", langId), field: "total_records", width: 120, visible: true, headerFilter: true, sorter: "number", frozen: false },

            { title: getStringFromMultiligualText("Group Name|團隊名字|团队名字", langId), field: "groupName", editor: groupNameEditor, formatter: "textarea", width: 180, sorter: "string", sorterParams: { alignEmptyValues: "bottom" }, headerFilter: "select", headerFilterParams: { values: true } },


            { title: getStringFromMultiligualText("Folder Name|文件夾名稱|文件夹名称", langId), field: "applicationTitle", formatter: "textarea", width: 180, headerFilter: true },
            { title: getStringFromMultiligualText("Folder Tags|文件夾標籤|文件夹标签", langId), field: "applicationTag", width: 180, headerFilter: true, editor: true },
            { title: getStringFromMultiligualText("Last Activity|上次活動|上次活动", langId), field: "lastActivityDate", width: 200, headerFilter: true, formatter: datetimeFormatter, sorter: "datetime", sorterParams: { format: "YYYY/MM/DD HH:mm", alignEmptyValues: "bottom" } },
            {
                title: getStringFromMultiligualText("Subscription Plan|訂閱計劃|订阅计划", langId), headerFilter: true, width: 120, formatter: planDetails, visible: $scope.planVisible, sorter: "string", frozen: false, cellClick: function (e, cell) {

                    $scope.plandet = {};
                    var param = {};
                    param.action = 6;
                    $scope.selectedTopicDetails = cell.getRow().getData();
                    param.TopicId = cell.getRow().getData().topicId;
                    if (cell.getRow().getData().roleName == "Super User" || cell.getRow().getData().roleName == "Admin") {
                        $scope.getPlanDetails(param);
                        var dialog = $ngBootbox.customDialog({
                            templateUrl: 'planDetails.html',
                            title: getStringFromMultiligualText("Update Plan|更新計劃|更新计划", langId),
                            scope: $scope,
                            closeButton: false,
                        });
                    }
                }
            },
            { title: getStringFromMultiligualText("Form Creator Name|表單創建者姓名|表单创建者姓名", langId), field: "creatorName", visible: false },
            /* { title: "Topic Name", field: "topicTitle", visible: false, visible: false },*/
            { title: getStringFromMultiligualText("Group Name|團隊名字|团队名字", langId), field: "groupName2", editor: groupNameEditor, headerFilter: "input", visible: false, headerFilterPlaceholder: " " },

            { title: getStringFromMultiligualText("Form Id|表格編號|表格编号", langId), field: "formId", headerFilter: true, align: 'right', headerFilterPlaceholder: " ", visible: false },
            { title: getStringFromMultiligualText("Number of Records|記錄數|记录数", langId), field: "total_records", headerFilter: false, sorter: "number", visible: false },
            { title: getStringFromMultiligualText("Created By|由...製作|由...制作", langId), headerFilterPlaceholder: " ", field: "createdBy", headerFilter: true, visible: false },
            { title: getStringFromMultiligualText("Application Id|申請編號|申请编号", langId), field: "applicationID", visible: false },
            { title: getStringFromMultiligualText("Topic Id|主題編號|主题编号", langId), field: "topicId", visible: false },
            { title: getStringFromMultiligualText("Form Slug|形成彈頭|形成弹头", langId) , field: "slug", visible: false },
            { title: getStringFromMultiligualText("Created By|由...製作|由...制作", langId) , field: "created_by", visible: false }
        ];
        $timeout(function () {

            if (type == 1) {
                if (localStorage.getItem("TabTwo")) {
                    $scope.tabulatorConfig.groupByTabTwo = localStorage.getItem("TabTwo");
                }
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabTwo;
                $scope.actionType = 27;
            }
            else if (type == 5) {
                if (localStorage.getItem("TabFive")) {
                    $scope.tabulatorConfig.groupByTabFive = localStorage.getItem("TabFive");
                }
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabFive;
                $scope.actionType = 32;
            }
            else if (type == 2) {

                if (localStorage.getItem("TabOne")) {
                    $scope.tabulatorConfig.groupByTabOne = localStorage.getItem("TabOne");
                }
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabOne;
                $scope.actionType = 28;
            }
            $timeout(function () {
                if ($("#example-table" + type).length) {

                    if ((tabulatorCalender == "" || tabulatorQueue == "") || ($scope.persist_tag != formTag && $scope.persist_tab != type.toString())
                        || ($scope.persist_tag != formTag && $scope.persist_tab == type.toString())
                    )

                        temp = initTabulator('example-table' + type, {
                            groupBy: !DataService.isEmpty($scope.tabulatorConfig.groupBy) ? $scope.tabulatorConfig.groupBy : null,
                            height: "550px",
                            layout: "fitDataStretch",
                            placeholder: "No form found...",
                            responsiveLayout: (actionObj ? actionObj['responsive'] : false),
                            persistentLayout: true,
                            persistenceID: "AllForms" + type,
                            persistenceMode: true,
                            persistence: {
                                sort: true, //persist column sorting
                                filter: true, //persist filter sorting
                                page: true, //persist page
                                columns: true, //persist columns
                            },
                            initialSort: [
                                { column: "lastActivityDate", dir: "desc" }
                            ],
                            footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                            dataLoaded: function (data) {
                                //data - all data loaded into the table                        
                                var count = 0;
                                if (data.length > 0)
                                    count = data[0].totalRecords;
                                $('#example-table' + type + ' .tabulator-footer #no-of-forms').text(getStringFromMultiligualText("Total|全部的|全部的", langId) + ":" + count + getStringFromMultiligualText("Entries|條目|条目", langId));;
                            },
                            initialSort: [
                                { column: "lastActivityDate", dir: "desc" }
                            ],
                            footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                            dataLoaded: function (data) {
                                //data - all data loaded into the table 

                                var count = 0;
                                if (data.length > 0)
                                    count = data[0].totalRecords;
                                $('#example-table' + type + ' .tabulator-footer #no-of-forms').text(getStringFromMultiligualText("Total|全部的|全部的", langId) + ":" + count + getStringFromMultiligualText("Entries|條目|条目", langId));;
                            },
                            columns: $scope.tabulatorHeaders,
                            rowClick: function (e, row) {
                                //e - the click event object
                                //row - row component             
                                $('.form-actions').removeClass('disabled hidden');
                                var role = row.getData().userRole;
                                $scope.formOptionDetails = row.getData();
                                if (role != 1) {
                                    $('.group-actions').removeClass('disabled hidden');
                                } else {
                                    $('.group-actions').addClass('disabled hidden');
                                }
                            },
                            cellEdited: function (cell) {

                                var fromType = "";
                                var input = [];
                                var json = {};
                                var where, columnName = cell.getColumn().getField();
                                var role = cell.getRow().getData().roleName;
                                if (columnName == "formTypeText") {//formType
                                    var formType = $scope.ddlFormType;//parseInt(formTypeId.indexOf(cell.getValue()));
                                    if (formType == undefined) {
                                        cell.restoreOldValue();
                                        alert("User role can't be blank.");
                                        return false;
                                    }
                                    json['formType'] = (formType != undefined ? formType : '');
                                    fromType = (formType != undefined ? formType : '');
                                    where = { 'formId': cell.getRow().getData().formId };
                                }
                                if (columnName == "formStatus") {
                                    var formStatus = parseInt(formStatusId.indexOf(cell.getValue()) + 1);
                                    if (formStatus == undefined) {
                                        cell.restoreOldValue();
                                        alert("User role can't be blank.");
                                        return false;
                                    }
                                    json['status'] = (formStatus != undefined ? formStatus : '');
                                    where = { 'formId': cell.getRow().getData().formId };
                                } if (columnName == "groupName") {
                                    json['groupID'] = (typeof (dllGroup) === 'undefined') ? 0 : dllGroup;
                                    json['status'] = (typeof (cell.getRow().getData().statusText) === 'undefined') ? 0 : cell.getRow().getData().statusText;
                                    json['formType'] = (typeof (cell.getRow().getData().formType) === 'undefined') ? 0 : cell.getRow().getData().formType;
                                    where = { 'formId': cell.getRow().getData().formId };
                                }
                                if (columnName == "formTag" && role == "Super User" && role == "Admin") {
                                    var txt = cell.getValue();
                                    console.log(cell.getValue(), 'fff');
                                    json['field'] = 'substr_check';
                                    json[columnName] = cell.getValue();
                                    var where = { 'formId': cell.getRow().getData().formId, 'app_id': cell.getRow().getData().applicationID };
                                }
                                if (columnName == "formTag" && role != "Super User" && role != "Admin") {
                                    alert("You don't have permission to change this field value!");

                                    return false;
                                }
                                input['data'] = { 'table': 'form', 'update': json, 'where': where };
                                var param = {};
                                param = cell.getRow().getData();
                                if (columnName == "formTypeText") {
                                    param.formType = fromType;
                                }
                                $scope.onUpdateForm(param);
                            },
                            ajaxFiltering: true,
                            ajaxSorting: true,
                            ajaxLoader: true,
                            pagination: "remote",
                            paginationSize: 30,
                            ajaxConfig: "POST",
                            ajaxContentType: "json",
                            ajaxURL: $scope.currentUrl + "/GetFormList",
                            ajaxParams: { action: $scope.actionType, created_by: $scope.userDetail.Id, formTag: formTag },
                            ajaxRequesting: function (url, params) {
                                var called = true;
                                var temp = _.filter(params.filters, function (fltr) {
                                    return typeof fltr.value == "object"
                                });
                                if (!DataService.isEmpty(temp)) {
                                    if (typeof temp[0].value == "object")
                                        called = false;
                                }
                                return called; //abort ajax request
                            },
                            ajaxResponse: function (url, params, response) {
                                setTimeout(function () {
                                    jQuery.curCSS = function (element, prop, val) {
                                        return jQuery(element).css(prop, val);
                                    };
                                    $('.showTooltip').bstooltip();
                                }, 500);
                                return response; //return the tableData property of a response json object
                            },
                        });
                    $scope.filterFieldsList = [];
                    _.each($scope.tabulatorHeaders, function (item) {
                        if (item.field != "rowHandle" && item.field != "subItems" && item.field != "parentActions") {
                            if (item.visible == false) { }
                            else
                                $scope.filterFieldsList.push(item);
                        }
                    });
                }
                if (type == 1 && temp != "") {
                    tabulatorCalender = temp;
                }
                else if (type == 2 && temp != "") {
                    tabulatorQueue = temp;
                }
            }, 150);
            $rootScope.safeApply();
        }, 120);

    };
    var planDetails = function (cell, formatterParams, onRendered) { //plain text value
        //cellFormatterBackgroundColor(cell)
        //console.log(cell.getRow().getData());
        var role = cell.getRow().getData().roleName;
        if (role == "Super User" || role == "Admin") {
            return "<a class='btn btn-warning'> Plan Details </a>";
        }
        else {
            return "N/A";
        }
    };
    $scope.upgradePlan = function (topicId) {
        $scope.allplan = {};
        var param = {};
        param.action = 8;
        $scope.getAllPlan(param);
        var dialog = $ngBootbox.customDialog({
            templateUrl: 'chooseplan.html',
            title: "Update Plan",
            scope: $scope,
            size: "large",
            className: 'modal2Xlarge',
            closeButton: true
        });
    }
    $scope.getAllPlan = function (param) {
        $rootScope.$emit("ShowLoading");
        mainService.ManageSubscriptionModelDetails("ManageSubscriptionModelDetails", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var data = response.data;
                    console.log(data);
                    if (data.length > 0) {
                        $scope.allplan = data;
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    }
    $scope.choosePlan = function (planDetails, ptype) {
        //console.log(planDetails,'my plan');
        //console.log($scope.ptype, 'radio');

        //return false;
        swal({
            title: "Are you sure, you want to choose this plan?",
            text: "Existing Plan will be changed after Successful Process.",
            type: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Proceed Now'
        }).then((result) => {
            if (result.value) {
                $rootScope.$emit("ShowLoading");
                var param = {};
                param.action = 9;
                $scope.selectedPlan = planDetails;
                param.Id = planDetails.Id;
                param.userId = $scope.userDetails.Id;
                if (ptype == "Monthly") {
                    param.subscription_fees = planDetails.PerMonthPrice;
                }
                else if (ptype == "Yearly") {
                    param.subscription_fees = planDetails.PerYearPrice;
                }
                else {
                    param.subscription_fees = 0;
                }
                $timeout(function () {
                    var formData = new FormData();
                    formData.append("USER", "madhvendra009_api2.gmail.com");
                    formData.append("PWD", "79WCDCBJE5YUE26R");
                    formData.append("SIGNATURE", "AFcWxV21C7fd0v3bYYYRCpSSRl31AoZmYBDy.dNhd4Sa2J7R1LUHAP4N");
                    formData.append("VERSION", "123.0");
                    formData.append("PAYMENTREQUEST_0_PAYMENTACTION", "Sale");
                    formData.append("PAYMENTREQUEST_0_AMT", "10");
                    formData.append("RETURNURL", "http://localhost:50892/#/home");//http://localhost:50892/#/orderHistory
                    formData.append("CANCELURL", "http://localhost:50892/#/PayPalCheckout/6/Yearly");
                    formData.append("METHOD", "SetExpressCheckOut");
                    //param.METHOD = "GetExpressCheckoutDetails";
                    $rootScope.$emit("ShowLoading");

                    if (param.subscription_fees != 0) {
                        $state.go("PayPalCheckout", { "planId": param.Id, "paidplan": ptype, topicId: $scope.selectedTopicDetails.topicId }, { reload: true, inherit: false });
                    } else {
                        var orderParam = {};
                        orderParam.action = 1;
                        orderParam.PlanId = $scope.selectedPlan.Id;
                        orderParam.userId = $scope.userDetails.Id;
                        orderParam.amount = planDetails.subscription_fees;
                        orderParam.ack = "success";
                        orderParam.profileStatus = "ActiveProfile";
                        $scope.updateOrderDetails(orderParam);
                    }

                }, 150);
            }
        });
    };
    $scope.changeListTab = function (type, tag, typeName) {
        var formTag = "";
        $scope.Viewtype = type;
        if (!DataService.isEmpty(typeName)) {
            $scope.tabname = "";
            $scope.tabname = typeName;
            loadTab($scope.tabname);
            localStorage.setItem('ActiveTab', $scope.tabname);
        }
        if (tag == "" || tag == undefined || tag == "ALL") {
            formTag = "ALL";
        }
        else if (tag == "NO TAG") {
            formTag = "";
        }
        else {
            formTag = tag;
        }
        localStorage.setItem('tag', tag);
        if (type == 3) {
            $scope.actionType = 20;
            $scope.Selectedfoldertag = tag;
            localStorage.setItem('ActiveTab', "Folders_List");
            //$('.tab-pane.fade').removeClass('show active');
            //$timeout(function () {
            //    if ($scope.tabname == "Folder_list")
            //        $("#pills-list").addClass("show active");
            //    if ($scope.tabname == "Folders_Grid")
            //        $("#pills-apps").addClass("show active");
            //}, 150);
            //localStorage.setItem('ActiveTab', "Folders_List");

        }
        else {
            $scope.actionType = 21;

            $scope.MSelectedfoldertag = tag;
            localStorage.setItem('ActiveTab', "MP_List");
        }
        $scope.tabulatorHeaders = [];
        $scope.tabulatorHeaders = [ //set column definitions for imported table data

            {
                title: getStringFromMultiligualText("Folder Name|文件夾名稱|文件夹名称", langId) , headerFilter: true, width: 160, field: "applicationTitle", formatter: folderLink, variableHeight: true, headerSort: true
            },
            { title: getStringFromMultiligualText("Folder Tags|文件夾標籤|文件夹标签", langId), headerFilter: true, field: "applicationTag", editor: true, width: 150 },
            { title: getStringFromMultiligualText("Template Type|模板類型|模板类型", langId) , field: "publicTemplate", formatter: formTypeText, width: 120, headerFilter: "select", headerSort: false, headerFilterParams: { values: formTypes } },
            { title: getStringFromMultiligualText("Status By|狀態依據|状态依据", langId), field: "statusname", headerFilter: true, visible: false },
            { title: getStringFromMultiligualText("Created By|由...製作|由...制作", langId) , headerFilterPlaceholder: " ", field: "createdBy", headerFilter: true, visible: false },
            { title: getStringFromMultiligualText("Application Id|申請編號|申请编号", langId) , field: "applicationID", visible: false },

        ];
        $timeout(function () {
            if (type == 3) {
                if (localStorage.getItem("TabThree")) {
                    $scope.tabulatorConfig.groupByTabThree = localStorage.getItem("TabThree");
                }
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabThree;
                $scope.actionType = 20;
            } else {
                if (localStorage.getItem("TabFour")) {
                    $scope.tabulatorConfig.groupByTabFour = localStorage.getItem("TabFour");
                }
                $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabFour;
                $scope.actionType = 21;
            }
            //if (localStorage.getItem("TabThree")) {
            //    $scope.tabulatorConfig.groupByTabThree = localStorage.getItem("TabThree");
            //    $scope.tabulatorConfig.groupBy = $scope.tabulatorConfig.groupByTabThree;

            //}
            //&& ($scope.persist_tag != formTag)
            $timeout(function () {
                if ($("#example-table" + type).length) {
                    if ((tabulatorCalender == "" || tabulatorQueue == ""))
                        temp = initTabulator('example-table' + type, {
                            groupBy: !DataService.isEmpty($scope.tabulatorConfig.groupBy) ? $scope.tabulatorConfig.groupBy : null,
                            height: "550px",
                            layout: "fitDataStretch",
                            placeholder: "No form found...",
                            responsiveLayout: (actionObj ? actionObj['responsive'] : false),
                            persistentLayout: true,
                            persistenceID: "AllForms" + type,                           
                            persistenceMode: true,
                            persistence: {
                                sort: false, //persist column sorting
                                filter: false, //persist filter sorting
                                columns: false, //persist columns
                            }, 
                            initialSort: [
                                { column: "applicationTitle", dir: "desc" }
                            ],
                            footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                            dataLoaded: function (data) {
                                //data - all data loaded into the table                        
                                var count = 0;
                                if (data.length > 0)
                                    count = data[0].total_records;
                                $('#example-table' + type + ' .tabulator-footer #no-of-forms').text(getStringFromMultiligualText("Total|全部的|全部的", langId) + ":" + count + getStringFromMultiligualText("Entries|條目|条目", langId));
                            },
                            footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                            dataLoaded: function (data) {
                                //data - all data loaded into the table                        
                                var count = 0;
                                if (data.length > 0)
                                    count = data[0].total_records;
                                $('#example-table' + type + ' .tabulator-footer #no-of-forms').text(getStringFromMultiligualText("Total|全部的|全部的", langId) + ":" + count + getStringFromMultiligualText("Entries|條目|条目", langId));;
                            },
                            columns: $scope.tabulatorHeaders,
                            rowClick: function (e, row) {
                                //e - the click event object
                                //row - row component             
                                $('.form-actions').removeClass('disabled hidden');
                                var role = row.getData().userRole;
                                $scope.formOptionDetails = row.getData();
                                if (role != 1) {
                                    $('.group-actions').removeClass('disabled hidden');
                                } else {
                                    $('.group-actions').addClass('disabled hidden');
                                }
                            },
                            cellEdited: function (cell) {
                                var input = [];
                                var json = {};
                                var where, columnName = cell.getColumn().getField();
                                if (columnName == "formType") {
                                    var formType = parseInt(formTypeId.indexOf(cell.getValue()));
                                    if (formType == undefined) {
                                        cell.restoreOldValue();
                                        alert("User role can't be blank.");
                                        return false;
                                    }
                                    json[columnName] = (formType != undefined ? formType : '');
                                    where = { 'formId': cell.getRow().getData().formId };
                                } if (columnName == "formStatus") {
                                    var formStatus = parseInt(formStatusId.indexOf(cell.getValue()) + 1);
                                    if (formStatus == undefined) {
                                        cell.restoreOldValue();
                                        alert("User role can't be blank.");
                                        return false;
                                    }
                                    json['status'] = (formStatus != undefined ? formStatus : '');
                                    where = { 'formId': cell.getRow().getData().formId };
                                } if (columnName == "groupName") {
                                    json['groupID'] = (typeof (dllGroup) === 'undefined') ? 0 : dllGroup;
                                    where = { 'formId': cell.getRow().getData().formId };
                                }
                                if (columnName == "formTag" && cell.getRow().getData().created_by == "1") {
                                    var txt = cell.getValue();
                                    json['field'] = 'substr_check';
                                    json[columnName] = cell.getValue();
                                    var where = { 'formId': cell.getRow().getData().formId, 'app_id': cell.getRow().getData().applicationID };
                                }
                                if (columnName == "formTag" && cell.getRow().getData().created_by != $scope.userDetail.Id) {
                                    alert("You don't have permission to change this field value!");

                                    return false;
                                }
                                input['data'] = { 'table': 'form', 'update': json, 'where': where };
                                var param = {};
                                param = cell.getRow().getData();
                                $scope.onUpdateForm(param);
                            },
                            ajaxFiltering: true,
                            ajaxSorting: true,
                            ajaxLoader: true,
                            pagination: "remote",
                            paginationSize: 30,
                            ajaxConfig: "POST",
                            ajaxContentType: "json",
                            ajaxURL: $scope.currentUrl + "/ManageApplication",
                            ajaxParams: { action: $scope.actionType, created_by: $scope.userDetail.Id, applicationTag: formTag },
                            ajaxRequesting: function (url, params) {
                                var called = true;
                                var temp = _.filter(params.filters, function (fltr) {
                                    return typeof fltr.value == "object"
                                });
                                if (!DataService.isEmpty(temp)) {
                                    if (typeof temp[0].value == "object")
                                        called = false;
                                }
                                return called; //abort ajax request
                            },
                            ajaxResponse: function (url, params, response) {
                                $rootScope.$emit("HideLoading");
                                return response; //return the tableData property of a response json object
                            },
                        });
                    $scope.filterFieldsList = [];
                    _.each($scope.tabulatorHeaders, function (item) {
                        if (item.field != "rowHandle" && item.field != "subItems" && item.field != "parentActions") {
                            if (item.visible == false) { }
                            else
                                $scope.filterFieldsList.push(item);
                        }
                    });
                }
                //if (type == 1 && temp != "") {
                //    tabulatorCalender = temp;
                //}
                //else if (type == 2 && temp != "") {
                //    tabulatorQueue = temp;
                //}
            }, 150);
        }, 120);
        $rootScope.safeApply();
    };
    $scope.editTopicPop = function (topicId) {
        var param = {};
        param.action = 10;
        param.topicId = topicId;
        $scope.topicdetail = {};
        $scope.TopicCRUD(param);
        $ngBootbox.hideAll();
        $scope.topicedit = {};
        $scope.title = 'Update Topic';
        $ngBootbox.customDialog({
            templateUrl: 'topicupdate.html',
            scope: $scope,

            size: "medium"
            //  buttons: $scope.customDialogButtons
        });

    };
    $scope.updateTopic = function () {
        var param = {};
        param.action = 2;
        param.topicId = $scope.topicdetail.topicId;
        param.topicTitle = $scope.topicdetail.topicTitle;
        param.topicDescription = $scope.topicdetail.topicDescription;
        $scope.TopicCRUD(param);
    };
    $scope.TopicCRUD = function (param) {
        $rootScope.$emit("ShowLoading");
        mainService.manageTopic("ManageTopic", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        if (param.action == 10) {
                            $scope.topicdetail = response.data[0];
                        }
                        else {
                            var exists = {};
                            exists = response.data[0];
                            if (exists.res == 1)
                                notifierService.notifyMessage('success', 'topic', exists.Message);
                            else
                                notifierService.notifyMessage('error', 'topic', exists.Message);
                            $('#form_settingsModalTopic').modal('hide');
                            $ngBootbox.hideAll();
                        }
                    }
                }
                $rootScope.$emit("HideLoading");

            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.$watch('tabname', function (oldVal, newVal) {
        if (oldVal != newVal) {
            //var valdd = newVal;
            //if (newVal == "")
            //    valdd = oldVal;
            //$('.tab-pane.fade').removeClass('show active');
            //$timeout(function () {
            //    if (valdd == "Folder_list")
            //        $("#pills-list").addClass("show active");
            //    if (valdd == "Folders_Grid")
            //        $("#pills-apps").addClass("show active");
            //}, 150);
        }
    });
    $scope.getPlanDetails = function (param) {
        $rootScope.$emit("ShowLoading");
        mainService.ManageSubscriptionModelForTopic("ManageSubscriptionModelForTopic", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var data = response.data;
                    console.log(data, 'plan');
                    if (data.length > 0) {
                        $scope.plandet = data[0];
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    }
    function loadTab(type) {
        $('.tab-pane.fade').removeClass('show active');
        $timeout(function () {
            if (type == "Folders_List")
                $("#pills-list").addClass("show active");
            else if (type == "Folders_Grid")
                $("#pills-apps").addClass("show active");
            else if (type == "MP_Grid")
                $("#pills-marketplace").addClass("show active");
            else if (type == "MP_List")
                $("#pills-Mlist").addClass("show active");
        }, 150);
    }
    $scope.selectFormLanguage = function (languageId) {
        if (localStorage.getItem("globalLang") == null) {
            localStorage.setItem("globalLang", languageId);
            localStorage.setItem("globalLangForm", languageId);
            window.location.reload();
        } else {
            if (localStorage.getItem("globalLang") != null && languageId != localStorage.getItem("globalLang") || languageId != localStorage.getItem("globalLangForm")) {
                localStorage.setItem("globalLang", languageId);
                localStorage.setItem("globalLangForm", languageId);
                window.location.reload();
            }
        }
    };

    $scope.SetLanguage = function () {
        if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
            if (localStorage.getItem("globalLang") == null) {
                localStorage.setItem("globalLang", $scope.importFormSettings.language);
            } else {
                if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                        $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                    } else {
                        $scope.importFormSettings.language = localStorage.getItem("globalLang");
                    }
                }
            }
        } else {

            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
            }
            else {
                $scope.importFormSettings.language = 1;
            }

        }
    };

    $scope.getLanguage = function () {
         
        var param = {};
        param.action = 5;
        param.formId = $scope.currentFormId;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        $rootScope.$emit("ShowLoading");
        mainService.ManageLanguages("ManageLanguages", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    // if ( response.data > 0) {
                    //console.log(response.data, "ldata");
                    $scope.languageList = null;
                    $scope.languageList = response.data;
                    $rootScope.$emit("HideLoading");
                    //}
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };

    $scope.ApplyMultilingualText = function () {
        var langId = '1';
        if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
            langId = localStorage.getItem("globalLangForm");
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }

        }
        else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
            if (langId == '1') {
                $scope.selectedLanguage = 'en';
            }
            else if (langId == '2') {
                $scope.selectedLanguage = 'tc';
            }
            else if (langId == '3') {
                $scope.selectedLanguage = 'ch';
            }
            else {
                $scope.selectedLanguage = 'en';
            }
        }
        else {
            $scope.selectedLanguage = 'en';
        }


        translationService.getTranslation($scope, $scope.selectedLanguage);
        //$scope.ApplyMultilingualText();
    };


    $scope.init();
});
FormGeneratorApp.controller('ModelPopDemoController1', function ($scope, $rootScope, applicationData, $timeout, $http, $location, $window, mainService) {
    $scope.init = function () {
        $scope.topicParam = {};
        $scope.topicList = [];
    }
    $scope.manageTopic = function (param) {
        mainService.manageTopic("ManageTopic", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (param.action == 4) {
                        if (response.data.length > 0) {
                            $scope.topicList = response.data;
                        }
                    } else {
                        if (response.data.length > 0) {
                            var exists = {};
                            exists = response.data[0];
                            var temp = {};
                            temp.topicId = exists.topicId;
                            temp.topicTitle = param.topicTitle;
                            $scope.topicList.push(temp);
                            $timeout(function () {
                                $(".selecttopic").selectpicker("refresh")
                            }, 120);
                            $scope.topicParamForForm.topicId = temp.topicId;
                            if (exists.res == 1)
                                notifierService.notifyMessage('success', 'Topic', exists.Message);
                            else
                                notifierService.notifyMessage('error', 'Topic', exists.Message);
                        }
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    }
    $scope.onTopicSubmit = function () {
        $scope.topicParam.action = 1;
        $scope.manageTopic($scope.topicParam);
    };
});
FormGeneratorApp.controller('ModelPopDemoController', function ($scope, $state, $uibModalInstance, $rootScope, applicationData, $timeout, $http, $location, $window, mainService) {
    $scope.init = function () {
        $scope.applicationData = {};
        if (angular.isDefined(applicationData))
            $scope.applicationData = applicationData;
        $scope.topicParam = {};
        $scope.topicList = [];
        $scope.topicParam.action = 5;
        $scope.topicParam.applicationId = $scope.applicationData.applicationId;
        $timeout(function () {
            $scope.manageTopic($scope.topicParam);
        }, 150);
    };
    $scope.init();
    $scope.manageTopic = function (param) {
        mainService.manageTopic("ManageTopic", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (param.action == 4 || param.action == 5) {
                        if (response.data.length > 0) {
                            $scope.topicList = response.data;
                        }
                    } else {
                        if (response.data.length > 0) {
                            var exists = {};
                            exists = response.data[0];
                            var temp = {};
                            temp.topicId = exists.topicId;
                            temp.topicTitle = param.topicTitle;
                            $scope.topicList.push(temp);
                            $scope.topicParamForForm.topicId = temp.topicId;
                            if (exists.res == 1)
                                notifierService.notifyMessage('success', 'Topic', exists.Message);
                            else
                                notifierService.notifyMessage('error', 'Topic', exists.Message);
                        }
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    }
    $rootScope.$on("updateTopic", function (event, data) {
        if (angular.isDefined(data)) {
            $scope.topicList.push(data);
        }
    });
    $scope.openAddTopic = function () {
        $scope.topicParam = {};
        $rootScope.$emit("newTopic", {});
    };
    $scope.saveFormModel = function () {
        localStorage.setItem("formModel", JSON.stringify($scope.topicParamForForm));
        $('#addTopicModal').modal('hide');
        $(".modal-backdrop").remove();
        $uibModalInstance.close();
        $state.go("form", { "topicId": $scope.topicParamForForm.topicId }, { reload: true, inherit: false });
    }
    $scope.onTopicSubmit = function () {
        $scope.topicParam.action = 1;
        $scope.manageTopic($scope.topicParam);
    };
    $scope.cancel = function () {
        $uibModalInstance.dismiss('cancel');
    };
});
FormGeneratorApp.controller("ModelPopHandlerController", function ($scope, $uibModalInstance) {
    $scope.cancelModal = function () {
        console.log("cancelmodal");
        $uibModalInstance.dismiss('close');
    };
    $scope.ok = function () {
        $uibModalInstance.close('save');
    };
});
FormGeneratorApp.controller('CommonCustomDialogController', function ($scope, $ngBootbox, DataService, notifierService, $rootScope, $state, $rootScope, $timeout, $http, $location, $window, mainService, $filter) {
    $scope.init = function () {
        $scope.applicationData = {};
        $scope.topicParam = {};
        $scope.topicList = [];
        $scope.popUpData = {};
        $scope.applicationCopyTemp = {};
        $timeout(function () {
            Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
            Waves.attach('.flat-buttons', ['waves-button']);
            Waves.init();
            $scope.$emit("loadSpecialAccess", {});
        }, 150);
        $scope.formDetail = {};
        $scope.formDetail.fileData = "";
        $scope.getApplicationList();
        $scope.getFormList();
        $scope.topicList = {};
        $scope.NewAppParam = {};
        $scope.fieldsTypeData = [
            { type: "Type" },
            { required: "Required" },
            { label: "Label" },
            { description: "Help Text" },
            { placeholder: "Placeholder" },
            { access: "Access" },
            { role: "Role" },
            { value: "Value" },
            { values: "Options" },
            { subtype: "Sub Type" },
            { UserField: "User Type" },
            { types: "Types" },
            { multiple: "Multiple Files" },
            { toggle: "Toggle" },
            { inline: "Inline" },
            { other: "Enable Other" },
            { image: "Image" },
            { style: "Style" },
            { reference_form: "Reference To Form" },
            { size: "Size Of Tabulator" },
            { columns: "Columns" },
            { columnHeadings: "Column Headings" },
            { rowHeadings: "Row Headings" },
            { columnInputs: "Column Inputs" },
            { alignment: "Heading Alignment" },
            { justify: "Heading Justification" },
            { label_width: "Heading Width" },
            { width: "Field Width" },
            { column: "Column" },
            { column_width: "Column Width" },
            { background_color: "Background Color" },
            { border: "Border" },
            { border_top: "Border Top" },
            { border_right: "Border Right" },
            { border_bottom: "Border Bottom" },
            { border_left: "Border Left" },
            { border_width: "Border Radius" },
            { maxlength: "Max Length" },
            { Min_Value: "Min Value" },
            { Max_Value: "Max Value" },
            { set_default: "Default Value" },
            { min: "Minimum Value" },
            { max: "Maximum Value" },
            { step: "Step" },
            { rows: "Rows" },
            { number_decimal: "Number of decimals" },
            { Start_Value: "Increment Start Value" },
            { End_Value: "Increment End Value" },
            { Unique_Value: "Unique Value" },
            { Incremental: "Auto Incremental" },
            { column_format: "Display Format" },
            { column_calculation: "Column Calculation" },
            { table_calculation: "Table Calculation" },
            { table_calculation_columns: "Table Columns" },
            { update_operation: "Update Formula" },
            { progress_color: "Colour of progress bar" },
            { prefix: "Prefix" },
            { suffix: "Suffix" },
            { align: "Align" },
            { Lat_Value: "Latitude" },
            { Log_Value: "Longitude" },
            { addRows: "Add Rows" },
            { Hide_show: "Hide" },
            { Display_Only: "Display Only" },
            { Default_Value: "Derived from Form" },
            { Default_Value_Field: "Derived from Field" },
            { Update_Form_Field: "Update Master Field" },
            { Inline_Edit: "Allow inline editing" },
            { List_column1: "List Field Table Layout" },
            { List_column2: "List Field Page Layout" },
            { Referral_Forms: "Referral To Form" },
            { Referral_Form_Fields: "Referral To Field" },
            { default_values: "Pick Default Values" },
            { populate_fields: "Populate other fields" },
            { dependent_field_names: "Dependent field" },
            { multiple_records: "Multiple records" },
            { Display_tab: "Display In Tab" },
            { worksheet: "Worksheet" },
            { XCoordinate: "Worksheet Column" },
            { YCoordinate: "Worksheet Row" },
            { attributeType: "Worksheet Field Type" },
            { className: "Class" },
            { name: "Name" },
            { UserName: "User Name" },
            { table_calculate_column: "Calculate column" }
        ];
        $scope.importFormSettings = {};
        $scope.currentUserFormRole = "";
        $scope.userDetail = mainService.loginDetails();
        if (!DataService.isEmpty($scope.formOptionDetails))
            if (!DataService.isEmpty($scope.formOptionDetails.isAllFormCustomDialog) && $scope.formOptionDetails.isAllFormCustomDialog == true) {
                var paramRoles = {};
                paramRoles.action = 5;
                paramRoles.formId = $scope.formOptionDetails.formId;
                paramRoles.userId = $scope.userDetail.Id;
                paramRoles.created_by = $scope.formOptionDetails.created_by;
                $scope.loadFormRoles(paramRoles);
            }
    };
    $scope.loadFormRoles = function (param) {
        $rootScope.$emit("ShowLoading");
        mainService.ManageFormRoles("ManageFormRoles", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (param.action == 5) {
                        if (response.data.length > 0) {
                            var exists = response.data[0];
                            $scope.currentUserFormRole = exists.role;
                            $timeout(function () {
                                Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
                                Waves.attach('.flat-buttons', ['waves-button']);
                                Waves.init();
                            }, 150);
                        }
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };

    $scope.quickFormCreate = function () {
        var param = {};
        param = $scope.formDetail;
        var dataRedirect = {};
        dataRedirect = $scope.formDetail;
        localStorage.setItem("formModel", JSON.stringify(dataRedirect));
        param.action = 11;
        param.applicationTitle = param.formName;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        param.status = 2;
        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        var exists = {};
                        exists = response.data[0];
                        if (exists.res == 1) {
                            exists.formName = param.formName;
                            localStorage.setItem("formModel", JSON.stringify(exists));
                            notifierService.notifyMessage('success', 'Folder', exists.Message);
                            if ($scope.currentFormType == 0 || $scope.currentFormType == 1)
                                $state.go("form", { "topicId": exists.topicId }, { reload: true, inherit: false });
                            else if ($scope.currentFormType == 2)
                                $state.go("queue", { "topicId": exists.topicId }, { reload: true, inherit: false });
                            else if ($scope.currentFormType == 3)
                                $state.go("form", { "topicId": exists.topicId }, { reload: true, inherit: false });
                        }
                        else
                            notifierService.notifyMessage('error', 'Folder', exists.Message);
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    };

    $scope.quickFormExisting = function () {
        var paramf = {};
        var newparam = {};
        if (DataService.isEmpty($scope.formDetail.formName)) {
            notifierService.notifyMessage('error', 'Fields', "Please fill fields");
            return false;
        }
        paramf = $scope.formDetail;
        paramf.action = 37;
        paramf.formId = $scope.formDetail.formId;
        var param = {};
        param = $scope.formDetail;
        var dataRedirect = {};
        dataRedirect = $scope.formDetail;
        localStorage.setItem("formModel", JSON.stringify(dataRedirect));
        param.action = 15;
        param.formId = $scope.formDetail.formId;
        param.applicationTitle = param.formName;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        param.status = 2;
        $rootScope.$emit("ShowLoading");
        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        var exists = {};
                        exists = response.data[0];
                        if (exists.res == 1) {
                            exists.formName = param.formName;
                            localStorage.setItem("formModel", JSON.stringify(exists));
                            notifierService.notifyMessage('success', 'Folder', exists.Message);
                            if (exists.currentFormType == 0 || exists.currentFormType == 1)
                                $state.go("formEdit", { "formId": exists.formId }, { reload: true, inherit: false });
                            else if (exists.currentFormType == 2)
                                $state.go("queueEdit", { "formId": exists.formId }, { reload: true, inherit: false });
                        }
                        else
                            notifierService.notifyMessage('error', 'Folder', exists.Message);
                    }
                    $rootScope.$emit("HideLoading");
                }
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.quickFormCopy = function () {
        var param = {};
        param = $scope.formDetail;
        var dataRedirect = {};
        dataRedirect = $scope.formDetail;
        localStorage.setItem("formModel", JSON.stringify(dataRedirect));
        param.action = 15;
        param.applicationTitle = param.formName;
        param.formId = $scope.formOptionDetails.formId;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        param.status = 2;
        $rootScope.$emit("ShowLoading");
        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        var exists = {};
                        exists = response.data[0];
                        if (exists.res == 1) {
                            exists.formName = param.formName;
                            localStorage.setItem("formModel", JSON.stringify(exists));
                            notifierService.notifyMessage('success', 'Folder', exists.Message);
                            if (exists.currentFormType == 0 || exists.currentFormType == 1)
                                $state.go("formEdit", { "formId": exists.formId }, { reload: true, inherit: false });
                            else if (exists.currentFormType == 2)
                                $state.go("queueEdit", { "formId": exists.formId }, { reload: true, inherit: false });
                        }
                        else
                            notifierService.notifyMessage('error', 'Folder', exists.Message);
                    }
                    $rootScope.$emit("HideLoading");
                }
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.showNewAppDialog = function () {
        $scope.NewAppParam = {};
        $scope.title = 'Add New Folder';
        $ngBootbox.customDialog({
            templateUrl: 'addNewApplication.html',
            scope: $scope,
            size: "large"
        });
        $timeout(function () {
            Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
            Waves.attach('.flat-buttons', ['waves-button']);
            Waves.init();
        }, 250);
    };
    $scope.submitNewApplication = function () {
        var param = {};
        param = $scope.NewAppParam;
        param.action = 1;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        param.status = 2;
        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        var exists = {};
                        exists = response.data[0];
                        var temp = {};
                        temp.applicationId = exists.applicationId;
                        temp.applicationTitle = $scope.NewAppParam.applicationTitle;
                        console.log(temp);
                        $scope.applicationList.push(temp);
                        $timeout(function () {
                            $('.selectapp').selectpicker({
                                liveSearch: true,
                                container: 'body'
                            });
                            $(".selectapp ").selectpicker("refresh");
                        }, 100);
                        $scope.formDetail.applicationId = temp.applicationId;
                        if (exists.res == 1)
                            notifierService.notifyMessage('success', 'Folder', exists.Message);
                        else
                            notifierService.notifyMessage('error', 'Folder', exists.Message);
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });
    };
    $scope.submitNewTopic = function () {
        if (!DataService.isEmpty($scope.formDetail.applicationId) && $scope.formDetail.applicationId != 0) {
            $scope.topicParam.action = 1;
            $scope.topicParam.max_records = 1000000;
            $scope.topicParam.created_by = $scope.userDetail.Id;
            $scope.topicParam.update_by = $scope.userDetail.Id;
            $scope.topicParam.applicationId = $scope.formDetail.applicationId;
            mainService.manageTopic("ManageTopic", $scope.topicParam)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        if (response.data.length > 0) {
                            var exists = {};
                            exists = response.data[0];
                            var temp = {};
                            temp.topicId = exists.topicId;
                            temp.topicTitle = $scope.topicParam.topicTitle;
                            $scope.topicList.push(temp);
                            $timeout(function () {
                                $scope.formDetail.topicId = "0";
                                $('.selecttopic').selectpicker({
                                    liveSearch: true,
                                    container: 'body'
                                });
                                $(".selecttopic").selectpicker("refresh")
                            }, 100);
                            if (exists.res == 1)
                                notifierService.notifyMessage('success', 'Topic', exists.Message);
                            else
                                notifierService.notifyMessage('error', 'Topic', exists.Message);
                        }
                    }
                    else { $scope.topicList = null; }
                }, function (err) {
                    console.log("some error occured." + err);
                });
        }
        else
            $ngBootbox.alert('Please select an application!')
    };
    $scope.showAddTopicDialog = function () {
        if (!DataService.isEmpty($scope.formDetail.applicationId) && $scope.formDetail.applicationId != 0) {
            $scope.topicParam = {};
            $scope.addTopicTitle = 'Add New Topic',
                $ngBootbox.customDialog({
                    templateUrl: 'addTopic.html',
                    scope: $scope,
                    size: "large"
                });
            $timeout(function () {
                Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
                Waves.attach('.flat-buttons', ['waves-button']);
                Waves.init();
            }, 250);
        }
        else {
            $ngBootbox.alert('Please select an application!')
        }
    };
    $scope.submitAdvanceForm = function () {
        $ngBootbox.hideAll();
        var dataRedirect = {};
        dataRedirect = $scope.formDetail;
        localStorage.setItem("formModel", JSON.stringify(dataRedirect));
        $('#addFormModal').modal('hide');
        $(".modal-backdrop").remove();
        if ($scope.currentFormType == 0 || $scope.currentFormType == 1) {
            if ($scope.currentFormType == 0)
                $state.go("form", { "topicId": $scope.formDetail.topicId, "popup": $scope.currentFormType }, { reload: true, inherit: false });
            else
                $state.go("calenderform", { "topicId": $scope.formDetail.topicId, "popup": $scope.currentFormType }, { reload: true, inherit: false });
        }
        else if ($scope.currentFormType == 2)
            $state.go("queue", { "topicId": $scope.formDetail.topicId }, { reload: true, inherit: false });
    };
    $scope.submitAdvanceFormCopy = function () {
        $ngBootbox.hideAll();
        var dataRedirect = {};
        dataRedirect = $scope.formDetail;
        $rootScope.$emit("ShowLoading");
        var param = {};
        param = $scope.formDetail;
        param.newTopicId = param.topicId;
        param.newApplicationId = param.applicationId;
        param.action = 16;
        param.formId = $scope.formOptionDetails.formId;
        $scope.currentFormType = $scope.formOptionDetails.currentFormType;
        param.applicationTitle = param.formName;
        param.created_by = $scope.userDetail.Id;
        param.updated_by = $scope.userDetail.Id;
        mainService.copyApplication("copyApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (angular.isDefined(response.data)) {
                        var exists = response.data;
                        if (exists.res == 1) {
                            notifierService.notifyMessage('success', 'Copy Form', exists.Message);
                            $ngBootbox.hideAll();
                            if ($scope.currentFormType == 0 || $scope.currentFormType == 1)
                                $state.go("formEdit", { "formId": exists.formId }, { reload: true, inherit: false });
                            else if ($scope.currentFormType == 2)
                                $state.go("queueEdit", { "formId": exists.formId }, { reload: true, inherit: false });
                        }
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.submitExcelForm = function () {
        var dataRedirect = $scope.formDetail;
        $scope.saveFormProperties();
    };
    $scope.saveFormProperties = function () {
        if (!DataService.isEmpty($scope.fieldsTemp)) {
            $rootScope.$emit("ShowLoading");
            $scope.importFormSettings.fields = JSON.stringify($scope.fieldsTemp);
            $scope.importFormSettings.html = JSON.stringify($scope.fieldsTemp);
            $scope.importFormSettings.topicId = $scope.formDetail.topicId;
            $scope.importFormSettings.applicationId = $scope.formDetail.applicationId;
            var param = {};
            param = $scope.importFormSettings;
            param.action = 1;
            $scope.importFormSettings.status = 1;
            $scope.importFormSettings.template = true;
            $scope.importFormSettings.title = $scope.formDetail.formName;
            param.created_by = $scope.userDetail.Id;
            param.update_by = $scope.userDetail.Id;
            param.currentFormType = 0;
            dynamicTableCreation($scope.importFormSettings);
            mainService.manageForm("ManageForm", param)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        if (response.data.length > 0) {
                            notifierService.notifyMessage('success', 'Form Setting', response.data[0].Message);
                            $timeout(function () {
                                if ($scope.currentFormType == 0 || $scope.currentFormType == 1)
                                    $state.go('formEdit', { 'formId': response.data[0].formId }, { reload: true, inherit: false });
                                else if ($scope.currentFormType == 2)
                                    $state.go('queueEdit', { 'formId': response.data[0].formId }, { reload: true, inherit: false });
                                $rootScope.$emit("HideLoading");
                            }, 450);
                        }
                    }
                }, function (err) {
                    $rootScope.$emit("HideLoading");
                    console.log("some error occured." + err);
                });
        } else {
            notifierService.notifyMessage('error', 'Excel File', 'Select Excel file');
        }
    };
    function dynamicTableCreation(dataParam) {
        var paramTable = {};
        paramTable = angular.copy(dataParam);
        paramTable.action = 1;
        paramTable.fields = generateQuery(dataParam);
        mainService.generateForm("GenerateForm", paramTable)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        notifierService.notifyMessage('success', 'Form Table Creations', response.data[0].Message);
                    }
                }
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    }
    function generateQuery(dataFields) {
        var result = "";
        var temp = angular.copy(dataFields);
        if (!DataService.isEmpty(temp.fields)) {
            var pagelist = JSON.parse(temp.fields);
            angular.forEach(pagelist, function (itemPage, keyPage) {
                if (!Array.isArray(itemPage))
                    itemPage = JSON.parse(itemPage);
                angular.forEach(itemPage, function (item, key) {
                    if (item.type != "header" && item.type != "line" && item.type != "button") {
                        if (item.type == "textarea") {
                            if (!DataService.isEmpty(item.name))
                                result += " " + replaceColumn(item.name) + " nvarchar(max) null,"
                            else {
                                result += " " + replaceColumn(item.id) + " nvarchar(max) null,"
                                item.name = item.id;
                            }
                        }
                        else {
                            if (!DataService.isEmpty(item.name))
                                result += " " + replaceColumn(item.name) + " nvarchar(500) null,"
                            else {
                                result += " " + replaceColumn(item.id) + " nvarchar(500) null,"
                                item.name = item.id;
                            }
                        }
                    }
                });
            });
        }
        return result;
    }

    $scope.changeAppddl = function (applicationId) {
        var appData = {};
        appData.action = 5;
        $scope.formDetail.topicId = "0";
        appData.applicationId = applicationId;
        $scope.getTopicList(appData);
    };
    $scope.getApplicationList = function () {
        var param = {};
        param.action = 18;
        param.created_by = $scope.userDetail.Id;
        $rootScope.$emit("ShowLoading");
        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.applicationList = response.data;
                    $scope.applicationList = $filter('orderBy')($scope.applicationList, 'applicationTitle', false);
                    $scope.formDetail.applicationId = "0";
                    $scope.formDetail.topicId = "0";
                    $timeout(function () {
                        $scope.formDetail.topicId = "0";
                        $('.selectapp').selectpicker({
                            liveSearch: true,
                            container: 'body'
                        });
                        $(".selectapp ").selectpicker("refresh");
                    }, 100);
                    $rootScope.safeApply();
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.getFormList = function () {
        var param = {};
        param.action = 36;
        mainService.manageForm("ManageForm", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.formList = response.data;
                    $scope.formList = $filter('orderBy')($scope.formList, 'title', false);
                    $timeout(function () {
                        $('.selectform').selectpicker({
                            liveSearch: true,
                            container: 'body'
                        });
                        $(".selectform").selectpicker("refresh")
                    }, 100);
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };

    $scope.getTopicList = function (appData) {
        $rootScope.$emit("ShowLoading");
        mainService.manageTopic("ManageTopic", appData)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.topicList = response.data;
                    $scope.topicList = $filter('orderBy')($scope.topicList, 'topicTitle', false);
                    $timeout(function () {
                        $scope.formDetail.topicId = "0";
                        $('.selecttopic').selectpicker({
                            liveSearch: true,
                            container: 'body'
                        });
                        $(".selecttopic").selectpicker("refresh")
                    }, 100);
                    $rootScope.safeApply();
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.fileChange = function (element) {
        $scope.fileData = element.files[0];
        var fd = new FormData();
        fd.append('file', $scope.fileData);
        var reqType = "form";
        var uid = $scope.userDetail.uid;
        var userId = $scope.userDetail.Id;
        var appIdParam = "";
        var appTitleParam = "";
        var formIdParam = "";
        var formTitleParam = "";
        $rootScope.$emit("ShowLoading");
        mainService.uploadFile("UploadDataFile", fd, reqType, uid, appIdParam, appTitleParam, formIdParam, formTitleParam, true, userId)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (angular.isDefined(response.data)) {
                        if (angular.isDefined(response.data[0])) {
                            $scope.fieldsListTemp = [];
                            $scope.fieldsListMain = [];
                            $scope.fieldsTemp = response.data;
                            $scope.fieldsListTemp = [];
                            $scope.fieldsListTempFull = [];
                            var Column_Name = "";
                            var isBasicSettingsExcel = _.filter($scope.fieldsTemp, function (item) {
                                return item.Basic_Settings != null
                            });
                            var newCopy = angular.copy($scope.fieldsTemp);
                            if (!DataService.isEmpty(isBasicSettingsExcel)) {
                                _.map($scope.fieldsTemp, function (pagesData, key) {
                                    if (!DataService.isEmpty(pagesData.Column_Name)) {
                                        $scope.fieldsListTempFull.push($scope.fieldsListTemp[Column_Name])
                                        Column_Name = pagesData.Column_Name;
                                        $scope.fieldsListTemp[Column_Name] = []
                                        var obj = {};
                                        obj["name"] = Column_Name;
                                        $scope.fieldsListTemp[Column_Name].push(obj);
                                        var obj = {};
                                        obj["id"] = Column_Name;
                                        $scope.fieldsListTemp[Column_Name].push(obj);
                                        var obj = {};
                                        obj["label"] = pagesData.Label;
                                        $scope.fieldsListTemp[Column_Name].push(obj);
                                        var obj = {};
                                        obj["required"] = pagesData.Required;
                                        $scope.fieldsListTemp[Column_Name].push(obj);
                                    }
                                    if (!DataService.isEmpty(pagesData.Advanced_Settings) || !DataService.isEmpty(pagesData.Basic_Settings) || !DataService.isEmpty(pagesData.Format_Settings) || !DataService.isEmpty(pagesData.More_Settings)) {
                                        if (!DataService.isEmpty(pagesData.Basic_Settings)) {
                                            var temp = pagesData.Basic_Settings;
                                            temp = temp.split('=');
                                            if (temp.length > 0) {
                                                var obj = {};
                                                var keySettings = temp[0].trim();
                                                var tempFilter = _.filter($scope.fieldsTypeData, function (fval, fkey) {
                                                    return _.values(fval)[0] == keySettings;
                                                });
                                                obj[_.keys(tempFilter[0])] = temp[1].trim();
                                                $scope.fieldsListTemp[Column_Name].push(obj);
                                            }
                                        }
                                        if (!DataService.isEmpty(pagesData.Advanced_Settings)) {
                                            var temp = pagesData.Advanced_Settings;
                                            temp = temp.split('=');
                                            if (temp.length > 0) {
                                                var obj = {};
                                                var keySettings = temp[0].trim();
                                                var tempFilter = _.filter($scope.fieldsTypeData, function (fval, fkey) {
                                                    return _.values(fval)[0] == keySettings;
                                                });
                                                obj[_.keys(tempFilter[0])] = temp[1].trim();
                                                $scope.fieldsListTemp[Column_Name].push(obj);
                                            }
                                        }
                                        if (!DataService.isEmpty(pagesData.Format_Settings)) {
                                            var temp = pagesData.Format_Settings;
                                            temp = temp.split('=');
                                            if (temp.length > 0) {
                                                var obj = {};
                                                var keySettings = temp[0].trim();
                                                var tempFilter = _.filter($scope.fieldsTypeData, function (fval, fkey) {
                                                    return _.values(fval)[0] == keySettings;
                                                });
                                                obj[_.keys(tempFilter[0])] = temp[1].trim();
                                                $scope.fieldsListTemp[Column_Name].push(obj);
                                            }
                                        }
                                        if (!DataService.isEmpty(pagesData.More_Settings)) {
                                            var temp = pagesData.More_Settings;
                                            temp = temp.split('=');
                                            if (temp.length > 0) {
                                                var obj = {};
                                                var keySettings = temp[0].trim();
                                                var tempFilter = _.filter($scope.fieldsTypeData, function (fval, fkey) {
                                                    return _.values(fval)[0] == keySettings;
                                                });
                                                obj[_.keys(tempFilter[0])] = temp[1].trim();
                                                $scope.fieldsListTemp[Column_Name].push(obj);
                                            }
                                        }
                                    }
                                });
                                var temp = {};
                                $scope.fieldsListTempNew = [];
                                $scope.fieldsListTempFull = _.filter($scope.fieldsListTempFull, function (item) {
                                    return item != undefined;
                                });
                                _.each($scope.fieldsListTempFull, function (newCopy1, keyTable) {
                                    var controls = "{ "
                                    var obj = {};
                                    _.each(newCopy1, function (item, key) {
                                        var rekey = _.keys(item)[0];
                                        if (rekey == "required") {
                                            var val1 = _.values(item)[0];
                                            if (!DataService.isEmpty(val1))
                                                obj[rekey] = val1.toLocaleLowerCase() == "false" ? false : true;
                                        }
                                        else {
                                            obj[rekey] = _.values(item)[0];
                                        }
                                    });
                                    $scope.fieldsListTempNew.push(obj);
                                });
                                temp["Page 1"] = angular.copy($scope.fieldsListTempNew);
                                $scope.fieldsTemp = angular.copy(temp);
                            } else {
                                _.each(newCopy, function (newCopy1, keyTable) {
                                    var controls = "{ "
                                    var obj = {};
                                    _.each(newCopy1, function (item, key) {
                                        var temp = _.filter($scope.fieldsTypeData, function (fval, fkey) {
                                            return _.values(fval)[0] == key;
                                        });
                                        if (!DataService.isEmpty(temp)) {
                                            if (!DataService.isEmpty(item)) {
                                                if (key == "Options") {
                                                    if (!Array.isArray(item))
                                                        item = JSON.parse(item);
                                                }
                                                var rekey = _.keys(temp[0]);
                                                if (rekey == "required") {
                                                    var val1 = item;
                                                    val1 = val1.toLocaleLowerCase() == "false" ? false : true;
                                                    item = val1;
                                                }
                                                obj[rekey] = item;
                                            }
                                        }
                                        if ("Column_Name" == key) {
                                            obj["name"] = item;
                                            obj["id"] = item;
                                        }
                                        if ("Sub_Type" == key) {
                                            obj["subtype"] = item;
                                        }
                                    });
                                    $scope.fieldsListTemp.push(obj);
                                });
                                var temp = {};
                                temp["Page 1"] = angular.copy($scope.fieldsListTemp);
                                $scope.fieldsTemp = angular.copy(temp);
                            }
                        }
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    }
    $rootScope.$on("openCustonDialog", function (event, data, type) {
        console.log(data);
    });
    $scope.test = function () {
        notifierService.notifyMessage('error', 'CUstom', 'CUstom');
    };
    $scope.deleteTopic = function () {
        swal({
            title: 'Are you sure want to delete this topic?',
            text: "It will automatically delete all related forms.",
            type: 'question',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, delete it',
            position: 'top'
        }).then((result) => {
            if (result.value) {
                commonManageDeletion(4);
            }
        });
    };
    $scope.deleteForm = function () {
        swal({
            title: 'Are you sure want to delete this form?',
            text: "It will automatically delete all related informations.",
            type: 'question',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, delete it',
            position: 'top'
        }).then((result) => {
            if (result.value) {
                //FormDeletion(6)
                commonManageDeletion(3);
            }
        });
    };
    $scope.clearRecords = function () {
        $ngBootbox.confirm('Are you sure you want to delete Records?')
            .then(function () {
                commonManageDeletion(2);
            }, function () {
                console.log('Confirm dismissed!');
            });
    };

    function commonManageDeletion(action) {
        $rootScope.$emit("ShowLoading");
        var param = {};
        param = $scope.formOptionDetails;
        param.action = action;
        param.created_by = $scope.userDetail.Id;
        param.updated_by = $scope.userDetail.Id;
        mainService.manageDeletion("ManageDeletion", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (angular.isDefined(response.data)) {
                        var exists = response.data;
                        console.log(exists, "result");
                        if (exists.res == 1) {
                            notifierService.notifyMessage('success', 'Deleted Records', exists.Message);
                            //$ngBootbox.hideAll();
                            //$state.reload();

                            setTimeout(function () {

                                swal({
                                    title: "This form's topic is attached only one form Do you want to delete topic Too?",
                                    text: "Note It will automatically delete all topic related forms.",
                                    type: 'question',
                                    showCancelButton: true,
                                    confirmButtonColor: '#3085d6',
                                    cancelButtonColor: '#d33',
                                    confirmButtonText: 'Yes, delete it',
                                    position: 'top'
                                }).then((result) => {
                                    if (result.value) {
                                        TopicDeletion(4);
                                    }
                                    else {
                                        $ngBootbox.hideAll();
                                        $state.reload();
                                    }
                                });

                            }, 800);



                        }
                        if (exists.res == 2 && action == "3") {
                            notifierService.notifyMessage('success', 'Deleted Records', exists.Message);
                            $ngBootbox.hideAll();
                            $state.reload();

                            setTimeout(function () {

                                swal({
                                    title: "This form's topic is attached to many forms Do you want to delete topic Too?",
                                    text: "Note It will automatically delete all topic related forms.",
                                    type: 'question',
                                    showCancelButton: true,
                                    confirmButtonColor: '#3085d6',
                                    cancelButtonColor: '#d33',
                                    confirmButtonText: 'Yes, delete it',
                                    position: 'top'
                                }).then((result) => {
                                    if (result.value) {
                                        TopicDeletion(4);
                                    }
                                });



                            }, 800);





                        }

                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };



    //function FormDeletion(action) {
    //    $rootScope.$emit("ShowLoading");
    //    var param = {};
    //    param = $scope.formOptionDetails;
    //    param.action = action;
    //    param.created_by = $scope.userDetail.Id;
    //    param.updated_by = $scope.userDetail.Id;
    //    mainService.manageDeletion("ManageDeletion", param)
    //        .then(function (response) {
    //            if (response.data != null && angular.isDefined(response.data)) {
    //                if (angular.isDefined(response.data)) {
    //                    var exists = response.data;
    //                    console.log(exists, "result");
    //                    if (exists.res == 1) {
    //                        swal({
    //                            title: 'This topic is attached to multiple forms Do you want to delete topic Too????',
    //                            text: "Note It will automatically delete all topic related forms.",
    //                            type: 'question',
    //                            showCancelButton: true,
    //                            confirmButtonColor: '#3085d6',
    //                            cancelButtonColor: '#d33',
    //                            confirmButtonText: 'Yes',                               
    //                            cancelButtonText: 'No',
    //                            position: 'top'
    //                        }).then((result) => {
    //                            if (result.value) {
    //                                //topic delete function
    //                                alert("delete topic too");
    //                            }
    //                            else {
    //                                alert("Only form delete");
    //                            }
    //                        });
    //                    }
    //                    if (exists.res == 2 && action == "3") {

    //                        swal({
    //                            title: 'Do you want to delete topic Too?',
    //                            text: "Note It will automatically delete all topic related forms.",
    //                            type: 'question',
    //                            showCancelButton: true,
    //                            confirmButtonColor: '#3085d6',
    //                            cancelButtonColor: '#d33',
    //                            confirmButtonText: 'Yes, delete it',
    //                            position: 'top'
    //                        }).then((result) => {
    //                            if (result.value) {
    //                                //topic delete function
    //                                alert("delete topic too");
    //                            }
    //                            else {
    //                                alert("Only form delete");
    //                            }
    //                        });

    //                    }

    //                }
    //            }
    //            $rootScope.$emit("HideLoading");
    //        }, function (err) {
    //            $rootScope.$emit("HideLoading");
    //            console.log("some error occured." + err);
    //        });
    //};

    function TopicDeletion(action) {
        $rootScope.$emit("ShowLoading");
        var param = {};
        param = $scope.formOptionDetails;
        param.action = action;
        param.created_by = $scope.userDetail.Id;
        param.updated_by = $scope.userDetail.Id;
        param.DeleteTopic = "True";
        mainService.manageDeletion("ManageDeletion", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (angular.isDefined(response.data)) {
                        var exists = response.data;
                        if (exists.res == 1) {
                            notifierService.notifyMessage('success', 'Deleted Records', exists.Message);
                            $ngBootbox.hideAll();
                            $state.reload();
                        }
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };


    var dialog = '';
    $scope.copyApplication = function (method) {
        $scope.applicationId = $scope.formOptionDetails.applicationId;
        if (method === "copy-application") {
            dialog = $ngBootbox.customDialog({
                templateUrl: 'copyApplication.html',
                scope: $scope,
                title: 'Copy Folder',
                size: "large"
            });
            $timeout(function () {
                Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
                Waves.attach('.flat-buttons', ['waves-button']);
                Waves.init();
            }, 250);
        }
        return false;
    };

    $scope.copyFormDetail = function (formdetails) {
        $scope.currentFormType = formdetails.currentFormType;
        $ngBootbox.hideAll();
        $ngBootbox.customDialog({
            templateUrl: 'advanceQuickAddFormsCopy.html',
            scope: $scope,
            size: "large"
        });
        $timeout(function () {
            Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
            Waves.attach('.flat-buttons', ['waves-button']);
            Waves.init();
        }, 250);
    };
    $scope.editTopic = function () {
        localStorage.setItem("editTopic", $scope.formOptionDetails.formId);
    };
    $scope.copyApplicationFunc = function () {
        $rootScope.$emit("ShowLoading");
        var param = {};
        param = $scope.applicationCopyTemp;
        param.action = 11;
        param.created_by = $scope.userDetail.Id;
        param.updated_by = $scope.userDetail.Id;
        param.applicationId = $scope.applicationId;
        mainService.copyApplication("copyApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (angular.isDefined(response.data)) {
                        var exists = response.data;
                        if (exists.res == 1) {
                            notifierService.notifyMessage('success', 'Copy Folder', exists.Message);
                            $ngBootbox.hideAll();
                        }
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.closeNOw = function () {
        $ngBootbox.hideAll();
    };

    $scope.openCalenderEntryPage = function (formid) {
        $rootScope.$emit("ShowLoading");
        var param = {};
        param.formId = formid;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        param.action = 4;
        mainService.manageForm("ManageForm", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    var formDataTemp = response.data[0];
                    $scope.formDetailsDataInfo = formDataTemp;
                    var formList = "";
                    var formlistIds = [];
                    var list = [];
                    if ($scope.formDetailsDataInfo.calenderSettingsList.length > 0) {
                        var temp = _.filter($scope.formDetailsDataInfo.calenderSettingsList, function (item) {
                            return item.resourceForm != 0 && !DataService.isEmpty(item.resourceForm)
                        });
                        _.each(temp, function (item) {
                            list.push(item.resourceForm);
                            formlistIds.push(0);
                        });
                        formList = list.join(',');
                        formlistIds = formlistIds.join(',');
                    }
                    $state.go("saveFormEventData", {
                        "formId": param.formId, "popup": 1, "customForms": formList, "customFormIds": formlistIds
                    });
                    $rootScope.$emit("HideLoading");
                }
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });



    };

    $scope.init();
});
FormGeneratorApp.controller('CreateNewFormsFromStrachController', function ($scope, $ngBootbox, DataService, notifierService, $rootScope, $state, $rootScope, $timeout, $http, $location, $window, mainService, $filter, translationService) {
    $scope.init = function () {
    };
    $scope.quickFormCreate = function () {
        var param = {};
        param = $scope.formDetail;
        var dataRedirect = {};
        dataRedirect = $scope.formDetail;
        localStorage.setItem("formModel", JSON.stringify(dataRedirect));
        param.action = 11;
        param.applicationTitle = param.formName;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        param.status = 2;
        $scope.importFormSettings = { language: 1 };
        $scope.getLanguage();        
        $scope.ApplyMultilingualText();

        mainService.manageApplication("ManageApplication", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (response.data.length > 0) {
                        var exists = {};
                        exists = response.data[0];
                        if (exists.res == 1) {
                            exists.formName = param.formName;
                            localStorage.setItem("formModel", JSON.stringify(exists));
                            notifierService.notifyMessage('success', 'Folder', exists.Message);
                            if ($scope.currentFormType == 0 || $scope.currentFormType == 1)
                                $state.go("form", { "topicId": exists.topicId }, { reload: true, inherit: false });
                            else if ($scope.currentFormType == 2)
                                $state.go("queue", { "topicId": exists.topicId }, { reload: true, inherit: false });
                            else if ($scope.currentFormType == 3)
                                $state.go("form", { "topicId": exists.topicId }, { reload: true, inherit: false });
                        }
                        else
                            notifierService.notifyMessage('error', 'Folder', exists.Message);
                    }
                }
            }, function (err) {
                console.log("some error occured." + err);
            });


        $scope.getLanguage = function () {
            var param = {};
            param.action = 5;
            param.formId = $scope.currentFormId;
            param.created_by = $scope.userDetail.Id;
            param.update_by = $scope.userDetail.Id;
            $rootScope.$emit("ShowLoading");
            mainService.ManageLanguages("ManageLanguages", param)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        // if ( response.data > 0) {
                        console.log(response.data, "ldata");
                        $scope.languageList = response.data;
                        $rootScope.$emit("HideLoading");
                        //}
                    }
                    $rootScope.$emit("HideLoading");
                }, function (err) {
                    $rootScope.$emit("HideLoading");
                    console.log("some error occured." + err);
                });
        };

        $scope.ApplyMultilingualText = function () {
             
            var langId = '1';
            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                langId = localStorage.getItem("globalLangForm");
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }

            }
            else if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                if (langId == '1') {
                    $scope.selectedLanguage = 'en';
                }
                else if (langId == '2') {
                    $scope.selectedLanguage = 'tc';
                }
                else if (langId == '3') {
                    $scope.selectedLanguage = 'ch';
                }
                else {
                    $scope.selectedLanguage = 'en';
                }
            }
            else {
                $scope.selectedLanguage = 'en';
            }


            translationService.getTranslation($scope, $scope.selectedLanguage);
            //$scope.ApplyMultilingualText();
        };



        if (!DataService.isEmpty($scope.importFormSettings.language) && $scope.importFormSettings.language != null) {
            if (localStorage.getItem("globalLang") == null) {
                localStorage.setItem("globalLang", $scope.importFormSettings.language);
            } else {
                if (localStorage.getItem("globalLang") != null && localStorage.getItem("globalLang") != 'null') {
                    if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                        $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
                    } else {
                        $scope.importFormSettings.language = localStorage.getItem("globalLang");
                    }
                }
            }
        } else {

            if (localStorage.getItem("globalLangForm") != null && localStorage.getItem("globalLangForm") != 'null') {
                $scope.importFormSettings.language = localStorage.getItem("globalLangForm");
            }
            else {
                $scope.importFormSettings.language = 1;
            }

        }

    };
    $scope.init();
});
FormGeneratorApp.controller('CreateNewFormsController', function ($scope, $ngBootbox, DataService, notifierService, $rootScope, $state, $rootScope, $timeout, $http, $location, $window, mainService, $filter) {
    $scope.init = function () {
        $scope.applicationData = {};
        $scope.topicParam = {};
        $scope.topicList = [];
        $scope.popUpData = {};
        $scope.applicationCopyTemp = {};
        $timeout(function () {
            Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
            Waves.attach('.flat-buttons', ['waves-button']);
            Waves.init();
            $scope.$emit("loadSpecialAccess", {});
        }, 150);
        $scope.formDetail = {};
        $scope.formDetail.fileData = "";
        $scope.topicList = {};
        $scope.NewAppParam = {};
        $scope.importFormSettings = {};
        $scope.currentUserFormRole = "";
        $scope.userDetail = mainService.loginDetails();
        if (!DataService.isEmpty($scope.formOptionDetails))
            if (!DataService.isEmpty($scope.formOptionDetails.isAllFormCustomDialog) && $scope.formOptionDetails.isAllFormCustomDialog == true) {
                var paramRoles = {};
                paramRoles.action = 5;
                paramRoles.formId = $scope.formOptionDetails.formId;
                paramRoles.userId = $scope.userDetail.Id;
                paramRoles.created_by = $scope.formOptionDetails.created_by;
                $scope.loadFormRoles(paramRoles);
            }
    };
    $scope.loadFormRoles = function (param) {
        $rootScope.$emit("ShowLoading");
        mainService.ManageFormRoles("ManageFormRoles", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (param.action == 5) {
                        if (response.data.length > 0) {
                            var exists = response.data[0];
                            $scope.currentUserFormRole = exists.role;
                            $timeout(function () {
                                Waves.attach('.float-buttons', ['waves-button', 'waves-float']);
                                Waves.attach('.flat-buttons', ['waves-button']);
                                Waves.init();
                            }, 150);
                        }
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
});
FormGeneratorApp.controller('CreateMenuDialogController', function ($scope, $ngBootbox, DataService, notifierService, $rootScope, $state, $rootScope, $timeout, $http, $location, $window, mainService, $filter) {
    $scope.init = function () {
        $scope.menuDetail = {};
        $scope.menuDetail.fileData = "";
        $scope.menuDetail.createMenuType = 1;
        $scope.getMenuList();
        $scope.menumasterParam = {};
    };
    $scope.mType = function (type) {
        $scope.menuDetail.createMenuType = type;
        $scope.getMenuList();
    }
    $scope.getMenuList = function () {
        var param = {};
        if ($scope.menuDetail.createMenuType == 1) {
            param.action = 6;
            param.created_by = $scope.userDetail.Id;
            param.updated_by = $scope.userDetail.Id;
            param.userId = $scope.userDetail.Id;
        }
        if ($scope.menuDetail.createMenuType == 2) {
            param.action = 8;
        }
        if ($scope.menuDetail.createMenuType == 3) {
            return false;
        }
        if ($scope.menuDetail.createMenuType == 4) {
            param.action = 7;
        }
        $rootScope.$emit("ShowLoading");
        mainService.manageMenuMaster("ManageMenuMaster", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    $scope.menuList = response.data;
                    $scope.menuList = $filter('orderBy')($scope.menuList, 'menuName', false);
                    $timeout(function () {
                        $('.selectmenu').selectpicker({
                            liveSearch: true,
                            container: 'body'
                        });
                        $(".selectmenu ").selectpicker("refresh")
                    }, 100);
                    $rootScope.safeApply();
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    };
    $scope.createnewmenu = function (type) {
        $scope.menumasterParam.created_by = $scope.userDetail.Id;
        $scope.menumasterParam.updated_by = $scope.userDetail.Id;
        $scope.menumasterParam.userId = $scope.userDetail.Id;
        if (type == 3) {
            $scope.menumasterParam.menuId = 0;  // set groupId==0 in case of create 
            $scope.menumasterParam.action = 1;
            $scope.menumasterParam.menuName = $scope.menuDetail.menuName;
        } else {
            $scope.menumasterParam.action = 9;
            $scope.menumasterParam.menuId = $scope.menuDetail.menuId;
            $scope.menumasterParam.menuName = $scope.menuDetail.menuName;
        }
        $scope.menumasterParam.created_by = $scope.userDetail.Id;
        $scope.menumasterParam.updated_by = $scope.userDetail.Id;
        $scope.menumasterParam.userId = $scope.userDetail.Id;
        $scope.manageMenu($scope.menumasterParam);
    }
    $scope.manageMenu = function (menumasterParam) {
        var param = {};
        param = menumasterParam;
        $rootScope.$emit("ShowLoading");
        mainService.manageMenuMaster("ManageMenuMaster", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (param.action == 9 || param.action == 1) {
                        var exists = response.data[0];
                        if (exists.res == 1) {
                            notifierService.notifyMessage('success', 'Menu  created ', exists.Message);
                            $state.go("updateMenu", { "menuId": exists.menuId }, { reload: true, inherit: false });
                        }
                        else
                            notifierService.notifyMessage('error', 'failed', exists.Message);
                    }
                }
                $rootScope.$emit("HideLoading");
            }, function (err) {
                $rootScope.$emit("HideLoading");
                console.log("some error occured." + err);
            });
    }
    $scope.upload = function (id) {
        var element = document.getElementById(id).files;
        if (angular.isDefined(element)) {
            var fileData = element;
            var fd = new FormData();
            var reqTypeParam = "menus";
            var uid = $scope.userDetail.uid;
            var userId = $scope.userDetail.Id;
            fd.append('file', fileData[0], fileData[0].name);
            fd.append('reqType', reqTypeParam);
            fd.append('uid', uid);
            mainService.uploadFile("UploadFile", fd, reqTypeParam, uid, "", "", "", "", false, userId)
                .then(function (response) {
                    if (response.data != null && angular.isDefined(response.data)) {
                        if (angular.isDefined(response.data)) {
                            $("input:hidden[name=" + id + "]").attr('value', "");
                            if (response.data.code == 200) {
                                $("input:hidden[name=" + id + "]").attr('value', response.data.fileUrl);
                            } else {
                                notifierService.notifySweetAlertMessage('error', 'File', response.data.message);
                            }
                            $rootScope.$emit("HideLoading");
                        }
                    }
                }
                    ,
                    function (err) {
                        console.log("some error occured." + err);
                        $rootScope.$emit("HideLoading");
                    });
        }
    }

    $scope.getGroups = function () {
        var param = {};
        param.action = 4;
        param.userId = $scope.userDetail.Id;
        param.created_by = $scope.userDetail.Id;
        param.update_by = $scope.userDetail.Id;
        mainService.manageGroups("ManageGroups", param)
            .then(function (response) {
                if (response.data != null && angular.isDefined(response.data)) {
                    if (param.action == 4) {
                        if (response.data.length > 0) {
                            $scope.groupList = response.data;
                            $scope.groupList = $filter('orderBy')($scope.groupList, 'groupName', false);
                            $timeout(function () {
                                $('.selectgroup').selectpicker({
                                    liveSearch: true,
                                    container: 'body'
                                });
                                $(".selectgroup ").selectpicker("refresh")
                            }, 100);
                        }
                    }
                }
            });
    };
    $scope.init();
});
FormGeneratorApp.filter('to_trustedControl', ['$sce', function ($sce) {
    return function (text) {
        return $sce.trustAsHtml(text);
    };
}]);





