# NovaCommerce

A backend Web API for an e-commerce platform. It handles products, categories, shopping carts, and orders.

## Features

- Product catalog: Manages products, categories, and brands.
- Shopping cart: Handles adding and managing items in a user cart.
- Order processing: Manages customer orders and checkout operations.
- Product reviews: Handles customer ratings and feedback for items.

## Technologies Used

- C#
- .NET 8 Web API
- Entity Framework Core
- SQL Server

## Swagger UI

<img width="1897" height="1078" alt="image" src="https://github.com/user-attachments/assets/3920cf53-3287-4094-86d3-388e5ea9c96b" />


## How to Run

1. Clone the project:
   git clone https://github.com/ziyad-aliyo/NovaCommerce.git

2. Update the connection string in appsettings.json with your SQL Server credentials.

3. Run migrations:
   dotnet ef database update

4. Run the application:
   dotnet run
