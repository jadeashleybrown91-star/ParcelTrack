
# ParcelTrack (starter)

CWEB2302 Web Development II, Common Coursework (Individual).

## Run it
1. Open `ParcelTrack.csproj` in Visual Studio.
2. Package Manager Console: `Update-Database`.
3. F5 (the **http** profile, http://localhost:5420), then open `/parcels`. Five parcels show.

## Demo accounts (made when the app starts)
| Email | Password | Role |
|---|---|---|
| admin@parceltrack.test | Pass123! | Admin |
| staff@parceltrack.test | Pass123! | Staff |

## What the starter already does
- Parcels and Branches tables (a foreign key), seeded, one migration
- Pages: `/parcels`, `/parcels/{id}`, add, edit, delete, `/branches/{id}`
- Identity with Admin and Staff roles: Staff add and edit, only the Admin deletes
- A JSON API at `/api/parcels` (GET, POST, PUT, DELETE) with a DTO. **Not locked yet.**

## My work
 Part B: RequestIdMiddleware logs every request after UseStaticFiles.
- Part C: RequireClientAttribute checks X-Client on POST/PUT/DELETE.
- Part D: DeliveryFeeCalculator is Scoped because it is stateless and should live for one request, same as the DbContext. I chose Scoped.
- Part E: TrackingCodeAttribute checks PT-123456 format.
- Part F: ParcelTrack.http has requests 1-10.
- works:All parts bult and run.Doesn't work:None known.

# Part A 
POST https://localhost:7420/api/auth/login

Body:
 ' ' ' json
 {
 "email":"admin@parceltrack.test",
 "password":"Pass123!"
}
