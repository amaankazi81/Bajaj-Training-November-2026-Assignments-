export class GeoLocation {
  constructor(
    public lat: number,
    public lng: number
  ) {}

  getGeoInfo(): string {
    return `Geo Location - Latitude: ${this.lat}, Longitude: ${this.lng}`;
  }
}

export class Address {
  constructor(
    public street: string,
    public suite: string,
    public city: string,
    public zipCode: string | number,
    public geo: GeoLocation
  ) {}

  getAddressInfo(): string {
    return `Address: Street - ${this.street}, Suite - ${this.suite}, City - ${this.city}, Zip Code - ${this.zipCode} (${this.geo.getGeoInfo()})`;
  }
}

export class User {
  id: number;
  name: string;
  userName = "";
  address?: Address;
  email?: string;
  geo?:GeoLocation;

  constructor(
    id: number,
    name: string,
    userName: string,
    email: string,
    address: Address,
    geo:GeoLocation
  );
  constructor(id: number, name: string, email: string);
  constructor(
    id: number,
    name: string,
    userNameOrEmail: string,
    email?: string,
    address?: Address,
    geo?:GeoLocation
  ) {
    this.id = id;
    this.name = name;

    if (email !== undefined && address !== undefined && geo != undefined) {
      this.userName = userNameOrEmail;
      this.email = email;
      this.address = address;
      this.geo = geo;
    } else {
      this.email = userNameOrEmail;
    }
  }

  getUserInfo(): string {
    const addressText = this.address ? this.address.getAddressInfo() : "N/A";
    const geoText = this.geo ? this.geo.getGeoInfo() : "N/A";
    return `User ID: ${this.id} | Name: ${this.name} | Username: ${this.userName || "N/A"} | Email: ${this.email ?? "N/A"} | Address: ${addressText} | Geo Location: ${geoText}`;
  }
}



