(function () {
    'use strict';
    FormGeneratorApp.controller('ContractEntryController', function ($scope, $compile, $rootScope, $ngBootbox, $http, $location, $window, mainService, $state, $stateParams, DataService, $timeout, notifierService, CookiesPersistenceService, translationService) {

       
        $scope.insertRecordsIntoOneManyCustom = function (formId, fieldName) {
            var temp = {};
            temp.formId = formId;
            temp.fieldName = fieldName;
            temp.formGroupKey = angular.copy(localStorage.getItem("formGroupKey" + $scope.currentFormId));
            temp.MasterFormID = $scope.currentFormId;
            $scope.strReferenceForm = formId;
            localStorage.setItem("insertReferrence", JSON.stringify(temp));
            var freshEntryformGroupKeyTemp = create_UUID();
            localStorage.setItem("formGroupKey" + formId, freshEntryformGroupKeyTemp);

            $scope.entryPage(formId, false, $scope.freshEntryformGroupKey, fieldName, false, true, '', '&refField=Contract_Id&refValue=' + $stateParams.Id);

         
        };

        
    });
}(FormGeneratorApp));