# Student Finance Management System

A desktop-based Student Finance Management System developed using **VB.NET Windows Forms** and **MySQL** as part of an academic group project at Dedan Kimathi University of Technology (DeKUT).

The system aims to simplify and centralise student fee management by providing functionality for student records, fee invoicing, payment processing, outstanding balance tracking and examination clearance.

---

## Project Overview

The Student Finance Management System is designed to provide an organised and reliable way of managing student financial records within an academic institution.

The application will provide a centralised interface for managing financial information, tracking payments, monitoring outstanding balances and determining examination clearance eligibility.

### Main Objectives

- Digitise student fee management processes.
- Maintain organised student financial records.
- Generate and manage student fee invoices.
- Record and track student payments.
- Calculate outstanding fee balances.
- Support examination clearance verification.
- Provide secure, role-based access to the application.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| Visual Basic .NET (VB.NET) | Application development |
| Windows Forms | Desktop graphical user interface |
| MySQL | Relational database management |
| MySql.Data | MySQL database connectivity |
| BCrypt.Net-Next | Password hashing and verification |
| DotNetEnv | Environment variable configuration |
| Git | Version control |
| GitHub | Source code hosting and collaboration |
| Visual Studio | Development environment |

---

## System Modules

The application is organised into the following modules:

| Module | Main Responsibilities | Assigned Developer |
|---|---|---|
| System Integration | Splash screen, authentication, dashboard and database connectivity | Evans Ngari |
| Student Records & Fee Invoices | Student registration, student records and fee invoice management | Winnfred Mumo |
| Payments & Financial Tracking | Payment processing, fee balances and examination clearance | Paula Githengi |

### Planned Functionalities

**1. Authentication**
- Administrator login.
- Secure password hashing using BCrypt.
- Account status verification.
- User access management.

**2. Student Records**
- Register students.
- View and manage student information.
- Retrieve student financial records.

**3. Fee Invoices**
- Generate student fee invoices.
- Track invoiced amounts.
- Maintain invoice records.

**4. Payments**
- Record student payments.
- Maintain payment histories.
- Associate payments with student accounts.

**5. Fee Balances**
- Calculate outstanding balances.
- Track paid and unpaid fees.
- Provide financial summaries.

**6. Examination Clearance**
- Check student fee balances.
- Support examination clearance verification.

---

## Project Structure

The project follows a modular Windows Forms application structure.

```text
Student Finance Management System/
│
├── StudentFinanceSystem.slnx
│
├── StudentFinanceSystem/
│   │
│   ├── frmSplash.vb
│   ├── frmSplash.Designer.vb
│   │
│   ├── frmLogin.vb
│   ├── frmLogin.Designer.vb
│   │
│   ├── frmDashboard.vb
│   ├── frmDashboard.Designer.vb
│   │
│   ├── Db.vb
│   │
│   ├── My Project/
│   └── StudentFinanceSystem.vbproj
│
├── .env.example
├── .gitignore
├── .gitattributes
└── README.md
```

*The structure will expand as additional modules and supporting files are implemented.*

---

## Database Configuration

The application uses MySQL as its relational database.

**Database name:**

```text
student_finance
```

Database connection details are stored in an environment configuration file rather than being hardcoded into the application.

### Environment Variables

Create a `.env` file in the project root using the following structure:

```env
DB_HOST=localhost
DB_PORT=3306
DB_NAME=student_finance
DB_USER=your_database_user
DB_PASS=your_database_password
```

The `.env.example` file provides a template for configuring the application.

**Security:** Never commit your actual `.env` file or database credentials to GitHub.

### Current Database Tables

| Table | Purpose |
|---|---|
| users | Stores application user accounts, password hashes, roles and account status |

Additional database tables will be introduced as the student records, invoicing and payment modules are developed.

---

## Installation and Setup

### Prerequisites

Ensure the following software is installed:

- Windows operating system.
- Visual Studio with Visual Basic .NET and Windows Forms development support.
- MySQL Server.
- MySQL Workbench (recommended).
- Git.

### 1. Clone the Repository

```bash
git clone YOUR_REPOSITORY_URL
```

Replace `YOUR_REPOSITORY_URL` with the HTTPS URL of this GitHub repository.

### 2. Open the Project

Open the `.slnx` solution file using a compatible version of Visual Studio.

### 3. Restore Dependencies

Restore the NuGet packages required by the project.

The application uses:

- MySql.Data
- DotNetEnv
- BCrypt.Net-Next

### 4. Create the Database

In MySQL Workbench, execute:

```sql
CREATE DATABASE student_finance;
```

### 5. Configure Environment Variables

Create a `.env` file using the `.env.example` template and enter your local MySQL connection details.

### 6. Create the Users Table

Execute the following SQL statement:

```sql
USE student_finance;

CREATE TABLE users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL DEFAULT 'Admin',
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### 7. Run the Application

Ensure that MySQL Server is running, then build and run the application from Visual Studio.

---

## Security Considerations

The project incorporates the following security practices:

- BCrypt password hashing instead of storing plaintext passwords.
- Parameterised SQL queries to reduce SQL injection risks.
- Environment-based database configuration.
- Account activation checks during authentication.
- Exclusion of sensitive configuration files from version control.

---

## Version Control and Collaboration

Git and GitHub are used to coordinate development among the project members.

Development is organised through individual branches, with completed and reviewed changes integrated into the main branch.

### Development Branches

| Developer | Branch |
|---|---|
| Evans Ngari | `evans-core-system` |
| Winnfred Mumo | `winnfred-students-invoices` |
| Paula Githengi | `paula-payments-module` |

### Collaboration Workflow

1. Clone the shared repository.
2. Create or switch to an assigned development branch.
3. Implement the assigned functionality.
4. Commit and push changes regularly.
5. Submit a Pull Request for review.
6. Merge approved changes into the main branch.

---

## Development Status

The application is being developed incrementally.

| Component | Status |
|---|---|
| Project initialization | Completed |
| MySQL database connectivity | Implemented |
| Splash screen | Implemented |
| Login interface | Implemented |
| BCrypt password authentication | Implemented |
| Administrator account setup | Completed |
| Dashboard form | Created; interface under development |
| Student records | Pending |
| Fee invoicing | Pending |
| Payment processing | Pending |
| Fee balance tracking | Pending |
| Examination clearance | Pending |
| Full system integration | Pending |

---

## Contributors

**Dedan Kimathi University of Technology**

Bachelor of Science in Information Technology

| Name | Project Responsibility |
|---|---|
| Evans Ngari | System Development & Integration |
| Winnfred Mumo | Student Records & Fee Invoices |
| Paula Githengi | Payments, Balances & Examination Clearance |

---

## Project Information

**Project:** Student Finance Management System  
**Institution:** Dedan Kimathi University of Technology  
**Course:** Bachelor of Science in Information Technology  
**Project Type:** Academic Group Project  
**Application Type:** Desktop Application  
**Primary Language:** Visual Basic .NET  
**Database:** MySQL  

---

*Developed as an academic project to demonstrate practical application development, database management, software integration and collaborative software engineering.*
