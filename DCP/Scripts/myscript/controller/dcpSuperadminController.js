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
                success: function (response) {
                    if (response.Status) {
                        notifierService.notifyMessage("success", "Success", "Claims saved successfully!")
                    }
                },
                error: function () {

                }
            })

        }

    });

}(FormGeneratorApp));