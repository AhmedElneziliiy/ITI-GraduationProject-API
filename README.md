EgyptTrip API
A RESTful API built with ASP.NET Core to manage tourism bookings in Egypt, enabling secure payments, booking management, and photo integration for hotels, tour packages, and guides.
Table of Contents

Overview
Features
Tech Stack
Setup Instructions
Testing the API
Project Structure
License

Overview
The EgyptTrip API powers a tourism booking platform, allowing users to book hotels, tour packages, and guides with secure USD-based payment processing via Stripe. It leverages a modular architecture with Entity Framework Core for database operations, Cloudinary for image management, and JWT authentication for secure access. The API is designed for scalability, reliability, and ease of maintenance, with custom middleware for error handling and rate limiting.
Features

Secure Payment Processing: Integrates Stripe PaymentIntents API to process USD payments for bookings, tied to the Booking entity with robust validation and user authorization.
Booking Management: Handles bookings for hotels, rooms, tour packages, and guides, stored in a SQL Server database.
Photo Management: Uses Cloudinary to upload and retrieve images for hotels, tour packages, and guides.
Authentication & Authorization: Implements JWT-based authentication with role-based access (e.g., Tourist role for payment endpoints).
Error Handling & Rate Limiting: Features custom middleware for standardized error responses (e.g., { "Errors": ["message"] }) and API rate limiting.
Modular Design: Organizes code with separated services, repositories, and DTOs (e.g., PaymentDtos.cs) for maintainability and scalability.

Tech Stack

Framework: ASP.NET Core
Database: SQL Server with Entity Framework Core
Payment Processing: Stripe API
Image Storage: Cloudinary
Authentication: ASP.NET Core Identity with JWT
Mapping: AutoMapper
API Documentation: Swagger (Swashbuckle)
Dependencies: Stripe.net (v41.27.0), Microsoft.EntityFrameworkCore

Setup Instructions

Clone the Repository:
git clone https://github.com/yourusername/EgyptTrip-API.git
cd EgyptTrip-API


Install Dependencies:
dotnet restore


Configure appsettings.json:Update the following sections with your credentials:
{
  "ConnectionStrings": {
    "DefaultConnection": "<your_connection_string>"
  },
  "StripeSetting": {
    "PublishableKey": "<your_stripe_publishable_key>",
    "SecretKey": "<your_stripe_secret_key>"
  },
  "Cloudinary": {
    "CloudName": "<your_cloud_name>",
    "ApiKey": "<your_api_key>",
    "ApiSecrets": "<your_api_secret>"
  },
  "Jwt": {
    "Key": "<your_jwt_key>",
    "Issuer": "<your_issuer>",
    "Audience": "<your_audience>"
  }
}


Apply Database Migrations:
dotnet ef database update


Run the API:
dotnet run


Access Swagger UI:Open https://localhost:7097/swagger (adjust port if needed) to explore and test endpoints.


Testing the API

Swagger UI: Navigate to https://localhost:7097/swagger to test endpoints interactively.

Authentication:

Generate a JWT token via your authentication endpoint (e.g., POST /api/auth/login).
In Swagger UI, click Authorize and enter Bearer <your_jwt_token>.


Payment Endpoint (POST /api/payment/create):

Request Body:{
  "BookingId": "booking_123",
  "PaymentMethodId": "pm_card_visa"
}


Note: PaymentMethodId is optional. Omit it to receive a ClientSecret for client-side confirmation (e.g., via Stripe.js). Use Stripe test PaymentMethod IDs like pm_card_visa (success) or pm_card_authenticationRequired (3D Secure) (Stripe Testing).


Response (success):{
  "ClientSecret": "pi_123_secret_456",
  "PaymentIntentId": "pi_123",
  "Status": "succeeded",
  "Errors": null
}


Test Data:Insert a test booking in your database:INSERT INTO Bookings (BookingID, UserID, HotelID, TotalPrice, Status, BookingDate)
VALUES ('booking_123', 'user_id_from_security_users', 'hotel_123', 100.50, 'Pending', GETDATE());

Replace user_id_from_security_users with a valid ApplicationUser ID matching the JWT.


Frontend Integration (example):Use the Stripe Publishable Key for client-side confirmation:
const stripe = await loadStripe('<your_stripe_publishable_key>');
const result = await stripe.confirmCardPayment(clientSecret, {
  payment_method: {
    card: stripe.elements().create('card'),
    billing_details: { name: 'Test User' }
  }
});



Project Structure
EgyptTrip-API/
├── Api/
│   ├── Controllers/
│   │   ├── PaymentController.cs
│   │   ├── HotelController.cs
│   │   └── ...
├── DataAccess/
│   ├── Context/
│   │   └── EgyptTripDbContext.cs
│   ├── Repository/
│   │   ├── IRepository/
│   │   │   ├── IBookingRepository.cs
│   │   │   └── ...
│   │   ├── BookingRepository.cs
│   │   └── ...
├── Models/
│   ├── Entities/
│   │   ├── Booking.cs
│   │   ├── Hotel.cs
│   │   └── ...
│   ├── DTOs/
│   │   ├── Payment/
│   │   │   ├── PaymentDtos.cs
│   │   ├── DashboardDTOs/
│   │   │   ├── DashboardDtos.cs
│   └── ...
├── Utility/
│   ├── Middleware/
│   │   ├── ErrorHandlingMiddleware.cs
│   │   └── ...
│   ├── Services/
│   │   ├── PaymentService.cs
│   │   ├── BookingService.cs
│   │   └── ...
│   ├── Profiles/
│   │   └── MappingProfile.cs
├── appsettings.json
├── Program.cs
├── README.md
├── .gitignore
└── EgyptTrip.csproj

License
MIT License
