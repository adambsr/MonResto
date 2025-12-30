# MonResto - Complete Project Documentation

## 📋 Table of Contents
1. [Project Overview](#project-overview)
2. [Architecture](#architecture)
3. [Technology Stack](#technology-stack)
4. [Project Structure](#project-structure)
5. [Backend (API_2)](#backend-api_2)
6. [Frontend (Front)](#frontend-front)
7. [Shared Library (metiers)](#shared-library-metiers)
8. [Database Schema](#database-schema)
9. [Authentication & Authorization](#authentication--authorization)
10. [API Endpoints](#api-endpoints)
11. [Key Features](#key-features)
12. [Setup Instructions](#setup-instructions)
13. [Development Workflow](#development-workflow)
14. [Template System](#template-system)

---

## Project Overview

**MonResto** is a full-stack restaurant management web application built with .NET 9.0. It provides a complete solution for managing a restaurant's menu, orders, and user accounts with role-based access control.

### Core Functionality
- **Menu Management**: Categories and articles (menu items) with images
- **Shopping Cart**: Add items, update quantities, remove items
- **Payment System**: Secure payment processing with multiple payment methods
- **Order Processing**: Create orders from cart items (requires completed payment)
- **User Management**: Registration, login, profile management
- **Admin Panel**: Full CRUD operations for categories, articles, orders, and users
- **Authentication**: JWT-based authentication with role-based authorization

---

## Architecture

### Solution Structure
The project follows a **3-tier architecture** with clear separation of concerns:

```
MonResto/
├── API_2/          # Backend API (ASP.NET Core Web API)
├── Front/           # Frontend (Blazor WebAssembly)
└── metiers/         # Shared Business Logic & DTOs
```

### Architecture Pattern
- **Backend**: Repository Pattern with Entity Framework Core
- **Frontend**: Service-based architecture with dependency injection
- **Communication**: RESTful API with JWT authentication
- **Data Access**: Entity Framework Core with SQL Server

### Data Flow
```
Frontend (Blazor) 
    ↓ HTTP Requests (with JWT)
Backend API (ASP.NET Core)
    ↓ Repository Pattern
Entity Framework Core
    ↓ SQL Queries
SQL Server Database
```

---

## Technology Stack

### Backend (API_2)
- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9.0.10** - ORM for database operations
- **SQL Server** - Database
- **ASP.NET Core Identity** - User management and authentication
- **JWT Bearer Authentication** - Token-based authentication
- **Swagger/OpenAPI** - API documentation

### Frontend (Front)
- **Blazor WebAssembly** - Client-side web framework
- **.NET 9.0** - Framework version
- **Blazored.LocalStorage** - Browser local storage management
- **Bootstrap** - CSS framework (included in wwwroot)
- **Custom Authentication State Provider** - JWT token management

### Shared (metiers)
- **.NET 9.0** - Class library
- **Data Models** - Entity classes
- **DTOs** - Data Transfer Objects for API communication

---

## Project Structure

### API_2 (Backend)
```
API_2/
├── Controllers/          # API Controllers
│   ├── AccountController.cs    # User authentication & management
│   ├── ArticleController.cs    # Menu items CRUD
│   ├── CartController.cs       # Shopping cart operations
│   ├── CategoryController.cs   # Category CRUD
│   ├── OrderController.cs      # Order management
│   └── PaymentController.cs    # Payment processing
├── Models/              # Database Context & User Model
│   ├── ApplicationContext.cs   # EF Core DbContext
│   └── ApplicationUser.cs     # Extended Identity User
├── Repositories/        # Data Access Layer
│   ├── Repository.cs          # Generic repository base
│   ├── ArticleRepository.cs   # Article-specific queries
│   ├── CartRepository.cs      # Cart-specific queries
│   ├── CategoryRepository.cs # Category-specific queries
│   ├── OrderRepository.cs    # Order-specific queries
│   ├── PaymentRepository.cs  # Payment-specific queries
│   └── UserRepository.cs     # User-specific queries
├── DTO/                 # Empty (DTOs are in metiers)
├── Migrations/          # EF Core database migrations
├── uploads/             # Uploaded images storage
│   └── images/          # Article images
├── Program.cs           # Application entry point & configuration
├── appsettings.json     # Configuration (connection string, JWT)
└── API_2.csproj        # Project file
```

### Front (Frontend)
```
Front/
├── Pages/               # Blazor pages/routes
│   ├── Admin/          # Admin-only pages
│   │   ├── ArticleList.razor
│   │   ├── CategoryList.razor
│   │   ├── CreateArticle.razor
│   │   ├── CreateCategory.razor
│   │   ├── EditArticle.razor
│   │   ├── EditCategory.razor
│   │   ├── EditUser.razor
│   │   ├── OrderDetails.razor
│   │   ├── OrderList.razor
│   │   └── UserList.razor
│   ├── Index.razor     # Home page
│   ├── Login.razor     # Login page
│   ├── Register.razor  # Registration page
│   ├── Menu.razor      # Menu browsing
│   ├── Cart.razor      # Shopping cart
│   ├── Checkout.razor  # Order checkout
│   ├── Payment.razor    # Payment processing
│   ├── OrderConfirmation.razor
│   ├── Profile.razor   # User profile
│   └── NotFound.razor  # 404 page
├── Services/           # API communication services
│   ├── AccountService.cs
│   ├── ArticleService.cs
│   ├── CartService.cs
│   ├── CategoryService.cs
│   ├── OrderService.cs
│   ├── PaymentService.cs
│   ├── AuthHttpMessageHandler.cs    # JWT token injection
│   ├── CustomAuthenticationStateProvider.cs
│   └── ImageHelper.cs
├── Shared/             # Reusable components
│   ├── Components/
│   │   ├── Avatar.razor
│   │   └── HeaderBar.razor
│   ├── CategoryFilter.razor
│   ├── PageTemplate.razor
│   └── RedirectToLogin.razor
├── Layout/             # Layout components
│   ├── MainLayout.razor
│   └── NavMenu.razor
├── Models/             # Frontend-specific models
│   └── LoginResponse.cs
├── wwwroot/            # Static files
│   ├── css/           # Stylesheets
│   ├── lib/           # Third-party libraries (Bootstrap)
│   └── index.html     # Entry HTML
├── Program.cs          # Application startup
├── App.razor          # Root component
└── Front.csproj       # Project file
```

### metiers (Shared Library)
```
metiers/
├── Models/            # Entity models
│   ├── Article.cs
│   ├── Category.cs
│   ├── Cart.cs
│   ├── CartItem.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── Payment.cs
└── DTO/               # Data Transfer Objects
    ├── ArticleDto.cs
    ├── ArticleCreateDto.cs
    ├── ArticleUpdateDto.cs
    ├── CategoryDto.cs
    ├── CategoryCreateDto.cs
    ├── CategoryUpdateDto.cs
    ├── CartDto.cs
    ├── CartItemDto.cs
    ├── CartItemCreateDto.cs
    ├── OrderDto.cs
    ├── OrderCreateDto.cs
    ├── OrderItemDto.cs
    ├── OrderItemCreateDto.cs
    ├── PaymentDto.cs
    ├── PaymentCreateDto.cs
    ├── UserDto.cs
    ├── LoginDTO.cs
    ├── NewUserDTO.cs
    ├── ChangePasswordDTO.cs
    ├── ChangeEmailDTO.cs
    └── ChangeUsernameDTO.cs
```

---

## Backend (API_2)

### Configuration

#### Program.cs
The main entry point configures:
- **Database**: SQL Server with Entity Framework Core
- **Identity**: ASP.NET Core Identity with custom ApplicationUser
- **JWT Authentication**: Token-based authentication
- **CORS**: Allows all origins (development)
- **Swagger**: API documentation (development only)
- **Static Files**: Serves uploaded images from `/uploads`
- **Repositories**: Dependency injection for all repositories
- **Default Admin**: Seeds admin user on startup

#### appsettings.json
```json
{
  "ConnectionStrings": {
    "cnx": "server=.;database=MonRestoDB;integrated security=true;trust server certificate=true;"
  },
  "JWT": {
    "SecretKey": "XYZQHZEZBK10374LKANE9QNZ102NSLMQSNF023",
    "audience": "http://localhost:5281",
    "issuer": "http://localhost:5281"
  }
}
```

### Controllers

#### AccountController
**Base Route**: `/api/Account`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/Register` | Public | Register new user |
| POST | `/Login` | Public | Login and get JWT token |
| GET | `/users` | Admin | Get all users |
| GET | `/users/{id}` | Authenticated | Get user by ID |
| PUT | `/users/{id}` | Admin | Update user (admin) |
| PUT | `/profile/{id}` | Authenticated | Update own profile |
| DELETE | `/users/{id}` | Admin | Delete user |
| POST | `/change-password/{id}` | Authenticated | Change password |
| POST | `/change-email/{id}` | Authenticated | Change email |
| POST | `/change-username/{id}` | Authenticated | Change username |

**Default Admin Credentials**:
- Username: `admin`
- Password: `Admin123!`
- Email: `admin@monresto.com`

#### ArticleController
**Base Route**: `/api/Article`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | Authenticated | Get all articles |
| GET | `/{id}` | Authenticated | Get article by ID |
| POST | `/` | Admin | Create article (with image upload) |
| PUT | `/{id}` | Admin | Update article (with image upload) |
| DELETE | `/{id}` | Admin | Delete article |

**Image Upload**:
- Supports: JPG, JPEG, PNG, GIF, WEBP
- Stored in: `uploads/images/`
- Returns: Relative URL path

#### CategoryController
**Base Route**: `/api/Category`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | Public | Get all categories with articles |
| GET | `/{id}` | Public | Get category by ID with articles |
| POST | `/` | Admin | Create category |
| PUT | `/{id}` | Admin | Update category |
| DELETE | `/{id}` | Admin | Delete category |

#### CartController
**Base Route**: `/api/Cart`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/{userId}` | Authenticated | Get user's cart |
| POST | `/{userId}/items` | Authenticated | Add item to cart |
| PUT | `/{userId}/items/{itemId}` | Authenticated | Update item quantity |
| DELETE | `/{userId}/items/{itemId}` | Authenticated | Remove item from cart |
| DELETE | `/{userId}` | Authenticated | Clear entire cart |

**Security**: Users can only access their own cart (unless Admin)

#### PaymentController
**Base Route**: `/api/Payment`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/` | Authenticated | Create payment |
| POST | `/{paymentId}/complete` | Authenticated | Complete payment |
| GET | `/{paymentId}` | Authenticated | Get payment by ID |
| GET | `/user/{userId}` | Authenticated | Get user's payments |
| GET | `/{paymentId}/verify` | Authenticated | Verify payment status |

**Payment Flow**:
1. User creates payment with amount and payment method
2. Payment is created with status "Pending"
3. Payment is completed (status changed to "Completed")
4. Order can only be created with a completed payment

#### OrderController
**Base Route**: `/api/Order`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | Admin | Get all orders |
| GET | `/user/{userId}` | Authenticated | Get user's orders |
| GET | `/{orderId}` | Authenticated | Get order by ID |
| POST | `/` | Authenticated | Create order from cart (requires completed payment) |
| DELETE | `/{orderId}` | Admin | Delete order |

**Order Creation Requirements**:
- Payment must be completed before order creation
- Payment amount must match order total
- Payment must belong to the current user
- Payment cannot be used for multiple orders

### Repository Pattern

#### Generic Repository (Repository<T>)
Base repository providing:
- `GetAllAsync()` - Get all entities
- `GetByIdAsync(int id)` - Get by ID
- `GetByIdWithIncludesAsync()` - Get with related entities
- `AddAsync(T entity)` - Add new entity
- `Update(T entity)` - Update entity
- `Delete(T entity)` - Delete entity
- `SaveChangesAsync()` - Save changes to database

#### Specialized Repositories
- **ArticleRepository**: Includes category in queries
- **CategoryRepository**: Includes articles in queries
- **CartRepository**: User-specific cart queries
- **OrderRepository**: Order queries with items
- **PaymentRepository**: Payment queries with order relationships
- **UserRepository**: User-specific queries

### Database Context

**ApplicationContext** extends `IdentityDbContext<ApplicationUser>` and includes:
- `Categories` - DbSet<Category>
- `Articles` - DbSet<Article>
- `Carts` - DbSet<Cart>
- `CartItems` - DbSet<CartItem>
- `Orders` - DbSet<Order>
- `OrderItems` - DbSet<OrderItem>
- `Payments` - DbSet<Payment>

**Relationship Configuration**:
- Order-Payment relationship is configured in `OnModelCreating`:
  - `Order.PaymentId` is the foreign key to `Payment.Id`
  - One-to-one relationship (Order depends on Payment)
  - Delete behavior is set to `Restrict` to prevent cascading deletes

---

## Frontend (Front)

### Application Structure

#### Program.cs
Configures:
- **Blazor WebAssembly Host**
- **Local Storage**: Blazored.LocalStorage for token storage
- **HTTP Client**: Configured with base URL `http://localhost:5281`
- **Authentication**: Custom authentication state provider
- **Services**: All service classes registered

#### App.razor
Root component with:
- **Router**: Handles routing
- **Authorization**: Cascading authentication state
- **Layout**: MainLayout for all pages
- **Error Handling**: NotFound page for 404s

### Authentication Flow

1. **Login**: User submits credentials → API returns JWT token
2. **Token Storage**: Token saved to browser localStorage
3. **Token Injection**: `AuthHttpMessageHandler` adds token to all HTTP requests
4. **State Management**: `CustomAuthenticationStateProvider` reads token and creates claims
5. **Authorization**: Blazor uses claims for role-based access

### Services

#### AccountService
- `Login(LoginDTO)` - Authenticate and get token
- `Register(NewUserDTO)` - Create new account
- `GetUserById(string)` - Get user details
- `UpdateUserProfile(string, UserDto)` - Update profile
- `GetUsers()` - Get all users (admin)
- `DeleteUser(string)` - Delete user (admin)
- `UpdateUser(string, UserDto)` - Update user (admin)
- `ChangePassword(string, ChangePasswordDTO)` - Change password
- `ChangeEmail(string, ChangeEmailDTO)` - Change email
- `ChangeUsername(string, ChangeUsernameDTO)` - Change username

#### ArticleService
- `GetArticles()` - Get all articles
- `GetArticle(int)` - Get article by ID
- `CreateArticle(ArticleCreateDto, IBrowserFile?)` - Create with image upload
- `UpdateArticle(int, ArticleUpdateDto, IBrowserFile?)` - Update with image
- `DeleteArticle(int)` - Delete article

#### CategoryService
- `GetCategories()` - Get all categories with articles
- `GetCategory(int)` - Get category by ID
- `CreateCategory(CategoryCreateDto)` - Create category
- `UpdateCategory(int, CategoryUpdateDto)` - Update category
- `DeleteCategory(int)` - Delete category

#### CartService
- `GetCart(string userId)` - Get user's cart
- `AddItem(string userId, CartItemCreateDto)` - Add item
- `UpdateItem(string userId, int itemId, CartItemCreateDto)` - Update quantity
- `RemoveItem(string userId, int itemId)` - Remove item
- `ClearCart(string userId)` - Clear cart

#### PaymentService
- `CreatePayment(PaymentCreateDto)` - Create payment
- `CompletePayment(int paymentId, string? transactionId)` - Complete payment
- `GetPayment(int paymentId)` - Get payment by ID
- `GetPaymentsByUser(string userId)` - Get user's payments
- `VerifyPayment(int paymentId)` - Verify payment status

#### OrderService
- `GetOrders()` - Get all orders (admin)
- `GetUserOrders(string userId)` - Get user's orders
- `GetOrder(int orderId)` - Get order by ID
- `CreateOrder(OrderCreateDto)` - Create order (requires completed payment)
- `DeleteOrder(int orderId)` - Delete order (admin)

### Pages

#### Public Pages
- **Index.razor** (`/`) - Home page with category showcase
- **Login.razor** (`/login`) - User login
- **Register.razor** (`/register`) - User registration
- **Menu.razor** (`/menu`) - Browse menu items by category

#### Authenticated Pages
- **Cart.razor** (`/cart`) - Shopping cart management
- **Checkout.razor** (`/checkout`) - Order review and proceed to payment
- **Payment.razor** (`/payment`) - Payment processing page
- **OrderConfirmation.razor** (`/order-confirmation`) - Order success page
- **Profile.razor** (`/profile`) - User profile management

**Payment Page Features**:
- Order summary display
- Multiple payment methods (Credit Card, Debit Card, PayPal, Cash on Delivery)
- Card number formatting
- Automatic order creation after successful payment
- Error handling with retry functionality

#### Admin Pages (`/admin/*`)
- **ArticleList.razor** - List all articles
- **CreateArticle.razor** - Create new article
- **EditArticle.razor** - Edit article
- **CategoryList.razor** - List all categories
- **CreateCategory.razor** - Create category
- **EditCategory.razor** - Edit category
- **OrderList.razor** - List all orders
- **OrderDetails.razor** - View order details
- **UserList.razor** - List all users
- **EditUser.razor** - Edit user

### Components

#### Shared Components
- **PageTemplate.razor** - Reusable page wrapper with header
- **CategoryFilter.razor** - Category filtering UI (pills, buttons, segmented)
- **HeaderBar.razor** - Top navigation bar
- **Avatar.razor** - User avatar with initials fallback
- **RedirectToLogin.razor** - Redirects unauthenticated users

---

## Shared Library (metiers)

### Models (Entities)

#### Article
- `Id` (int, PK)
- `Name` (string, required, max 50)
- `Description` (string, optional, max 250)
- `Price` (decimal, required)
- `ImageUrl` (string, optional)
- `CategoryId` (int, FK)
- `Category` (navigation property)

#### Category
- `Id` (int, PK)
- `Name` (string, required, max 50)
- `Description` (string, optional, max 250)
- `Articles` (List<Article>, navigation)

#### Cart
- `Id` (int, PK)
- `UserId` (string, required, FK to ApplicationUser)
- `CreatedAt` (DateTime)
- `Items` (List<CartItem>, navigation)

#### CartItem
- `Id` (int, PK)
- `Quantity` (int, required)
- `CartId` (int, FK)
- `Cart` (navigation)
- `ArticleId` (int, FK)
- `Article` (navigation)

#### Payment
- `Id` (int, PK)
- `UserId` (string, required, FK to ApplicationUser)
- `OrderId` (int?, nullable, reference to Order)
- `Amount` (decimal, required)
- `PaymentMethod` (string, max 50, default "CreditCard")
- `Status` (string, max 50, default "Pending") - Pending, Completed, Failed, Refunded
- `TransactionId` (string?, max 200) - External payment gateway transaction ID
- `PaymentDetails` (string?, max 500) - Encrypted card details or payment info
- `CreatedAt` (DateTime)
- `CompletedAt` (DateTime?, nullable)
- `Order` (navigation property)

#### Order
- `Id` (int, PK)
- `UserId` (string, required, FK to ApplicationUser)
- `PaymentId` (int?, nullable, FK to Payment) - Required for order creation
- `CreatedAt` (DateTime)
- `TotalAmount` (decimal)
- `Status` (string, default "Pending")
- `Items` (List<OrderItem>, navigation)
- `Payment` (navigation property)

#### OrderItem
- `Id` (int, PK)
- `Quantity` (int, required)
- `UnitPrice` (decimal, required) - Snapshot of price at order time
- `OrderId` (int, FK)
- `Order` (navigation)
- `ArticleId` (int, FK)
- `Article` (navigation)

### DTOs (Data Transfer Objects)

DTOs are used for API communication to:
- Separate API contracts from database entities
- Control what data is sent/received
- Prevent over-posting attacks
- Optimize payload sizes

**Key DTOs**:
- **ArticleDto**: Read operations
- **ArticleCreateDto**: Create operations
- **ArticleUpdateDto**: Update operations
- **CategoryDto**: Includes nested Articles
- **CartDto**: Includes CartItems with totals
- **PaymentDto**: Payment information
- **PaymentCreateDto**: Create payment with amount and method
- **OrderDto**: Includes OrderItems
- **OrderCreateDto**: Create order (requires PaymentId)
- **UserDto**: User information (without password)

---

## Database Schema

### Entity Relationships

```
ApplicationUser (Identity)
    ├── Cart (1:1)
    │   └── CartItems (1:many)
    │       └── Article (many:1)
    ├── Payments (1:many)
    │   └── Order (1:1, optional)
    └── Orders (1:many)
        ├── Payment (1:1, required)
        └── OrderItems (1:many)
            └── Article (many:1)

Category (1:many) Article
```

### Tables

1. **AspNetUsers** (Identity)
   - Extended with `FullName` and navigation to Cart/Orders

2. **AspNetRoles** (Identity)
   - Admin, User

3. **Categories**
   - Id, Name, Description

4. **Articles**
   - Id, Name, Description, Price, ImageUrl, CategoryId

5. **Carts**
   - Id, UserId, CreatedAt

6. **CartItems**
   - Id, CartId, ArticleId, Quantity

7. **Payments**
   - Id, UserId, OrderId, Amount, PaymentMethod, Status, TransactionId, PaymentDetails, CreatedAt, CompletedAt

8. **Orders**
   - Id, UserId, PaymentId, CreatedAt, TotalAmount, Status

9. **OrderItems**
   - Id, OrderId, ArticleId, Quantity, UnitPrice

### Database Connection
- **Server**: Local SQL Server (`.`)
- **Database**: `MonRestoDB`
- **Authentication**: Windows Integrated Security
- **Migrations**: Entity Framework Core Migrations in `API_2/Migrations/`

---

## Authentication & Authorization

### Authentication Method
**JWT (JSON Web Tokens)**

### Token Structure
- **Issuer**: `http://localhost:5281`
- **Audience**: `http://localhost:5281`
- **Algorithm**: HMAC SHA256
- **Expiration**: 1 hour
- **Claims**: Username, UserId, Roles

### Roles
- **Admin**: Full access to all resources
- **User**: Standard user access

### Authorization Levels

#### Public Endpoints
- `POST /api/Account/Register`
- `POST /api/Account/Login`
- `GET /api/Category` (all categories)

#### Authenticated Endpoints
- All cart operations (own cart only)
- All order operations (own orders only)
- Profile management (own profile only)
- View articles and menu

#### Admin-Only Endpoints
- All CRUD operations on Articles
- All CRUD operations on Categories
- User management (list, edit, delete)
- View all orders
- Delete orders

### Frontend Authorization
- **AuthorizeView**: Conditionally render UI based on auth state
- **Authorize Attribute**: Protect routes (`@attribute [Authorize]`)
- **Role Checks**: `context.User.IsInRole("Admin")`

---

## API Endpoints

### Base URL
`http://localhost:5281`

### Authentication
All authenticated requests require:
```
Authorization: Bearer {JWT_TOKEN}
```

### Complete Endpoint List

#### Account
```
POST   /api/Account/Register
POST   /api/Account/Login
GET    /api/Account/users              [Admin]
GET    /api/Account/users/{id}          [Auth]
PUT    /api/Account/users/{id}          [Admin]
PUT    /api/Account/profile/{id}       [Auth]
DELETE /api/Account/users/{id}         [Admin]
POST   /api/Account/change-password/{id}    [Auth]
POST   /api/Account/change-email/{id}       [Auth]
POST   /api/Account/change-username/{id}    [Auth]
```

#### Articles
```
GET    /api/Article                    [Auth]
GET    /api/Article/{id}               [Auth]
POST   /api/Article                    [Admin] (multipart/form-data)
PUT    /api/Article/{id}               [Admin] (multipart/form-data)
DELETE /api/Article/{id}               [Admin]
```

#### Categories
```
GET    /api/Category                   [Public]
GET    /api/Category/{id}              [Public]
POST   /api/Category                   [Admin]
PUT    /api/Category/{id}              [Admin]
DELETE /api/Category/{id}             [Admin]
```

#### Cart
```
GET    /api/Cart/{userId}              [Auth]
POST   /api/Cart/{userId}/items        [Auth]
PUT    /api/Cart/{userId}/items/{itemId}  [Auth]
DELETE /api/Cart/{userId}/items/{itemId}  [Auth]
DELETE /api/Cart/{userId}              [Auth]
```

#### Payments
```
POST   /api/Payment                    [Auth]
POST   /api/Payment/{paymentId}/complete  [Auth]
GET    /api/Payment/{paymentId}        [Auth]
GET    /api/Payment/user/{userId}     [Auth]
GET    /api/Payment/{paymentId}/verify [Auth]
```

#### Orders
```
GET    /api/Order                      [Admin]
GET    /api/Order/user/{userId}        [Auth]
GET    /api/Order/{orderId}            [Auth]
POST   /api/Order                      [Auth] (requires PaymentId)
DELETE /api/Order/{orderId}            [Admin]
```

---

## Key Features

### 1. Menu Management
- Browse menu items by category
- Filter by category
- View item details (name, description, price, image)
- Image upload and storage

### 2. Shopping Cart
- Add items to cart
- Update quantities
- Remove items
- View cart total
- Persistent cart per user

### 3. Payment System
- Multiple payment methods (Credit Card, Debit Card, PayPal, Cash on Delivery)
- Secure payment processing
- Payment status tracking (Pending, Completed, Failed, Refunded)
- Transaction ID management
- Payment verification
- Payment history per user

### 4. Order Processing
- Payment required before order creation
- Create orders from cart (with completed payment)
- Automatic order creation after successful payment
- Order confirmation
- Order history (user's own orders)
- Admin order management

### 5. User Management
- User registration
- Login/Logout
- Profile management
- Password/email/username change
- Admin user management

### 6. Admin Panel
- Full CRUD for categories
- Full CRUD for articles (with image upload)
- View all orders
- Manage users (view, edit, delete)

### 7. Authentication & Security
- JWT-based authentication
- Role-based authorization
- Secure password storage (Identity)
- Token expiration
- Protected API endpoints

### 8. Image Management
- Upload article images
- Image validation (format, size)
- Automatic file cleanup on delete
- Support for external URLs

---

## Setup Instructions

### Prerequisites
- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download)
- **SQL Server** - LocalDB or Express edition
- **Visual Studio 2022** or **VS Code** with C# extension
- **Git** (optional)

### Step 1: Clone/Open Project
```bash
# If using Git
git clone <repository-url>
cd MonResto

# Or open the solution file
# Open API_2.sln in Visual Studio
```

### Step 2: Configure Database

1. **Update Connection String** (if needed)
   - Edit `API_2/appsettings.json`
   - Modify `ConnectionStrings:cnx` if using different SQL Server instance

2. **Create Database**
   ```bash
   cd API_2
   dotnet ef database update
   ```
   This will:
   - Create the database `MonRestoDB`
   - Run all migrations
   - Seed default admin user

### Step 3: Configure Frontend API URL

1. **Update API Base URL** (if needed)
   - Edit `Front/Program.cs`
   - Change `client.BaseAddress` if API runs on different port

### Step 4: Run the Application

#### Option A: Visual Studio
1. Set **API_2** as startup project
2. Press F5 to run API
3. Set **Front** as startup project
4. Press F5 to run Frontend

#### Option B: Command Line

**Terminal 1 - Backend:**
```bash
cd API_2
dotnet run
```
API will run on `http://localhost:5281`

**Terminal 2 - Frontend:**
```bash
cd Front
dotnet run
```
Frontend will run on `http://localhost:5000` (or similar)

### Step 5: Access the Application

1. **Frontend**: Open browser to `http://localhost:5000`
2. **API Swagger**: Open `http://localhost:5281/swagger` (development only)

### Step 6: Login

**Default Admin Account:**
- Username: `admin`
- Password: `Admin123!`

---

## Development Workflow

### Adding a New Feature

#### Backend
1. **Create/Update Model** in `metiers/Models/`
2. **Add Migration**: `dotnet ef migrations add MigrationName --project API_2`
3. **Update Database**: `dotnet ef database update --project API_2`
4. **Create DTOs** in `metiers/DTO/`
5. **Create Repository** (if needed) in `API_2/Repositories/`
6. **Create Controller** in `API_2/Controllers/`
7. **Register Services** in `API_2/Program.cs`

#### Frontend
1. **Create Service** in `Front/Services/` (if needed)
2. **Register Service** in `Front/Program.cs`
3. **Create Page/Component** in `Front/Pages/` or `Front/Shared/`
4. **Add Route** using `@page "/route"` directive

### Database Migrations

```bash
# Create new migration
cd API_2
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Remove last migration (if not applied)
dotnet ef migrations remove
```

### Testing API Endpoints

1. **Swagger UI**: `http://localhost:5281/swagger`
2. **API_2.http**: REST Client file in API_2 project
3. **Postman**: Import OpenAPI spec from Swagger

### Debugging

#### Backend
- Set breakpoints in Controllers/Repositories
- Use Visual Studio debugger
- Check logs in console output

#### Frontend
- Use browser DevTools
- Check Network tab for API calls
- Check Console for errors
- Use Blazor DevTools extension

---

## Template System

The project includes a custom template system for consistent UI design.

### Template Files
- **site.css**: Global styles with CSS variables, fonts (Bebas Neue, Raleway)
- **PageTemplate.razor**: Reusable page wrapper
- **CategoryFilter.razor**: Category filtering component
- **HeaderBar.razor**: Top navigation bar
- **Avatar.razor**: User avatar component

### Design System
- **Colors**: Primary (#d32f2f), Secondary (#ff6f00), Accent (#ffc107)
- **Fonts**: Bebas Neue (headings), Raleway (body)
- **Spacing**: CSS variables for consistent spacing
- **Shadows**: Predefined shadow utilities

### Usage
See `TEMPLATE_USAGE_GUIDE.md` for detailed usage instructions.

---

## Important Notes

### Security Considerations
- **JWT Secret Key**: Change in production (`appsettings.json`)
- **CORS Policy**: Currently allows all origins (restrict in production)
- **Connection String**: Use secure connection strings in production
- **Password Policy**: Enforced by ASP.NET Core Identity

### File Uploads
- **Location**: `API_2/uploads/images/`
- **Max Size**: 10MB (configured in ArticleService)
- **Allowed Formats**: JPG, JPEG, PNG, GIF, WEBP
- **Cleanup**: Old images deleted when article is updated/deleted

### Token Management
- **Storage**: Browser localStorage
- **Expiration**: 1 hour
- **Refresh**: User must re-login after expiration
- **Security**: Token sent in Authorization header

### Database
- **Provider**: SQL Server
- **Migrations**: All migrations in `API_2/Migrations/`
- **Seeding**: Admin user created on first run
- **Backup**: Regular backups recommended

---

## Troubleshooting

### Common Issues

#### Database Connection Error
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database exists or run migrations

#### CORS Errors
- Verify CORS is configured in `Program.cs`
- Check API base URL in `Front/Program.cs`

#### Authentication Not Working
- Check JWT secret key matches
- Verify token is stored in localStorage
- Check token expiration

#### Images Not Loading
- Verify `uploads/images/` folder exists
- Check static file serving in `Program.cs`
- Verify image URLs in database

#### Build Errors
- Restore NuGet packages: `dotnet restore`
- Clean and rebuild solution
- Check .NET 9.0 SDK is installed

---

## Project Status

### Completed Features
✅ User authentication (JWT)
✅ User registration and management
✅ Category CRUD
✅ Article CRUD with image upload
✅ Shopping cart functionality
✅ Payment system with multiple payment methods
✅ Order creation and management (with payment requirement)
✅ Admin panel
✅ Role-based authorization
✅ Template system

### Potential Enhancements
- Email verification
- Password reset functionality
- Order status updates
- Real payment gateway integration (Stripe, PayPal API)
- Payment refund functionality
- Search functionality
- Pagination for lists
- Image optimization
- Caching
- Unit tests
- Integration tests

---

## Contact & Support

For questions or issues:
1. Check this documentation
2. Review code comments
3. Check Swagger API documentation
4. Review Entity Framework migrations history

---

**Last Updated**: December 2024
**Version**: 1.1.0
**Framework**: .NET 9.0

---

## Payment System Details

### Payment Flow

1. **User adds items to cart** → Cart page
2. **User reviews order** → Checkout page
3. **User proceeds to payment** → Payment page
4. **User enters payment details** → Payment form
5. **Payment is created** → Status: "Pending"
6. **Payment is completed** → Status: "Completed"
7. **Order is automatically created** → With completed payment
8. **Cart is cleared** → After successful order
9. **User redirected** → Order confirmation page

### Payment Validation

- Payment amount must match order total (with 1 cent tolerance for rounding)
- Payment must be completed before order creation
- Payment must belong to the current user
- Payment cannot be reused for multiple orders
- Payment status must be "Completed" to create order

### Payment Methods

- **Credit Card / Debit Card**: Card number, expiry date, CVV, cardholder name
- **PayPal**: Redirect to PayPal (simulated in current implementation)
- **Cash on Delivery**: Payment collected upon delivery

### Database Relationships

- **Order → Payment**: One-to-one relationship
  - `Order.PaymentId` is foreign key to `Payment.Id`
  - Order depends on Payment (Payment must exist first)
  - Delete behavior: Restrict (prevents deleting Payment if Order exists)

### Security Features

- All payment endpoints require authentication
- Users can only access their own payments (unless Admin)
- Payment details are stored securely (can be encrypted in production)
- Transaction IDs are generated for tracking
- Payment verification endpoint for status checks

