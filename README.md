# 🎫 Offline Ticketing System API

An internal ticketing system built with **ASP.NET Core 8 Web API** and **Entity Framework Core**, designed for offline/local usage inside an organization.

---

## 🛠️ Technologies Used

- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core (EF Core)
- SQLite (Local Database)
- JWT Authentication
- Swagger / Postman for API testing

---

## 🚀 How to Run

### 🔧 Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Visual Studio 2022 / Rider / VS Code
- Git (optional)

### 📦 Setup Instructions

```bash
# 1. Clone the repo
git clone https://github.com/yourusername/ticketing-system.git
cd ticketing-system

# 2. Restore packages
dotnet restore

# 3. Apply migrations (creates SQLite DB)
dotnet ef database update

# 4. Run the application
dotnet run

# 5. Program Help
The API will be available at:
📍 http://localhost:5192 (or the port shown in console)

🌱 Seeding Initial Data
            Seed logic is in DataSeeder.cs or inside Program.cs under SeedDatabase() method.

It creates:

    Admin

        Email: admin@example.com

        Password: Admin@123

    Employee

        Email: employee@example.com

        Password: Employee@123

        Passwords are hashed using ASP.NET Identity's PasswordHasher.

🔐 Authentication
        All endpoints require JWT-based authentication.

Login Endpoint
{
  "email": "admin@example.com",
  "password": "Admin@123"
}

Returns:
{
  "token": "your-jwt-token-here"
}

Add this token to Authorization header in Postman:

Authorization: Bearer <token>
🧪 API Endpoints Overview

Endpoint	        Method	        Role	                                Description

/auth/login	        POST	        Public	                Authenticate user and return token
/tickets	            POST	       Employee	               Create a new ticket
/tickets/my	        GET	            Employee	            Get current user's tickets
/tickets	            GET	            Admin	                 List all tickets
/tickets/{id}	    PUT	            Admin	                Update ticket (status/assign)
/tickets/{id}	    GET	                Both	                Get specific ticket (owner/admin)
/tickets/{id}	DELETE	        Admin	                Delete ticket
/tickets/stats	    GET	            Admin	                Show ticket statistics

📫 Example Postman Requests
Import postman_collection.json in Postman or test via Swagger.

Create Ticket

POST /tickets
Headers:
  Authorization: Bearer <token>
Body (JSON):
{
  "title": "Network issue",
  "description": "Internet is down in HR department",
  "priority": 2
}
📌 Assumptions and Design Decisions
Passwords stored securely using PasswordHasher<TUser>.

Authorization handled using [Authorize(Roles = "...")].

DTOs are used to avoid circular references in JSON responses.

Only Admins can assign/update/delete tickets.

Employees can only view and manage their own tickets.

Navigation properties like CreatedByUser are excluded from JSON using [JsonIgnore].

🗃️ Database Schema
Users Table

Id (GUID)

FullName

Email (unique)

PasswordHash

Role (Admin / Employee)

Tickets Table

Id (GUID)

Title

Description

Status (Open, InProgress, Closed)

Priority (Low, Medium, High)

CreatedAt

UpdatedAt

CreatedByUserId (FK)

AssignedToUserId (nullable FK)

📎 License
MIT © 2025 Rasoul Qashqaei