var permissionList = [];

(function () {
    'use strict';
    FormGeneratorApp.controller('ContractEntryController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.openRemarksForm = function () {

            $scope.entryPageCustom(208546, false, null, "Photo/PDF", "&cname=Contract_Id&value=" + $stateParams.Id);

        }

        $scope.entryPageCustom = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();

            newWindow = window.open(baseUrl + "#/form/saveEntry/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);
                    $scope.BindPhotoPdf($stateParams.Id);
                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };

        $scope.BindPhotoPdf = function (id) {
            $scope.CanAddRemarks = false;
            $scope.PhotoList = null;

            adminService.postAsync('Admin/GetContractPhoto/' + id, {}).then(function (response) {
                var result = response.data;
                result.ContractPhotoMasterDetails.forEach(x => {
                    x.created_at = moment(x.created_at).format("DD/MM/YYYY (hh:mm a)");
                })
                $scope.PhotoList = result.ContractPhotoMasterDetails;
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            })

        }

        $scope.CopyCurrentContract = function () {
            $scope.ContractId = $stateParams.Id;

            if (confirm($scope.translation.You_are_about_to_copy_this_contract_Are_you_sure_you_want_to_copy_this_contract)) {
                adminService.postAsync('Admin/CopyContract/', { ContractId: $scope.ContractId }).then(function (response) {
                    if (response.data.Status) {
                        swal({
                            icon: "success",
                            title: "Success!",
                            text: $scope.translation.Contract_copied_successfully
                        }).then(function () {
                            window.location.href = "/Home/Index#/form/records/208491";
                        });

                    }

                });
            }

        }

        $scope.UpdateQuotationItemTemplate = function (rowDataId, thisdata) {

            let value = thisdata.value;
            let tex = thisdata.options[thisdata.selectedIndex].text;

            if (value != "-1") {
                if (!confirm($scope.translation.Are_you_sure_to + " " + $scope.translation.Update + "?")) {
                    return;
                }
            } else {
                return;
            }


            adminService.postAsync('Admin/UpdateQuotationTemplate/', { QuoteId: rowDataId, Id: value, group: tex }).then(function (response) {
                if (response.data.Status) {
                    notifierService.notifyMessage("success", "Success", response.data.Message);
                    $scope.RebindItemList();
                } else {
                    notifierService.notifyMessage("error", "Error", response.data.Message);
                    $scope.RebindItemList();
                }
            });

        }


        $scope.bindContractHeader = function () {

            if ($stateParams.Id != undefined) {
                adminService.postAsync('Admin/GetSingleContract/', { ContractId: $stateParams.Id }).then(function (response) {
                    $scope.contractHeaderDetails = response.data.Data;
                });
            }
        }
        $scope.bindContractHeader();

        $scope.PrintPdf = function () {
            $rootScope.$emit("ShowLoading");

            var quotes = localStorage.getItem("ContractPrintableQuotation");

            if (quotes == "" || quotes == null) {
                quotes = null
            } else {
                quotes = JSON.parse(quotes);
            }
            debugger;
            adminService.postAsync('Admin/ContractPdf/', { ContractId: $stateParams.Id, QuotationItems: quotes }).then(function (response) {

                if (response.data.Status) {
                    window.open(response.data.Data.replace("~", ".."), "_blank")
                }
                $rootScope.$emit("HideLoading");
            });
        }

        $(document).on("click", "#pills-home-tab-1-5", function () {
            $scope.bindMaterials();
        })

        $scope.bindMaterials = function () {

            $("#pills-home-1-5").empty();
            $("#pills-home-1-5").append(`<div class="row">

                                        <div class="col-lg-12 mt-4" style="margin-left:8px;">
<div style="width:100%; padding:8px;">
            <h5>Item Balance</h5>
        </div>
                                            
                                            <div class="row" style="padding-left: 8px;">
                                                <div class="col-md-3">
                                                    <label class="operator-label">From</label>
                                                    <div class="operator-detail">
                                                        <input type="date" class="form-control" id="materials-start-date-filter-1"/>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="operator-label">To</label>
                                                    <div class="operator-detail">
                                                        <input type="date" class="form-control" id="materials-end-date-filter-1"/>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="operator-label" style="height:28px;"></label>
                                                    <div class="operator-detail">
                                                        <button type="button" class="btn btn-primary" onclick="angular.element(this).scope().bindMaterialsTable1()">Go</button>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12"  style="margin-left:8px;">

                                                    <div class="sale-detail" style="max-height: 400px; overflow-y: scroll;">
                                                        <table class="table table-bordered" style="width:100%" id="Materials-1">
                                                            <thead>
                                                                <tr style="background: #e0f6fe; color: #202055 ">
                                                                    <th>
                                                                        <span class="d-block">SKU #</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Item Name</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Day Rate</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Month Rate</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">U/M</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Order Quantity</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Quantity Delivered</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Quantity Return</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Balance</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Billed Quantity</span>
                                                                    </th>
                                                                </tr>
                                                            </thead>
                                                            <tbody></tbody>
                                                        </table>
                                                    </div>

                                                </div>

                                            </div>
                                        </div>
                                    </div>

                                    <div class="row" style="margin-top: 32px;">

                                        <div class="col-lg-12 mt-4" style="margin-left:8px;">
                                            <div style="width:100%; padding:8px;">
                                                <h5>Item Balance by Site Contact Person</h5>
                                            </div>
                                            
                                            <div class="row" style="padding-left: 8px;">
                                                <div class="col-md-3">
                                                    <label class="operator-label">From</label>
                                                    <div class="operator-detail">
                                                        <input type="date" class="form-control" id="materials-start-date-filter-2"/>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="operator-label">To</label>
                                                    <div class="operator-detail">
                                                        <input type="date" class="form-control" id="materials-end-date-filter-2"/>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <label class="operator-label" style="height:28px;"></label>
                                                    <div class="operator-detail">
                                                        <button type="button" class="btn btn-primary" onclick="angular.element(this).scope().bindMaterialsTable2()">Go</button>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12"  style="margin-left:8px;">

                                                    <div class="sale-detail" style="max-height: 400px; overflow-y: scroll;">
                                                        <table class="table table-bordered" style="width:100%" id="Materials-2">
                                                            <thead>
                                                                <tr style="background: #e0f6fe; color: #202055 ">
                                                                    <th>
                                                                        <span class="d-block">SKU #</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Item Name</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Contact Person</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Day Rate</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Month Rate</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">U/M</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Order Quantity</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Quantity Delivered</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Quantity Return</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Balance</span>
                                                                    </th>
                                                                    <th>
                                                                        <span class="d-block">Billed Quantity</span>
                                                                    </th>
                                                                </tr>
                                                            </thead>
                                                            <tbody></tbody>
                                                        </table>
                                                    </div>

                                                </div>

                                            </div>
                                        </div>
                                    </div>

`);

            $scope.bindMaterialsTable1();
            $scope.bindMaterialsTable2();

        }

        $scope.bindMaterialsTable1 = function () {

            let startDate = $("#materials-start-date-filter-1").val();
            let endDate = $("#materials-end-date-filter-1").val();

            adminService.postAsync('Admin/GetContractMaterials/', { ContractId: $stateParams.Id, filterByContactPerson: false, StartDate: startDate, EndDate: endDate }).then(function (response) {
                console.log(response.data.Data)
                var data = response.data.Data;

                $("#Materials-1 tbody").empty();

                for (var i = 0; i < data.length; i++) {
                    $("#Materials-1 tbody").append(`<tr>
                                                                    <td>
                                                                        <span class="d-block">${(i + 1)}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Item_name}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Day_rate}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Month_rate}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].UM}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Quantity}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].TotalDelivery}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].TotalReturn}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Balance}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].BilledQuantity}</span>
                                                                    </td>
                                                                </tr>`);
                }
            });
        }
        $scope.bindMaterialsTable2 = function () {
            let startDate = $("#materials-start-date-filter-2").val();
            let endDate = $("#materials-end-date-filter-2").val();

            adminService.postAsync('Admin/GetContractMaterials/', { ContractId: $stateParams.Id, filterByContactPerson: true, StartDate: startDate, EndDate: endDate }).then(function (response) {
                console.log(response.data.Data)
                var data = response.data.Data;

                $("#Materials-2 tbody").empty();

                for (var i = 0; i < data.length; i++) {
                    $("#Materials-2 tbody").append(`<tr>
                                                                    <td>
                                                                        <span class="d-block">${(i + 1)}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Item_name}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Site_Contact_Person}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Day_rate}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Month_rate}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].UM}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Quantity}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].TotalDelivery}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].TotalReturn}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].Balance}</span>
                                                                    </td>
                                                                    <td>
                                                                        <span class="d-block">${data[i].BilledQuantity}</span>
                                                                    </td>
                                                                </tr>`);
                }
            });
        }

        //setTimeout(function () {
        //    if ($scope.isEdit) {
        //        $scope.bindMaterials();
        //    }
        //}, 5000);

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
            debugger;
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

        $scope.insertRecordsIntoOneManyCustomForItem = function () {

            $("#tblItemMasterModal").modal("show");

            $scope.BindItemMasterList();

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

        $scope.AddItemMastertemp = function () {
            debugger;
            var selectedData = $scope.ItemMasterTable.getSelectedData();
            if (selectedData != null) {
                if (selectedData.length <= 0) {
                    notifierService.notifyMessage('error', 'Error', $scope.translation.select_atleast_one_item);
                    return;
                }
            } else {
                notifierService.notifyMessage('error', 'Error', $scope.translation.select_atleast_one_item);
                return;
            }

            var idArray = [];

            selectedData.forEach(x => {
                idArray.push({
                    Id: x["Id"],
                    Template: "-1"
                })
            });

            var data = { Ids: idArray, ContractId: $scope.rowId };
            $rootScope.$emit("ShowLoading");
            adminService.postAsync("Admin/AddContractQuotatationItemsFromItemMaster", data).then(function (response) {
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

            var columns = [
                {
                    title: $scope.translation.Action, field: 'IsSelected', formatter: function (cell, formatterParams, onRendered) {
                        return `<button class="btn btn-outline-primary" onclick="angular.element($('#ContactEntryControllerScope')).scope().BindQuotationItemList(${cell.getData().Id})" data-bs-target="#tblItemModel" data-bs-toggle="modal">${$scope.translation.View}</button>
                                <button class="btn btn-outline-primary" onclick="angular.element($('#ContactEntryControllerScope')).scope().AddQuotationtemp(${cell.getData().Id})">${$scope.translation.Add}</button>`;
                    },
                },
                { title: $scope.translation.Template_name, field: 'Template_Name' },
                { title: $scope.translation.Description, field: 'Template_Description' }
            ];

            $timeout(function () {
                $scope.ItemMasterTable = new Tabulator('#form-records-item-from-template-master',
                    {
                        ajaxURL: BASE_URL + 'FormAPI/GetFormRecordList',
                        ajaxResponse: function (url, params, response) {
                            if (response) {
                                return response.data;
                            } else {
                                return [];
                            }
                        },
                        ajaxParams: { action: 32, formid: 208501 },
                        ajaxConfig: "POST",
                        ajaxContentType: "json",
                        height: "500px",
                        layout: "fitColumns",
                        placeholder: "No Data Available",
                        columns: columns,
                        //pagination: "local",
                        //paginationSize: 100,
                        selectable: false,
                        dataLoaded: function (data) {
                            //data - all data loaded into the table                        
                            var count = 0;
                            if (data.length > 0)
                                count = data.length;
                            $('#form-records-item-from-template-master .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                        },
                        footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                    });
            }, 150);
            $('.form-builder-loader').hide();
            $rootScope.$emit("HideLoading");

            //var data = { action: 32, formid: 208501 };
            //$scope.QuatationList = [];
            //adminService.postAsync('FormAPI/GetFormRecordList', data).then(function (response) {
            //    $rootScope.$emit("HideLoading");
            //    var result = response.data;
            //    if (Array.isArray(result.data)) {
            //        $scope.QuatationList = result.data;
            //    } else {
            //        $scope.QuatationList = [];
            //    }

            //}, function (err) {
            //    notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            //    $rootScope.$emit("HideLoading");
            //});
        };



        $scope.BindItemMasterList = function () {

            var columns = [
                {
                    title: $scope.translation.Action, field: 'IsSelected', formatter: function (cell, formatterParams, onRendered) {
                        return '<input type="checkbox" class="select-row" aria-label="select this row" />';
                    },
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
                    },
                },
                { title: $scope.translation.ITEM_NUMBER, field: 'Item_number', headerFilter: "input" },
                { title: $scope.translation.ITEM_DESCRIPTION, field: 'Item_description', headerFilter: "input" },
                { title: $scope.translation.Month + ' ' + $scope.translation.PRICE, field: 'Item_Month_Rate', headerFilter: "input" },
                { title: $scope.translation.Day + ' ' + $scope.translation.PRICE, field: 'Item_Day_Rate', headerFilter: "input" },
                { title: $scope.translation.Item_Type, field: 'Item_Type_English', headerFilter: "input" }
            ];

            $timeout(function () {
                $scope.ItemMasterTable = new Tabulator('#form-records-item-master',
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
                        selectable: false,
                        dataLoaded: function (data) {
                            //data - all data loaded into the table                        
                            var count = 0;
                            if (data.length > 0)
                                count = data.length;
                            $('#form-records-item-master .tabulator-footer #no-of-forms').text("Total: " + count + " Entries");
                        },
                        footerElement: "<div style='text-align:left' id='no-of-forms'></div>",
                    });
            }, 150);
            $('.form-builder-loader').hide();
            $rootScope.$emit("HideLoading");

        };


        $scope.BindQuotationItemList = function (Id) {
            $rootScope.$emit("ShowLoading");
            var data = {
                action: 32, formid: 208502, filter: { "field": "Quotation_Temp_Id", "type": "=", "value": Id }
            };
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

        $scope.AddNewContactPerson = function () {
            var customer = $('#Customer_Company').val();
            var params = windowParams();
            $scope.newWindow = window.open(BASE_URL + "/Home/EditIndex#/form/saveEntry/208525?popup=2&cname=Client_Id&value=" + customer, 'example', params, true);

            $scope.newWindow.focus();

            var timer = setInterval(function () {
                if ($scope.newWindow.closed) {
                    clearInterval(timer);
                    $scope.BindContactPerson(customer);
                }
            }, 500);
        }

        $scope.EditContactPerson = function (item) {
            var customer = $('#Customer_Company').val();
            var params = windowParams();
            $scope.newWindow = window.open(BASE_URL + `/Home/EditIndex#/form/editEntry/208525/${item.formGroupKey}/${item.Id}?popup=2`, 'example', params, true);

            $scope.newWindow.focus();

            var timer2 = setInterval(function () {
                if ($scope.newWindow.closed) {
                    clearInterval(timer2);
                    $scope.BindContactPerson(customer);
                }
            }, 500);
        }

        $scope.DeleteContactPerson = function (item) {
            if (confirm("Are you sure to delete this contact person?")) {
                var customer = $('#Customer_Company').val();
                $.ajax({
                    url: "/Admin/DeleteContactPerson",
                    method: "POST",
                    data: {
                        Id: item.Id
                    },
                    success: function (response) {
                        $scope.BindContactPerson(customer);
                    }
                })
            }
        }

        $scope.OpenContactPersons = function () {

            var customer = $('#Customer_Company').val();
            if (!(customer && customer != '' && customer != '0')) {
                alert($scope.translation.Please_select_customer);
                return;
            }
            $scope.BindContactPerson(customer);
        };


        $scope.BindContactPerson = function (customerId) {
            $rootScope.$emit("ShowLoading");
            var data = { action: 32, formid: 208525, filter: { "field": "Client_Id", "type": "=", "value": customerId } };
            $scope.ContactPersonList = [];
            adminService.postAsync('FormAPI/GetFormRecordList', data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (Array.isArray(result.data)) {
                    $scope.ContactPersonList = result.data;
                } else {
                    $scope.ContactPersonList = [];
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.AddContactPerson = function (item) {

            var tblContactPerson = document.getElementById('tblContactPerson');

            var tblContactPersonModal = bootstrap.Modal.getInstance(tblContactPerson);

            $('#Customer_Contact_Person_Name').val(item.Contact_Person_Name);
            $('#Contact_Phone_Number').val(item.Contact_Person_Tel);
            $('#Contact_Person_Email').val(item.Contact_Person_Email);

            tblContactPersonModal.hide();

        }


        if ($stateParams.Id != undefined && $stateParams.Id != null && $stateParams.Id != "null") {
            $scope.BindPhotoPdf($stateParams.Id);
        }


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
                    title: $scope.translation.ITEM_NUMBER, field: 'Item_number', headerFilter: "input"
                },
                {
                    title: $scope.translation.ITEM_DESCRIPTION, field: 'Item_description', headerFilter: "input"
                },
                {
                    title: $scope.translation.Item_Type, field: 'Item_Type_English', headerFilter: "input"
                },
                {
                    title: "Item unit", field: 'Item_Unit', headerFilter: "input"
                },
                {
                    title: "Item day rate", field: 'Item_Day_Rate', headerFilter: "input"
                },
                {
                    title: "Item month rate", field: 'Item_Month_Rate', headerFilter: "input"
                },
                {
                    title: "Item unit rate", field: 'Item_Unit_Rate', headerFilter: "input"
                }
            ];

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

                alert($scope.translation.please_select_data);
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
        if ($stateParams.Id != undefined) {
            adminService.postAsync('Operator/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
                debugger;
                $scope.TicketDetails = response.data.Data[0];
                $("#TicketStatusSelector").val((($scope.TicketDetails.Status == null || $scope.TicketDetails.Status == "") ? "Draft" : $scope.TicketDetails.Status));
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        if ($stateParams.Id != undefined) {
            adminService.postAsync('DeliveryDriver/GetdeliveryItemsByTicketId/' + $stateParams.Id, {}).then(function (response) {

                $scope.DeliverItem = response.data.Data;
                console.log(response.data.Data, "DeliverItem");
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });

            adminService.postAsync('DeliveryDriver/GetReturnItemsByTicketId/' + $stateParams.Id, {}).then(function (response) {
                $scope.ReturnItem = response.data.Data;

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });

            adminService.postAsync('DeliveryDriver/GetClientEndorseDelivery/' + $stateParams.Id, {}).then(function (response) {
                $scope.DeliveryClientEndorse = response.data.Data;

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        $scope.PrintEndorseForm = function () {

            $rootScope.$emit("ShowLoading");
            adminService.postAsync('Operator/PrintEndorseForm', { Id: $scope.clientEndorseDetails.Id }).then(function (response) {
                if (response.data.Status == true) {
                    window.open(response.data.Data, "_blank");
                    $rootScope.$emit("HideLoading");
                } else {
                    alert($scope.translation.unable_to_create_pdf);
                    $rootScope.$emit("HideLoading");
                }

            });
        }

        $scope.PrintDREndorseForm = function (id) {
            $rootScope.$emit("ShowLoading");
            adminService.postAsync('Operator/PrintEndorseForm', { Id: id, IsDeliveryReturn: true }).then(function (response) {
                if (response.data.Status == true) {
                    window.open(response.data.Data, "_blank");
                    $rootScope.$emit("HideLoading");
                } else {
                    alert($scope.translation.Client_endorse_details_not_found);
                    $rootScope.$emit("HideLoading");
                }

            });
        }

        $scope.OpenClientEndorseDeliveryLogDetails = function (Id) {
            $scope.OpenClientEndorseDeliveryLogDetailsform(208539, false, null, "Delivery client endorse", "&Id=" + $stateParams.Id + "&LogId=" + Id);

        }

        $scope.OpenClientEndorseDeliveryLogDetailsform = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {

            var params = windowParams();
            var newWindow = {};
            var baseUrl = mainService.getEditBaseUrl();

            newWindow = window.open(baseUrl + "#/DeliveryClientEndorseLogDetails/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {

                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };

        if ($stateParams.Id != undefined) {
            adminService.postAsync('DeliveryDriver/GetClientEndorseReturn/' + $stateParams.Id, {}).then(function (response) {
                $scope.ReturnClientEndorse = response.data.Data;
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        $scope.OpenClientEndorseReturnLogDetails = function (Id) {
            $scope.OpenClientEndorseReturnLogformDetails(208539, false, null, "Delivery client endorse", "&Id=" + $stateParams.Id + "&LogId=" + Id);
        }

        $scope.OpenClientEndorseReturnLogformDetails = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {

            var params = windowParams();
            var newWindow = {};
            var baseUrl = mainService.getEditBaseUrl();

            newWindow = window.open(baseUrl + "#/ReturnClientEndorseLogDetails/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {

                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };

        $scope.DispatchTicket = function () {

            if ($scope.TicketDetails.Status == "Published" || $scope.TicketDetails.Status == "Wait for sign" || $scope.TicketDetails.Status == "Completed" || $scope.TicketDetails.Status == "Cancelled") {

                if ($scope.TicketDetails.Status == "Cancelled") {
                    notifierService.notifyMessage('warning', 'Warning', 'Ticket is Cancelled!');
                    return;
                }

                if ($scope.TicketDetails.Status == "Published" || $scope.TicketDetails.Status == "Wait for sign") {
                    notifierService.notifyMessage('warning', 'Warning', 'Ticket is already Dispatched!');
                    return;
                }

                if ($scope.TicketDetails.Status == "Completed") {
                    notifierService.notifyMessage('warning', 'Warning', 'Ticket is already Completed!');
                    return;
                }
            }

            if (confirm($scope.translation.Are_you_sure_you_want_to_dispatch_this_ticket)) {

                var resp = UpdateTicketStatus($scope.TicketDetails.Id, "Published");

                if (resp.Status) {
                    notifierService.notifyMessage('success', 'Success', 'Ticket Dispatched Successfully');
                    setTimeout(function () {
                        window.location.reload();
                    }, 2500)
                }

            }
        }

        $scope.UpdateTicketStatus = function () {
            var status = $("#TicketStatusSelector option:selected").val();
            UpdateTicketStatus($scope.TicketDetails.Id, status);
            window.location.reload();
        }

        //$rootScope.$emit("ShowLoading");
        if (!DataService.isEmpty($stateParams.Id)) {
            $scope.isEdit = true;
        } else {
            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
            $scope.isEdit = false;
        }

        $scope.getUserAccessibility = function () {

            adminService.postAsync('Accessibility/GetAccessibilityData/', {}).then(function (response) {

                if (response.data.result.Status) {
                    console.log(response.data.result.Data)
                    $rootScope.permissions = response.data.result.Data;
                    if ($rootScope.permissions != null) {
                        if ($rootScope.permissions.length > 0) {
                            if (parseInt($rootScope.permissions[0].Role_Id) == 2) {
                                $(".hide-for-sales").hide();
                                $(".hide-for-sales").attr("style", "display:none!important;");
                            }
                        }
                    }
                }

            });

        }

        $scope.getHeaderData = function (id) {

            adminService.postAsync('Admin/GetContractHeaderData/' + id, {}).then(function (response) {
                $scope.headerDetails = response.data.header;
                $scope.ticketNo = response.data.header.TicketNo;
            });
        }

        $scope.BindOtherFormDetails = function (id) {
            //$rootScope.$emit("ShowLoading");

            adminService.postAsync('Admin/GetTicketOtherFormDetails/' + id, {}).then(function (response) {
                $scope.OperatorName = "";

                var result = response.data;

                $scope.clientEndorseDetails = result.clientEndorseDetails;
                $scope.clientEndorseFormDetails = result.clientEndorseFormDetails;
                debugger;
                if (result.clientEndorseDetails == null || result.clientEndorseDetails == undefined) {
                    $("#operator-client-endorse-button").show();
                    $(".for-new").show();
                    $(".for-update").hide();
                } else {
                    $("#operator-client-endorse-button").hide();
                    $(".for-new").hide();
                    $(".for-update").show();
                }

                console.log($stateParams);

                // for basic Info details
                $scope.ticketPermit = $rootScope.permissions.filter(x => x.Form_Id == "208495");
                if ($scope.ticketPermit != undefined) {


                    if (!DataService.isEmpty(result.ticketMasterDetails)) {
                        if ($scope.ticketPermit.find(x => x.Permissions.includes("Update")) || $scope.ticketPermit.find(x => x.Permissions.includes("Read"))) {
                            var ticketMasterDetails = result.ticketMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = `/Template/Index/#/form/editEntry/${ticketMasterDetails.formID}/${ticketMasterDetails.formGroupKey}/${ticketMasterDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }

                    } else {
                        if ($scope.ticketPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
                        }
                    }



                }


                // for order details

                $scope.orderPermit = $rootScope.permissions.filter(x => x.Form_Id == "208506");
                if ($scope.orderPermit != undefined) {
                    if (!DataService.isEmpty(result.orderDetails)) {

                        if ($scope.orderPermit.find(x => x.Permissions.includes("Update")) || $scope.orderPermit.find(x => x.Permissions.includes("Read"))) {
                            var orderDetails = result.orderDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = `/Template/Index/#/order-details/edit/${orderDetails.formID}/${orderDetails.formGroupKey}/${orderDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }
                    } else {
                        if ($scope.orderPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = "/Template/Index/#/order-details/entry/208506?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }
                    setTimeout(function () {
                        var iframe = document.getElementById("frame-pills-order-details");
                        resizeIFrameToFitContent(iframe);
                    }, 1500);
                }


                // for operator details
                $scope.operatorPermit = $rootScope.permissions.filter(x => x.Form_Id == "208508");
                $scope.currentOperatorDetails = {
                    OperatorName: "",
                    OperatorPhone: "",
                    TimeStart: "",
                    TimeEnd: "",
                    OperationStart: "",
                    OperationEnd: "",
                    StoneQuantity: "",
                    NumberOfPartTime: ""
                };

                if ($scope.operatorPermit != undefined) {
                    if (!DataService.isEmpty(result.operatorDetails)) {
                        if ($scope.operatorPermit.find(x => x.Permissions.includes("Read"))) {
                            debugger;
                            $scope.currentOperatorDetails = result.operatorDetails;

                        }

                    }
                }




                // for ticket remarks data
                $scope.CanAddRemarks = false;
                $scope.remarksList = null;
                $scope.remarksPermit = $rootScope.permissions.filter(x => x.Form_Id == "208510");
                if ($scope.remarksPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketRemarksMasterDetails)) {

                        for (var i = 0; i < result.ticketRemarksMasterDetails.length; i++) {
                            result.ticketRemarksMasterDetails[i].created_at = moment(result.ticketRemarksMasterDetails[i].created_at).format("hh:mm a")
                        }
                    }

                    if ($scope.remarksPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CanAddRemarks = true;
                    }

                    if ($scope.remarksPermit.find(x => x.Permissions.includes("Read"))) {
                        $scope.remarksList = result.ticketRemarksMasterDetails;
                    }
                }


                // for ticket photo data

                $scope.CanAddPhoto = false;
                $scope.photoPermit = $rootScope.permissions.filter(x => x.Form_Id == "208511");
                if ($scope.photoPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketPhotoMasterDetails)) {
                        $("#photo-area").empty();

                        $("#photo-area").append(`<div id="owl-demo2" class="owl-carousel owl-theme"></div>`);

                        if ($scope.photoPermit.find(x => x.Permissions.includes("Read"))) {
                            for (var i = 0; i < result.ticketPhotoMasterDetails.length; i++) {
                                var imgTag = `<img src="${result.ticketPhotoMasterDetails[i].Ticket_Media}">`;

                                if (result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".mp4") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".mov") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".MKV")) {

                                    imgTag = `<video src="${result.ticketPhotoMasterDetails[i].Ticket_Media}"></video>`;
                                }
                                $("#owl-demo2").append(`<div class="item" ng-repeat="photo in ticketPhotoList">
                                                        <div class="item-inner">
                                                            <a href="${result.ticketPhotoMasterDetails[i].Ticket_Media}" target="_blank">
                                                                <div class="pro-im">
                                                                    ${imgTag}
                                                                </div>
                                                            </a>
                                                            <div class="pro-text">
                                                                <div class="p1">${result.ticketPhotoMasterDetails[i].English_Name}</div>
                                                                <div class="p2">${moment(result.ticketPhotoMasterDetails[i].created_at).format("YYYY-MM-DD")}</div>
                                                                <div class="p3">${moment(result.ticketPhotoMasterDetails[i].created_at).format("hh:mm a")}</div>
                                                            </div>
                                                        </div>
                                                    </div>`);


                            }
                            $scope.ticketPhotoList = result.ticketPhotoMasterDetails;
                            $("#owl-demo2").owlCarousel({
                                loop: false,
                                margin: 10,
                                dots: false,
                                responsiveClass: true,
                                responsive: {
                                    0: {
                                        items: 1.5,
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

                    if ($scope.photoPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CanAddPhoto = true;
                    }

                }



                // for part time Master Details
                $scope.partTimePermit = $rootScope.permissions.filter(x => x.Form_Id == "208509");
                $scope.currentPartTimeDetails = {
                    OperatorName: "",
                    OperatorPhone: "",
                    PartTimeFixerName: "",
                    PartTimeList: []
                }
                if ($scope.partTimePermit != undefined) {

                    if (!DataService.isEmpty(result.partTimeMasterDetails)) {
                        if ($scope.partTimePermit.find(x => x.Permissions.includes("Read"))) {
                            //        
                            $scope.currentPartTimeDetails.OperatorName = result.partTimeMasterDetails[0].OperatorName
                            $scope.currentPartTimeDetails.OperatorPhone = result.partTimeMasterDetails[0].OperatorPhone
                            $scope.currentPartTimeDetails.PartTimeFixerName = result.partTimeMasterDetails[0].PartTimeFixerName
                            $scope.currentPartTimeDetails.PartTimeList = result.partTimeMasterDetails
                        }
                    }
                }



                // for operator report Details
                $scope.operatorReportPermit = $rootScope.permissions.filter(x => x.Form_Id == "208512");
                if ($scope.operatorReportPermit != undefined) {

                    if (!DataService.isEmpty(result.operatorReportDetails)) {
                        if ($scope.operatorReportPermit.find(x => x.Permissions.includes("Update")) || $scope.operatorReportPermit.find(x => x.Permissions.includes("Read"))) {
                            var operatorReportDetails = result.operatorReportDetails;
                            $scope.operatorReportDetails = result.operatorReportDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = `/Template/Index/#/form/editEntry/${operatorReportDetails.formID}/${operatorReportDetails.formGroupKey}/${operatorReportDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.operatorReportPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = "/Template/Index/#/form/saveEntry/208512?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }

                    setTimeout(function () {
                        var iframe = document.getElementById("frame-pills-operator-report");
                        resizeIFrameToFitContent(iframe);
                    }, 1500);
                }



                // for trailer Details
                $scope.trailerPermit = $rootScope.permissions.filter(x => x.Form_Id == "208513");
                $scope.currentTrailerDetails = {
                    Trailer: "",
                    DriverPhone: "",
                    TrailerRemarks: "",
                    TrailerStartPoint: "",
                    TrailerEndPoint: "",
                    TrailerParkAddress: "",
                    Status: ""
                };

                if ($scope.trailerPermit != undefined) {
                    if (!DataService.isEmpty(result.trailerMasterDetails)) {
                        if ($scope.trailerPermit.find(x => x.Permissions.includes("Read"))) {
                            $scope.currentTrailerDetails = result.trailerMasterDetails;
                        }

                    }
                }



                // for delivery Details
                $scope.deliveryPermit = $rootScope.permissions.filter(x => x.Form_Id == "208514");
                if ($scope.deliveryPermit != undefined) {
                    if (!DataService.isEmpty(result.deliveryMasterDetails)) {
                        if ($scope.deliveryPermit.find(x => x.Permissions.includes("Read"))) {
                            $scope.pipeDeliveryDate = result.orderDetails.Pipe_delivery_date;
                            $scope.DeliverItem = result.deliveryMasterDetails;

                        }

                    }
                }


                // for return Details
                if (!DataService.isEmpty(result.returnMasterDetails)) {
                    $scope.pipeReturnDate = result.orderDetails.Pipe_return_date;
                    $scope.ReturnItem = result.returnMasterDetails;
                }



                // for claim form
                $scope.claimPermit = $rootScope.permissions.filter(x => x.Form_Id == "208517");
                $scope.showReceiptButton = false;
                $scope.showReceiptButton2 = false;
                if ($scope.claimPermit != undefined) {
                    if (!DataService.isEmpty(result.claimFormMasterDetails)) {

                        if ($scope.claimPermit.find(x => x.Permissions.includes("Read"))) {
                            $scope.currentClaimFormDetails = result.claimFormMasterDetails;

                            $scope.currentClaimFormDetails.forEach(x => x.Amount_recipt = x.Amount_recipt.replace("~", ".."))

                            if (result.claimFormMasterDetails.Goway_amount_recipt != "" || result.claimFormMasterDetails.Goway_amount_recipt != null) {
                                $scope.showReceiptButton = true;
                            }

                            if (result.claimFormMasterDetails.back_way_amount_recipt != "" || result.claimFormMasterDetails.back_way_amount_recipt != null) {
                                $scope.showReceiptButton2 = true;
                            }

                            //var claimFormMasterDetails = result.claimFormMasterDetails;
                            //$scope.CustomEdit = true;
                            //$scope.CustomId = $stateParams.Id;
                            //$scope.claimFormUrl = `/Template/Index/#/form/editEntry/${claimFormMasterDetails.formID}/${claimFormMasterDetails.formGroupKey}/${claimFormMasterDetails.Id}?popup=1`;
                        }

                    }
                }



                // for gas refill form
                $scope.gasRefillPermit = $rootScope.permissions.filter(x => x.Form_Id == "208518");
                $scope.currentGasDetails = {
                    GasRefillDate: "",
                    GasRequestDate: "",
                    OilQuantity: "",
                    OilCarNumber: "",
                    MeterReading: "",
                    Status: ""
                }
                if ($scope.gasRefillPermit != undefined) {
                    if (!DataService.isEmpty(result.gasRefillFormMasterDetails)) {
                        $scope.currentGasDetails = result.gasRefillFormMasterDetails;
                    }
                }



                // for repair form
                $scope.repairPermit = $rootScope.permissions.filter(x => x.Form_Id == "208519");
                if ($scope.repairPermit != undefined) {
                    if (!DataService.isEmpty(result.repairFormMasterDetails)) {

                        if ($scope.repairPermit.find(x => x.Permissions.includes("Read"))) {
                            $scope.currentRepairDetails = result.repairFormMasterDetails;
                            //var repairFormMasterDetails = result.repairFormMasterDetails;
                            //$scope.CustomEdit = true;
                            //$scope.CustomId = $stateParams.Id;
                            //$scope.repairFormUrl = `/Template/Index/#/form/editEntry/${repairFormMasterDetails.formID}/${repairFormMasterDetails.formGroupKey}/${repairFormMasterDetails.Id}?popup=1`;
                        }

                    }
                }

                setTimeout(function () {
                    //        
                    var iframes = document.querySelectorAll("iframe");
                    for (var i = 0; i < iframes.length; i++) {
                        resizeIFrameToFitContent(iframes[i]);
                    }

                }, 1500);

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.entryPageCustom = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};

            newWindow = window.open(window.document.baseURI + "home/editIndex#/form/saveEntry/" + formId + '?popup=2' + extraParam, 'example', params, true);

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
            /*$scope.ticketNo = String("00000" + ).slice(-5);*/
            $scope.getHeaderData($stateParams.Id);
            $("#ticket-no-area").show();
            $scope.BindOtherFormDetails($stateParams.Id);
        } else {
            $("#ticket-no-area").hide();
        }

    });


    FormGeneratorApp.controller('OperatorTicketViewController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.CurrentIFrame = "";
        $rootScope.$emit("ShowLoading");
        if (!DataService.isEmpty($stateParams.Id)) {
            $scope.isEdit = true;
        } else {
            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
            $scope.isEdit = false;
        }

        $("#CustomerTicketMaster").addClass("mm-active")

        $scope.getUserAccessibility = function () {

            adminService.postAsync('Accessibility/GetAccessibilityData/', {}).then(function (response) {

                if (response.data.result.Status) {
                    $rootScope.permissions = response.data.result.Data;
                }

            });

        }

        $scope.SaveOperatorData = function () {
            console.log($scope.PartTimeUserDetails, "fdata");

            var data = { Ticket_Id: $stateParams.Id, Part_time_remarks: $("#Part_time_remarks").val(), Part_time_start: $("#Operaton_start").val(), Part_time_end: $("#Operaton_End").val() };


            adminService.postAsync('Operator/SaveOperatorData', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.BindOtherFormDetails = function (id) {
            $rootScope.$emit("ShowLoading");

            adminService.postAsync('Operator/GetTicketOtherFormDetails/' + id, {}).then(function (response) {
                $scope.OperatorName = "";

                var result = response.data;

                $scope.clientEndorseDetails = result.clientEndorseDetails;
                $scope.clientEndorseFormDetails = result.clientEndorseFormDetails;
                debugger;
                $scope.pipeDetails = result.pipeDetails;
                $scope.ClientEndorsePipeDetails = result.ClientEndorsePipeDetails;

                if (result.clientEndorseDetails == null) {
                    $("#operator-client-endorse-button").show();
                    $(".for-new").show();
                    $(".for-update").hide();
                    $scope.isClientEndorseEdit = false;
                } else {
                    $("#operator-client-endorse-button").hide();
                    $(".for-new").hide();
                    $(".for-update").show();
                    $scope.isClientEndorseEdit = true;
                }


                // for basic Info details
                $scope.ticketPermit = $rootScope.permissions.filter(x => x.Form_Id == "208495");
                if ($scope.ticketPermit != undefined) {


                    if (!DataService.isEmpty(result.ticketMasterDetails)) {
                        if ($scope.ticketPermit.find(x => x.Permissions.includes("Update")) || $scope.ticketPermit.find(x => x.Permissions.includes("Read"))) {
                            var ticketMasterDetails = result.ticketMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = `/Template/Index/#/form/editEntry/${ticketMasterDetails.formID}/${ticketMasterDetails.formGroupKey}/${ticketMasterDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }

                    } else {
                        if ($scope.ticketPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
                        }

                    }


                }


                // for order details
                $scope.orderPermit = $rootScope.permissions.filter(x => x.Form_Id == "208506");
                if ($scope.orderPermit != undefined) {
                    if (!DataService.isEmpty(result.orderDetails)) {

                        if ($scope.orderPermit.find(x => x.Permissions.includes("Update")) || $scope.orderPermit.find(x => x.Permissions.includes("Read"))) {
                            var orderDetails = result.orderDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = `/Template/Index/#/form/editEntry/${orderDetails.formID}/${orderDetails.formGroupKey}/${orderDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }
                    } else {
                        if ($scope.orderPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = "/Template/Index/#/form/saveEntry/208506?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }
                }


                //        
                if (result.operatorDetails != null) {
                    debugger;
                    $scope.operatorPrimaryDetails = result.operatorDetails;

                }


                // for operator details
                $scope.operatorPermit = $rootScope.permissions.filter(x => x.Form_Id == "208508");
                if ($scope.operatorPermit != undefined) {
                    if (!DataService.isEmpty(result.operatorFormDetails)) {

                        if ($scope.operatorPermit.find(x => x.Permissions.includes("Update")) || $scope.operatorPermit.find(x => x.Permissions.includes("Read"))) {
                            //debugger
                            var operatorDetails = result.operatorFormDetails;
                            $scope.operatorDetails = result.operatorFormDetails;
                            $scope.OperatorName = result.operatorFormDetails.Operator_name;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            //        
                            $scope.operatorUrl = `/Template/Index/#/form/editEntry/${operatorDetails.formID}/${operatorDetails.formGroupKey}/${operatorDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.operatorPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            //        
                            $scope.operatorUrl = "/Template/Index/#/form/saveEntry/208508?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }




                // for ticket remarks data
                $scope.CanAddRemarks = false;
                $scope.remarksList = null;
                $scope.remarksPermit = $rootScope.permissions.filter(x => x.Form_Id == "208510");
                if ($scope.remarksPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketRemarksMasterDetails)) {

                        for (var i = 0; i < result.ticketRemarksMasterDetails.length; i++) {
                            result.ticketRemarksMasterDetails[i].created_at = moment(result.ticketRemarksMasterDetails[i].created_at).format("hh:mm a")
                        }
                    }

                    if ($scope.remarksPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CanAddRemarks = true;
                    }

                    if ($scope.remarksPermit.find(x => x.Permissions.includes("Read"))) {
                        $scope.remarksList = result.ticketRemarksMasterDetails;
                    }

                    //console.log(result.ticketRemarksMasterDetails, "ff");
                    //console.log($scope.remarksList, "fdfdfff");
                }


                // for ticket photo data

                $scope.CanAddPhoto = false;
                $scope.photoPermit = $rootScope.permissions.filter(x => x.Form_Id == "208511");
                if ($scope.photoPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketPhotoMasterDetails)) {
                        $("#photo-area").empty();

                        $("#photo-area").append(`<div id="owl-demo2" class="owl-carousel owl-theme"></div>`);

                        if ($scope.photoPermit.find(x => x.Permissions.includes("Read"))) {
                            for (var i = 0; i < result.ticketPhotoMasterDetails.length; i++) {
                                var imgTag = `<img src="${result.ticketPhotoMasterDetails[i].Ticket_Media}">`;

                                if (result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".mp4") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".mov") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".WMV") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".AVI")) {


                                    imgTag = `<video src="${result.ticketPhotoMasterDetails[i].Ticket_Media}"></video>`;
                                }
                                $("#owl-demo2").append(`<div class="item" ng-repeat="photo in ticketPhotoList">
                                                        <div class="item-inner">
                                                            <a href="${result.ticketPhotoMasterDetails[i].Ticket_Media}" target="_blank">
                                                                <div class="pro-im">
                                                                    ${imgTag}
                                                                </div>
                                                            </a>
                                                            <div class="pro-text">
                                                                <div class="p1">${result.ticketPhotoMasterDetails[i].Created_User_Id}</div>
                                                                <div class="p2">${moment(result.ticketPhotoMasterDetails[i].created_at).format("YYYY-MM-DD")}</div>
                                                                <div class="p3">${moment(result.ticketPhotoMasterDetails[i].created_at).format("hh:mm a")}</div>
                                                            </div>
                                                        </div>
                                                    </div>`);

                            }
                            $scope.ticketPhotoList = result.ticketPhotoMasterDetails;
                            $("#owl-demo2").owlCarousel({
                                loop: false,
                                margin: 10,
                                dots: false,
                                responsiveClass: true,
                                responsive: {
                                    0: {
                                        items: 1.5,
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

                    if ($scope.photoPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CanAddPhoto = true;
                    }

                }



                // for part time Master Details
                $scope.partTimePermit = $rootScope.permissions.filter(x => x.Form_Id == "208509");
                if ($scope.partTimePermit != undefined) {

                    if (!DataService.isEmpty(result.partTimeMasterDetails)) {
                        if ($scope.partTimePermit.find(x => x.Permissions.includes("Update")) || $scope.partTimePermit.find(x => x.Permissions.includes("Read"))) {
                            var partTimeMasterDetails = result.partTimeMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.partTimeUrl = `/Template/Index/#/form/editEntry/${partTimeMasterDetails.formID}/${partTimeMasterDetails.formGroupKey}/${partTimeMasterDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.partTimePermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.partTimeUrl = "/Template/Index/#/form/saveEntry/208509?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }

                }



                // for operator report Details
                $scope.operatorReportPermit = $rootScope.permissions.filter(x => x.Form_Id == "208512");
                if ($scope.operatorReportPermit != undefined) {

                    if (!DataService.isEmpty(result.operatorReportDetails)) {
                        if ($scope.operatorReportPermit.find(x => x.Permissions.includes("Update")) || $scope.operatorReportPermit.find(x => x.Permissions.includes("Read"))) {
                            var operatorReportDetails = result.operatorReportDetails;
                            $scope.operatorReportDetails = result.operatorReportDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = `/Template/Index/#/form/editEntry/${operatorReportDetails.formID}/${operatorReportDetails.formGroupKey}/${operatorReportDetails.Id}?popup=1`;
                            //setTimeout(function () {
                            //            
                            //    $("#Stone_Qty_Readonly").val(operatorReportDetails.Stone_Quantity);
                            //}, 5000)
                        }

                    } else {
                        if ($scope.operatorReportPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = "/Template/Index/#/form/saveEntry/208512?cname=Ticket_Id&value=" + $stateParams.Id;

                            setTimeout(function () {

                            }, 5000);

                        }

                    }

                }



                // for trailer Details

                //        
                $scope.trailerPermit = $rootScope.permissions.filter(x => x.Form_Id == "208513");
                if ($scope.trailerPermit != undefined) {
                    if (!DataService.isEmpty(result.trailerMasterDetails)) {
                        if ($scope.trailerPermit.find(x => x.Permissions.includes("Update")) || $scope.trailerPermit.find(x => x.Permissions.includes("Read"))) {
                            var trailerMasterDetails = result.trailerMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.trailerUrl = `/Template/Index/#/form/editEntry/${trailerMasterDetails.formID}/${trailerMasterDetails.formGroupKey}/${trailerMasterDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.trailerPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.trailerUrl = "/Template/Index/#/form/saveEntry/208513?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }



                // for delivery Details
                $scope.deliveryPermit = $rootScope.permissions.filter(x => x.Form_Id == "208514");
                if ($scope.deliveryPermit != undefined) {
                    if (!DataService.isEmpty(result.deliveryMasterDetails)) {
                        if ($scope.deliveryPermit.find(x => x.Permissions.includes("Update")) || $scope.deliveryPermit.find(x => x.Permissions.includes("Read"))) {
                            var deliveryMasterDetails = result.deliveryMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.deliveryUrl = `/Template/Index/#/form/editEntry/${deliveryMasterDetails.formID}/${deliveryMasterDetails.formGroupKey}/${deliveryMasterDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.deliveryPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.deliveryUrl = "/Template/Index/#/form/saveEntry/208514?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }



                // for claim form
                $scope.claimPermit = $rootScope.permissions.filter(x => x.Form_Id == "208517");
                if ($scope.claimPermit != undefined) {
                    if (!DataService.isEmpty(result.claimFormMasterDetails)) {

                        if ($scope.claimPermit.find(x => x.Permissions.includes("Update")) || $scope.claimPermit.find(x => x.Permissions.includes("Read"))) {
                            var claimFormMasterDetails = result.claimFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.claimFormUrl = `/Template/Index/#/form/editEntry/${claimFormMasterDetails.formID}/${claimFormMasterDetails.formGroupKey}/${claimFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($scope.claimPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.claimFormUrl = "/Template/Index/#/form/saveEntry/208517?cname=Ticket_Id&value=" + $stateParams.Id + "&popup=2";
                        }

                    }
                }



                // for gas refill form
                $scope.gasRefillPermit = $rootScope.permissions.filter(x => x.Form_Id == "208518");
                if ($scope.gasRefillPermit != undefined) {
                    if (!DataService.isEmpty(result.gasRefillFormMasterDetails)) {

                        if ($scope.gasRefillPermit.find(x => x.Permissions.includes("Update")) || $scope.gasRefillPermit.find(x => x.Permissions.includes("Read"))) {
                            var gasRefillFormMasterDetails = result.gasRefillFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.gasRefillFormUrl = `/Template/Index/#/form/editEntry/${gasRefillFormMasterDetails.formID}/${gasRefillFormMasterDetails.formGroupKey}/${gasRefillFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($scope.gasRefillPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.gasRefillFormUrl = "/Template/Index/#/form/saveEntry/208518?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }



                // for repair form
                $scope.repairPermit = $rootScope.permissions.filter(x => x.Form_Id == "208519");
                if ($scope.repairPermit != undefined) {
                    if (!DataService.isEmpty(result.repairFormMasterDetails)) {

                        if ($scope.repairPermit.find(x => x.Permissions.includes("Update")) || $scope.repairPermit.find(x => x.Permissions.includes("Read"))) {
                            var repairFormMasterDetails = result.repairFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.repairFormUrl = `/Template/Index/#/form/editEntry/${repairFormMasterDetails.formID}/${repairFormMasterDetails.formGroupKey}/${repairFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($scope.repairPermit.find(x => x.Permissions.includes("Add"))) {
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

                }, 1500);


            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.entryPageCustom = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();

            newWindow = window.open(baseUrl + "#/form/saveEntry/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);
                    $scope.BindOtherFormDetails($stateParams.Id);
                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };

        $scope.PrintEndorseForm = function () {

            $rootScope.$emit("ShowLoading");
            adminService.postAsync('Operator/PrintEndorseForm', { Id: $scope.clientEndorseDetails.Id }).then(function (response) {
                if (response.data.Status == true) {
                    window.open(response.data.Data, "_blank");
                    $rootScope.$emit("HideLoading");
                } else {
                    alert($scope.translation.unable_to_create_pdf);
                    $rootScope.$emit("HideLoading");
                }

            });
        }

        $scope.ClientEndorse = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();


            /*location.href = baseUrl + "#/ClientEndorse/" + formId + '?popup=2' + extraParam, 'example', params;*/
            newWindow = window.open(baseUrl + "#/ClientEndorse/" + formId + '?popup=2' + extraParam, 'example', params, true);
            //Index#/ClientEndorse/208530?Id=14
            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {

                    clearInterval(timer);
                    window.location.reload();
                }
            }, 500);
        };



        $scope.SaveOperatorClientEndorse = function () {

            //if ($("#CE_Password").val() == "") {
            //    swal("warning!", $scope.translation.please_enter_password, "warning")
            //    return false;
            //}

            if (signaturePad.isEmpty()) {

                swal("warning!", $scope.translation.please_provide_signature, "warning")
                return false;
            }

            var Signature = signaturePad.toDataURL('image/png');

            var data = { TicketId: $stateParams.Id, Client_endorse_remark: $("#CE_Client_remarks").val(), Password: $("#CE_Password").val(), Signature: Signature };

            $scope.ClientEndorsePipeDetails.forEach(x => {
                x.Fixed_Pipe_Quantity = $("#fixed-pipe-quantity_" + x.Id).val();
                x.Loose_Pipe_Quantity = $("#loose-pipe-quantity_" + x.Id).val();
            })

            var pipeDetailsData = $scope.ClientEndorsePipeDetails;

            var finalData = {
                StoneQuantity: $("#CE_Stone_quantity").val(),
                OperationStart: $("#CE_Operation_Start").val(),
                OperationEnd: $("#CE_Operation_End").val(),
                PartTimeStart: $("#CE_PartTime_Start").val(),
                PartTimeEnd: $("#CE_PartTime_End").val(),
                endorse: data,
                pipeDetails: pipeDetailsData
            };

            adminService.postAsync('Operator/SaveClienEndorse', finalData).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', response.data.Message);
                    setTimeout(function () {
                        window.location.reload();
                    }, 2000);

                }

                else {
                    notifierService.notifyMessage('error', 'error', response.data.Message);
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };



        $scope.OperationStart = function () {
            adminService.postAsync('Operator/OperationStart/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {

                    $("#Operaton_start").val(response.data.Data);
                    $("#button_Start").hide();
                    $("#button_End").show();
                    notifierService.notifyMessage('success', 'success', 'Operation started !');

                    setTimeout(function () { location.reload(); }, 2000);

                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.OperationFnish = function () {
            adminService.postAsync('Operator/OperationFnish/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {
                    $("#Operaton_End").val(response.data.Data);
                    $("#button_End").hide();
                    setTimeout(function () { location.reload(); }, 2000);
                    notifierService.notifyMessage('success', 'success', 'Operation finished !');
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };





        $scope.CustomId = '';
        $scope.CustomEdit = false;

        $scope.openRemarksForm = function () {

            $scope.entryPageCustom(208510, false, null, "Remarks", "&cname=Ticket_Id&value=" + $stateParams.Id);

        }

        $scope.openPhotosForm = function () {

            $scope.entryPageCustom(208511, false, null, "Photos", "&cname=Ticket_Id&value=" + $stateParams.Id);

        }

        $scope.openClientEndorseForm = function () {

            $scope.ClientEndorse(208530, false, null, "Client endorse", "&Id=" + $stateParams.Id);


        }


        $scope.getUserAccessibility();
        let t = setInterval(function () {
            $rootScope.$emit("ShowLoading");
        }, 100);

        if ($scope.isEdit) {
            $scope.ticketNo = String("00000" + $stateParams.Id).slice(-5);
            $("#ticket-no-area").show();

            $scope.BindOtherFormDetails($stateParams.Id);


            setTimeout(function () {
                t = clearInterval(t);
                $("div[loaderAttribute=IND_loading]").removeClass("active");
                $rootScope.$emit("HideLoading");
            }, 1500);

        } else {
            $("#ticket-no-area").hide();

        }

    });

    FormGeneratorApp.controller('OperatorClaimFormController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $rootScope.$emit("ShowLoading");

        var a = window.location.href.split('/')

        $scope.removeRow = function (ind) {

            $scope.ClaimList.splice(ind, 1);

            if ($scope.ClaimList.length == 0) {
                var Claim = angular.copy($scope.ClaimObject);
                $scope.ClaimList.push(Claim);
            }

        }

        //$("#myForm").on("submit", function () {
        //    $scope.SubmitClaims();
        //})

        $scope.SubmitClaims = function (form) {

            //$scope.finalList = $scope.ClaimList.filter(x => x.isNew);

            //if ($scope.finalList.length == 0) {
            //    alert("No claims to submit.");
            //    return;
            //} else {

            //    if ($scope.finalList.find(x => x.Start_point == "" || x.End_point == "" || x.Amount == "")) {
            //        alert("Claims can not be saved empty")
            //        return;
            //    }

            //}

            if (form.$valid) {

                $scope.invalid = false;

                var formData = new FormData();
                /*formData = angular.copy($scope.ClaimList);*/
                for (var i = 0; i < $scope.ClaimList.length; i++) {
                    if ($("input[name=Amount_recipt_" + i + "]").get(0).files.length > 0) {
                        if (!($("input[name=Amount_recipt_" + i + "]").get(0).files[0].type.includes("image") || $("input[name=Amount_recipt_" + i + "]").get(0).files[0].type.includes("pdf"))) {
                            alert($scope.translation.Please_select_image_or_pdf_file_only)
                            return;
                        }
                    }

                    formData.append("Start_point_" + i, $scope.ClaimList[i].Start_point)
                    formData.append("End_point_" + i, $scope.ClaimList[i].End_point)
                    formData.append("Amount_" + i, $scope.ClaimList[i].Amount)
                    formData.append("Ticket_Id_" + i, $scope.ClaimList[i].Ticket_Id)
                    formData.append("Id_" + i, $scope.ClaimList[i].Id)
                    formData.append("Amount_recipt_" + i, $("input[name=Amount_recipt_" + i + "]").get(0).files[0])
                    /* $scope.ClaimList[i].Amount_recipt = $("input[name=Amount_recipt_" + i + "]").get(0).files[0];*/
                }

                formData.append("DataCount", $scope.ClaimList.length);

                console.log(formData);

                $.ajax({
                    url: "Operator/SaveClaimFormData/",
                    method: "POST",
                    data: formData,
                    contentType: false,
                    processData: false,
                    success: function (response) {
                        if (response.Status) {
                            notifierService.notifyMessage("success", "Success", "Claims saved successfully!")
                            $scope.getClaims();
                        }
                    },
                    error: function () {

                    }
                })
            } else {
                $scope.invalid = true;
            }



        }

        $scope.getClaims = function () {
            $scope.ClaimObject = {
                Id: null,
                Start_point: "",
                End_point: "",
                Amount: "",
                Amount_recipt: "",
                Ticket_Id: a[a.length - 1],
                isRemovable: true,
                English_Name: "",
                Claim_Status: "Draft"
            };

            $scope.ClaimList = [];

            adminService.postAsync('Operator/GetClaimFormData/', { TicketId: a[a.length - 1] }).then(function (response) {
                //        
                if (response.data.Status) {
                    for (var i = 0; i < response.data.Data.length; i++) {
                        $scope.ClaimList.push(response.data.Data[i])
                        $scope.ClaimList[i].isRemovable = false;

                    }

                    if ($scope.ClaimList.length == 0) {
                        var Claim = angular.copy($scope.ClaimObject);
                        $scope.ClaimList.push(Claim);
                        $scope.ClaimList[0].isRemovable = false;
                    }

                }

            });
        }

        $scope.getClaims();

        $scope.addNewLine = function () {
            if ($scope.ClaimList.length < 4) {
                var Claim = angular.copy($scope.ClaimObject);
                $scope.ClaimList.push(Claim);
            } else {
                alert($scope.translation.You_have_already_added_4_claims);
            }

        }

        if ($scope.isEdit) {

        } else {

        }

    });


    FormGeneratorApp.controller('OperatorTicketMasterController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $scope.gosaveForm = function (formId) {

            if (formId == "208491") {
                $state.go("contractentry", { formId: formId })
            }
            else if (formId == "208501") {
                $state.go("itemtemplatesentry", { formId: formId })
            }
            else if (formId == "208495") {
                $state.go("ticketadd", { formId: formId })
            }
            else {
                $state.go("saveFormEntryData", { formId: formId })
            }
        }


        $scope.currentFormId = "208495"
        $scope.hasCreateAccess = checkAccess($scope.currentFormId, "Add");
        $scope.hasDeleteAccess = checkAccess($scope.currentFormId, "Delete");

        $scope.TicketMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Edit, field: "Edit", formatter: function (cell, formatter) {
                        return `<a href="#/ticket/View/208495/${cell.getData().formGroupKey}/${cell.getData().Id}" class="btn btn-primary" style="color:white; padding-top:2px;"><i class="bi bi-info-circle"></i></a>`
                    }, download: false
                },
                {
                    title: $scope.translation.Ticket + ' #', field: 'Ticket_No', headerFilter: "input"
                },
                {
                    title: $scope.translation.Status, field: 'Status', formatter: function (cell, formatter) {
                        return $scope.translation[cell.getData().Status];
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return $scope.translation[value];
                    }, headerFilter: "input"
                },

                { title: $scope.translation.Customer_Name, field: 'Customer_Name', headerFilter: "input" },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref', headerFilter: "input" },
                {
                    title: $scope.translation.Work_Date, field: 'Start_Date', formatter: function (cell, formatter) {
                        return moment(cell.getData().Start_Date).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
                { title: $scope.translation.Site_name, field: 'Site_Name', headerFilter: "input" },
                { title: $scope.translation.Site_Location, field: 'Site_Address', headerFilter: "input" },
                { title: "PO#", field: 'Purchase_Order_Number', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Person, field: 'Site_Contact_Person', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Phone, field: 'Site_Contact_Phone', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Email, field: 'Site_Contact_Email', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Fax, field: 'Site_Contact_Fax', headerFilter: "input" },
                { title: $scope.translation.Substitute_Mortar, field: 'Cement_Mortar_Alternate', headerFilter: "input" },
                { title: $scope.translation.Towing, field: 'Towing', headerFilter: "input" },
                { title: $scope.translation.Whole_Day, field: 'Whole_Day', headerFilter: "input" },
                { title: $scope.translation.Include_Oil, field: 'Include_Oil', headerFilter: "input" },
                { title: $scope.translation.Start_Time, field: 'Start_Time', headerFilter: "input" },
                { title: $scope.translation.End_Time, field: 'End_Time', headerFilter: "input" },
                {
                    title: $scope.translation.Created_At, field: 'created_at', formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
            ];

            var removeColumns = ['Edit', 'created_at', 'updated_at', 'updated_by'];
            $scope.filterFieldsList = columns.filter(x => !removeColumns.find(y => y == x.field));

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
                    ajaxURL: BASE_URL + "Operator/GetOperatorTicketMaster/",
                    ajaxConfig: "POST", //ajax HTTP request type
                    ajaxContentType: "json",
                    ajaxParams: {}, //ajax parameters
                    ajaxProgressiveLoad: "scroll",
                    ajaxProgressiveLoadScrollMargin: 75,
                    ajaxRequesting: function (url, params) {

                        var called = true;
                        if ($scope.filterBy.filterByValue) {
                            params.filter = {};
                            params.filter.field = $scope.filterBy.fieldByRecord;
                            params.filter.type = $scope.filterBy.filterByType;
                            params.filter.value = $scope.filterBy.filterByValue;
                        }
                        else {
                            params.filter = {};
                            if ($scope.filterBy.filterByType == 'Blank') {
                                params.filter.field = $scope.filterBy.fieldByRecord;
                                params.filter.type = $scope.filterBy.filterByType;
                                params.filter.value = '';

                            }
                            if ($scope.filterBy.filterByType == 'NotBlank') {
                                params.filter.field = $scope.filterBy.fieldByRecord;
                                params.filter.type = $scope.filterBy.filterByType;
                                params.filter.value = '';

                            }
                        }





                        var temp = _.filter(params.filters, function (fltr) {
                            var exists = _.findWhere($scope.formAllDatafields, { name: fltr.field });
                            if (!DataService.isEmpty(exists)) {
                                //if (exists.type == "checkbox-group") {
                                //    fltr.value = fltr.value == "Yes" ? "true" : "false";
                                //}
                            }
                            return typeof fltr.value == "object"
                        });
                        if (params.sorters?.length == 0) {
                            params.sorters.push({ field: "created_at", dir: "asc" });
                        }
                        if (!DataService.isEmpty(temp)) {
                            if (typeof temp[0].value == "object")
                                called = false;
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
                $scope.tabulator2 = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };



        $scope.init = function () {
            $scope.filterFieldsList = [];
            $scope.filterBy = {};
            $scope.TicketMaster();
        }

        $scope.uploaddownloadPopup = function () {
            var title = "";

            title = $scope.translation.Download
            $scope.currentFormType = 0;

            var dialog = $ngBootbox.customDialog({
                templateUrl: 'uploaddownload.html',
                title: title,
                scope: $scope,
                size: "large"
                //  buttons: $scope.customDialogButtons 
            });
        };

        $scope.exportAll = function (type) {
            var data = "";

            var fileNameDownload = "Ticket_Master";
            fileNameDownload = fileNameDownload.split(" ").join("");
            var dataformatFile = moment(new Date());
            fileNameDownload = fileNameDownload + "_" + dataformatFile.format("DD_MM_YYYY") + "_" + dataformatFile.format("HH:MM:SS");
            switch (type) {
                case 1:
                    $scope.tabulator2.download("json", fileNameDownload + ".json");
                    break;
                case 2:
                    $scope.tabulator2.download("xlsx", fileNameDownload + ".xlsx", { sheetName: "sheet1" });
                    break;
                case 3:
                    //tabulator.download(fileFormatter, "test.txt");
                    $scope.tabulator2.download("csv", fileNameDownload + ".csv", { delimiter: ",", bom: true });
                    break;
                case 4:
                    $scope.tabulator2.download("pdf", fileNameDownload + ".pdf", {
                        orientation: "portrait", //set page orientation to portrait
                        title: "Ticket Master" //add title to report
                        , bom: true
                        //autoTable: { //advanced table styling
                        //    styles: {
                        //        fillColor: [100, 255, 255]
                        //    },
                        //    columnStyles: {
                        //        id: { fillColor: 255 }
                        //    },
                        //    margin: { top: 60 },
                        //},
                        //documentProcessing: function (doc) {
                        //    //carry out an action on the doc object
                        //}
                    });
                    break;
                case 5:
                    data = 1;
                    if ($scope.selectedDeletedRecordList.length == 1) {
                        var temp = $scope.selectedDeletedRecordList[0];
                        var path = mainService.getCurrentEndPointUrl() + "/downloadExcel?formId=" + (!DataService.isEmpty(temp.formId) ? temp.formId : temp.formID) + "&formgroupkey='" + (!DataService.isEmpty(temp.formgroupkey) ? temp.formgroupkey : temp.formGroupKey) + "'&id=" + temp.Id + "&uid=" + $scope.userDetail.uid + "";

                        var filename = $scope.formDetailsDataInfo.xlsFile;
                        if (!DataService.isEmpty(filename)) {
                            downloadFileFunc(filename, path);
                        } else {
                            notifierService.notifyMessage('error', 'Download Excel', 'Excel File doesnot exists!');
                        }

                    } else {
                        notifierService.notifyMessage('error', 'Download Excel', 'Select atleast one record only');
                    }
                    break;
                case 6:
                    var path = BASE_URL + "Operator/ExportOperatorTicketMasterList/";
                    downloadFileFunc("", path);
                    break;
                case 7:
                    var temp = {};
                    temp.formId = $scope.currentFormId;
                    var path = mainService.getCurrentEndPointUrl() + "/downloadFiles/" + (!DataService.isEmpty(temp.formId) ? temp.formId : temp.formID) + "/5";
                    downloadFileFunc("", path);
                    break;
                default:
                    data = "";
                    break;
            }
        };

        function downloadFileFunc(file, path) {
            window.location.href = path;
        };
        $scope.showAdvancedSearch = function () {
            $scope.isShowAdvanceSearch = !$scope.isShowAdvanceSearch;
        };

        $scope.onGroupByChange = function (data) {
            debugger;
            if (!DataService.isEmpty(data.groupByRecord)) {
                $scope.tabulator2.setGroupBy(data.groupByRecord);
            }
            else
                $scope.tabulator2.setGroupBy(null);
        };

        $scope.onFilterFieldByChange = function () {

            $scope.searchByFilter($scope.filterBy.filterByValue);

        };

        $scope.searchByFilter = function (nval) {
            $scope.TicketMaster();
        };

        $scope.$watch('filterBy.filterByValue', function (nval, oval) {

            if (oval !== nval) {
                $scope.searchByFilter(nval);
            }
        });

        $scope.clearFilter = function () {
            $scope.filterBy = {};
            $scope.tabulator2.setGroupBy(null);
            $window.location.reload();
        };
        $scope.init();
    });

    FormGeneratorApp.controller('CustomerTicketMasterController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        //$scope.gosaveForm = function (formId) {

        //    if (formId == "208491") {
        //        $state.go("contractentry", { formId: formId })
        //    }
        //    else if (formId == "208501") {
        //        $state.go("itemtemplatesentry", { formId: formId })
        //    }
        //    else if (formId == "208495") {
        //        $state.go("ticketadd", { formId: formId })
        //    }
        //    else {
        //        $state.go("saveFormEntryData", { formId: formId })
        //    }
        //}


        $scope.currentFormId = "208495"
        $scope.hasCreateAccess = checkAccess($scope.currentFormId, "Add");
        $scope.hasDeleteAccess = checkAccess($scope.currentFormId, "Delete");

        $scope.TicketMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Edit, field: "Edit", formatter: function (cell, formatter) {
                        return `<a href="#/Customer/View/208495/${cell.getData().formGroupKey}/${cell.getData().Id}" class="btn btn-primary" style="color:white; padding-top:2px;"><i class="bi bi-info-circle"></i></a>`
                    }, download: false
                },
                {
                    title: $scope.translation.Ticket + ' #', field: 'Ticket_No', headerFilter: "input"
                },
                {
                    title: $scope.translation.Status, field: 'Status', formatter: function (cell, formatter) {
                        return $scope.translation[cell.getData().Status];
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return $scope.translation[value];
                    }, headerFilter: "input"
                },

                { title: $scope.translation.Customer_Name, field: 'Customer_Name', headerFilter: "input" },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref', headerFilter: "input" },
                {
                    title: $scope.translation.Work_Date, field: 'Start_Date', formatter: function (cell, formatter) {
                        return moment(cell.getData().Start_Date).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
                { title: $scope.translation.Site_name, field: 'Site_Name', headerFilter: "input" },
                { title: $scope.translation.Site_Location, field: 'Site_Address', headerFilter: "input" },
                { title: "PO#", field: 'Purchase_Order_Number', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Person, field: 'Site_Contact_Person', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Phone, field: 'Site_Contact_Phone', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Email, field: 'Site_Contact_Email', headerFilter: "input" },
                { title: $scope.translation.Site_Contact_Fax, field: 'Site_Contact_Fax', headerFilter: "input" },
                { title: $scope.translation.Substitute_Mortar, field: 'Cement_Mortar_Alternate', headerFilter: "input" },
                { title: $scope.translation.Towing, field: 'Towing', headerFilter: "input" },
                { title: $scope.translation.Whole_Day, field: 'Whole_Day', headerFilter: "input" },
                { title: $scope.translation.Include_Oil, field: 'Include_Oil', headerFilter: "input" },
                { title: $scope.translation.Start_Time, field: 'Start_Time', headerFilter: "input" },
                { title: $scope.translation.End_Time, field: 'End_Time', headerFilter: "input" },
                {
                    title: $scope.translation.Created_At, field: 'created_at', formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
            ];

            var removeColumns = ['Edit', 'created_at', 'updated_at', 'updated_by'];
            $scope.filterFieldsList = columns.filter(x => !removeColumns.find(y => y == x.field));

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
                    ajaxURL: BASE_URL + "Customer/GetCustomerTicketMaster/",
                    ajaxConfig: "POST", //ajax HTTP request type
                    ajaxContentType: "json",
                    ajaxParams: {}, //ajax parameters
                    ajaxProgressiveLoad: "scroll",
                    ajaxProgressiveLoadScrollMargin: 75,
                    ajaxRequesting: function (url, params) {

                        var called = true;
                        if ($scope.filterBy.filterByValue) {
                            params.filter = {};
                            params.filter.field = $scope.filterBy.fieldByRecord;
                            params.filter.type = $scope.filterBy.filterByType;
                            params.filter.value = $scope.filterBy.filterByValue;
                        }
                        else {
                            params.filter = {};
                            if ($scope.filterBy.filterByType == 'Blank') {
                                params.filter.field = $scope.filterBy.fieldByRecord;
                                params.filter.type = $scope.filterBy.filterByType;
                                params.filter.value = '';

                            }
                            if ($scope.filterBy.filterByType == 'NotBlank') {
                                params.filter.field = $scope.filterBy.fieldByRecord;
                                params.filter.type = $scope.filterBy.filterByType;
                                params.filter.value = '';

                            }
                        }





                        var temp = _.filter(params.filters, function (fltr) {
                            var exists = _.findWhere($scope.formAllDatafields, { name: fltr.field });
                            if (!DataService.isEmpty(exists)) {
                                //if (exists.type == "checkbox-group") {
                                //    fltr.value = fltr.value == "Yes" ? "true" : "false";
                                //}
                            }
                            return typeof fltr.value == "object"
                        });
                        if (params.sorters?.length == 0) {
                            params.sorters.push({ field: "created_at", dir: "asc" });
                        }
                        if (!DataService.isEmpty(temp)) {
                            if (typeof temp[0].value == "object")
                                called = false;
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
                $scope.tabulator2 = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };



        $scope.init = function () {
            $scope.filterFieldsList = [];
            $scope.filterBy = {};

            $("#CustomerTicketMaster").addClass("mm-active")

            $scope.TicketMaster();
        }

        $scope.uploaddownloadPopup = function () {
            var title = "";

            title = $scope.translation.Download
            $scope.currentFormType = 0;

            var dialog = $ngBootbox.customDialog({
                templateUrl: 'uploaddownload.html',
                title: title,
                scope: $scope,
                size: "large"
                //  buttons: $scope.customDialogButtons 
            });
        };

        $scope.exportAll = function (type) {
            var data = "";

            var fileNameDownload = "Ticket_Master";
            fileNameDownload = fileNameDownload.split(" ").join("");
            var dataformatFile = moment(new Date());
            fileNameDownload = fileNameDownload + "_" + dataformatFile.format("DD_MM_YYYY") + "_" + dataformatFile.format("HH:MM:SS");
            switch (type) {
                case 1:
                    $scope.tabulator2.download("json", fileNameDownload + ".json");
                    break;
                case 2:
                    $scope.tabulator2.download("xlsx", fileNameDownload + ".xlsx", { sheetName: "sheet1" });
                    break;
                case 3:
                    //tabulator.download(fileFormatter, "test.txt");
                    $scope.tabulator2.download("csv", fileNameDownload + ".csv", { delimiter: ",", bom: true });
                    break;
                case 4:
                    $scope.tabulator2.download("pdf", fileNameDownload + ".pdf", {
                        orientation: "portrait", //set page orientation to portrait
                        title: "Ticket Master" //add title to report
                        , bom: true
                        //autoTable: { //advanced table styling
                        //    styles: {
                        //        fillColor: [100, 255, 255]
                        //    },
                        //    columnStyles: {
                        //        id: { fillColor: 255 }
                        //    },
                        //    margin: { top: 60 },
                        //},
                        //documentProcessing: function (doc) {
                        //    //carry out an action on the doc object
                        //}
                    });
                    break;
                case 5:
                    data = 1;
                    if ($scope.selectedDeletedRecordList.length == 1) {
                        var temp = $scope.selectedDeletedRecordList[0];
                        var path = mainService.getCurrentEndPointUrl() + "/downloadExcel?formId=" + (!DataService.isEmpty(temp.formId) ? temp.formId : temp.formID) + "&formgroupkey='" + (!DataService.isEmpty(temp.formgroupkey) ? temp.formgroupkey : temp.formGroupKey) + "'&id=" + temp.Id + "&uid=" + $scope.userDetail.uid + "";

                        var filename = $scope.formDetailsDataInfo.xlsFile;
                        if (!DataService.isEmpty(filename)) {
                            downloadFileFunc(filename, path);
                        } else {
                            notifierService.notifyMessage('error', 'Download Excel', 'Excel File doesnot exists!');
                        }

                    } else {
                        notifierService.notifyMessage('error', 'Download Excel', 'Select atleast one record only');
                    }
                    break;
                case 6:
                    var path = BASE_URL + "Operator/ExportOperatorTicketMasterList/";
                    downloadFileFunc("", path);
                    break;
                case 7:
                    var temp = {};
                    temp.formId = $scope.currentFormId;
                    var path = mainService.getCurrentEndPointUrl() + "/downloadFiles/" + (!DataService.isEmpty(temp.formId) ? temp.formId : temp.formID) + "/5";
                    downloadFileFunc("", path);
                    break;
                default:
                    data = "";
                    break;
            }
        };

        function downloadFileFunc(file, path) {
            window.location.href = path;
        };
        $scope.showAdvancedSearch = function () {
            $scope.isShowAdvanceSearch = !$scope.isShowAdvanceSearch;
        };

        $scope.onGroupByChange = function (data) {
            debugger;
            if (!DataService.isEmpty(data.groupByRecord)) {
                $scope.tabulator2.setGroupBy(data.groupByRecord);
            }
            else
                $scope.tabulator2.setGroupBy(null);
        };

        $scope.onFilterFieldByChange = function () {

            $scope.searchByFilter($scope.filterBy.filterByValue);

        };

        $scope.searchByFilter = function (nval) {
            $scope.TicketMaster();
        };

        $scope.$watch('filterBy.filterByValue', function (nval, oval) {

            if (oval !== nval) {
                $scope.searchByFilter(nval);
            }
        });

        $scope.clearFilter = function () {
            $scope.filterBy = {};
            $scope.tabulator2.setGroupBy(null);
            $window.location.reload();
        };
        $scope.init();
    });

    FormGeneratorApp.controller('PartTimeTicketMasterController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $scope.gosaveForm = function (formId) {

            if (formId == "208491") {
                $state.go("contractentry", { formId: formId })
            }
            else if (formId == "208501") {
                $state.go("itemtemplatesentry", { formId: formId })
            }
            else if (formId == "208495") {
                $state.go("ticketadd", { formId: formId })
            }
            else {
                $state.go("saveFormEntryData", { formId: formId })
            }
        }

        $scope.currentFormId = "208495"
        $scope.hasCreateAccess = checkAccess($scope.currentFormId, "Add");
        $scope.hasDeleteAccess = checkAccess($scope.currentFormId, "Delete");

        $scope.TicketMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Edit, field: "", formatter: function (cell, formatter) {
                        return `<a href="#/ticket/View/208495/${cell.getData().formGroupKey}/${cell.getData().Id}" class="btn btn-primary" style="color:white; padding-top:2px;"><i class="bi bi-info-circle"></i></a>`
                    }
                },
                { title: $scope.translation.Ticket + ' #', field: 'Ticket_No' },
                {
                    title: $scope.translation.Status, field: 'Status', formatter: function (cell, formatter) {
                        return $scope.translation[cell.getData().Status];
                    }
                },

                { title: $scope.translation.Customer_Name, field: 'Customer_Name' },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref' },
                {
                    title: "Work Date", field: 'Work_date', formatter: function (cell, formatter) {
                        return moment(cell.getData().Work_date).format("YYYY-MM-DD");
                    }
                },
                { title: $scope.translation.Site_name, field: 'Site_Name' },
                { title: "Site Location", field: 'Site_Address' },
                { title: "PO#", field: 'Purchase_Order_Number' },
                { title: "Site Contact Person", field: 'Site_Contact_Person' },
                { title: "Site Contact Phone", field: 'Site_Contact_Phone' },
                { title: "Site Contact Email", field: 'Site_Contact_Email' },
                { title: "Site Contact Fax", field: 'Site_Contact_Fax' },
                { title: "Substitute Mortar", field: 'Cement_Mortar_Alternate' },

                { title: "Towing", field: 'Towing' },
                { title: "Whole Day", field: 'Whole_Day' },
                { title: "Include Oil", field: 'Include_Oil' },
                { title: "Start time", field: 'Start_Time' },
                { title: "End Time", field: 'End_Time' },
                {
                    title: $scope.translation.Created_At, field: 'created_at', formatter: function (cell, formatter) {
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
                    ajaxURL: BASE_URL + "PartTimeUser/GetPartTimeTicketMaster/",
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
                $scope.tabulator2 = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.TicketMaster();
    });

    FormGeneratorApp.controller('RepairShopTicketViewController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.CurrentIFrame = "";
        $rootScope.$emit("ShowLoading");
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

            adminService.postAsync('Operator/GetTicketOtherFormDetails/' + id, {}).then(function (response) {
                $scope.OperatorName = "";

                var result = response.data;

                $scope.clientEndorseDetails = result.clientEndorseDetails;

                // for basic Info details
                $scope.ticketPermit = $rootScope.permissions.filter(x => x.Form_Id == "208495");
                if ($scope.ticketPermit != undefined) {


                    if (!DataService.isEmpty(result.ticketMasterDetails)) {
                        if ($scope.ticketPermit.find(x => x.Permissions.includes("Update")) || $scope.ticketPermit.find(x => x.Permissions.includes("Read"))) {
                            var ticketMasterDetails = result.ticketMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = `/Template/Index/#/form/editEntry/${ticketMasterDetails.formID}/${ticketMasterDetails.formGroupKey}/${ticketMasterDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }

                    } else {
                        if ($scope.ticketPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.basicInfoUrl = "/Template/Index/#/form/saveEntry/208495";
                        }

                    }


                }


                // for order details
                $scope.orderPermit = $rootScope.permissions.filter(x => x.Form_Id == "208506");
                if ($scope.orderPermit != undefined) {
                    if (!DataService.isEmpty(result.orderDetails)) {

                        if ($scope.orderPermit.find(x => x.Permissions.includes("Update")) || $scope.orderPermit.find(x => x.Permissions.includes("Read"))) {
                            var orderDetails = result.orderDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = `/Template/Index/#/form/editEntry/${orderDetails.formID}/${orderDetails.formGroupKey}/${orderDetails.Id}?popup=1&cname=Ticket_Id&value=` + $stateParams.Id;
                        }
                    } else {
                        if ($scope.orderPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.OrderUrl = "/Template/Index/#/form/saveEntry/208506?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }
                }


                // for operator details
                $scope.operatorPermit = $rootScope.permissions.filter(x => x.Form_Id == "208508");
                if ($scope.operatorPermit != undefined) {
                    if (!DataService.isEmpty(result.operatorFormDetails)) {
                        if ($scope.operatorPermit.find(x => x.Permissions.includes("Update")) || $scope.operatorPermit.find(x => x.Permissions.includes("Read"))) {
                            var operatorDetails = result.operatorFormDetails;
                            $scope.OperatorName = result.operatorFormDetails.Operator_name;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            //        
                            $scope.operatorUrl = `/Template/Index/#/form/editEntry/${operatorDetails.formID}/${operatorDetails.formGroupKey}/${operatorDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.operatorPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            //        
                            $scope.operatorUrl = "/Template/Index/#/form/saveEntry/208508?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }




                // for ticket remarks data
                $scope.CanAddRemarks = false;
                $scope.remarksList = null;
                $scope.remarksPermit = $rootScope.permissions.filter(x => x.Form_Id == "208510");
                if ($scope.remarksPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketRemarksMasterDetails)) {

                        for (var i = 0; i < result.ticketRemarksMasterDetails.length; i++) {
                            result.ticketRemarksMasterDetails[i].created_at = moment(result.ticketRemarksMasterDetails[i].created_at).format("hh:mm a")
                        }
                    }

                    if ($scope.remarksPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CanAddRemarks = true;
                    }

                    if ($scope.remarksPermit.find(x => x.Permissions.includes("Read"))) {
                        $scope.remarksList = result.ticketRemarksMasterDetails;
                    }

                    //console.log(result.ticketRemarksMasterDetails, "ff");
                    //console.log($scope.remarksList, "fdfdfff");
                }


                // for ticket photo data

                $scope.CanAddPhoto = false;
                $scope.photoPermit = $rootScope.permissions.filter(x => x.Form_Id == "208511");
                if ($scope.photoPermit != undefined) {
                    if (!DataService.isEmpty(result.ticketPhotoMasterDetails)) {
                        $("#photo-area").empty();

                        $("#photo-area").append(`<div id="owl-demo2" class="owl-carousel owl-theme"></div>`);

                        if ($scope.photoPermit.find(x => x.Permissions.includes("Read"))) {
                            for (var i = 0; i < result.ticketPhotoMasterDetails.length; i++) {
                                var imgTag = `<img src="${result.ticketPhotoMasterDetails[i].Ticket_Media}">`;

                                if (result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".mp4") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".mov") || result.ticketPhotoMasterDetails[i].Ticket_Media.includes(".MKV")) {

                                    imgTag = `<video src="${result.ticketPhotoMasterDetails[i].Ticket_Media}"></video>`;
                                }
                                $("#owl-demo2").append(`<div class="item" ng-repeat="photo in ticketPhotoList">
                                                        <div class="item-inner">
                                                            <a href="${result.ticketPhotoMasterDetails[i].Ticket_Media}" target="_blank">
                                                                <div class="pro-im">
                                                                    ${imgTag}
                                                                </div>
                                                            </a>
                                                            <div class="pro-text">
                                                                <div class="p1">${result.ticketPhotoMasterDetails[i].Created_User_Id}</div>
                                                                <div class="p2">${moment(result.ticketPhotoMasterDetails[i].created_at).format("YYYY-MM-DD")}</div>
                                                                <div class="p3">${moment(result.ticketPhotoMasterDetails[i].created_at).format("hh:mm a")}</div>
                                                            </div>
                                                        </div>
                                                    </div>`);

                            }
                            $scope.ticketPhotoList = result.ticketPhotoMasterDetails;
                            $("#owl-demo2").owlCarousel({
                                loop: false,
                                margin: 10,
                                dots: false,
                                responsiveClass: true,
                                responsive: {
                                    0: {
                                        items: 1.5,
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

                    if ($scope.photoPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CanAddPhoto = true;
                    }

                }



                // for part time Master Details
                $scope.partTimePermit = $rootScope.permissions.filter(x => x.Form_Id == "208509");
                if ($scope.partTimePermit != undefined) {

                    if (!DataService.isEmpty(result.partTimeMasterDetails)) {
                        if ($scope.partTimePermit.find(x => x.Permissions.includes("Update")) || $scope.partTimePermit.find(x => x.Permissions.includes("Read"))) {
                            var partTimeMasterDetails = result.partTimeMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.partTimeUrl = `/Template/Index/#/form/editEntry/${partTimeMasterDetails.formID}/${partTimeMasterDetails.formGroupKey}/${partTimeMasterDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.partTimePermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.partTimeUrl = "/Template/Index/#/form/saveEntry/208509?cname=Ticket_Id&value=" + $stateParams.Id;
                        }
                    }

                }



                // for operator report Details
                $scope.operatorReportPermit = $rootScope.permissions.filter(x => x.Form_Id == "208512");
                if ($scope.operatorReportPermit != undefined) {

                    if (!DataService.isEmpty(result.operatorReportDetails)) {
                        if ($scope.operatorReportPermit.find(x => x.Permissions.includes("Update")) || $scope.operatorReportPermit.find(x => x.Permissions.includes("Read"))) {
                            var operatorReportDetails = result.operatorReportDetails;
                            $scope.operatorReportDetails = result.operatorReportDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = `/Template/Index/#/form/editEntry/${operatorReportDetails.formID}/${operatorReportDetails.formGroupKey}/${operatorReportDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.operatorReportPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.operatorReportUrl = "/Template/Index/#/form/saveEntry/208512?cname=Ticket_Id&value=" + $stateParams.Id;

                            setTimeout(function () {

                            }, 5000);

                        }

                    }

                }



                // for trailer Details
                $scope.trailerPermit = $rootScope.permissions.filter(x => x.Form_Id == "208513");
                if ($scope.trailerPermit != undefined) {
                    if (!DataService.isEmpty(result.trailerMasterDetails)) {
                        if ($scope.trailerPermit.find(x => x.Permissions.includes("Update")) || $scope.trailerPermit.find(x => x.Permissions.includes("Read"))) {
                            var trailerMasterDetails = result.trailerMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.trailerUrl = `/Template/Index/#/form/editEntry/${trailerMasterDetails.formID}/${trailerMasterDetails.formGroupKey}/${trailerMasterDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.trailerPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.trailerUrl = "/Template/Index/#/form/saveEntry/208513?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }



                // for delivery Details
                $scope.deliveryPermit = $rootScope.permissions.filter(x => x.Form_Id == "208514");
                if ($scope.deliveryPermit != undefined) {
                    if (!DataService.isEmpty(result.deliveryMasterDetails)) {
                        if ($scope.deliveryPermit.find(x => x.Permissions.includes("Update")) || $scope.deliveryPermit.find(x => x.Permissions.includes("Read"))) {
                            var deliveryMasterDetails = result.deliveryMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.deliveryUrl = `/Template/Index/#/form/editEntry/${deliveryMasterDetails.formID}/${deliveryMasterDetails.formGroupKey}/${deliveryMasterDetails.Id}?popup=1`;
                        }

                    } else {
                        if ($scope.deliveryPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.deliveryUrl = "/Template/Index/#/form/saveEntry/208514?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }



                // for claim form
                $scope.claimPermit = $rootScope.permissions.filter(x => x.Form_Id == "208517");
                if ($scope.claimPermit != undefined) {
                    if (!DataService.isEmpty(result.claimFormMasterDetails)) {

                        if ($scope.claimPermit.find(x => x.Permissions.includes("Update")) || $scope.claimPermit.find(x => x.Permissions.includes("Read"))) {
                            var claimFormMasterDetails = result.claimFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.claimFormUrl = `/Template/Index/#/form/editEntry/${claimFormMasterDetails.formID}/${claimFormMasterDetails.formGroupKey}/${claimFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($scope.claimPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.claimFormUrl = "/Template/Index/#/form/saveEntry/208517?cname=Ticket_Id&value=" + $stateParams.Id + "&popup=2";
                        }

                    }
                }



                // for gas refill form
                $scope.gasRefillPermit = $rootScope.permissions.filter(x => x.Form_Id == "208518");
                if ($scope.gasRefillPermit != undefined) {
                    if (!DataService.isEmpty(result.gasRefillFormMasterDetails)) {

                        if ($scope.gasRefillPermit.find(x => x.Permissions.includes("Update")) || $scope.gasRefillPermit.find(x => x.Permissions.includes("Read"))) {
                            var gasRefillFormMasterDetails = result.gasRefillFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.gasRefillFormUrl = `/Template/Index/#/form/editEntry/${gasRefillFormMasterDetails.formID}/${gasRefillFormMasterDetails.formGroupKey}/${gasRefillFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($scope.gasRefillPermit.find(x => x.Permissions.includes("Add"))) {
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.gasRefillFormUrl = "/Template/Index/#/form/saveEntry/208518?cname=Ticket_Id&value=" + $stateParams.Id;
                        }

                    }
                }



                // for repair form
                $scope.repairPermit = $rootScope.permissions.filter(x => x.Form_Id == "208519");
                if ($scope.repairPermit != undefined) {
                    if (!DataService.isEmpty(result.repairFormMasterDetails)) {

                        if ($scope.repairPermit.find(x => x.Permissions.includes("Update")) || $scope.repairPermit.find(x => x.Permissions.includes("Read"))) {
                            var repairFormMasterDetails = result.repairFormMasterDetails;
                            $scope.CustomEdit = true;
                            $scope.CustomId = $stateParams.Id;
                            $scope.repairFormUrl = `/Template/Index/#/form/editEntry/${repairFormMasterDetails.formID}/${repairFormMasterDetails.formGroupKey}/${repairFormMasterDetails.Id}?popup=1`;
                        }

                    } else {

                        if ($scope.repairPermit.find(x => x.Permissions.includes("Add"))) {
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

                }, 1500);


            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.entryPageCustom = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();

            newWindow = window.open(baseUrl + "#/form/saveEntry/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);
                    $scope.BindOtherFormDetails($stateParams.Id);
                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };



        $scope.ClientEndorse = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();


            /*location.href = baseUrl + "#/ClientEndorse/" + formId + '?popup=2' + extraParam, 'example', params;*/
            newWindow = window.open(baseUrl + "#/ClientEndorse/" + formId + '?popup=2' + extraParam, 'example', params, true);
            //Index#/ClientEndorse/208530?Id=14
            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);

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

        $scope.openClientEndorseForm = function () {
            $scope.ClientEndorse(208530, false, null, "Client endorse", "&Id=" + $stateParams.Id);


        }


        $scope.getUserAccessibility();
        let t = setInterval(function () {
            $rootScope.$emit("ShowLoading");
        }, 100);

        if ($scope.isEdit) {
            $scope.ticketNo = String("00000" + $stateParams.Id).slice(-5);
            $("#ticket-no-area").show();

            $scope.BindOtherFormDetails($stateParams.Id);


            setTimeout(function () {
                t = clearInterval(t);
                $("div[loaderAttribute=IND_loading]").removeClass("active");
                $rootScope.$emit("HideLoading");
            }, 1500);

        } else {
            $("#ticket-no-area").hide();

        }

    });

    FormGeneratorApp.controller('GetTicketDetailsController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        if ($stateParams.Id != undefined) {
            adminService.postAsync('Operator/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
                $scope.TicketDetails = response.data.Data[0];
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        $scope.ClaimTiket = function () {
            adminService.postAsync('Operator/ClaimTicket/' + $stateParams.Id, {}).then(function (response) {


                //console.log(response,"response");

                if (response.data.Status == true) {
                    alert($scope.translation.Ticket_claimed);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.ClaimTiketParttimeUser = function () {
            adminService.postAsync('PartTimeUser/ClaimTicketParttime/' + $stateParams.Id, {}).then(function (response) {


                //console.log(response,"response");

                if (response.data.Status == true) {
                    alert($scope.translation.Ticket_claimed);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.OperationStart = function () {
            adminService.postAsync('Operator/OperationStart/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {

                    $("#Operaton_start").val(response.data.Data);
                    notifierService.notifyMessage('success', 'success', 'Operation started !');

                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.OperationFnish = function () {
            adminService.postAsync('Operator/OperationFnish/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {
                    $("#Operaton_End").val(response.data.Data);
                    notifierService.notifyMessage('success', 'success', 'Operation finished !');
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.SaveOperatorClientEndorse = function () {

            if ($("#Password").val() == "") {
                swal("warning!", $scope.translation.please_enter_password, "warning")
                return false;
            }

            if (signaturePad.isEmpty()) {

                swal("warning!", $scope.translation.please_provide_signature, "warning")
                return false;
            }

            var Signature = signaturePad.toDataURL('image/png');




            var data = { TicketId: $stateParams.Id, Client_endorse_remark: $("#Client_endorse_remark").val(), Password: $("#Password").val(), Signature: Signature };

            adminService.postAsync('Operator/SaveClienEndorse', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    setTimeout(function () {
                        var data = UpdateTicketStatus($stateParams.Id, "Completed");
                        if (data.Status)
                            window.close();
                    }, 2000);

                }

                else {
                    notifierService.notifyMessage('error', 'error', response.data.Message);
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };





    });

    FormGeneratorApp.controller('GetSalesPersonTicketDetailsController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        adminService.postAsync('Operator/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];

        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        $scope.DispatchTicket = function () {

            if ($scope.TicketDetails.Status == "Published" || $scope.TicketDetails.Status == "Wait for sign" || $scope.TicketDetails.Status == "Completed" || $scope.TicketDetails.Status == "Cancelled") {

                if ($scope.TicketDetails.Status == "Cancelled") {
                    notifierService.notifyMessage('warning', 'Warning', 'Ticket is Cancelled!');
                    return;
                }

                if ($scope.TicketDetails.Status == "Published" || $scope.TicketDetails.Status == "Wait for sign") {
                    notifierService.notifyMessage('warning', 'Warning', 'Ticket is already Dispatched!');
                    return;
                }

                if ($scope.TicketDetails.Status == "Completed") {
                    notifierService.notifyMessage('warning', 'Warning', 'Ticket is already Completed!');
                    return;
                }
            }

            if (confirm("Are you sure you want to dispatch this ticket?")) {

                var resp = UpdateTicketStatus($scope.TicketDetails.Id, "Published");

                if (resp.Status) {
                    notifierService.notifyMessage('success', 'Success', 'Ticket Dispatched Successfully');
                    setTimeout(function () {
                        window.location.reload();
                    }, 2500)
                }

            }
        }

        $scope.ClaimTiket = function () {
            adminService.postAsync('Operator/ClaimTicket/' + $stateParams.Id, {}).then(function (response) {


                //console.log(response,"response");

                if (response.data.Status == true) {
                    alert($scope.translation.Ticket_claimed);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.ClaimTiketParttimeUser = function () {
            adminService.postAsync('PartTimeUser/ClaimTicketParttime/' + $stateParams.Id, {}).then(function (response) {


                //console.log(response,"response");

                if (response.data.Status == true) {
                    alert($scope.translation.Ticket_claimed);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.OperationStart = function () {
            adminService.postAsync('Operator/OperationStart/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {

                    $("#Operaton_start").val(response.data.Data);
                    notifierService.notifyMessage('success', 'success', 'Operation started !');

                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.OperationFnish = function () {
            adminService.postAsync('Operator/OperationFnish/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {
                    $("#Operaton_End").val(response.data.Data);
                    notifierService.notifyMessage('success', 'success', 'Operation finished !');
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.SaveOperatorClientEndorse = function () {

            if ($("#Password").val() == "") {
                swal("warning!", $scope.translation.please_enter_password, "warning")
                return false;
            }

            if (signaturePad.isEmpty()) {

                swal("warning!", $scope.translation.please_provide_signature, "warning")
                return false;
            }

            var Signature = signaturePad.toDataURL('image/png');




            var data = { TicketId: $stateParams.Id, Client_endorse_remark: $("#Client_endorse_remark").val(), Password: $("#Password").val(), Signature: Signature };
            adminService.postAsync('Operator/SaveClienEndorse', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    setTimeout(function () {
                        window.close();
                    }, 2000);

                }

                else {
                    notifierService.notifyMessage('error', 'error', response.data.Message);
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };





    });



    FormGeneratorApp.controller('GetGasStationTicketDetailsController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        adminService.postAsync('GaisStation/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


        adminService.postAsync('Operator/GetTicketOtherFormDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.OperatorName = "";

            var result = response.data;
            //        
            // for gas refill form
            $scope.gasRefillPermit = $rootScope.permissions.filter(x => x.Form_Id == "208518");
            if ($scope.gasRefillPermit != undefined) {
                if (!DataService.isEmpty(result.gasRefillFormMasterDetails)) {

                    if ($scope.gasRefillPermit.find(x => x.Permissions.includes("Update")) || $scope.gasRefillPermit.find(x => x.Permissions.includes("Read"))) {
                        var gasRefillFormMasterDetails = result.gasRefillFormMasterDetails;
                        $scope.CustomEdit = true;
                        $scope.CustomId = $stateParams.Id;
                        $scope.gasRefillFormUrl = `/Template/Index/#/form/editEntry/${gasRefillFormMasterDetails.formID}/${gasRefillFormMasterDetails.formGroupKey}/${gasRefillFormMasterDetails.Id}?popup=1`;
                    }

                } else {

                    if ($scope.gasRefillPermit.find(x => x.Permissions.includes("Add"))) {
                        $scope.CustomEdit = true;
                        $scope.CustomId = $stateParams.Id;
                        $scope.gasRefillFormUrl = "/Template/Index/#/form/saveEntry/208518?cname=Ticket_Id&value=" + $stateParams.Id;
                    }

                }
            }


            setTimeout(function () {
                var iframes = document.querySelectorAll("iframe");
                for (var i = 0; i < iframes.length; i++) {
                    resizeIFrameToFitContent(iframes[i]);
                }

            }, 1500);


        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


    });

    FormGeneratorApp.controller('GetRepairShopTicketDetailsController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        adminService.postAsync('RepairShop/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


    });







    FormGeneratorApp.controller('GetTicketDetailsPartTimeController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        adminService.postAsync('PartTimeUser/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


        adminService.postAsync('PartTimeUser/GetParttimedetailsbyTicketId/' + $stateParams.Id, {}).then(function (response) {

            $scope.PartTimeUserDetails = response.data.Data;

        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


        adminService.postAsync('PartTimeUser/GetUserDetails/', {}).then(function (res) {
            $scope.UserInfo = res.data[0];

            $rootScope.$emit("HideLoading");
        }, function (err) {
            $rootScope.$emit("HideLoading");
        });


        $scope.OperationStartPartTime = function () {
            adminService.postAsync('PartTimeUser/OperationStart/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {

                    $("#Operaton_start").val(response.data.Data);
                    $("#button_Start").hide();
                    $("#button_End").show();
                    notifierService.notifyMessage('success', 'success', 'Operation started !');

                    setTimeout(function () { location.reload(); }, 2000);

                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.OperationFnishPartTime = function () {
            adminService.postAsync('PartTimeUser/OperationFnish/' + $stateParams.Id, {}).then(function (response) {
                if (response.data.Status == true) {
                    $("#Operaton_End").val(response.data.Data);
                    $("#button_End").hide();
                    notifierService.notifyMessage('success', 'success', 'Operation finished !');

                    setTimeout(function () { location.reload(); }, 2000);
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.SavePartTimeData = function () {
            /*var data = { Id: $scope.PartTimeUserDetails.Id, TicketId: $stateParams.Id, Part_time_remarks: $("#Part_time_remarks").val(), Part_time_start: $("#Operaton_start").val(), Part_time_end: $("#Operaton_End").val() };*/

            var TempPartTimeUserDetails = angular.copy($scope.PartTimeUserDetails);

            if (TempPartTimeUserDetails == null) {
                alert($scope.translation.This_operation_is_not_started_or_finished);

            } else {
                var data = { Id: $scope.PartTimeUserDetails.Id, TicketId: $stateParams.Id, Part_time_remarks: $("#Part_time_remarks").val() };

                adminService.postAsync('PartTimeUser/SaveParttimeData', data).then(function (response) {
                    if (response.data.Status == true) {
                        notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    }

                }, function (err) {
                    notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                    $rootScope.$emit("HideLoading");
                });
            }


        };

        $scope.SaveOperatorClientEndorse = function () {

            if ($("#CE_Password").val() == "") {
                swal("warning!", $scope.translation.please_enter_password, "warning")
                return false;
            }

            if (signaturePad.isEmpty()) {

                swal("warning!", $scope.translation.please_provide_signature, "warning")
                return false;
            }

            var Signature = signaturePad.toDataURL('image/png');



            var data = { TicketId: $stateParams.Id, Client_endorse_remark: $("#CE_Client_remarks").val(), Password: $("#CE_Password").val(), Signature: Signature };
            var finalData = {
                StoneQuantity: $("#CE_Stone_quantity").val(),
                endorse: data
            };

            adminService.postAsync('Operator/SaveClienEndorse', finalData).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    setTimeout(function () {
                        window.location.reload();
                    }, 2000);

                }

                else {
                    notifierService.notifyMessage('error', 'error', response.data.Message);
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        adminService.postAsync('PartTimeUser/GetTicketOtherFormDetails/' + $stateParams.Id, {}).then(function (response) {

            var result = response.data;
            //        
            // for part time Master Details
            $scope.operatorDetails_parttime = result.operatorDetails;

            $scope.clientEndorseFormDetails_parttime = result.clientEndorseFormDetails;

            if (!result.clientEndorseDetails) {
                $("#part-time-client-endorse-button").show();
                $(".for-new-part-time").show();
                $(".for-update-part-time").hide();
            } else {
                $("#part-time-client-endorse-button").hide();
                $(".for-new-part-time").hide();
                $(".for-update-part-time").show();
            }

        }, function (err) {

            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


    });

    FormGeneratorApp.controller('OperatorWorkHistoryController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $scope.WorkHistoryMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Action, field: "", formatter: function (cell, formatter) {
                        return `<a href="#/ticket/View/208495/${cell.getData().formGroupKey}/${cell.getData().Ticket_Id}" class="btn btn-primary" style="color:white; padding-top:2px;"><i class="bi bi-info-circle"></i></a>`
                    }
                },
                {
                    title: $scope.translation.Date, field: 'created_at', formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD");
                    }
                },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref' },
                { title: $scope.translation.Site_name, field: 'Site_Name' },
                {
                    title: $scope.translation.Status, field: 'Status', formatter: function (cell, formatter) {
                        return $scope.translation[cell.getData().Status]
                    }
                },
                {
                    title: $scope.translation.Claim_status, field: 'Claim_Status',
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
                    ajaxURL: BASE_URL + "Operator/GetOperatorWorkHistory/",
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
                $scope.tabulator2 = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.WorkHistoryMaster();
    });

    FormGeneratorApp.controller('PartTimeWorkHistoryController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $scope.WorkHistoryMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Action, field: "", formatter: function (cell, formatter) {
                        return `<a href="#/ticket/View/208495/${cell.getData().formGroupKey}/${cell.getData().Ticket_Id}" class="btn btn-primary" style="color:white; padding-top:2px;"><i class="bi bi-info-circle"></i></a>`
                    }
                },
                {
                    title: $scope.translation.Date, field: 'created_at', formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD");
                    }
                },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref' },
                { title: $scope.translation.Site_name, field: 'Site_Name' },
                {
                    title: $scope.translation.Status, field: 'Status', formatter: function (cell, formatter) {
                        return $scope.translation[cell.getData().Status]
                    }
                }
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
                    ajaxURL: BASE_URL + "Operator/GetOperatorWorkHistory/",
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
                $scope.tabulator2 = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };

        $scope.WorkHistoryMaster();
    });

    FormGeneratorApp.controller('PipeDeliveryReturnConroller', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");

        adminService.postAsync('DeliveryDriver/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        adminService.postAsync('DeliveryDriver/GetdeliveryItemsByTicketId/' + $stateParams.Id, {}).then(function (response) {
            $scope.DeliverItem = response.data.Data;
            console.log(response.data.Data, "DeliverItem");
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        adminService.postAsync('DeliveryDriver/GetReturnItemsByTicketId/' + $stateParams.Id, {}).then(function (response) {
            $scope.ReturnItem = response.data.Data;

        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


        $("#Pipe_delivery_date").datetimepicker({
            format: "yyyy-mm-dd",
            assumeNearbyYear: true,
            autoclose: true,
            todayBtn: true,
            todayHighlight: true,
            //weekStart: '1',
            minView: 2,
            viewMode: 'days',
            pickerPosition: "bottom-left"
        }).on('changeDate', function (e) {
            // Revalidate the date field
            $('#customForm').formValidation('revalidateField', "Pipe_delivery_date");
        });


        $("#Pipe_Return_date").datetimepicker({
            format: "yyyy-mm-dd",
            assumeNearbyYear: true,
            autoclose: true,
            todayBtn: true,
            todayHighlight: true,
            //weekStart: '1',
            minView: 2,
            viewMode: 'days',
            pickerPosition: "bottom-left"
        }).on('changeDate', function (e) {
            // Revalidate the date field
            $('#customForm').formValidation('revalidateField', "Pipe_Return_date");
        });

        $scope.PrintDREndorseForm = function (id) {
            $rootScope.$emit("ShowLoading");
            adminService.postAsync('Operator/PrintEndorseForm', { Id: id, IsDeliveryReturn: true }).then(function (response) {
                if (response.data.Status == true) {
                    window.open(response.data.Data, "_blank");
                    $rootScope.$emit("HideLoading");
                } else {
                    alert($scope.translation.Client_endorse_details_not_found);
                    $rootScope.$emit("HideLoading");
                }

            });
        }

        GetClientEndorseDelivery();

        GetClientEndorseReturn();

        $scope.ChaeckQuantity = function (myValue, RemaingQuantity, index) {
            if (parseInt(myValue) > parseInt(RemaingQuantity)) {
                notifierService.notifyMessage('error', 'Warning', 'Can not enter more than Remainig Quantity');

                $("#EQ" + index).val('');
            }
        };

        $scope.ChaeckQuantityReturn = function (ReturningValue, RemaingQuantity, index) {
            if (parseInt(ReturningValue) > parseInt(RemaingQuantity)) {
                notifierService.notifyMessage('error', 'Warning', 'Can not enter more than Remainig Quantity');
                $("#RQ" + index).val('');
            }
        };

        $scope.SaveDelivery = function () {
            var orderArr = [];
            orderArr.length = 0;
            if ($("#Pipe_delivery_date").val() == "") {
                //alert('Please enter Delivery date !');
                //notifierService.notifyMessage('error', 'warning', 'Please enter Delivery date !');
                swal("warning", "Please enter Delivery date !", "warning");
                return false;

            }

            $.each($("#Delivery tbody tr"), function () {
                orderArr.push({
                    ItemId: $(this).find("input:eq(0)").val(),
                    Quantity: $(this).find("input:eq(1)").val()
                });
            });

            var data = { TicketId: $stateParams.Id, Itemms: orderArr, date: $("#Pipe_delivery_date").val() };
            adminService.postAsync('DeliveryDriver/SaveDeilivery', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    $("#Pipe_delivery_date").val('');
                    adminService.postAsync('DeliveryDriver/GetdeliveryItemsByTicketId/' + $stateParams.Id, {}).then(function (response) {
                        $scope.DeliverItem = response.data.Data;
                        console.log(response.data.Data, "DeliverItem");
                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });

                    adminService.postAsync('DeliveryDriver/GetClientEndorseDelivery/' + $stateParams.Id, {}).then(function (response) {
                        $scope.DeliveryClientEndorse = response.data.Data;

                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });




                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.ClientEndorseAllDelivery = function () {

            var remainingQtyWarning = "";

            if ($scope.DeliverItem.find(x => parseInt(x.Remaining) > 0)) {
                var sum = 0;
                $scope.DeliverItem.filter(x => parseInt(x.Remaining) > 0).forEach(x => {
                    sum += parseInt(x.Remaining)
                });
                remainingQtyWarning = sum + " " + $scope.translation.Quantity_are_still_remaining_to_be_delivered_for_this_ticket_order;
            }

            if (confirm(remainingQtyWarning + " \n\n" + $scope.translation.Are_you_sure_you_want_to_complete_this_delivery)) {
                adminService.postAsync('DeliveryDriver/ClientEndorseAllDelivery/', { TicketId: $stateParams.Id }).then(function (response) {
                    if (response.data.Status) {
                        notifierService.notifyMessage('success', 'Success', 'All Deliveries Endorsed');
                        setTimeout(function () {
                            window.location.reload();
                        }, 2000);
                    } else {
                        notifierService.notifyMessage('error', 'Warning', 'Kinly endorse the pending deliveries.');
                    }
                }, function (err) {
                    notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                    $rootScope.$emit("HideLoading");
                });
            }


        }

        $scope.ClientEndorseAllReturn = function () {

            var remainingQtyWarning = "";

            if ($scope.ReturnItem.find(x => parseInt(x.Remaining) > 0)) {
                var sum = 0;
                $scope.ReturnItem.filter(x => parseInt(x.Remaining) > 0).forEach(x => {
                    sum += parseInt(x.Remaining)
                });

                remainingQtyWarning = sum + " " + $scope.translation.Quantity_are_still_remaining_to_be_delivered_for_this_ticket_order;
            }

            if (confirm($scope.translation.Are_you_sure_you_want_to_complete_this_return)) {
                adminService.postAsync('DeliveryDriver/ClientEndorseAllReturn/', { TicketId: $stateParams.Id }).then(function (response) {
                    if (response.data.Status) {
                        notifierService.notifyMessage('success', 'Success', 'All Returns Endorsed');
                        setTimeout(function () {
                            window.location.reload();
                        }, 2000);
                    } else {
                        notifierService.notifyMessage('error', 'Warning', 'Kinly endorse the pending returns.');
                    }
                }, function (err) {
                    notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                    $rootScope.$emit("HideLoading");
                });
            }
        }


        $scope.SaveReturn = function () {
            var orderArr = [];
            orderArr.length = 0;

            if ($("#Pipe_Return_date").val() == "") {
                swal("warning", "Please enter return date !", "warning");
                return false;
            }


            $.each($("#Return tbody tr"), function () {
                orderArr.push({
                    ItemId: $(this).find("input:eq(0)").val(),
                    Quantity: $(this).find("input:eq(1)").val()

                });
            });
            // console.log(orderArr, "orderArr");
            var data = { TicketId: $stateParams.Id, Itemms: orderArr, Date: $("#Pipe_Return_date").val() };
            adminService.postAsync('DeliveryDriver/SaveReturnItems', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');

                    adminService.postAsync('DeliveryDriver/GetReturnItemsByTicketId/' + $stateParams.Id, {}).then(function (response) {
                        $scope.ReturnItem = response.data.Data;

                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });

                    adminService.postAsync('DeliveryDriver/GetClientEndorseReturn/' + $stateParams.Id, {}).then(function (response) {
                        $scope.ReturnClientEndorse = response.data.Data;

                    }, function (err) {
                        notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                        $rootScope.$emit("HideLoading");
                    });


                    $("#Pipe_Return_date").val('');

                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };





        $scope.ClientEndorseReturn = function (Id) {
            $scope.OpenClientEndorseReturn(208539, false, null, "Return client endorse", "&Id=" + $stateParams.Id + "&LogId=" + Id);

        }

        $scope.ClientEndorseDelivery = function (Id) {
            $scope.OpenClientEndorseDelivery(208539, false, null, "Delivery client  endorse", "&Id=" + $stateParams.Id + "&LogId=" + Id);

        }



        $scope.OpenClientEndorseReturn = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();
            var newWindow = {};
            var baseUrl = mainService.getEditBaseUrl();

            newWindow = window.open(baseUrl + "#/DeliveryDriverReturnClientEndorse/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);

                    GetClientEndorseReturn();
                }

            }, 500);
        };



        $scope.OpenClientEndorseDelivery = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getEditBaseUrl();

            newWindow = window.open(baseUrl + "#/DeliveryDriverDeliveryClientEndorse/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);
                    //window.location.reload();
                    GetClientEndorseDelivery();

                }

            }, 500);
        };




        $scope.OpenClientEndorseDeliveryLogDetails = function (Id) {
            $scope.OpenClientEndorseDeliveryLogDetailsform(208539, false, null, "Delivery client endorse", "&Id=" + $stateParams.Id + "&LogId=" + Id);

        }


        $scope.OpenClientEndorseDeliveryLogDetailsform = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {

            var params = windowParams();
            var newWindow = {};
            var baseUrl = mainService.getEditBaseUrl();

            newWindow = window.open(baseUrl + "#/DeliveryClientEndorseLogDetails/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {

                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };



        $scope.OpenClientEndorseReturnLogDetails = function (Id) {
            $scope.OpenClientEndorseReturnLogformDetails(208539, false, null, "Delivery client endorse", "&Id=" + $stateParams.Id + "&LogId=" + Id);

        }


        $scope.OpenClientEndorseReturnLogformDetails = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {

            var params = windowParams();
            var newWindow = {};
            var baseUrl = mainService.getEditBaseUrl();

            newWindow = window.open(baseUrl + "#/ReturnClientEndorseLogDetails/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {

                    $rootScope.$emit("HideLoading");
                }

            }, 500);
        };






        function GetClientEndorseDelivery() {
            adminService.postAsync('DeliveryDriver/GetClientEndorseDelivery/' + $stateParams.Id, {}).then(function (response) {
                $scope.DeliveryClientEndorse = response.data.Data;

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }

        function GetClientEndorseReturn() {
            adminService.postAsync('DeliveryDriver/GetClientEndorseReturn/' + $stateParams.Id, {}).then(function (response) {
                $scope.ReturnClientEndorse = response.data.Data;

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        }




    });


    FormGeneratorApp.controller('CustomContractMasterController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {

        $scope.init = function () {
            $scope.filterFieldsList = [];
            $scope.filterBy = {};
            $scope.WorkHistoryMaster();
        }

        $scope.WorkHistoryMaster = function () {
            var columns = [
                {
                    title: $scope.translation.Edit, field: "Edit", formatter: function (cell, formatter) {
                        return `<a href="#/contract/edit/208491/${cell.getData().formGroupKey}/${cell.getData().Id}" class="btn btn-primary" style="color:white; padding-top:2px;"><i class="bi bi-info-circle"></i></a>`
                    }
                },
                {
                    title: $scope.translation.Customer_Name, field: 'Customer_Name', headerFilter: "input"
                },
                { title: $scope.translation.Contract + ' #', field: 'Contract_Ref', headerFilter: "input" },
                { title: $scope.translation.Site_name, field: 'Site_Name', headerFilter: "input" },
                {
                    title: $scope.translation.Contract + " " + $scope.translation.Start_Date, field: 'Contract_Start_Date', formatter: function (cell, formatter) {
                        return moment(cell.getData().Contract_Start_Date).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Contract + " " + $scope.translation.End_Date, field: 'Contract_End_Date', formatter: function (cell, formatter) {
                        return moment(cell.getData().Contract_End_Date).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Sales_Person, field: 'Sales_Person', headerFilter: "input"
                },
                {
                    title: $scope.translation.Status, field: 'Contract_Status', formatter: function (cell, formatter) {
                        return $scope.translation[cell.getData().Contract_Status]
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Updated_By, field: 'updated_by', headerFilter: "input"
                },
                {
                    title: $scope.translation.Created_At, field: 'created_at', formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
                {
                    title: $scope.translation.Last_Updated_At, field: 'updated_at', formatter: function (cell, formatter) {
                        return moment(cell.getData().updated_at).format("YYYY-MM-DD");
                    },
                    accessorDownload: function (value, data, type, params, column) {
                        return moment(value).format("YYYY-MM-DD")
                    }, headerFilter: "input"
                },
            ];

            var removeColumns = ['Edit', 'created_at', 'updated_at', 'updated_by'];
            $scope.filterFieldsList = columns.filter(x => !removeColumns.find(y => y == x.field));

            $timeout(function () {
                var options = {
                    placeholder: "No Data.",
                    tooltips: function (cell) {
                        return cell.getValue();
                    },
                    height: "630px",
                    layout: "fitDataFill",
                    responsiveLayout: false,
                    initialSort: [
                        { column: "created_at", dir: "desc" }
                    ],
                    persistenceID: "persisrecords",
                    persistenceMode: true,
                    persistentLayout: true,
                    selectable: true,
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
                    ajaxURL: BASE_URL + "Admin/GetContractMasterList/",
                    ajaxConfig: "POST", //ajax HTTP request type
                    ajaxContentType: "json",
                    ajaxParams: {}, //ajax parameters
                    ajaxProgressiveLoad: "scroll",
                    ajaxProgressiveLoadScrollMargin: 75,
                    ajaxRequesting: function (url, params) {


                        var called = true;
                        if ($scope.filterBy.filterByValue) {
                            params.filter = {};
                            params.filter.field = $scope.filterBy.fieldByRecord;
                            params.filter.type = $scope.filterBy.filterByType;
                            params.filter.value = $scope.filterBy.filterByValue;
                        }
                        else {
                            params.filter = {};
                            if ($scope.filterBy.filterByType == 'Blank') {
                                params.filter.field = $scope.filterBy.fieldByRecord;
                                params.filter.type = $scope.filterBy.filterByType;
                                params.filter.value = '';

                            }
                            if ($scope.filterBy.filterByType == 'NotBlank') {
                                params.filter.field = $scope.filterBy.fieldByRecord;
                                params.filter.type = $scope.filterBy.filterByType;
                                params.filter.value = '';

                            }
                        }





                        var temp = _.filter(params.filters, function (fltr) {
                            var exists = _.findWhere($scope.formAllDatafields, { name: fltr.field });
                            if (!DataService.isEmpty(exists)) {
                                //if (exists.type == "checkbox-group") {
                                //    fltr.value = fltr.value == "Yes" ? "true" : "false";
                                //}
                            }
                            return typeof fltr.value == "object"
                        });
                        if (params.sorters?.length == 0) {
                            params.sorters.push({ field: "created_at", dir: "asc" });
                        }
                        if (!DataService.isEmpty(temp)) {
                            if (typeof temp[0].value == "object")
                                called = false;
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
                $scope.tabulator2 = initTabulator('form-records', options);

            }, 150);
            $('.form-builder-loader').hide();
        };



        $scope.deleteRecords = function () {
            var rows = $scope.tabulator2.getSelectedData();

            if (rows.length <= 0) {
                alert($scope.translation.select_atleast_one_item + "!");
                return
            } else {
                if (!confirm($scope.translation.Are_you_sure_to_delete_selected_record + "?")) {
                    return;
                }
            }

            var tempIds = "";

            rows.forEach(x => {
                tempIds += "," + x.Id
            });

            tempIds = tempIds.substring(1, tempIds.length);

            adminService.postAsync('Admin/DeleteContractMasterItems/', { Ids: tempIds }).then(function (response) {
                if (response.data.Status) {
                    notifierService.notifyMessage('success', 'Success', 'Records deleted successfully');
                    $scope.WorkHistoryMaster();
                } else {
                    notifierService.notifyMessage('error', 'Failed', response.data.Message);
                    $scope.WorkHistoryMaster();
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });

        }

        $scope.uploaddownloadPopup = function () {
            var title = "";

            title = $scope.translation.Download
            $scope.currentFormType = 0;

            var dialog = $ngBootbox.customDialog({
                templateUrl: 'uploaddownload.html',
                title: title,
                scope: $scope,
                size: "large"
                //  buttons: $scope.customDialogButtons 
            });
        };

        $scope.exportAll = function (type) {
            var data = "";

            var fileNameDownload = "Contract Master";
            fileNameDownload = fileNameDownload.split(" ").join("");
            var dataformatFile = moment(new Date());
            fileNameDownload = fileNameDownload + "_" + dataformatFile.format("DD_MM_YYYY") + "_" + dataformatFile.format("HH:MM:SS");
            switch (type) {
                case 1:
                    $scope.tabulator2.download("json", fileNameDownload + ".json");
                    break;
                case 2:
                    $scope.tabulator2.download("xlsx", fileNameDownload + ".xlsx", { sheetName: "sheet1" });
                    break;
                case 3:
                    //tabulator.download(fileFormatter, "test.txt");
                    $scope.tabulator2.download("csv", fileNameDownload + ".csv", { delimiter: ",", bom: true });
                    break;
                case 4:
                    $scope.tabulator2.download("pdf", fileNameDownload + ".pdf", {
                        orientation: "portrait", //set page orientation to portrait
                        title: "Contract Master" //add title to report
                        , bom: true
                        //autoTable: { //advanced table styling
                        //    styles: {
                        //        fillColor: [100, 255, 255]
                        //    },
                        //    columnStyles: {
                        //        id: { fillColor: 255 }
                        //    },
                        //    margin: { top: 60 },
                        //},
                        //documentProcessing: function (doc) {
                        //    //carry out an action on the doc object
                        //}
                    });
                    break;
                case 5:
                    data = 1;
                    if ($scope.selectedDeletedRecordList.length == 1) {
                        var temp = $scope.selectedDeletedRecordList[0];
                        var path = mainService.getCurrentEndPointUrl() + "/downloadExcel?formId=" + (!DataService.isEmpty(temp.formId) ? temp.formId : temp.formID) + "&formgroupkey='" + (!DataService.isEmpty(temp.formgroupkey) ? temp.formgroupkey : temp.formGroupKey) + "'&id=" + temp.Id + "&uid=" + $scope.userDetail.uid + "";

                        var filename = $scope.formDetailsDataInfo.xlsFile;
                        if (!DataService.isEmpty(filename)) {
                            downloadFileFunc(filename, path);
                        } else {
                            notifierService.notifyMessage('error', 'Download Excel', 'Excel File doesnot exists!');
                        }

                    } else {
                        notifierService.notifyMessage('error', 'Download Excel', 'Select atleast one record only');
                    }
                    break;
                case 6:
                    var path = BASE_URL + "Admin/ExportContractMasterList/";
                    downloadFileFunc("", path);
                    break;
                case 7:
                    var temp = {};
                    temp.formId = $scope.currentFormId;
                    var path = mainService.getCurrentEndPointUrl() + "/downloadFiles/" + (!DataService.isEmpty(temp.formId) ? temp.formId : temp.formID) + "/5";
                    downloadFileFunc("", path);
                    break;
                default:
                    data = "";
                    break;
            }
        };

        function downloadFileFunc(file, path) {
            window.location.href = path;
        };
        $scope.showAdvancedSearch = function () {
            $scope.isShowAdvanceSearch = !$scope.isShowAdvanceSearch;
        };

        $scope.onGroupByChange = function (data) {
            debugger;
            if (!DataService.isEmpty(data.groupByRecord)) {
                $scope.tabulator2.setGroupBy(data.groupByRecord);
            }
            else
                $scope.tabulator2.setGroupBy(null);
        };

        $scope.onFilterFieldByChange = function () {

            $scope.searchByFilter($scope.filterBy.filterByValue);

        };

        $scope.searchByFilter = function (nval) {
            $scope.WorkHistoryMaster();
        };

        $scope.$watch('filterBy.filterByValue', function (nval, oval) {

            if (oval !== nval) {
                $scope.searchByFilter(nval);
            }
        });

        $scope.clearFilter = function () {
            $scope.filterBy = {};
            $scope.tabulator2.setGroupBy(null);
            $window.location.reload();
        };
        $scope.init();
    });


    FormGeneratorApp.controller('PipeReturnClientEndorse', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");

        adminService.postAsync('DeliveryDriver/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        adminService.postAsync('DeliveryDriver/GetClientEndorseDetails/' + $stateParams.LogId, {}).then(function (response) {
            $scope.ClientEndorseDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });



        var data = { id: $stateParams.Id, LogId: $stateParams.LogId };
        adminService.postAsync('DeliveryDriver/GetReturnedItemsByLogId', data).then(function (response) {
            $scope.ClientEndorseReturnItem = response.data.Data;
            console.log(response.data.Data, "DeliverItem");
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        $scope.SaveReturnClientEndorse = function () {

            if ($("#Password").val() == "") {
                swal("warning!", $scope.translation.please_enter_password, "warning")
                return false;
            }

            if (signaturePad.isEmpty()) {

                swal("warning!", $scope.translation.please_provide_signature, "warning")
                return false;
            }

            var Signature = signaturePad.toDataURL('image/png');


            var data = { TicketId: $stateParams.Id, LogId: $stateParams.LogId, Client_endorse_remark: $("#Client_endorse_remark").val(), Password: $("#Password").val(), Signature: Signature };
            adminService.postAsync('DeliveryDriver/SaveClienEndorse', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    setTimeout(function () {
                        window.close();
                    }, 2000);

                }

                else {
                    notifierService.notifyMessage('error', 'error', response.data.Message);
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };
        $scope.ChaeckQuantityReturn = function (ReturningValue, RemaingQuantity, index) {

            if (parseInt(ReturningValue) > parseInt(RemaingQuantity)) {
                notifierService.notifyMessage('error', 'Warning', 'Can not enter more than Remainig Quantity');
                $("#RQ" + index).val('');
            }
        };
        $scope.SaveReturn = function () {
            var orderArr = [];
            orderArr.length = 0;


            $.each($("#Delivery tbody tr"), function () {
                orderArr.push({
                    ItemId: $(this).find("input:eq(0)").val(),
                    Quantity: $(this).find("input:eq(1)").val()

                });
            });
            // console.log(orderArr, "orderArr");
            var data = { TicketId: $stateParams.Id, LogId: $stateParams.LogId, Itemms: orderArr };
            adminService.postAsync('DeliveryDriver/UpdateReturnItems', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    window.close();
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

    });


    FormGeneratorApp.controller('PipeDeliveryClientEndorseController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");

        adminService.postAsync('DeliveryDriver/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        adminService.postAsync('DeliveryDriver/GetClientEndorseDetails/' + $stateParams.LogId, {}).then(function (response) {
            $scope.ClientEndorseDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });


        var data = { id: $stateParams.Id, LogId: $stateParams.LogId };
        adminService.postAsync('DeliveryDriver/GetdeliveryItemsByLogId', data).then(function (response) {
            $scope.ClientEndorseDeliveryItem = response.data.Data;
            console.log(response.data.Data, "DeliverItem");
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        $scope.SaveDeliveryClientEndorse = function () {

            if ($("#Password").val() == "") {
                swal("warning!", $scope.translation.please_enter_password, "warning")
                return false;

            }
            if (signaturePad.isEmpty()) {
                swal("warning!", $scope.translation.please_provide_signature, "warning")
                return false;
            }

            var Signature = signaturePad.toDataURL('image/png');
            //console.log(data);


            var data = { TicketId: $stateParams.Id, LogId: $stateParams.LogId, Client_endorse_remark: $("#Client_endorse_remark").val(), Password: $("#Password").val(), Signature: Signature };
            adminService.postAsync('DeliveryDriver/SaveClienEndorse', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    setTimeout(function () { window.close(); }, 2000);
                }

                else {
                    notifierService.notifyMessage('error', 'error', response.data.Message);
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

        $scope.ClientEndorseQr = function () {

            $scope.OpenClientEndorseQr(208539, false, null, "Delivery client  endorse", "&Id=" + $stateParams.Id);

        }

        $scope.OpenClientEndorseQr = function (formId, isEdit, formGroupKey, fieldName, extraParam = '') {
            var params = windowParams();

            var newWindow = {};
            var baseUrl = mainService.getBaseUrl();

            newWindow = window.open(baseUrl + "#/DeliveryDriverClientEndorseQR/" + formId + '?popup=2' + extraParam, 'example', params, true);

            newWindow.focus();
            var timer = setInterval(function () {
                if (newWindow.closed) {
                    clearInterval(timer);
                    window.location.reload();
                }

            }, 500);
        };

        $scope.ChaeckQuantity = function (myValue, RemaingQuantity, index) {

            if (parseInt(myValue) > (parseInt(RemaingQuantity))) {
                notifierService.notifyMessage('error', 'Warning', 'Can not enter more than Remainig Quantity');

                $("#EQ" + index).val('');
            }
        };



        $scope.SaveDelivery = function () {
            var orderArr = [];
            orderArr.length = 0;

            $.each($("#Delivery tbody tr"), function () {
                orderArr.push({
                    ItemId: $(this).find("input:eq(0)").val(),
                    Quantity: $(this).find("input:eq(1)").val()
                });
            });

            var data = { TicketId: $stateParams.Id, LogId: $stateParams.LogId, Itemms: orderArr };
            adminService.postAsync('DeliveryDriver/UpdateDeilivery', data).then(function (response) {
                if (response.data.Status == true) {
                    notifierService.notifyMessage('success', 'success', 'Submitted successfully !');
                    window.close();
                }
            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };

    });


    FormGeneratorApp.controller('DeliveryDriverClientEndorseQRController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");

        adminService.postAsync('DeliveryDriver/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });






    });


    FormGeneratorApp.controller('PipeDeliveryClientEndorseLogController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        adminService.postAsync('DeliveryDriver/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        adminService.postAsync('DeliveryDriver/GetClientEndorseDeliveryLog/' + $stateParams.Id, {}).then(function (response) {
            $scope.ClientEndorseDeliveryLog = response.data.Data;
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });





    });



    FormGeneratorApp.controller('PipeReturnClientEndorseLogController', function ($scope, $http, $timeout, $state, DataService, $ngBootbox, $location, $window, $stateParams, $rootScope, mainService, adminService, CookiesPersistenceService, notifierService, translationService) {
        $rootScope.$emit("ShowLoading");
        //        
        adminService.postAsync('DeliveryDriver/GetTicketDetails/' + $stateParams.Id, {}).then(function (response) {
            $scope.TicketDetails = response.data.Data[0];
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

        adminService.postAsync('DeliveryDriver/GetClientEndorseReturnLog/' + $stateParams.Id, {}).then(function (response) {
            $scope.ClientEndorseReturnLog = response.data.Data;
        }, function (err) {
            notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
            $rootScope.$emit("HideLoading");
        });

    });







    FormGeneratorApp.controller('PermissionsController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {
        $scope.hasUpdatePermit = true;
        adminService.postAsync('Accessibility/GetAccessibilityData/', {}).then(function (response) {

            if (response.data.result.Status) {
                if (!response.data.result.Data.find(x => x.Form_Id == "208522")) {
                    window.location.href = "/Home/Index#/home";
                } else {
                    if (response.data.result.Data.find(x => x.Form_Id == "208522").Permissions.includes("Update") || response.data.result.Data.find(x => x.Form_Id == "208522").Permissions.includes("Add") || response.data.result.Data.find(x => x.Form_Id == "208522").Permissions.includes("Delete")) {
                        $scope.hasUpdatePermit = true;
                    } else {
                        $scope.hasUpdatePermit = false;
                        $("#SubmitButton").remove();
                    }
                }
            } else {
                window.location.href = "/Home/Index#/home"
            }

        });

        $scope.bindPermissions = function (firstCall = false) {

            var RoleIds = null

            if (!firstCall) {
                RoleIds = $("#ddRoleSelector option:selected").val();
            }

            adminService.postAsync('Accessibility/GetPermissionsViewData/', { Roles: RoleIds }).then(function (response) {

                var rolesList = response.data.Data[0];

                $("#ddRoleSelector").empty();
                for (var i = 0; i < rolesList.length; i++) {
                    $("#ddRoleSelector").append(`
                                        <option ${(rolesList[i].check == "true") ? "selected" : ""} value="${rolesList[i].Id}">
                                            ${rolesList[i].Role_Name}
                                        </option>`);
                }

                var permissions = response.data.Data[1];
                $("#nestable_list_1").empty();
                $("#nestable_list_1").append(`
                                    <div class="drag_disabled dd">
                                        <ol class="dd-list noDragClass" id="permissionsSelectorOL">
                                        </ol>
                                    </div>`);

                permissionList = [];
                var permit = ["", "", "", ""];

                for (var i = 0; i < permissions.length; i++) {
                    permit = ["", "", "", ""];
                    if (permissions[i].Permissions != null) {
                        if (permissions[i].Permissions.includes("Add")) {
                            permit[0] = "checked";
                        }
                    }

                    if (permissions[i].Permissions != null) {
                        if (permissions[i].Permissions.includes("Update")) {
                            permit[1] = "checked";
                        }
                    }

                    if (permissions[i].Permissions != null) {
                        if (permissions[i].Permissions.includes("Delete")) {
                            permit[2] = "checked";
                        }
                    }

                    if (permissions[i].Permissions != null) {
                        if (permissions[i].Permissions.includes("Read")) {
                            permit[3] = "checked";
                        }
                    }

                    permissionList.push({
                        Id: permissions[i].Id,
                        RoleId: permissions[i].RoleId,
                        Permissions: permissions[i].Permissions,
                        IsUpdated: false,
                        Name: permissions[i].Page_Name
                    });

                    //var t;

                    //$(document).on("mouseenter", ".main-item", function () {
                    //    var context = this;
                    //    t = setTimeout(function () {
                    //        $(context)[0].children[0].style = "display:block;"
                    //        $(context)[0].children[1].style = "display:none;"
                    //        $($(context)[0].children[3]).slideDown(200)
                    //    }, 1000);
                    //})

                    $(document).on("mouseleave", ".main-item", function () {
                        //clearTimeout(t);
                        $(this)[0].children[1].style = "display:block;";
                        $(this)[0].children[0].style = "display:none;";
                        $($(this)[0].children[3]).slideUp();
                    })

                    $("#permissionsSelectorOL").append(`
                                            <li class="dd-item main-item nodrag drag_disabled">
                                                <div class="dd-handle dd2-handle drag_disabled">
                                                    <div class="checkbox">
                                                        <label id="LblMainMenu" class="MainMenuLbl form-checkbox form-icon" onclick="MainMenuChkBoxClick(this)" MyAttribute="${permissions[i].Id}" my-click-once>
                                                            <input id="ChkBoxMainMenu" ${(permissions[i].Permissions == "Add,Update,Delete,Read") ? "checked" : ""} class="ChkBoxMainMenu" type="checkbox" value="${permissions[i].Id}">  ${permissions[i].Page_Name}
                                                        </label>
                                                
                                                    </div>
                                                  
                                                </div>
                                                <ol class="MainMenuChildMenu dd-list drag_disabled">
                                                    <li class="drag_disabled dd-item clearfix">
                                                        <div class="drag_disabled dd-handle dd2-handle">
                                                            <div class="checkbox">
                                                                <label id="LblMenu" class="MenuLbl form-checkbox form-icon" onclick="MenuChkBoxClick(this)" MyAttribute="${permissions[i].Id}_Add" my-click-once>
                                                                    <input id="ChkBoxMenuID" ${permit[0]} class="ChkBoxMenu" type = "checkbox" value = "${permissions[i].Id}_Add" > Add
                                                                </label>
                                                            </div>
                                                            
                                                        </div>
                                                    </li>
                                                    <li class="dd-item clearfix">
                                                        <div class="dd-handle dd2-handle">
                                                            <div class="checkbox">
                                                                <label id="LblMenu" class="MenuLbl form-checkbox form-icon" onclick="MenuChkBoxClick(this)" MyAttribute="${permissions[i].Id}_Update" my-click-once>
                                                                    <input id="ChkBoxMenuID" ${permit[1]} class="ChkBoxMenu" type="checkbox" value="${permissions[i].Id}_Update"> Update
                                                                </label>
                                                            </div>
                                                            
                                                        </div>
                                                    </li>
                                                    <li class="dd-item clearfix">
                                                        <div class="dd-handle dd2-handle">
                                                            <div class="checkbox">
                                                                <label id="LblMenu" class="MenuLbl form-checkbox form-icon" onclick="MenuChkBoxClick(this)" MyAttribute="${permissions[i].Id}_Delete" my-click-once>
                                                                    <input id="ChkBoxMenuID" ${permit[2]} class="ChkBoxMenu" type="checkbox" value="${permissions[i].Id}_Delete"> Delete
                                                                </label>
                                                            </div>
                                                            
                                                        </div>
                                                    </li>
                                                    <li class="dd-item clearfix">
                                                        <div class="dd-handle dd2-handle">
                                                            <div class="checkbox">
                                                                <label id="LblMenu" class="MenuLbl form-checkbox form-icon" onclick="MenuChkBoxClick(this)" MyAttribute="${permissions[i].Id}_Read" my-click-once>
                                                                    <input id="ChkBoxMenuID" ${permit[3]} class="ChkBoxMenu" type="checkbox" value="${permissions[i].Id}_Read"> Read
                                                                </label>
                                                            </div>
                                                            
                                                        </div>
                                                    </li>
                                                </ol>
                                            </li>`);
                }

                // activate Nestable for list 1
                $('.dd').nestable({
                    group: 1,
                    noDragClass: "nodrag"
                }).nestable('collapseAll');
                displayPermissions();
            });

        }

        $scope.submitPermissionData = function () {

            for (var i = 0; i < permissionList.length; i++) {
                permissionList[i].RoleId = $("#ddRoleSelector option:selected").val();
            }

            $.ajax({
                url: "/Accessibility/SubmitAccessibilityData",
                type: "POST",
                data: {
                    data: JSON.stringify(permissionList)
                },
                success: function (data) {

                    if (data.Status) {
                        swal({
                            icon: "success",
                            title: "Success!",
                            text: data.Message,
                            buttons: {
                                confirm: "Okay"
                            }
                        }).then(function (value) {
                            $scope.bindPermissions();
                        })
                    }
                }
            })
        }

        $scope.bindPermissions(true);
    });


    FormGeneratorApp.controller('OrderDetailsController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        var table;
        $scope.insertRecordsIntoOneManyCustom = function () {


            var tbltemplateModal = document.getElementById('tbltemplateModal');

            var myModal = bootstrap.Modal.getInstance(tbltemplateModal);

            $scope.BindQuotationList();

        };

        $scope.SaveQuotation = function () {
            var selectedRows = table.getSelectedData();

            if (selectedRows == 0) {
                alert($scope.translation.Please_select_item);
                return;
            }


            var data = { Order_Details_Id: $scope.rowId, RequestData: JSON.stringify(selectedRows), formGroupKey: $scope.formGroupKey };
            $rootScope.$emit("ShowLoading");
            adminService.postAsync("Admin/AddOrderPipeDetails", data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (result.Status) {
                    notifierService.notifyMessage('success', 'Pipe Details', result.Message);

                } else {
                    notifierService.notifyMessage('error', 'failed', result.Message);
                }

                $scope.RebindItemList();

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
                $scope.RebindItemList();
            });


        };

        $scope.RebindItemList = function () {

            var param = {};
            param.action = 4;
            var fieldName = "PipeDetails_Tabulator";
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

        $scope.BindQuotationList = function (id) {

            $rootScope.$emit("ShowLoading");
            var ticketid = $('#Ticket_Id').val();
            var columns = [
                //{
                //    title: 'Work Item Group', field: 'Work_item_Group'
                //},
                { title: 'Item Number', field: 'Item_number' },
                { title: 'Item Description', field: 'Item_description' },
                { title: 'Description 2', field: 'Description_2' },
                { title: 'Item Type', field: 'Item_type' },
                { title: 'Day Rate', field: 'Item_Day_Rate' },
                { title: 'Month Rate', field: 'Item_Month_Rate' },
                { title: 'Unit Rate', field: 'Item_Unit_Rate' },
                { title: 'Price', field: 'Price' },
                { title: 'Discount', field: 'Discount' }
            ];

            table = new Tabulator('#quotation-item_list',
                {
                    ajaxURL: BASE_URL + 'Admin/GetTicketPipeDetailsList/' + ticketid,
                    ajaxResponse: function (url, params, response) {

                        $rootScope.$emit("HideLoading");
                        if (response) {
                            return response.Data;
                        } else {
                            return [];
                        }
                    },
                    ajaxParams: {},
                    ajaxConfig: "POST",
                    ajaxContentType: "json",
                    height: "500px",
                    layout: "fitColumns",
                    placeholder: "No Data Available",
                    columns: columns,
                    //pagination: "local",
                    //paginationSize: 100,
                    selectable: true
                });
        };
    });


    FormGeneratorApp.controller('TicketEntryFormCtr', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.getHeaderData = function (id) {
            adminService.postAsync('Admin/GetContractHeaderData/' + id, {}).then(function (response) {
                $scope.ContractId = response.data.header.ContractId;
            });
        }

        $scope.AddNewSiteContactPerson = function () {

            var contract = $('#Contract_No').val();
            var params = windowParams();
            $scope.newWindow = window.open(BASE_URL + "/Home/EditIndex#/form/saveEntry/208535?popup=2&cname=Contract_Id&value=" + contract, 'example', params, true);

            $scope.newWindow.focus();

            var timer = setInterval(function () {
                if ($scope.newWindow.closed) {
                    clearInterval(timer);
                    $scope.BindSiteContactPerson(contract);
                }
            }, 500);
        }

        $scope.OpenSiteContactPersons = function () {
            var contractId = $('#Contract_No').val();
            if (!(contractId && contractId != '' && contractId != '0')) {
                alert($scope.translation.Please_select_contract);
                return;
            }

            $scope.BindSiteContactPerson(contractId);
        };

        $scope.SiteContactPersonList = [];

        $scope.BindContracts = function (id) {
            $('#Contract_No').empty();
            $("#Contract_No").append(`<option value="0">select</option>`);
            if (id && id != '' && id != '0') {

                $.ajax({
                    type: "POST",
                    url: BASE_URL + "FormAPI/GetFormRecordList",
                    contentType: "application/json",
                    data: JSON.stringify({
                        "action": 32,
                        "formId": 208491,
                        "filter": { "field": "f.Customer_Company", "type": "=", "value": id }
                    }),
                    datatype: "json",
                    success: function (response) {
                        console.log(response);

                        if (Array.isArray(response?.data) && response.data.length > 0) {

                            var result = response.data;

                            for (var i = 0; i < result.length; i++) {
                                $("#Contract_No").append(`<option value="${result[i].Id}">${result[i].Contract_Ref}</option>`);
                            }

                            //$("#Contract_No").val($stateParams.Id);
                        }


                    },
                    error: function (err) {
                        console.log('Bind operator dropdown error');
                    }
                });
            }
        }

        $scope.BindSiteContactPerson = function (contractId) {
            $rootScope.$emit("ShowLoading");
            var data = { action: 32, formid: 208535, filter: { "field": "Contract_Id", "type": "=", "value": contractId } };
            $scope.SiteContactPersonList = [];
            adminService.postAsync('FormAPI/GetFormRecordList', data).then(function (response) {
                $rootScope.$emit("HideLoading");
                var result = response.data;
                if (Array.isArray(result.data)) {
                    $scope.SiteContactPersonList = result.data;
                } else {
                    $scope.SiteContactPersonList = [];
                }

            }, function (err) {
                notifierService.notifyMessage('error', 'failed', 'Some Internal Error');
                $rootScope.$emit("HideLoading");
            });
        };


        $scope.AddSiteContactPerson = function (item) {
            $('#Site_Contact_Person').val(item.Site_Cont_PName);
            $('#Site_Contact_Phone').val(item.Site_Cont_PPhone);
            $('#Site_Contact_Email').val(item.Site_Cont_PEmail);
            $('#Site_Contact_Fax').val(item.Site_Cont_PFax);

            var tblSiteContactPerson = document.getElementById('tblSiteContactPerson');
            var tblSiteContactPersonModal = bootstrap.Modal.getInstance(tblSiteContactPerson);
            tblSiteContactPersonModal.hide();
        }

    });



}(FormGeneratorApp));

function bindPermissions() {
    angular.element($("#ddRoleSelector")).scope().bindPermissions(false);
}

function MainMenuChkBoxClick(event) {
    let Id = $(event).attr("myattribute");

    var checkedVal = $("label[myattribute=" + Id + "] input").is(":checked");

    $("label[myattribute=" + Id + "_Add] input").prop("checked", checkedVal)
    $("label[myattribute=" + Id + "_Update] input").prop("checked", checkedVal)
    $("label[myattribute=" + Id + "_Delete] input").prop("checked", checkedVal)
    $("label[myattribute=" + Id + "_Read] input").prop("checked", checkedVal)

    permissionList.find(x => x.Id == Id).IsUpdated = true;

    if (checkedVal) {
        permissionList.find(x => x.Id == Id).Permissions = "Add,Update,Delete,Read"
    } else {
        permissionList.find(x => x.Id == Id).Permissions = ""
    }

    displayPermissions();
}

function MenuChkBoxClick(event) {
    // get id and action
    let Id = $(event).attr("myattribute").split('_')[0];
    let action = $(event).attr("myattribute").split('_')[1];

    // mark list item as isUpdated
    permissionList.find(x => x.Id == Id).IsUpdated = true;
    let check1 = $("label[myattribute=" + Id + "_Add] input").is(":checked")
    let check2 = $("label[myattribute=" + Id + "_Update] input").is(":checked")
    let check3 = $("label[myattribute=" + Id + "_Delete] input").is(":checked")
    let check4 = $("label[myattribute=" + Id + "_Read] input").is(":checked")

    if (check1 && check2 && check3 && check4) {
        $("label[myattribute=" + Id + "] input").prop("checked", true)
    } else {
        $("label[myattribute=" + Id + "] input").prop("checked", false)
    }

    if ($("label[myattribute=" + $(event).attr("myattribute") + "] input").is(":checked")) {

        if (permissionList.find(x => x.Id == Id).Permissions == null || permissionList.find(x => x.Id == Id).Permissions == "") {
            permissionList.find(x => x.Id == Id).Permissions = action;
        } else {
            if (!permissionList.find(x => x.Id == Id).Permissions.includes(action)) {
                permissionList.find(x => x.Id == Id).Permissions += "," + action;
            }
        }

    } else {

        if (permissionList.find(x => x.Id == Id).Permissions.includes(action)) {

            if (permissionList.find(x => x.Id == Id).Permissions.includes(',')) {
                var tempPermits = permissionList.find(x => x.Id == Id).Permissions.split(',')

                permissionList.find(x => x.Id == Id).Permissions = "";
                for (var i = 0; i < tempPermits.length; i++) {
                    if (!(tempPermits[i] == $(event).attr("myattribute").split('_')[1])) {
                        if (i == tempPermits.length - 1) {
                            permissionList.find(x => x.Id == Id).Permissions += tempPermits[i];
                        } else {
                            permissionList.find(x => x.Id == Id).Permissions += tempPermits[i] + ",";
                        }
                    }
                }

            } else {
                permissionList.find(x => x.Id == Id).Permissions = "";
            }

        }
    }

    // sort the permissions

    if (permissionList.find(x => x.Id == Id).Permissions.includes(',')) {


        var tempSortSplit = permissionList.find(x => x.Id == Id).Permissions.split(',');
        permissionList.find(x => x.Id == Id).Permissions = "";
        if (tempSortSplit.find(x => x == "Add")) {
            permissionList.find(x => x.Id == Id).Permissions = "Add"
        }

        if (tempSortSplit.find(x => x == "Update")) {
            if (permissionList.find(x => x.Id == Id).Permissions.length > 0) {
                permissionList.find(x => x.Id == Id).Permissions += ",Update"
            } else {
                permissionList.find(x => x.Id == Id).Permissions += "Update"
            }
        }

        if (tempSortSplit.find(x => x == "Delete")) {
            if (permissionList.find(x => x.Id == Id).Permissions.length > 0) {
                permissionList.find(x => x.Id == Id).Permissions += ",Delete"
            } else {
                permissionList.find(x => x.Id == Id).Permissions += "Delete"
            }
        }

        if (tempSortSplit.find(x => x == "Read")) {
            if (permissionList.find(x => x.Id == Id).Permissions.length > 0) {
                permissionList.find(x => x.Id == Id).Permissions += ",Read"
            } else {
                permissionList.find(x => x.Id == Id).Permissions += "Read"
            }
        }

    }

    displayPermissions();
}

function displayPermissions() {
    $("#DisplayPermissions").empty();
    if (permissionList.find(x => x.Permissions != null && x.Permissions != "")) {
        for (var i = 0; i < permissionList.length; i++) {
            if (permissionList[i].Permissions != null && permissionList[i].Permissions != "") {
                $("#DisplayPermissions").append(`
                                        <p>
                                                <b>${permissionList[i].Name}</b>
                                                <br />
                                                ${permissionList[i].Permissions}
                                            </p>`);
            }

        }
    } else {
        $("#DisplayPermissions").append(`
                                        <p>
                                                <b>N/A</b>
                                                <br />
                                                
                                            </p>`);
    }


}
