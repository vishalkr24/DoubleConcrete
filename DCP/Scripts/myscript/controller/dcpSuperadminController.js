(function () {

    'use strict';
    
    FormGeneratorApp.controller('dcpSuperadminController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.UploadData = function () {
            debugger;
            var formData = new FormData();
            
            //if ($("input[name=ExcelSelector]").get(0).files.length > 0) {
            //    if (!($("input[name=ExcelSelector]").get(0).files[0].type.includes("Spreadsheet"))) {
            //        alert("Please select Excel file");
            //        return;
            //    }
            //}

            formData.append("ExcelFile", $("input[name=ExcelSelector]").get(0).files[0])

            $.ajax({
                url: "Superadmin/UploadExcelData/",
                method: "POST",
                data: formData,
                contentType: false,
                processData: false,
                beforeSend: function () {
                    $rootScope.$emit("ShowLoading");
                },
                success: function (response) {
                    debugger;
                    if (response.Status) {
                        swal({
                            icon: "success",
                            title: "Success",
                            text: "Entries saved successfully"
                        }).then(function () {
                            window.location.reload();
                        });

                        
                        $rootScope.$emit("HideLoading");
                    }
                    $rootScope.$emit("HideLoading");
                },
                error: function () {
                    $rootScope.$emit("HideLoading");
                }
            })

        }

        $scope.Master = function () {
            var columns = [
                //{
                //    title: $scope.translation.Action, field: "Action", formatter: function (cell, formatter) {
                //        return `<a target="_blank" href="" class="btn btn-primary" style="color:white;">Execute Again</a>`
                //    }
                //},
                {
                    title: $scope.translation.Created_At, field: 'created_at', headerFilter: "input", formatter: function (cell, formatter) {
                        return moment(cell.getData().created_at).format("YYYY-MM-DD HH:mm:ss");
                    }
                },
                /*{ title: "Is Rolled Back?", field: 'Is_Rolled_Back', headerFilter: "input" },*/
                { title: "Migration Response", field: 'Migration_Response', headerFilter: "input" },
                //{
                //    title: "Response Time", field: 'Response_Time', headerFilter: "input", formatter: function (cell, formatter) {
                //        return moment(cell.getData().Response_Time).format("YYYY-MM-DD HH:mm:ss");
                //    } },
                
                //{ title: "SQL SavePoint", field: 'Transaction_SavePoint', headerFilter: "input" },
                
                {
                    title: $scope.translation.Data, field: "Excel_Path", formatter: function (cell, formatter) {
                        return `<a target="_blank" href="${cell.getData().Excel_Path.replace("~", "..")}" class="btn btn-primary" style="color:white;">EXCEL</a>`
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
                    layout: "fitColumns",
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
                    ajaxURL: BASE_URL + "Superadmin/GetAllMigrationHistory/",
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

        $scope.Master();

    });

}(FormGeneratorApp));