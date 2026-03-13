# RideOn - Project Documentation & Blueprint

Welcome to the comprehensive documentation for **RideOn**, a next-generation urban mobility platform. This document covers the architecture, implementation details of high-end features, and the project's overall blueprint.

---

## 1. Project Overview
RideOn is a dual-project solution consisting of:
- **RideOn_API**: An ASP.NET Core Web API handling data, authentication (Identity), and business logic.
- **RideOn_Web**: An ASP.NET Core MVC frontend providing a high-end, 3D-animated user experience.

---

## 2. Architectural Blueprint

### Backend (Web API)
- **Framework**: .NET 8.0
- **Database**: SQL Server via Entity Framework Core.
- **Auth**: ASP.NET Core Identity with JWT (JSON Web Tokens).
- **Key Models**:
    - `ApplicationUser`: Extends IdentityUser for custom profile data.
    - `RideRequest`: Stores pickup/destination, vehicle type, and status.
    - `Bid`: Driver offers for specific ride requests.
    - `Payment`: Records transactions with method (eSewa, Khalti, Cash).
    - `LoyaltyPoint`: Tracks user rewards.

### Frontend (MVC)
- **Framework**: ASP.NET Core MVC (Client-side rendering via AJAX).
- **Styling**: Tailwind CSS (CDN) + Custom Glassmorphism.
- **Communication**: `ApiService.cs` (Server-side) + `site.js` (Client-side AJAX).
- **Security**: JWT tokens stored in HttpOnly cookies for secure API communication.

---

## 3. High-End Feature Implementation

### A. Next-Level 3D Animations
We moved away from "old 2D" styles to a high-end aesthetic inspired by Vizcom and Mynte Studio.

1.  **Three.js (Global 3D Background)**:
    - **Implementation**: Located in `_Layout.cshtml`.
    - **Logic**: We initialize a Three.js scene with a wireframe `IcosahedronGeometry`. It is fixed to the background (`z-index: -2`) and persists across all pages (About, Services, Dashboard).
    - **Animation**: The mesh rotates slowly using `requestAnimationFrame`, creating a "tech-forward" atmosphere.

2.  **GSAP (Text & Element Reveals)**:
    - **Implementation**: Used in `Home/Index.cshtml`.
    - **Logic**: When the page loads, GSAP "assembles" the hero section. It animates the title spans from `y: 100` to `0` with a `rotateX` effect, creating a 3D reveal.

3.  **Lenis (Smooth Scroll)**:
    - **Implementation**: Global initialization in `_Layout.cshtml`.
    - **Logic**: Overrides the browser's default scroll with momentum-based fluid movement, matching the feel of premium design websites.

4.  **3D Tilt Effects**:
    - **Implementation**: CSS-based in `_Layout.cshtml`.
    - **Logic**: The `.glass-card:hover` selector uses `perspective(1000px)` and `rotateX/rotateY` to make cards physically tilt toward the user's mouse.

### B. Location Services (Geolocation)
The "Allow Location" functionality is implemented using the browser's native **Web Geolocation API**.

- **Code Logic**:
    ```javascript
    navigator.geolocation.getCurrentPosition(
        (pos) => {
            const lat = pos.coords.latitude;
            const lng = pos.coords.longitude;
            // Update input field
            $('#ride-origin').val(`Current Location (${lat}, ${lng})`);
        },
        (error) => { alert("Location access denied."); }
    );
    ```
- **Visuals**: In the Services page, we added a "Map Preview" placeholder that fades in (`zoom-in` animation) once the user grants permission.

### C. Payment Integration
We integrated multiple payment methods to provide a modern transaction UI.

- **Methods**: eSewa, Khalti, and Cash.
- **Workflow**:
    1.  User selects a driver bid.
    2.  Selects a payment method from a dropdown.
    3.  Accepts the bid.
    4.  The system records the `PaymentMethod` in the database and mocks a successful transaction for visual feedback.

---

## 4. How to Run the Project

1.  **Database Setup**: 
    - Update `ConnectionStrings` in `RideOn_API/appsettings.json`.
    - Run `Update-Database` in Package Manager Console (Target: RideOn_API).
2.  **Start API**: Run the `RideOn_API` project (default port 5000/5001).
3.  **Start Web**: Run the `RideOn_Web` project.
4.  **Login**: Register as a "Rider" or "Driver" to access the 3D Dashboard.

---

## 5. Technical Stack Summary
| Category | Technology |
| :--- | :--- |
| **Language** | C#, JavaScript |
| **Backend** | ASP.NET Core 8 Web API |
| **Frontend** | MVC, Tailwind CSS |
| **3D Rendering** | Three.js |
| **Animations** | GSAP, AOS (Animate On Scroll) |
| **Scrolling** | Lenis Smooth Scroll |
| **Database** | SQL Server (EF Core) |

---


    1 RideOn (Root Solution)
    2 │
    3 ├── RideOn_API (Backend - The Engine)
    4 │   ├── Controllers/            # API Endpoints
    5 │   │   ├── AuthController.cs   # Login/Register logic
    6 │   │   └── RideController.cs   # Rides, Bids, and Loyalty Points
    7 │   ├── Data/                   # Database Configuration
    8 │   │   └── ApplicationDbContext.cs
    9 │   ├── Models/                 # Database Tables
   10 │   │   ├── ApplicationUser.cs  # Profile & Roles
   11 │   │   ├── RideRequest.cs      # Location & Vehicle data
   12 │   │   ├── Bid.cs              # Driver offers
   13 │   │   ├── Payment.cs          # Transaction records
   14 │   │   └── LoyaltyPoint.cs     # User rewards
   15 │   ├── DTOs/                   # Data shapes for API requests
   16 │   └── Program.cs              # API setup & Identity config
   17 │
   18 ├── RideOn_Web (Frontend - The High-End UI)
   19 │   ├── Controllers/            # MVC Routing
   20 │   │   ├── AccountController.cs   # Auth Bridge
   21 │   │   ├── DashboardController.cs # User/Driver Panel
   22 │   │   └── HomeController.cs      # Home, About, Services
   23 │   ├── Views/                  # The 3D UI Pages
   24 │   │   ├── Home/
   25 │   │   │   ├── Index.cshtml    # Hero with GSAP/3D
   26 │   │   │   └── Services.cshtml # Geolocation features
   27 │   │   ├── Dashboard/
   28 │   │   │   └── Index.cshtml    # Booking & Payment Panel
   29 │   │   └── Shared/
   30 │   │       └── _Layout.cshtml  # Global Three.js & Lenis Scroll
   31 │   ├── wwwroot/                # Static Assets
   32 │   │   ├── js/site.js          # AJAX communication logic
   33 │   │   └── css/site.css        # Glassmorphism styles
   34 │   ├── Services/               # Backend Communication
   35 │   │   └── ApiService.cs       # Server-side API caller
   36 │   └── Program.cs              # Cookie & Web Auth setup
   37 │
   38 └── PROJECT_DOCUMENTATION.md    # Full manual & technical guide


  How they connect:
   1. UI Level: RideOn_Web uses Three.js and GSAP in the Browser to render the 3D visuals.
   2. Logic Level: When you click "Book a Ride" or "Use Current Location", site.js (JavaScript) sends an AJAX request to the Web Controller.
   3. Data Level: The DashboardController uses ApiService.cs to pass that data to the RideOn_API via JWT Tokens.
   4. Storage Level: The API saves the locations and payment methods into the SQL Server database.

*Documentation generated on March 13, 2026.*