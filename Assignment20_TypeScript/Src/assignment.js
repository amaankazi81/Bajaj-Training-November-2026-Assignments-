"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Internal = exports.External = void 0;
var External;
(function (External) {
    function salesNetProfit(cogs, expense = 18000, actualSales, gstPerc) {
        gstPerc = gstPerc ?? 0;
        let gstAmount = (actualSales * gstPerc) / 100;
        return actualSales - (cogs + expense + gstAmount);
    }
    External.salesNetProfit = salesNetProfit;
})(External || (exports.External = External = {}));
var Internal;
(function (Internal) {
    function salesNetProfit(cogs, expense = 18000, actualSales) {
        let amount = actualSales / 100;
        return actualSales - (cogs + expense + amount);
    }
    Internal.salesNetProfit = salesNetProfit;
})(Internal || (exports.Internal = Internal = {}));
console.log(`External Sales Net Profit is \u20B9${External.salesNetProfit(12000, 13000, 150000, 18)}`);
console.log(`Internal Sales Net Profit is \u20B9${Internal.salesNetProfit(12000, 13000, 150000)}`);
//# sourceMappingURL=assignment.js.map