# Blood Donation App

A first-pass .NET MAUI mobile UI for finding blood donors in Bangladesh.

## Included in this version

- Login page with phone number and password
- Registration page with required first name, phone number, and password
- Two user roles: `Admin` and `Donor`
- Dashboard with a donor list visible after login
- Editable donor profile fields including:
  - photo URL
  - blood group
  - full address
  - division, district, city, village
  - occupation
  - weight
  - last donation date
  - availability
  - health or emergency notes

## Demo login

- Phone: `01711001122`
- Password: `123456`

## Run

```bash
$env:DOTNET_CLI_HOME='D:\Projects\BloodDonationApp\.dotnet'
dotnet build
```

Then run from Visual Studio or with a MAUI target, for example Android or Windows.
