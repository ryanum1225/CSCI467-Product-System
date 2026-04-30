# CSCI467-Product-System

## turing-server
This folder contains 3 php files meant to be hosted on NIU's Linux server. Turing-Server is a minimal REST Api that accesses the Legacy Database. This was originally going to work in tandem with another WebApi that could access a local Database, but those plans were ultimately scrapped as CORS could not be configured to give a client Razor page permission to access the API endpoint.

## PartSystemApi
This folder contains a .NET WebApi that can both access the Legacy Database (though usage of MySqlConnector and a registered service) and a local DB to handle inventory management, brackets, and other admin activities. However, due to database migrations breaking the SqlServer, the Api is currently unworkable.

## PartSystemMVC
This folder contains the most up-to-date version of this project. Using .NET's MVC template, this accesses the legacy database through the same method as PartSystemApi. The WebApp is broken up into 3 areas: Customer, Warehouse, and Admin. Each area has multiple Views to handle different responsibilities.

### Customer Area
Currently, the Customer Area allows for a prospective customer to view all purchaseable parts, along with their weights, prices, and current inventory. Customers can add parts to their shopping cart, and remove them from said cart as well. Total price and total weight of these orders is automatically calculated, along with a shipping fee determined by shipping brackets specified by admins. Part purchasing still needs to be implemented.

### Warehouse Area
The Warehouse Area allows warehouse workers to view the inventory of all parts, regardless of weather the parts are availaible for purchase or not. Warehouse crew can update the inventory when new shipments of parts come in. Handling orders placed by customers still needs to be implemented.

### Admin Area
The Admin Area allows administrators to modify shipping brackets and select which parts should be available for customers to purchase. The ability to view all orders has not been implemented yet.
