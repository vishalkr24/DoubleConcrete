(function () {

    'use strict';
    FormGeneratorApp.controller('dcpCustomPipeDetailsController', function ($scope, $sce, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, adminService, $timeout, notifierService, CookiesPersistenceService, translationService) {

        $scope.OrderDetailsId = $stateParams.OrderDetailsId;

        $scope.pipeDetailData = [];
        $scope.tempList = [];

        $scope.pipeDetailsFlag = false;
        
        $scope.getPIpeDetails = function () {
            adminService.postAsync('Admin/GetPipeDetailsByOrderDetailsId', { OrderDetailsId: $scope.OrderDetailsId }).then(function (response) {

                if (response.data.Status) {
                    let result = response.data.Data
                    $scope.pipeDetailData = result;
                    $scope.tempList = angular.copy($scope.pipeDetailData);

                    if (angular.toJson($scope.tempList) === angular.toJson($scope.pipeDetailData)) {
                        $scope.pipeDetailsFlag = false;
                    } else {
                        $scope.pipeDetailsFlag = true;
                    }
                }

            })
        }
        
        $scope.updateQuantity = function (flag, Id) {
            
            let qty = parseInt($scope.pipeDetailData.find(x => x.Id == Id).Quantity);

            if (isNaN(qty) || qty == "" || qty == null || qty < 0) {
                qty = 0;
            }

            if (flag == "ADD") {
                qty += 1;
            } else {
                if (qty <= 0) {
                    qty = 0
                } else {
                    qty -= 1;
                }
            }

            $scope.pipeDetailData.find(x => x.Id == Id).Quantity = qty;
            
            if (angular.toJson($scope.tempList) === angular.toJson($scope.pipeDetailData)) {
                $scope.pipeDetailsFlag = false;
            } else {
                $scope.pipeDetailsFlag = true;
            }
            
        }

        $scope.SaveChangesPipeDetails = function () {
            $rootScope.$emit("showLoading");
            adminService.postAsync('Admin/SavePipeDetailsData', { pipeDetails: $scope.pipeDetailData, OrderDetailsId: $scope.OrderDetailsId }).then(function (response) {
                debugger;
                if (response.data.Status) {
                    $rootScope.$emit("hideLoading");
                    swal({
                        icon: "success",
                        title: "Success",
                        text: response.data.Message
                    }).then(function () {
                        $scope.getPIpeDetails();
                    });
                    
                }

            })
        }


        $scope.getPIpeDetails();

    });

}(FormGeneratorApp));