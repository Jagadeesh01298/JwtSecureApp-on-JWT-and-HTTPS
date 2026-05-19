# JWT Secure App - ASP.NET Core Web API

## Project Description

JWT Secure App is an ASP.NET Core Web API project created to demonstrate secure authentication and authorization using JWT tokens.

The application allows users to log in and receive a JWT token. This token is then used to access protected API endpoints. The project also implements HTTPS redirection, token expiry validation, JWT signature validation, and role-based authorization.

---

## Technologies Used

- ASP.NET Core Web API
- C#
- JWT Authentication
- ASP.NET Core Authorization
- Swagger / Swashbuckle
- HTTPS / SSL / TLS
- Visual Studio

---

## Main Features

- JWT-based authentication
- Login API that returns JWT token
- Protected API endpoints
- Role-based authorization
- Admin role access
- User role access
- JWT token expiry
- JWT issuer validation
- JWT audience validation
- JWT signing key validation
- HTTPS redirection
- Secure cookie policy using Secure, HttpOnly, and SameSite settings
- Swagger testing support

---

## Project Structure

```text
JwtSecureApp
│
├── Controllers
│   ├── AuthController.cs
│   ├── SecureController.cs
│   ├── AdminController.cs
│   ├── UserController.cs
│   └── WeatherForecastController.cs
│
├── Models
│   ├── LoginRequest.cs
│   └── LoginResponse.cs
│
├── appsettings.json
├── Program.cs
└── JwtSecureApp.csproj
