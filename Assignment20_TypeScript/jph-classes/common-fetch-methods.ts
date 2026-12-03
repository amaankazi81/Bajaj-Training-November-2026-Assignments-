interface CommonCrudOperations<T>{
    getAll():T[]
    getDetails(id:number):T
    // insert(item:T):void
    // update(item:T):void
    // delete(id:number):void
}

class CommonRepository<T> implements CommonCrudOperations<T>{
    getAll(): T[] {
        throw new Error("Method not implemented.")
    }
    getDetails(id: number): T {
        throw new Error("Method not implemented.")
    } 
    
}

