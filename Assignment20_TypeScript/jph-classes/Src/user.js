export class GeoLocation {
    lat;
    lng;
    constructor(lat, lng) {
        this.lat = lat;
        this.lng = lng;
    }
    getGeoInfo() {
        return `Geo Location - Latitude: ${this.lat}, Longitude: ${this.lng}`;
    }
}
export class Address {
    street;
    suite;
    city;
    zipCode;
    geo;
    constructor(street, suite, city, zipCode, geo) {
        this.street = street;
        this.suite = suite;
        this.city = city;
        this.zipCode = zipCode;
        this.geo = geo;
    }
    getAddressInfo() {
        return `Address: Street - ${this.street}, Suite - ${this.suite}, City - ${this.city}, Zip Code - ${this.zipCode} (${this.geo.getGeoInfo()})`;
    }
}
export class User {
    id;
    name;
    userName = "";
    address;
    email;
    geo;
    constructor(id, name, userNameOrEmail, email, address, geo) {
        this.id = id;
        this.name = name;
        if (email !== undefined && address !== undefined && geo != undefined) {
            this.userName = userNameOrEmail;
            this.email = email;
            this.address = address;
            this.geo = geo;
        }
        else {
            this.email = userNameOrEmail;
        }
    }
    getUserInfo() {
        const addressText = this.address ? this.address.getAddressInfo() : "N/A";
        const geoText = this.geo ? this.geo.getGeoInfo() : "N/A";
        return `User ID: ${this.id} | Name: ${this.name} | Username: ${this.userName || "N/A"} | Email: ${this.email ?? "N/A"} | Address: ${addressText} | Geo Location: ${geoText}`;
    }
}
//# sourceMappingURL=user.js.map