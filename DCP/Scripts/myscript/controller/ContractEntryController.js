(function () {
    'use strict';
    FormGeneratorApp.controller('ContractEntryController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {


        

        
        $scope.insertRecordsIntoOneManyCustom = function () {
            //var temp = {};
            //temp.formId = formId;
            //temp.fieldName = fieldName;
            //temp.formGroupKey = angular.copy(localStorage.getItem("formGroupKey" + $scope.currentFormId));
            //temp.MasterFormID = $scope.currentFormId;
            //$scope.strReferenceForm = formId;
            //localStorage.setItem("insertReferrence", JSON.stringify(temp));
            //var freshEntryformGroupKeyTemp = create_UUID();
            //localStorage.setItem("formGroupKey" + formId, freshEntryformGroupKeyTemp);

            //$scope.entryPage(formId, false, $scope.freshEntryformGroupKey, fieldName, false, true, '', '&refField=Contract_Id&refValue=' + $stateParams.Id);
            //alert('Hello');


            var tblItemModel = document.getElementById('tblItemModel');
            var tbltemplateModal = document.getElementById('tbltemplateModal');

            var myModal = bootstrap.Modal.getInstance(tbltemplateModal);

            tblItemModel.addEventListener('show.bs.modal', function (event) {
                myModal.toggle();
            });
            tblItemModel.addEventListener('hide.bs.modal', function (event) {
                myModal.toggle();
            });

            $scope.BindQuotationList();
         
        };
        $scope.AddQuotationtemp = function (id) {
            var data = { TemplateId: id, ContractId: $scope.rowId };
            $rootScope.$emit("ShowLoading");
            adminService.postAsync("Admin/AddContractQuotatationItems", data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (result.Status) {
                    notifierService.notifyMessage('success', 'Contract Quotation', result.Message);

                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

                $scope.RebindItemList();

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
                $scope.RebindItemList();
            });
        }


        $scope.RebindItemList = function () {

            var param = {};
            param.action = 4;
            var fieldName = "Tabulator_Contract_Quotation";
            param.fieldName = fieldName;
            param.tabularId = "formGeneratorTabulator" + fieldName;


            param.formGroupKey = angular.copy(localStorage.getItem("formGroupKey" + $scope.currentFormId));


            param.formId = 0;
            var listAllFields = [];
            angular.forEach($scope.formFields, function (pageData, pageKey) {
                angular.forEach(pageData, function (item, key) {
                    listAllFields.push(item);
                });
            });


            var tabularId = param.fieldName;
            var exists = _.findWhere(listAllFields, { name: tabularId });
            if (!DataService.isEmpty(exists)) {
                param.formId = exists.reference_form;
                fieldName = tabularId;
            }
            param.formGroupKeyTemp = angular.copy(param.formGroupKey);
            param.isFormGroupKey = true;
            $scope.bindOneToManyControl(param, param.tabularId, fieldName);

            var tbltemplateModal = document.getElementById('tbltemplateModal');

            var myModal = bootstrap.Modal.getInstance(tbltemplateModal);
            myModal.hide();
        }


        $scope.QuatationList = [];
        $scope.QuatationItemsList = [];
        $scope.TermsConditionList = [];

        $scope.BindQuotationList = function () {
            $rootScope.$emit("ShowLoading");
            var data = { action: 32, formid: 208501 };
            $scope.QuatationList = [];
            adminService.postAsync('FormAPI/GetFormRecordList', data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (Array.isArray(result.data)) {
                    $scope.QuatationList = result.data;
                } else {
                    $scope.QuatationList = [];
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error'); 
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.BindQuotationItemList = function (Id) {
            $rootScope.$emit("ShowLoading");
            var data = {
                action: 32, formid: 208502, filter: { "field": "Quotation_Temp_Id", "type": "=", "value": Id } };
            $scope.QuatationItemsList = [];
            adminService.postAsync('FormAPI/GetFormRecordList', data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (Array.isArray(result.data)) {
                    $scope.QuatationItemsList = result.data;
                } else {
                    $scope.QuatationItemsList = [];
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.showTermsTemplist = function () {

            $scope.BindTermsCondtionTemplate();
        };


        $scope.BindTermsCondtionTemplate = function () {
            $rootScope.$emit("ShowLoading");
            var data = { action: 32, formid: 208504 };
            $scope.TermsConditionList = [];
            adminService.postAsync('FormAPI/GetFormRecordList', data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (Array.isArray(result.data)) {
                    result.data.forEach(item => {
                        item.Terms_And_Condition_Temp_Safe = $sce.trustAsHtml(item.Terms_And_Condition_Temp);
                        $scope.TermsConditionList.push(item);
                    });
                    
                } else {
                    $scope.TermsConditionList = [];
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };
        $scope.addTermConditionTemp = function (id) {

            var item = $scope.TermsConditionList.find(x => x.Id == id);
            //$('p#Terms_Condition').html('');
            //$('p#Terms_Condition').html(item?.Terms_And_Condition_Temp);

            var editorInstance = tinymce.get('Terms_Condition');
            editorInstance.setContent(item?.Terms_And_Condition_Temp);

            

            var tblTermsConditionModal = document.getElementById('tblTermsConditionModal');

            var myModal = bootstrap.Modal.getInstance(tblTermsConditionModal);
            myModal.hide();
        };
    });

    FormGeneratorApp.controller('ItemstemplatesCtrl', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {


        var table = {};


        $scope.insertRecordsIntoOneManyCustom = function (formId, fieldName) {
            //var temp = {};
            //temp.formId = formId;
            //temp.fieldName = fieldName;
            //temp.formGroupKey = angular.copy(localStorage.getItem("formGroupKey" + $scope.currentFormId));
            //temp.MasterFormID = $scope.currentFormId;
            //$scope.strReferenceForm = formId;
            //localStorage.setItem("insertReferrence", JSON.stringify(temp));
            //var freshEntryformGroupKeyTemp = create_UUID();
            //localStorage.setItem("formGroupKey" + formId, freshEntryformGroupKeyTemp);
            //$scope.entryPage(formId, false, $scope.freshEntryformGroupKey, fieldName, false, true, '', '&refField=Contract_Id&refValue=' + $stateParams.Id);

            //tblItemListModal
            $scope.bindTabulator();

        };

        $scope.bindTabulator = function (id) {
            var columns = [
                {
                    title: 'Item_number', field: 'Item_number'
                },
                { title: 'Item_description', field: 'Item_description' },
                { title: 'Time_from', field: 'Time_from' },
                { title: 'Time_to', field: 'Time_to' },
                { title: 'Item_type', field: 'Item_type' }
            ];
         
                //columns.unshift({
                //    title: 'Action', field: 'Action', width: "10%", formatter: function (cell, formatter) {
                //        return `<button class="btn btn-outline-primary"> Add</button>`;
                //    }
                //});
            
            $timeout(function () {
                table = new Tabulator('#form-item_list',
                    {
                        ajaxURL: BASE_URL + 'FormAPI/GetFormRecordList',
                        ajaxResponse: function (url, params, response) {
                            if (response) {
                                return response.data;
                            } else {
                                return [];
                            }
                        },
                        ajaxParams: { action: 32, formid: 208520 },
                        ajaxConfig: "POST",
                        ajaxContentType: "json",
                        height: "500px",
                        layout: "fitColumns",
                        placeholder: "No Data Available",
                        columns: columns,
                        //pagination: "local",
                        //paginationSize: 100,
                        selectable: true,
                        dataLoaded: function (data) {
                            //data - all data loaded into the table                        
                            var count = 0;
                            if (data.length > 0)
                                count = data.length;
                            $('#form-records .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                        },
                        footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                    });
            }, 150);
            $('.form-builder-loader').hide();
        };

       

        $scope.AddRow = function (id) {

            var selectedRows = table.getSelectedData();
            if (selectedRows.length > 0) {

                var data = { TemplateId: $scope.rowId, RequestData: JSON.stringify(selectedRows) };
                $rootScope.$emit("ShowLoading");
                adminService.postAsync("Admin/AddItemsmasterTemplate", data).then(function (response) {
                    $rootScope.$emit("HideLoading");
                    var result = response.data;
                    if (result.Status) {
                        notifierService.notifyMessage('success', 'Items Template', result.Message);

                    } else {
                        notifierService.notifyMessage('error', 'failed', result.Message);
                    }

                    $scope.RebindItemList();

                }, function (err) {
                    notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                    $rootScope.$emit("HideLoading");
                    $scope.RebindItemList();
                });

            } else {

                alert('please select data');
            }
            
        }


        $scope.RebindItemList = function () {

            var param = {};
            param.action = 4;
            var fieldName = "Contact_Template_Items";
            param.fieldName = fieldName;
            param.tabularId = "formGeneratorTabulator" + fieldName;


            param.formGroupKey = angular.copy(localStorage.getItem("formGroupKey" + $scope.currentFormId));


            param.formId = 0;
            var listAllFields = [];
            angular.forEach($scope.formFields, function (pageData, pageKey) {
                angular.forEach(pageData, function (item, key) {
                    listAllFields.push(item);
                });
            });


            var tabularId = param.fieldName;
            var exists = _.findWhere(listAllFields, { name: tabularId });
            if (!DataService.isEmpty(exists)) {
                param.formId = exists.reference_form;
                fieldName = tabularId;
            }
            param.formGroupKeyTemp = angular.copy(param.formGroupKey);
            param.isFormGroupKey = true;
            $scope.bindOneToManyControl(param, param.tabularId, fieldName);

            var tblItemListModal = document.getElementById('tblItemListModal');

            var myModal = bootstrap.Modal.getInstance(tblItemListModal);
            myModal.hide();
        }
       
    });

    FormGeneratorApp.controller('TicketEntryCtrl', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {
        
        $scope.CurrentIFrame = "";

        if (!DataService.isEmpty($stateParams.Id)) {
            $scope.isEdit = true;
        } else {
            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
            $scope.isEdit = false;
        }

        $scope.getUserAccessibility = function () {

            adminService.postAsync('Accessibility/GetAccessibilityData/', {}).then(function (response) {
                
                if (response.data.result.Status) {
                    $rootScope.permissions = response.data.result.Data;
                }

            });

        }
        
        $scope.BindOtherFormDetails = function (id) {
            $rootScope.$emit("ShowLoading");

            adminService.postAsync('Admin/GetTicketOtherFormDetails/' + id, {}).then(function (response) {
                $scope.OperatorName = "";

                var result = response.data;

                console.log($stateParams);

                // for basic Info details
                $scope.ticketPermit = $rootScope.permissions.find(x => x.Form_Id == "208495");
                if ($scope.ticketPermit != undefined) {


                    if (!DataService.isEmpty(result.ticketMasterDetails)) {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208495").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208495").Permissions.includes("Read")) {
                            var ticketMasterDetails = result.ticketMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = `/Template/Index/#/form/editEntry/${ticketMasterDetails.formID}/${ticketMasterDetails.formGroupKey}/${ticketMasterDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        } 

                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208495").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
                        }

                    }


                }
                

                // for order details
                $scope.orderPermit = $rootScope.permissions.find(x => x.Form_Id == "208506");
                if ($scope.orderPermit != undefined) {
                    if (!DataService.isEmpty(result.orderDetails)) {

                        if ($rootScope.permissions.find(x => x.Form_Id == "208506").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208506").Permissions.includes("Read")) {
                            var orderDetails = result.orderDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = `/Template/Index/#/form/editEntry/${orderDetails.formID}/${orderDetails.formGroupKey}/${orderDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }
                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208506").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = "/Template/Index/#/form/saveEntry/208506?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }
                }
                

                // for operator details
                $scope.operatorPermit = $rootScope.permissions.find(x => x.Form_Id == "208508");
                if ($scope.operatorPermit != undefined) {
                    if (!DataService.isEmpty(result.operatorDetails)) {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208508").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208508").Permissions.includes("Read")) {
                            var operatorDetails = result.operatorDetails;
                            $scope.OperatorName = result.operatorDetails.Operator_name;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorUrl = `/Template/Index/#/form/editEntry/${operatorDetails.formID}/${operatorDetails.formGroupKey}/${operatorDetails.Id}?popup=1`;
                        } 

                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208508").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorUrl = "/Template/Index/#/form/saveEntry/208508?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }

                


                // for ticket remarks data
                $scope.CanAddRemarks = false;
                $scope.remarksList = null;

                $scope.remarksPermit = $rootScope.permissions.find(x => x.Form_Id == "208510");
                if ($scope.remarksPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketRemarksMasterDetails)) {

                        for (var i = 0; i < result.ticketRemarksMasterDetails.length; i++) {
                            result.ticketRemarksMasterDetails[i].created_at = moment(result.ticketRemarksMasterDetails[i].created_at).format("hh:mm a")
                        }

                        if ($rootScope.permissions.find(x => x.Form_Id == "208510").Permissions.includes("Add")) {
                            CanAddRemarks = true;
                        }

                        if ($rootScope.permissions.find(x => x.Form_Id == "208510").Permissions.includes("Read")) {
                            $scope.remarksList = result.ticketRemarksMasterDetails;
                        }

                    }
                }
                

                // for ticket photo data
                $scope.CanAddPhoto = false;
                $scope.photoPermit = $rootScope.permissions.find(x => x.Form_Id == "208511");
                if ($scope.photoPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketPhotoMasterDetails)) {
                        $("#photo-area").empty();

                        $("#photo-area").append(`<div id="owl-demo2" class="owl-carousel owl-theme"></div>`);


                        if ($rootScope.permissions.find(x => x.Form_Id == "208511").Permissions.includes("Add")) {
                            CanAddRemarks = true;
                        }

                        if ($rootScope.permissions.find(x => x.Form_Id == "208511").Permissions.includes("Read")) {
                            for (var i = 0; i < result.ticketPhotoMasterDetails.length; i++) {
                                $("#owl-demo2").append(`<div class="item" ng-repeat="photo in ticketPhotoList">
                                                        <div class="item-inner">
                                                            <a href="${result.ticketPhotoMasterDetails[i].Ticket_Media}" target="_blank">
                                                                <div class="pro-im">
                                                                    <img src="${result.ticketPhotoMasterDetails[i].Ticket_Media}">
                                                                </div>
                                                            </a>
                                                            <div class="pro-text">
                                                                <div class="p1">Username</div>
                                                                <div class="p2">${moment(result.ticketPhotoMasterDetails[i].created_at).format("YYYY-MM-DD")}</div>
                                                                <div class="p3">${moment(result.ticketPhotoMasterDetails[i].created_at).format("hh:mm a")}</div>
                                                            </div>
                                                        </div>
                                                    </div>`);

                            }
                            $scope.ticketPhotoList = result.ticketPhotoMasterDetails;
                            $("#owl-demo2").owlCarousel({
                                loop: true,
                                margin: 10,
                                dots: false,
                                responsiveClass: true,
                                responsive: {
                                    0: {
                                        items: 1,
                                        nav: false
                                    },
                                    600: {
                                        items: 3,
                                        nav: false
                                    },
                                    1000: {
                                        items: 6,
                                        nav: true,
                                        loop: false,
                                        margin: 20
                                    }
                                }
                            });
                        }

                    }
                }
                


                // for part time Master Details
                $scope.partTimePermit = $rootScope.permissions.find(x => x.Form_Id == "208509");
                if ($scope.partTimePermit != undefined) {

                    if (!DataService.isEmpty(result.partTimeMasterDetails)) {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208509").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208509").Permissions.includes("Read")) {
                            var partTimeMasterDetails = result.partTimeMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.partTimeUrl = `/Template/Index/#/form/editEntry/${partTimeMasterDetails.formID}/${partTimeMasterDetails.formGroupKey}/${partTimeMasterDetails.Id}?popup=1`;
                        }
                        
                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208509").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.partTimeUrl = "/Template/Index/#/form/saveEntry/208509?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }

                }

                

                // for operator report Details
                $scope.operatorReportPermit = $rootScope.permissions.find(x => x.Form_Id == "208512");
                if ($scope.operatorReportPermit != undefined) {

                    if (!DataService.isEmpty(result.operatorReportDetails)) {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208512").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208512").Permissions.includes("Read")) {
                            var operatorReportDetails = result.operatorReportDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = `/Template/Index/#/form/editEntry/${operatorReportDetails.formID}/${operatorReportDetails.formGroupKey}/${operatorReportDetails.Id}?popup=1`;
                        }
                        
                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208512").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = "/Template/Index/#/form/saveEntry/208512?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                        
                    }

                }
                


                // for trailer Details
                $scope.trailerPermit = $rootScope.permissions.find(x => x.Form_Id == "208513");
                if ($scope.trailerPermit != undefined) {
                    if (!DataService.isEmpty(result.trailerMasterDetails)) {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208513").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208513").Permissions.includes("Read")) {
                            var trailerMasterDetails = result.trailerMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.trailerUrl = `/Template/Index/#/form/editEntry/${trailerMasterDetails.formID}/${trailerMasterDetails.formGroupKey}/${trailerMasterDetails.Id}?popup=1`;
                        }
                        
                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208513").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.trailerUrl = "/Template/Index/#/form/saveEntry/208513?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                        
                    }
                }
                


                // for delivery Details
                $scope.deliveryPermit = $rootScope.permissions.find(x => x.Form_Id == "208514");
                if ($scope.deliveryPermit != undefined) {
                    if (!DataService.isEmpty(result.deliveryMasterDetails)) {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208514").Permissions.includes("Updated") || $rootScope.permissions.find(x => x.Form_Id == "208514").Permissions.includes("Read")) {
                            var deliveryMasterDetails = result.deliveryMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.deliveryUrl = `/Template/Index/#/form/editEntry/${deliveryMasterDetails.formID}/${deliveryMasterDetails.formGroupKey}/${deliveryMasterDetails.Id}?popup=1`;
                        }
                        
                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208514").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.deliveryUrl = "/Template/Index/#/form/saveEntry/208514?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                        
                    }
                }
                


                // for claim form
                $scope.claimPermit = $rootScope.permissions.find(x => x.Form_Id == "208517");
                if ($scope.claimPermit != undefined) {
                    if (!DataService.isEmpty(result.claimFormMasterDetails)) {

                        if ($rootScope.permissions.find(x => x.Form_Id == "208517").Permissions.includes("Updated") || $rootScope.permissions.find(x => x.Form_Id == "208517").Permissions.includes("Read")) {
                            var claimFormMasterDetails = result.claimFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.claimFormUrl = `/Template/Index/#/form/editEntry/${claimFormMasterDetails.formID}/${claimFormMasterDetails.formGroupKey}/${claimFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($rootScope.permissions.find(x => x.Form_Id == "208517").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.claimFormUrl = "/Template/Index/#/form/saveEntry/208517?cname=Ticket_Id&value=" + $stateParams.Id + "&popup=2";
                        }

                    }
                }
                


                // for gas refill form
                $scope.gasRefillPermit = $rootScope.permissions.find(x => x.Form_Id == "208518");
                if ($scope.gasRefillPermit != undefined) {
                    if (!DataService.isEmpty(result.gasRefillFormMasterDetails)) {

                        if ($rootScope.permissions.find(x => x.Form_Id == "208518").Permissions.includes("Updated") || $rootScope.permissions.find(x => x.Form_Id == "208518").Permissions.includes("Read")) {
                            var gasRefillFormMasterDetails = result.gasRefillFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.gasRefillFormUrl = `/Template/Index/#/form/editEntry/${gasRefillFormMasterDetails.formID}/${gasRefillFormMasterDetails.formGroupKey}/${gasRefillFormMasterDetails.Id}?popup=1`;
                        }
                        
                    } else {
                        if ($rootScope.permissions.find(x => x.Form_Id == "208518").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.gasRefillFormUrl = "/Template/Index/#/form/saveEntry/208518?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                        
                    }
                }
                


                // for repair form
                $scope.repairPermit = $rootScope.permissions.find(x => x.Form_Id == "208519");
                if ($scope.repairPermit != undefined) {
                    if (!DataService.isEmpty(result.repairFormMasterDetails)) {

                        if ($rootScope.permissions.find(x => x.Form_Id == "208519").Permissions.includes("Update") || $rootScope.permissions.find(x => x.Form_Id == "208519").Permissions.includes("Read")) {
                            var repairFormMasterDetails = result.repairFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.repairFormUrl = `/Template/Index/#/form/editEntry/${repairFormMasterDetails.formID}/${repairFormMasterDetails.formGroupKey}/${repairFormMasterDetails.Id}?popup=1`;
                        }
                        
                    } else {

                        if ($rootScope.permissions.find(x => x.Form_Id == "208519").Permissions.includes("Add")) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.repairFormUrl = "/Template/Index/#/form/saveEntry/208519?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                        
                    }
                }
                


                setTimeout(function () {
                    var iframes = document.querySelectorAll("iframe");
                    for (var i = 0; i < iframes.length; i++) {
                        resizeIFrameToFitContent(iframes[i]);
                    }
                    
                }, 3000);


                $rootScope.$emit("HideLoading");

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.entryPageCustom = function (formId, isEdit, formGroupKey, fieldName, extraParam='') {
            var params = windowParams();
            
            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();

            newWindow = window.open(baseUrl + "#/form/saveEntry/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);
                    $scope.BindOtherFormDetails($stateParams.Id);
                }

            }, 500);
        };


        $scope.CustomId = '';
        $scope.CustomEdit = false;

        $scope.openRemarksForm = function () {

            $scope.entryPageCustom(208510, false, null, "Remarks", "&cname=Ticket_Id&value=" + $stateParams.Id);

        }

        $scope.openPhotosForm = function () {

            $scope.entryPageCustom(208511, false, null, "Photos", "&cname=Ticket_Id&value=" + $stateParams.Id);

        }

        $scope.getUserAccessibility();

        if ($scope.isEdit) {
            $scope.ticketNo = String("00000" + $stateParams.Id).slice(-5);
            $("#ticket-no-area").show();
            $scope.BindOtherFormDetails($stateParams.Id);

        } else {
            $("#ticket-no-area").hide();
           
        }



    });

    FormGeneratorApp.controller('PermissionsController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {
        alert("Hi");
        $scope.getUserAccessibility = function () {

            adminService.postAsync('Accessibility/GetAccessibilityData/', {}).then(function (response) {

                if (response.data.result.Status) {
                    $rootScope.permissions = response.data.result.Data;
                }

            });

        }


    });
    
}(FormGeneratorApp));