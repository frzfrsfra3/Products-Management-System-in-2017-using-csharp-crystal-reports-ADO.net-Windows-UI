# Products Management System in 2017

A Windows Forms application for managing products, customers, orders, and sales with reporting and backup capabilities. Built with C# and .NET Framework 3.5, using SQL Server as the database and Crystal Reports for printing.

## Features

- **Product Management**: Add, edit, delete, and search products. Store product images and categories.
- **Customer Management**: Maintain customer details with contact information and photos.
- **Order Processing**: Create new sales orders, add products with quantity and discount, calculate totals, and print invoices.
- **User Management**: Role-based login (Admin / Regular) with user addition, modification, and deletion.
- **Database Backup & Restore**: Create and restore full database backups.
- **Reporting**: Print product lists, individual product details, and order invoices using Crystal Reports.
- **Export**: Export product list to Excel.
- **Configurable Database Connection**: Switch between SQL Server Authentication and Windows Authentication.

## Technologies Used

- **Language**: C#
- **Framework**: .NET Framework 3.5 (Client Profile)
- **UI**: Windows Forms
- **Database**: SQL Server (2005/2008/Express)
- **Reporting**: Crystal Reports (version 10.5)
- **Data Access**: ADO.NET with stored procedures

## Requirements

- **Operating System**: Windows (XP/Vista/7/8/10/11)
- **.NET Framework**: Version 3.5 (or higher with backward compatibility)
- **SQL Server**: Any edition (Express, Standard, Enterprise) with SQL Server Authentication or Windows Authentication enabled.
- **Crystal Reports**: Required runtime (Crystal Reports Basic for Visual Studio 2008 or later). The project references Crystal Reports assemblies; you may need to install the Crystal Reports runtime if not already present.

> **Note**: The project was originally created with Visual Studio 2008/2010. It should open in newer versions, but you may need to retarget the framework or update Crystal Reports references.
