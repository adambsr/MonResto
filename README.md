# 🍽️ MonResto

<div align="center">

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?style=for-the-badge&logo=json-web-tokens&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**A modern, full-stack restaurant management platform built with .NET 9.0**

[Features](#-key-features) • [Tech Stack](#-tech-stack) • [Installation](#-installation) • [Usage](#-usage) • [API Docs](#-api-documentation) • [Roadmap](#-roadmap)

</div>

---

## 📖 Overview

**MonResto** is a production-ready restaurant management web application that provides a complete solution for managing menus, processing orders, handling payments, and managing user accounts. Built with a modern .NET stack, it features a responsive Blazor WebAssembly frontend and a robust ASP.NET Core API backend.

Whether you're running a small café or a multi-location restaurant chain, MonResto offers the flexibility and scalability to meet your needs.

---

## ✨ Key Features

### 🛒 Customer Features
- **Browse Menu** — View categories and menu items with images and descriptions
- **Shopping Cart** — Add items, adjust quantities, and manage your order
- **Secure Checkout** — Complete payment processing with multiple payment methods
- **Order Tracking** — View order history and status
- **User Profiles** — Manage account details, change password, and update email

### 🔧 Admin Features
- **Menu Management** — Full CRUD for categories and articles (menu items)
- **Order Management** — View, process, and update order statuses
- **User Management** — Manage customer accounts and roles
- **Image Uploads** — Upload and manage article images
- **Dashboard** — Overview of restaurant operations

### 🔐 Security & Technical
- **JWT Authentication** — Secure token-based authentication
- **Role-Based Authorization** — Admin and Customer roles
- **ASP.NET Core Identity** — Enterprise-grade user management
- **Repository Pattern** — Clean separation of concerns
- **Entity Framework Core** — Type-safe database operations

---

## 🛠️ Tech Stack

### Backend
| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 9.0 | Runtime framework |
| ASP.NET Core Web API | 9.0 | RESTful API |
| Entity Framework Core | 9.0.10 | ORM & data access |
| SQL Server | Latest | Database |
| ASP.NET Core Identity | 9.0.10 | Authentication |
| JWT Bearer | 9.0.10 | Token authentication |
| Swagger/OpenAPI | 9.0.6 | API documentation |

### Frontend
| Technology | Version | Purpose |
|------------|---------|---------|
| Blazor WebAssembly | 9.0 | SPA framework |
| Blazored.LocalStorage | Latest | Token persistence |
| Bootstrap | 5.x | UI styling |

### Architecture
```
┌─────────────────────────────────────────────────────────────┐
│                    Frontend (Blazor WASM)                   │
│  ┌─────────┐  ┌─────────┐  ┌─────────┐  ┌─────────────────┐ │
│  │  Pages  │  │Services │  │ Layout  │  │ Auth Provider   │ │
│  └─────────┘  └─────────┘  └─────────┘  └─────────────────┘ │
└───────────────────────────┬─────────────────────────────────┘
                            │ HTTP + JWT
┌───────────────────────────▼─────────────────────────────────┐
│                   Backend (ASP.NET Core API)                │
│  ┌────────────┐  ┌─────────────┐  ┌──────────────────────┐  │
│  │Controllers │  │Repositories │  │ Identity + JWT Auth  │  │
│  └────────────┘  └─────────────┘  └──────────────────────┘  │
└───────────────────────────┬─────────────────────────────────┘
                            │ Entity Framework Core
┌───────────────────────────▼─────────────────────────────────┐
│                      SQL Server Database                     │
└─────────────────────────────────────────────────────────────┘
```

---

## 📸 Screenshots

<div align="center">

| Home Page | Menu | Shopping Cart |
|:---------:|:----:|:-------------:|
| ![Home](https://via.placeholder.com/300x200?text=Home+Page) | ![Menu](https://via.placeholder.com/300x200?text=Menu) | ![Cart](https://via.placeholder.com/300x200?text=Cart) |

| Admin Dashboard | Order Management | User Management |
|:---------------:|:----------------:|:---------------:|
| ![Admin](https://via.placeholder.com/300x200?text=Admin+Panel) | ![Orders](https://via.placeholder.com/300x200?text=Orders) | ![Users](https://via.placeholder.com/300x200?text=Users) |

</div>

> 📷 *Replace placeholder images with actual screenshots of your application*

---

## 📋 Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express, or full edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended) or VS Code
- [Git](https://git-scm.com/)

---

## 🚀 Installation

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/MonResto.git
cd MonResto
```

### 2. Configure the Database

Update the connection string in `API_2/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "cnx": "server=YOUR_SERVER;database=MonRestoDB;integrated security=true;trust server certificate=true;"
  }
}
```

### 3. Apply Database Migrations
```bash
cd API_2
dotnet ef database update
```

### 4. Configure JWT Secret (Optional)

For production, update the JWT secret key in `API_2/appsettings.json`:
```json
{
  "JWT": {
    "SecretKey": "YOUR_SECURE_SECRET_KEY_MIN_32_CHARACTERS"
  }
}
```

### 5. Run the Application

**Option A: Visual Studio**
1. Open `API_2.sln` in Visual Studio
2. Set multiple startup projects (API_2 and Front)
3. Press `F5` to run

**Option B: Command Line**

Terminal 1 - Backend:
```bash
cd API_2
dotnet run
```

Terminal 2 - Frontend:
```bash
cd Front
dotnet run
```

### 6. Access the Application

| Service | URL |
|---------|-----|
| 🌐 Frontend | http://localhost:5282 |
| 🔧 API | http://localhost:5281 |
| 📖 Swagger | http://localhost:5281/swagger |

---

## 💻 Usage

### Default Admin Account
On first run, a default admin account is created:

| Field | Value |
|-------|-------|
| Email | `admin@monresto.com` |
| Password | `Admin@123` |

> ⚠️ **Important**: Change the default admin password in production!

### Customer Workflow
1. **Register** — Create a new account
2. **Browse** — Explore menu categories and items
3. **Add to Cart** — Select items and quantities
4. **Checkout** — Complete payment
5. **Track** — View order status

### Admin Workflow
1. **Login** — Use admin credentials
2. **Manage Categories** — Create/edit/delete menu categories
3. **Manage Articles** — Add menu items with images and prices
4. **Process Orders** — View and update order statuses
5. **Manage Users** — Administer user accounts

---

## 📁 Project Structure

```
MonResto/
├── 📂 API_2/                    # Backend API
│   ├── Controllers/             # API endpoints
│   │   ├── AccountController    # Auth & user management
│   │   ├── ArticleController    # Menu items CRUD
│   │   ├── CartController       # Shopping cart
│   │   ├── CategoryController   # Categories CRUD
│   │   ├── OrderController      # Order management
│   │   └── PaymentController    # Payment processing
│   ├── Models/                  # DB context & user model
│   ├── Repositories/            # Data access layer
│   ├── Migrations/              # EF Core migrations
│   └── uploads/                 # Uploaded images
│
├── 📂 Front/                    # Blazor Frontend
│   ├── Pages/                   # Razor pages
│   │   ├── Admin/               # Admin-only pages
│   │   ├── Index.razor          # Home page
│   │   ├── Menu.razor           # Menu browsing
│   │   ├── Cart.razor           # Shopping cart
│   │   └── ...                  # Other pages
│   ├── Services/                # API communication
│   ├── Shared/                  # Reusable components
│   ├── Layout/                  # App layout
│   └── wwwroot/                 # Static assets
│
├── 📂 metiers/                  # Shared Library
│   ├── Models/                  # Entity models
│   └── DTO/                     # Data transfer objects
│
├── 📄 API_2.sln                 # Solution file
└── 📄 README.md                 # This file
```

---

## ⚙️ Configuration

### Environment Settings

| Setting | Location | Description |
|---------|----------|-------------|
| Connection String | `appsettings.json` | SQL Server connection |
| JWT Secret | `appsettings.json` | Token signing key |
| API Base URL | `Front/Program.cs` | Backend API address |

### CORS Configuration
The API is configured to allow all origins in development. For production:

```csharp
// In API_2/Program.cs
builder.Services.AddCors(options =>
    options.AddPolicy("Production", policy =>
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyHeader()
              .AllowAnyMethod()));
```

---

## 📖 API Documentation

Full API documentation is available via Swagger at `/swagger` when running the API.

### Key Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| `POST` | `/api/Account/register` | Register new user | ❌ |
| `POST` | `/api/Account/login` | User login | ❌ |
| `GET` | `/api/Category` | Get all categories | ❌ |
| `GET` | `/api/Article` | Get all articles | ❌ |
| `POST` | `/api/Cart/add` | Add item to cart | ✅ |
| `POST` | `/api/Order` | Create order | ✅ |
| `POST` | `/api/Payment` | Process payment | ✅ |

---

## 🔒 Security & Performance

### Security Features
- ✅ JWT token-based authentication
- ✅ Password hashing with ASP.NET Core Identity
- ✅ Role-based access control (Admin/Customer)
- ✅ HTTPS ready
- ✅ SQL injection protection via EF Core
- ✅ XSS protection with Blazor

### Performance Optimizations
- ✅ Repository pattern for efficient data access
- ✅ Async/await throughout
- ✅ JSON serialization with cycle handling
- ✅ Static file caching for images
- ✅ Client-side Blazor for reduced server load

---

## 🗺️ Roadmap

### Version 1.1 (Planned)
- [ ] Email confirmation for registration
- [ ] Password reset functionality
- [ ] Order email notifications
- [ ] Multi-language support (i18n)

### Version 1.2 (Future)
- [ ] Real-time order updates (SignalR)
- [ ] Analytics dashboard
- [ ] Inventory management
- [ ] Mobile app (MAUI)

### Version 2.0 (Vision)
- [ ] Multi-restaurant support
- [ ] Delivery tracking integration
- [ ] Loyalty program
- [ ] AI-powered recommendations

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Credits

**MonResto** was developed as a full-stack restaurant management solution.

### Built With
- [ASP.NET Core](https://docs.microsoft.com/aspnet/core)
- [Blazor WebAssembly](https://docs.microsoft.com/aspnet/core/blazor)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Bootstrap](https://getbootstrap.com)

---

<div align="center">

**⭐ Star this repo if you find it helpful!**

Made with ❤️ using .NET 9.0

</div>
