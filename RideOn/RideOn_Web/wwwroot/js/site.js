// Global AJAX setup - no longer need Bearer header manually, 
// as we are calling our own controller which uses HttpOnly cookies.
$.ajaxSetup({
    cache: false
});

const RideOn = {
    // Now pointing to MVC Controllers instead of direct API
    login: function (username, password) {
        return $.ajax({
            url: '/Account/Login',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ userName: username, password: password }),
            success: function (response) {
                localStorage.setItem('username', response.userName); // For UI display only
                window.location.href = '/Dashboard';
            },
            error: function (err) {
                alert('Login failed: ' + err.responseText);
            }
        });
    },

    register: function (data) {
        return $.ajax({
            url: '/Account/Register',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function (response) {
                localStorage.setItem('username', response.userName);
                window.location.href = '/Dashboard';
            },
            error: function (err) {
                alert('Registration failed: ' + err.responseText);
            }
        });
    },

    logout: function () {
        localStorage.removeItem('username');
        window.location.href = '/Account/Logout';
    },

    postRideRequest: function (data) {
        return $.ajax({
            url: '/Dashboard/PostRideRequest',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data)
        });
    },

    getAvailableRides: function () {
        return $.ajax({
            url: '/Dashboard/GetAvailableRides',
            type: 'GET'
        });
    },

    postBid: function (rideRequestId, bidPrice) {
        return $.ajax({
            url: '/Dashboard/PostBid',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ rideRequestId: rideRequestId, bidPrice: bidPrice })
        });
    },

    getMyRides: function () {
        return $.ajax({
            url: '/Dashboard/GetMyRides',
            type: 'GET'
        });
    },

    getBidsForRide: function (rideId) {
        return $.ajax({
            url: '/Dashboard/GetBidsForRide',
            type: 'GET',
            data: { id: rideId }
        });
    },

    acceptBid: function (bidId, paymentMethod) {
        return $.ajax({
            url: '/Dashboard/AcceptBid',
            type: 'POST',
            data: { id: bidId, paymentMethod: paymentMethod }
        });
    },

    getLoyaltyPoints: function () {
        return $.ajax({
            url: '/Dashboard/GetLoyaltyPoints',
            type: 'GET'
        });
    }
};
