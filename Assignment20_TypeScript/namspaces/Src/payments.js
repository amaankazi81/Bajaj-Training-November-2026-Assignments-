"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var Payment;
(function (Payment) {
    let COD;
    (function (COD) {
        function makePayment(orderId, customerId, amount) {
            return `Customer Id${customerId} has Paid Cash Amount of INR ${amount} for an Order Id - ${orderId}`;
        }
        COD.makePayment = makePayment;
    })(COD = Payment.COD || (Payment.COD = {}));
    let Wallet;
    (function (Wallet) {
        function makePayment(orderId, customerId, amount, walletName) {
            return `Customer Id${customerId} has Paid Cash Amount of INR ${amount} for an Order Id - ${orderId} with Wallet - ${walletName}`;
        }
        Wallet.makePayment = makePayment;
    })(Wallet = Payment.Wallet || (Payment.Wallet = {}));
})(Payment || (Payment = {}));
console.log(Payment.COD.makePayment(1, 1, 1500));
console.log(Payment.Wallet.makePayment(2, 2, 1200, "Phone Pe"));
//# sourceMappingURL=payments.js.map