'use strict';

/* Copyright (C) 2013, 2014, Uri Shaked. License: MIT. */

angular.module('FormGeneratorApp', ['angularPayments'])

	.config(function() {
        window.Stripe.setPublishableKey('pk_test_51HSwNLK5K0QLTOdfEQmIVMreEs2W3bYu2U1vRo1Iryxj7aGCSU7veAesxgk9dTbTwJN1PyKt09bnSOJ8ChGCRHhi00su0xIW5F');
		
		
	})
