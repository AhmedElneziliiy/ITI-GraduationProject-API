Perfect 👍 I’ll format your text into a **beautiful `README.md` layout** with bold titles, proper Markdown headings, lists, and code blocks so it looks professional on GitHub.

Here’s the formatted version:

````markdown
# 🌍 EgyptTrip API

A **RESTful API** built with **ASP.NET Core** to manage tourism bookings in Egypt.  
It enables **secure payments**, **booking management**, and **photo integration** for **hotels**, **tour packages**, and **guides**.

---

## 📑 Table of Contents
- [Overview](#overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Setup Instructions](#setup-instructions)
- [Testing the API](#testing-the-api)
- [Project Structure](#project-structure)
- [License](#license)

---

## 📌 Overview
The **EgyptTrip API** powers a tourism booking platform, allowing users to book hotels, tour packages, and guides with **secure USD-based payment processing** via **Stripe**.  

It leverages a modular architecture with:
- **Entity Framework Core** for database operations  
- **Cloudinary** for image management  
- **JWT authentication** for secure access  
- **Custom middleware** for error handling & rate limiting  

Designed for **scalability, reliability, and ease of maintenance**.

---

## ✨ Features
- **Secure Payment Processing**  
  - Integrates **Stripe PaymentIntents API** to process USD payments for bookings.  
  - Payments tied to the `Booking` entity with robust validation & authorization.  

- **Booking Management**  
  - Handles bookings for hotels, rooms, tour packages, and guides.  
  - Stored in **SQL Server** database.  

- **Photo Management**  
  - Uses **Cloudinary** to upload & retrieve images for hotels, tours & guides.  

- **Authentication & Authorization**  
  - JWT-based authentication with **role-based access** (e.g., *Tourist role* for payments).  

- **Error Handling & Rate Limiting**  
  - Custom middleware for standardized error responses:  
    ```json
    { "Errors": ["message"] }
    ```  

- **Modular Design**  
  - Organized with separated services, repositories, and DTOs  
  - Example: `PaymentDtos.cs`

---

## 🛠 Tech Stack
- **Framework:** ASP.NET Core  
- **Database:** SQL Server + Entity Framework Core  
- **Payment Processing:** Stripe API  
- **Image Storage:** Cloudinary  
- **Authentication:** ASP.NET Core Identity + JWT  
- **Mapping:** AutoMapper  
- **API Documentation:** Swagger (Swashbuckle)  
- **Dependencies:** Stripe.net (v41.27.0), Microsoft.EntityFrameworkCore  

---

## ⚙️ Setup Instructions

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/yourusername/EgyptTrip-API.git
cd EgyptTrip-API
````

### 2️⃣ Install Dependencies

```bash
dotnet restore
```

### 3️⃣ Configure `appsettings.json`

Update with your credentials:

```json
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
```

### 4️⃣ Apply Database Migrations

```bash
dotnet ef database update
```

### 5️⃣ Run the API

```bash
dotnet run
```

### 6️⃣ Access Swagger UI

Visit:
👉 [https://localhost:7097/swagger](https://localhost:7097/swagger) (adjust port if needed)

---

## 🧪 Testing the API

### 🔹 Swagger UI

Navigate to:
👉 [https://localhost:7097/swagger](https://localhost:7097/swagger)

### 🔹 Authentication

1. Generate a JWT token via:

   ```http
   POST /api/auth/login
   ```
2. In **Swagger UI**, click **Authorize** and enter:

   ```
   Bearer <your_jwt_token>
   ```

### 🔹 Payment Endpoint

**POST** `/api/payment/create`

**Request Body:**

```json
{
  "BookingId": "booking_123",
  "PaymentMethodId": "pm_card_visa"
}
```

* `PaymentMethodId` is optional.
* Use Stripe test IDs like:

  * ✅ `pm_card_visa` → success
  * ⚠️ `pm_card_authenticationRequired` → 3D Secure

**Response (success):**

```json
{
  "ClientSecret": "pi_123_secret_456",
  "PaymentIntentId": "pi_123",
  "Status": "succeeded",
  "Errors": null
}
```

### 🔹 Test Data

Insert a test booking:

```sql
INSERT INTO Bookings (BookingID, UserID, HotelID, TotalPrice, Status, BookingDate) 
VALUES ('booking_123', 'user_id_from_security_users', 'hotel_123', 100.50, 'Pending', GETDATE());
```

Replace `user_id_from_security_users` with a valid `ApplicationUser` ID.

### 🔹 Frontend Integration (example)

```javascript
const stripe = await loadStripe('<your_stripe_publishable_key>');

const result = await stripe.confirmCardPayment(clientSecret, {
  payment_method: {
    card: stripe.elements().create('card'),
    billing_details: { name: 'Test User' }
  }
});
```

---

## 📂 Project Structure

```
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
```

---

## 📜 License

This project is licensed under the **Travelia Team License**.

