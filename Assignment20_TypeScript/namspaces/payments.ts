namespace Payment {
    export namespace COD {
        export function makePayment(
            orderId: number,
            customerId: number,
            amount: number,
        ): string {
            return `Customer Id${customerId} has Paid Cash Amount of INR ${amount} for an Order Id - ${orderId}`;
        }
    }

    export namespace Wallet {
        export function makePayment(
            orderId: number,
            customerId: number,
            amount: number,
            walletName?:string
        ): string {
            return `Customer Id${customerId} has Paid Cash Amount of INR ${amount} for an Order Id - ${orderId} with Wallet - ${walletName}`;
        }
    }
}

console.log(Payment.COD.makePayment(1, 1, 1500));
console.log(Payment.Wallet.makePayment(2, 2, 1200,"Phone Pe"));
