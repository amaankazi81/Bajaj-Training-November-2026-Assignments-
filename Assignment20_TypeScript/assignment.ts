export namespace External{
    export function salesNetProfit(cogs:number, expense:number = 18000, actualSales:number, gstPerc:number): number {
    gstPerc = gstPerc ?? 0;
    let gstAmount = (actualSales * gstPerc) / 100;
    return actualSales - (cogs + expense + gstAmount);
}

}

export namespace Internal{
    export function salesNetProfit(cogs:number, expense:number = 18000, actualSales:number): number {
    let amount = actualSales / 100;
    return actualSales - (cogs + expense + amount);
}

}

console.log(`External Sales Net Profit is \u20B9${External.salesNetProfit(12000,13000,150000,18)}`)
console.log(`Internal Sales Net Profit is \u20B9${Internal.salesNetProfit(12000,13000,150000)}`)