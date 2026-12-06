
<div align="center">

# 🎬 FilmDatabase

### A Movie Management Web Application built with ASP.NET Core MVC

A simple and responsive web application for managing a personal movie collection. Add, view, edit, and delete movies through an intuitive interface.

<br/>

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Backend-239120?logo=csharp&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-Vanilla-F7DF1E?logo=javascript&logoColor=black)
![HTML5](https://img.shields.io/badge/HTML5-Markup-E34F26?logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-Styling-1572B6?logo=css3&logoColor=white)

</div>

---

## 📖 About The Project

**FilmDatabase** is a web application developed using ASP.NET Core MVC that allows users to manage a collection of movies.

The application provides basic CRUD functionality (Create, Read, Update, Delete), allowing users to easily organize movie information.

Each movie contains the following information:

- **Title** – Name of the movie.
- **Duration** – Movie length in minutes.
- **Director** – Name of the movie director.

The application features a clean user interface, responsive layout, form validation, and interactive JavaScript functionality.

## ✨ Features

- 🎬 **View Movies** – Display all movies in an organized table.
- ➕ **Add Movies** – Add new movies using a dedicated form.
- ✏️ **Edit Movies** – Update existing movie information.
- 🗑️ **Delete Movies** – Remove movies with confirmation before deletion.
- ✅ **Form Validation** – Validate required fields and movie duration.
- 📱 **Responsive Design** – Adapted for desktop, tablet, and mobile devices.
- 🎨 **Custom Styling** – Custom CSS design combined with Bootstrap 5.
- ⚡ **Interactive UI** – JavaScript confirmation dialog for delete operations.

## 📸 Screenshots

### 1. Movie List

The main dashboard displays all movies in a responsive table with options to edit or delete individual records.

![Movie List](docs/screenshots/01-movie-list.png)

### 2. Add Movie

A simple form for adding a new movie, including its title, duration, and director.

![Add Movie](docs/screenshots/02-add-movie.png)

### 3. Edit Movie

Users can update existing movie information through a pre-filled editing form.

![Edit Movie](docs/screenshots/03-edit-movie.png)

### 4. Delete Confirmation

Before deleting a movie, the application displays a JavaScript confirmation dialog.

![Delete Confirmation](docs/screenshots/04-delete-confirmation.png)

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core MVC | Web application framework |
| Razor Views | Dynamic HTML rendering |
| HTML5 | Application structure |
| CSS3 | Custom styling |
| Bootstrap 5 | Responsive layout and UI components |
| JavaScript | Interactive functionality |

## 🏗️ Project Architecture

The application follows the Model-View-Controller (MVC) architectural pattern.

```text
BazaFilmow/
│
├── Controllers/
│   ├── FilmsController.cs
│   └── HomeController.cs
│
├── Models/
│   ├── Film.cs
│   └── ErrorViewModel.cs
│
├── Views/
│   ├── Films/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   └── Edit.cshtml
│   │
│   ├── Home/
│   └── Shared/
│       └── _Layout.cshtml
│
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   │
│   ├── js/
│   │   └── site.js
│   │
│   └── lib/
│       └── bootstrap/
│
├── Program.cs
├── appsettings.json
└── BazaFilmow.csproj
```

### MVC Components

**Model – Film.cs**

Represents a movie and defines its properties and validation rules.

**Controller – FilmsController.cs**

Handles application requests and implements CRUD operations:

- Index()
- Create()
- Edit()
- Delete()

**Views – Razor Pages**

Responsible for displaying movie information and providing forms for user interaction.

## ⚙️ Validation

The application uses Data Annotations to validate user input.

| Field | Validation |
|---|---|
| Title | Required, maximum 100 characters |
| Duration | Required, between 1 and 600 minutes |
| Director | Required, maximum 100 characters |

Validation is performed through ASP.NET Core MVC model validation.

## 📱 Responsive Design

The application uses Bootstrap 5 to provide a responsive user interface.

Responsive features include:

- Responsive navigation bar.
- Responsive movie table.
- Flexible forms.
- Mobile-friendly buttons and layouts.

## 🚀 Getting Started

Follow these instructions to run the project locally.

### Prerequisites

Make sure you have installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Visual Studio](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/Artemvorozhbyt/FilmDatabase.git
```

**2. Navigate to the project directory**

```bash
cd FilmDatabase
```

**3. Restore dependencies**

```bash
dotnet restore
```

**4. Build the application**

```bash
dotnet build
```

**5. Run the application**

```bash
dotnet run
```

**6. Open the application**

Open the local URL displayed in your terminal, for example:

```text
https://localhost:5001
```

The exact port may differ depending on your local configuration.

## 🔄 Application Workflow

The application supports the following operations:

| Operation | Description |
|---|---|
| Create | Add a new movie to the collection |
| Read | Display all movies |
| Update | Edit existing movie information |
| Delete | Remove a movie after confirmation |

## 💾 Data Storage

The current version uses a static in-memory collection to store movie records.

This implementation is suitable for demonstrating CRUD functionality without requiring a database configuration.

**Note:** Movie records are not persistent and will be lost when the application stops or restarts.

Database integration using Entity Framework Core and SQLite could be implemented in a future version.

## 🎯 Project Goals

This project was developed to practise and demonstrate:

- ASP.NET Core MVC architecture.
- C# object-oriented programming.
- CRUD operations.
- Razor Views and Tag Helpers.
- HTML forms and validation.
- Bootstrap 5 responsive design.
- CSS customization.
- JavaScript event handling.
- Git and GitHub version control.

## 👨‍💻 Author

**Artem Vorozhbyt**

GitHub: [@Artemvorozhbyt](https://github.com/Artemvorozhbyt)

---

<div align="center">

**FilmDatabase**

Built with ❤️ using ASP.NET Core MVC

</div>
